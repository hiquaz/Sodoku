using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Meowdoku.Editor
{
    /// <summary>
    /// Crops transparent borders from a batch of PNG files.
    /// The tool intentionally works on the whole image, so Multiple sprite sheets are skipped by default.
    /// </summary>
    public sealed class PngWhitespaceTrimmerWindow : EditorWindow
    {
        private const string DefaultFolder = "Assets/_Project/Art/UI/CapybaraTheme";
        private const string TrimmedSuffix = "_trimmed";

        private enum OutputMode
        {
            CreateTrimmedCopies,
            OverwriteOriginals
        }

        private sealed class TrimResult
        {
            public string AssetPath;
            public string Message;
            public bool Changed;
        }

        private string folderPath = DefaultFolder;
        private bool includeSubfolders = true;
        private bool skipMultipleSpriteSheets = true;
        private int alphaThreshold = 1;
        private int padding;
        private OutputMode outputMode = OutputMode.CreateTrimmedCopies;
        private bool overwriteExistingCopies;
        private Vector2 resultScrollPosition;
        private readonly List<TrimResult> results = new List<TrimResult>();

        [MenuItem("Tools/Meowdoku/PNG Whitespace Trimmer")]
        public static void Open()
        {
            GetWindow<PngWhitespaceTrimmerWindow>("PNG Whitespace Trimmer");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("PNG Whitespace Trimmer", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Cắt phần viền trong suốt của từng PNG. Alpha Threshold = 0 chỉ bỏ pixel alpha bằng 0; tăng giá trị để bỏ thêm viền gần như trong suốt.",
                MessageType.Info);

            DrawFolderInput();
            DrawOptions();
            DrawActions();
            DrawResults();
        }

        private void DrawFolderInput()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                folderPath = EditorGUILayout.TextField("Folder", folderPath);

                if (GUILayout.Button("Browse", GUILayout.Width(70f)))
                {
                    var absolutePath = EditorUtility.OpenFolderPanel("Select PNG folder", GetAbsoluteFolderPath(), string.Empty);
                    if (!string.IsNullOrEmpty(absolutePath))
                    {
                        var selectedAssetPath = FileUtil.GetProjectRelativePath(absolutePath);
                        if (selectedAssetPath.StartsWith("Assets", StringComparison.OrdinalIgnoreCase))
                            folderPath = NormalizeAssetPath(selectedAssetPath);
                        else
                            EditorUtility.DisplayDialog("Invalid folder", "Hãy chọn một folder nằm bên trong Unity project.", "OK");
                    }
                }
            }

            includeSubfolders = EditorGUILayout.Toggle("Include subfolders", includeSubfolders);
        }

        private void DrawOptions()
        {
            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Options", EditorStyles.boldLabel);

            outputMode = (OutputMode)EditorGUILayout.EnumPopup("Output", outputMode);
            alphaThreshold = EditorGUILayout.IntSlider("Alpha threshold", alphaThreshold, 0, 255);
            padding = Mathf.Max(0, EditorGUILayout.IntField("Padding (px)", padding));
            skipMultipleSpriteSheets = EditorGUILayout.Toggle("Skip Multiple sprite sheets", skipMultipleSpriteSheets);

            if (outputMode == OutputMode.CreateTrimmedCopies)
            {
                overwriteExistingCopies = EditorGUILayout.Toggle("Overwrite existing _trimmed", overwriteExistingCopies);
                EditorGUILayout.HelpBox(
                    "Bản sao sẽ có hậu tố _trimmed.png. File đã tồn tại sẽ được bỏ qua, trừ khi bật overwrite.",
                    MessageType.None);
            }
            else
            {
                EditorGUILayout.HelpBox(
                    "Overwrite sẽ thay thế file PNG gốc nhưng giữ nguyên GUID và cấu hình importer của asset.",
                    MessageType.Warning);
            }
        }

        private void DrawActions()
        {
            EditorGUILayout.Space(6f);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Trim PNGs", GUILayout.Height(28f)))
                    TrimAll();

                if (GUILayout.Button("Clear results", GUILayout.Height(28f)))
                    results.Clear();
            }
        }

        private void DrawResults()
        {
            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Results", EditorStyles.boldLabel);

            if (results.Count == 0)
            {
                EditorGUILayout.LabelField("Chưa có kết quả.", EditorStyles.miniLabel);
                return;
            }

            resultScrollPosition = EditorGUILayout.BeginScrollView(resultScrollPosition, GUILayout.MinHeight(100f));
            for (var i = 0; i < results.Count; i++)
            {
                var result = results[i];
                var messageType = result.Changed ? MessageType.Info : MessageType.None;
                EditorGUILayout.HelpBox(result.AssetPath + "\n" + result.Message, messageType);
            }
            EditorGUILayout.EndScrollView();
        }

        private void TrimAll()
        {
            results.Clear();

            var normalizedFolder = NormalizeAssetPath(folderPath);
            if (!AssetDatabase.IsValidFolder(normalizedFolder))
            {
                EditorUtility.DisplayDialog("Invalid folder", "Không tìm thấy folder: " + normalizedFolder, "OK");
                return;
            }

            var candidates = new List<string>();
            // Query Unity's asset database instead of converting file-system paths. This also works
            // for assets imported as Sprite, whose main asset type may not be Texture2D.
            var assetGuids = AssetDatabase.FindAssets(string.Empty, new[] { normalizedFolder });
            for (var i = 0; i < assetGuids.Length; i++)
            {
                var assetPath = NormalizeAssetPath(AssetDatabase.GUIDToAssetPath(assetGuids[i]));
                if (!string.Equals(Path.GetExtension(assetPath), ".png", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!includeSubfolders && !string.Equals(GetParentAssetPath(assetPath), normalizedFolder, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (Path.GetFileNameWithoutExtension(assetPath).EndsWith(TrimmedSuffix, StringComparison.OrdinalIgnoreCase))
                    continue;

                candidates.Add(assetPath);
            }

            if (candidates.Count == 0)
            {
                EditorUtility.DisplayDialog("No PNG found", "Folder không có PNG phù hợp để xử lý.", "OK");
                return;
            }

            if (!ConfirmOperation(candidates))
                return;

            var changedCount = 0;
            try
            {
                for (var i = 0; i < candidates.Count; i++)
                {
                    var progress = (float)i / candidates.Count;
                    var fileName = Path.GetFileName(candidates[i]);
                    if (EditorUtility.DisplayCancelableProgressBar("Trimming PNGs", fileName, progress))
                        break;

                    var result = TrimAsset(candidates[i]);
                    results.Add(result);
                    if (result.Changed)
                        changedCount++;
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }

            Debug.Log(string.Format(
                "PNG Whitespace Trimmer completed. Changed: {0}, processed: {1}.",
                changedCount,
                results.Count));
        }

        private bool ConfirmOperation(List<string> candidates)
        {
            if (outputMode == OutputMode.OverwriteOriginals)
            {
                return EditorUtility.DisplayDialog(
                    "Overwrite PNG originals?",
                    string.Format("Tool sẽ kiểm tra và có thể thay thế {0} file PNG gốc. Nên backup trước khi tiếp tục.", candidates.Count),
                    "Trim originals",
                    "Cancel");
            }

            if (!overwriteExistingCopies)
                return true;

            return EditorUtility.DisplayDialog(
                "Overwrite existing _trimmed files?",
                "Các file _trimmed đã tồn tại sẽ bị thay thế.",
                "Continue",
                "Cancel");
        }

        private TrimResult TrimAsset(string assetPath)
        {
            var result = new TrimResult { AssetPath = assetPath };
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;

            if (importer == null)
            {
                result.Message = "Skipped: không lấy được TextureImporter.";
                return result;
            }

            if (skipMultipleSpriteSheets && importer.spriteImportMode == SpriteImportMode.Multiple)
            {
                result.Message = "Skipped: đây là Multiple sprite sheet.";
                return result;
            }

            var wasReadable = importer.isReadable;
            var sourceImporterSettings = new TextureImporterSettings();
            importer.ReadTextureSettings(sourceImporterSettings);
            Texture2D sourceTexture = null;

            try
            {
                if (!wasReadable)
                {
                    importer.isReadable = true;
                    importer.SaveAndReimport();
                }

                sourceTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                if (sourceTexture == null)
                {
                    result.Message = "Skipped: không load được texture.";
                    return result;
                }

                var pixels = sourceTexture.GetPixels32();
                var bounds = FindOpaqueBounds(pixels, sourceTexture.width, sourceTexture.height, (byte)alphaThreshold, padding);
                if (!bounds.HasValue)
                {
                    result.Message = "Skipped: ảnh hoàn toàn trong suốt.";
                    return result;
                }

                var crop = bounds.Value;
                if (crop.width == sourceTexture.width && crop.height == sourceTexture.height)
                {
                    result.Message = string.Format("Unchanged: không có khoảng trong suốt (size {0}x{1}).", sourceTexture.width, sourceTexture.height);
                    return result;
                }

                var croppedTexture = new Texture2D(crop.width, crop.height, TextureFormat.RGBA32, false);
                try
                {
                    var croppedPixels = new Color32[crop.width * crop.height];
                    for (var y = 0; y < crop.height; y++)
                    {
                        var sourceOffset = (crop.y + y) * sourceTexture.width + crop.x;
                        var destinationOffset = y * crop.width;
                        Array.Copy(pixels, sourceOffset, croppedPixels, destinationOffset, crop.width);
                    }

                    croppedTexture.SetPixels32(croppedPixels);
                    croppedTexture.Apply(false, false);
                    var pngBytes = croppedTexture.EncodeToPNG();
                    var outputAssetPath = GetOutputAssetPath(assetPath);
                    var outputAbsolutePath = AssetPathToAbsolutePath(outputAssetPath);

                    if (File.Exists(outputAbsolutePath) && !ShouldOverwrite())
                    {
                        result.Message = "Skipped: output đã tồn tại -> " + outputAssetPath;
                        return result;
                    }

                    File.WriteAllBytes(outputAbsolutePath, pngBytes);
                    if (outputMode == OutputMode.OverwriteOriginals)
                        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                    else
                        CopyImporterSettings(outputAssetPath, sourceImporterSettings);

                    result.Changed = true;
                    result.Message = string.Format(
                        "Trimmed: {0}x{1} -> {2}x{3}{4}",
                        sourceTexture.width,
                        sourceTexture.height,
                        crop.width,
                        crop.height,
                        outputMode == OutputMode.CreateTrimmedCopies ? " -> " + outputAssetPath : string.Empty);
                    return result;
                }
                finally
                {
                    DestroyImmediate(croppedTexture);
                }
            }
            catch (Exception exception)
            {
                result.Message = "Error: " + exception.Message;
                Debug.LogException(exception);
                return result;
            }
            finally
            {
                if (sourceTexture != null)
                    Resources.UnloadAsset(sourceTexture);

                if (!wasReadable)
                {
                    importer.isReadable = false;
                    importer.SaveAndReimport();
                }
            }
        }

        private bool ShouldOverwrite()
        {
            return outputMode == OutputMode.OverwriteOriginals || overwriteExistingCopies;
        }

        private static void CopyImporterSettings(string outputAssetPath, TextureImporterSettings sourceSettings)
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var outputImporter = AssetImporter.GetAtPath(outputAssetPath) as TextureImporter;
            if (outputImporter == null)
                return;

            outputImporter.SetTextureSettings(sourceSettings);
            outputImporter.SaveAndReimport();
        }

        private string GetOutputAssetPath(string sourceAssetPath)
        {
            if (outputMode == OutputMode.OverwriteOriginals)
                return sourceAssetPath;

            var directory = Path.GetDirectoryName(sourceAssetPath).Replace('\\', '/');
            var fileName = Path.GetFileNameWithoutExtension(sourceAssetPath);
            return directory + "/" + fileName + TrimmedSuffix + ".png";
        }

        private string GetAbsoluteFolderPath()
        {
            var normalizedFolder = NormalizeAssetPath(folderPath);
            return Directory.Exists(AssetPathToAbsolutePath(normalizedFolder))
                ? AssetPathToAbsolutePath(normalizedFolder)
                : UnityEngine.Application.dataPath;
        }

        private static RectInt? FindOpaqueBounds(Color32[] pixels, int width, int height, byte alphaThreshold, int padding)
        {
            var minX = width;
            var minY = height;
            var maxX = -1;
            var maxY = -1;

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    if (pixels[y * width + x].a <= alphaThreshold)
                        continue;

                    minX = Mathf.Min(minX, x);
                    minY = Mathf.Min(minY, y);
                    maxX = Mathf.Max(maxX, x);
                    maxY = Mathf.Max(maxY, y);
                }
            }

            if (maxX < minX || maxY < minY)
                return null;

            minX = Mathf.Max(0, minX - padding);
            minY = Mathf.Max(0, minY - padding);
            maxX = Mathf.Min(width - 1, maxX + padding);
            maxY = Mathf.Min(height - 1, maxY + padding);
            return new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }

        private static string NormalizeAssetPath(string path)
        {
            return string.IsNullOrEmpty(path) ? string.Empty : path.Replace('\\', '/').TrimEnd('/');
        }

        private static string GetParentAssetPath(string assetPath)
        {
            var lastSlashIndex = assetPath.LastIndexOf('/');
            return lastSlashIndex < 0 ? string.Empty : assetPath.Substring(0, lastSlashIndex);
        }

        private static string AssetPathToAbsolutePath(string assetPath)
        {
            var projectRoot = Directory.GetParent(UnityEngine.Application.dataPath).FullName;
            var relativePath = assetPath.Replace('/', Path.DirectorySeparatorChar);
            return Path.GetFullPath(Path.Combine(projectRoot, relativePath));
        }
    }
}
