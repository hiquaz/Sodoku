using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Meowdoku.Editor
{
    /// <summary>
    /// Batch-resizes PNG files while preserving their aspect ratio.
    /// </summary>
    public sealed class PngBatchResizerWindow : EditorWindow
    {
        private const string DefaultFolder = "Assets/_Project/Art/UI/CapybaraTheme";
        private const string ResizedSuffix = "_resized";

        private enum ResizeMode
        {
            AutoUiProfile,
            CustomMaxLongEdge,
            ScaleAllByPercent
        }

        private enum OutputMode
        {
            CreateResizedCopies,
            OverwriteOriginals
        }

        private sealed class ResizeResult
        {
            public string AssetPath;
            public string Message;
            public bool Changed;
        }

        private string folderPath = DefaultFolder;
        private bool includeSubfolders = true;
        private ResizeMode resizeMode = ResizeMode.AutoUiProfile;
        private int customMaxLongEdge = 1024;
        private int scalePercent = 100;
        private bool neverUpscale = true;
        private bool skipMultipleSpriteSheets = true;
        private OutputMode outputMode = OutputMode.CreateResizedCopies;
        private bool overwriteExistingCopies;
        private Vector2 resultScrollPosition;
        private readonly List<ResizeResult> results = new List<ResizeResult>();

        [MenuItem("Tools/Meowdoku/PNG Batch Resizer")]
        public static void Open()
        {
            GetWindow<PngBatchResizerWindow>("PNG Batch Resizer");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("PNG Batch Resizer", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Resizes every PNG while keeping its aspect ratio. The default output is a _resized copy, so existing UI references stay untouched.",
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
                    var selectedPath = EditorUtility.OpenFolderPanel("Select PNG folder", GetAbsoluteFolderPath(), string.Empty);
                    if (string.IsNullOrEmpty(selectedPath))
                        return;

                    var selectedAssetPath = FileUtil.GetProjectRelativePath(selectedPath);
                    if (selectedAssetPath.StartsWith("Assets", StringComparison.OrdinalIgnoreCase))
                        folderPath = NormalizeAssetPath(selectedAssetPath);
                    else
                        EditorUtility.DisplayDialog("Invalid folder", "Select a folder inside this Unity project.", "OK");
                }
            }

            includeSubfolders = EditorGUILayout.Toggle("Include subfolders", includeSubfolders);
        }

        private void DrawOptions()
        {
            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Resize settings", EditorStyles.boldLabel);

            resizeMode = (ResizeMode)EditorGUILayout.EnumPopup("Sizing mode", resizeMode);
            if (resizeMode == ResizeMode.CustomMaxLongEdge)
            {
                customMaxLongEdge = Mathf.Max(1, EditorGUILayout.IntField("Max long edge (px)", customMaxLongEdge));
            }
            else if (resizeMode == ResizeMode.ScaleAllByPercent)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    scalePercent = Mathf.Clamp(EditorGUILayout.IntField("Scale all (%)", scalePercent), 10, 400);

                    if (GUILayout.Button("-10%", GUILayout.Width(55f)))
                        scalePercent = Mathf.Max(10, scalePercent - 10);

                    if (GUILayout.Button("+10%", GUILayout.Width(55f)))
                        scalePercent = Mathf.Min(400, scalePercent + 10);
                }

                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Space(EditorGUIUtility.labelWidth);
                    if (GUILayout.Button("50%", GUILayout.Width(55f)))
                        scalePercent = 50;
                    if (GUILayout.Button("100%", GUILayout.Width(55f)))
                        scalePercent = 100;
                    if (GUILayout.Button("200%", GUILayout.Width(55f)))
                        scalePercent = 200;
                }

                EditorGUILayout.HelpBox(
                    "Applies the same percentage to every PNG. Example: 90% reduces all images by 10%; 110% enlarges all images by 10%.",
                    MessageType.None);
            }
            else
            {
                EditorGUILayout.HelpBox(
                    "Auto UI profile: icon = 256px, button/frame/bar = 512px, character/popup = 1024px, background/mockup/preview = 1920px. Other files use 1024px.",
                    MessageType.None);
            }

            if (resizeMode != ResizeMode.ScaleAllByPercent)
                neverUpscale = EditorGUILayout.Toggle("Never upscale", neverUpscale);
            skipMultipleSpriteSheets = EditorGUILayout.Toggle("Skip Multiple sprite sheets", skipMultipleSpriteSheets);
            if (skipMultipleSpriteSheets)
                EditorGUILayout.LabelField("Multiple sheets are skipped because their sprite rects would no longer match after resizing.", EditorStyles.miniLabel);

            outputMode = (OutputMode)EditorGUILayout.EnumPopup("Output", outputMode);

            if (outputMode == OutputMode.CreateResizedCopies)
            {
                overwriteExistingCopies = EditorGUILayout.Toggle("Overwrite existing _resized", overwriteExistingCopies);
            }
            else
            {
                EditorGUILayout.HelpBox(
                    "This replaces the original PNG files. Their Unity GUID and importer settings are retained.",
                    MessageType.Warning);
            }
        }

        private void DrawActions()
        {
            EditorGUILayout.Space(6f);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Analyze sizes", GUILayout.Height(28f)))
                    ProcessAll(false);

                if (GUILayout.Button("Create resized PNGs", GUILayout.Height(28f)))
                    ProcessAll(true);

                if (GUILayout.Button("Clear", GUILayout.Height(28f)))
                    results.Clear();
            }
        }

        private void DrawResults()
        {
            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Results", EditorStyles.boldLabel);
            if (results.Count == 0)
            {
                EditorGUILayout.LabelField("No results yet.", EditorStyles.miniLabel);
                return;
            }

            resultScrollPosition = EditorGUILayout.BeginScrollView(resultScrollPosition, GUILayout.MinHeight(120f));
            for (var i = 0; i < results.Count; i++)
            {
                var result = results[i];
                EditorGUILayout.HelpBox(result.AssetPath + "\n" + result.Message, result.Changed ? MessageType.Info : MessageType.None);
            }
            EditorGUILayout.EndScrollView();
        }

        private void ProcessAll(bool writeFiles)
        {
            results.Clear();
            var normalizedFolder = NormalizeAssetPath(folderPath);
            if (!AssetDatabase.IsValidFolder(normalizedFolder))
            {
                EditorUtility.DisplayDialog("Invalid folder", "Folder was not found: " + normalizedFolder, "OK");
                return;
            }

            var candidates = FindPngAssets(normalizedFolder);
            if (candidates.Count == 0)
            {
                EditorUtility.DisplayDialog("No PNG found", "No PNG files were found in this folder.", "OK");
                return;
            }

            if (writeFiles && !ConfirmOperation(candidates.Count))
                return;

            var changedCount = 0;
            try
            {
                for (var i = 0; i < candidates.Count; i++)
                {
                    if (EditorUtility.DisplayCancelableProgressBar(
                            writeFiles ? "Resizing PNGs" : "Analyzing PNGs",
                            Path.GetFileName(candidates[i]),
                            (float)i / candidates.Count))
                        break;

                    var result = ProcessAsset(candidates[i], writeFiles);
                    results.Add(result);
                    if (result.Changed)
                        changedCount++;
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                if (writeFiles)
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }

            Debug.Log(string.Format(
                "PNG Batch Resizer completed. {0}: {1}, processed: {2}.",
                writeFiles ? "Resized" : "Candidates",
                changedCount,
                results.Count));
        }

        private List<string> FindPngAssets(string normalizedFolder)
        {
            var candidates = new List<string>();
            var assetGuids = AssetDatabase.FindAssets(string.Empty, new[] { normalizedFolder });
            for (var i = 0; i < assetGuids.Length; i++)
            {
                var assetPath = NormalizeAssetPath(AssetDatabase.GUIDToAssetPath(assetGuids[i]));
                if (!string.Equals(Path.GetExtension(assetPath), ".png", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!includeSubfolders && !string.Equals(GetParentAssetPath(assetPath), normalizedFolder, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (Path.GetFileNameWithoutExtension(assetPath).EndsWith(ResizedSuffix, StringComparison.OrdinalIgnoreCase))
                    continue;

                candidates.Add(assetPath);
            }

            return candidates;
        }

        private bool ConfirmOperation(int fileCount)
        {
            if (outputMode == OutputMode.OverwriteOriginals)
            {
                return EditorUtility.DisplayDialog(
                    "Overwrite PNG originals?",
                    string.Format("The tool may replace {0} original PNG files. Back up first if needed.", fileCount),
                    "Resize originals",
                    "Cancel");
            }

            if (!overwriteExistingCopies)
                return true;

            return EditorUtility.DisplayDialog(
                "Overwrite existing _resized files?",
                "Existing resized copies may be replaced.",
                "Continue",
                "Cancel");
        }

        private ResizeResult ProcessAsset(string assetPath, bool writeFile)
        {
            var result = new ResizeResult { AssetPath = assetPath };
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                result.Message = "Skipped: TextureImporter was not found.";
                return result;
            }

            if (skipMultipleSpriteSheets && importer.spriteImportMode == SpriteImportMode.Multiple)
            {
                result.Message = "Skipped: this is a Multiple sprite sheet.";
                return result;
            }

            var sourceSettings = new TextureImporterSettings();
            importer.ReadTextureSettings(sourceSettings);
            var sourceTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                var sourceBytes = File.ReadAllBytes(AssetPathToAbsolutePath(assetPath));
                if (!ImageConversion.LoadImage(sourceTexture, sourceBytes, false))
                {
                    result.Message = "Skipped: PNG could not be decoded.";
                    return result;
                }

                var maxLongEdge = GetMaxLongEdge(assetPath);
                var targetSize = resizeMode == ResizeMode.ScaleAllByPercent
                    ? CalculateScaledSize(sourceTexture.width, sourceTexture.height, scalePercent)
                    : CalculateTargetSize(sourceTexture.width, sourceTexture.height, maxLongEdge, neverUpscale);
                var sizingDescription = resizeMode == ResizeMode.ScaleAllByPercent
                    ? "scale " + scalePercent + "%"
                    : "limit " + maxLongEdge + "px";
                if (targetSize.x == sourceTexture.width && targetSize.y == sourceTexture.height)
                {
                    result.Message = string.Format("Unchanged: {0}x{1} ({2}).", sourceTexture.width, sourceTexture.height, sizingDescription);
                    return result;
                }

                var outputAssetPath = GetOutputAssetPath(assetPath);
                if (!writeFile)
                {
                    result.Changed = true;
                    result.Message = string.Format(
                        "Proposed: {0}x{1} -> {2}x{3} ({4}).",
                        sourceTexture.width,
                        sourceTexture.height,
                        targetSize.x,
                        targetSize.y,
                        sizingDescription);
                    return result;
                }

                var outputAbsolutePath = AssetPathToAbsolutePath(outputAssetPath);
                if (File.Exists(outputAbsolutePath) && !ShouldOverwrite())
                {
                    result.Message = "Skipped: output already exists -> " + outputAssetPath;
                    return result;
                }

                var resizedTexture = ResizeTexture(sourceTexture, targetSize.x, targetSize.y);
                try
                {
                    File.WriteAllBytes(outputAbsolutePath, resizedTexture.EncodeToPNG());
                }
                finally
                {
                    DestroyImmediate(resizedTexture);
                }

                if (outputMode == OutputMode.OverwriteOriginals)
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                else
                    CopyImporterSettings(outputAssetPath, sourceSettings);

                result.Changed = true;
                result.Message = string.Format(
                    "Resized: {0}x{1} -> {2}x{3}{4}",
                    sourceTexture.width,
                    sourceTexture.height,
                    targetSize.x,
                    targetSize.y,
                    outputMode == OutputMode.CreateResizedCopies ? " -> " + outputAssetPath : string.Empty);
                return result;
            }
            catch (Exception exception)
            {
                result.Message = "Error: " + exception.Message;
                Debug.LogException(exception);
                return result;
            }
            finally
            {
                DestroyImmediate(sourceTexture);
            }
        }

        private int GetMaxLongEdge(string assetPath)
        {
            if (resizeMode == ResizeMode.CustomMaxLongEdge)
                return customMaxLongEdge;

            var fileName = Path.GetFileNameWithoutExtension(assetPath).ToLowerInvariant();
            if (ContainsAny(fileName, "background", "mockup", "preview", "screen"))
                return 1920;
            if (ContainsAny(fileName, "icon", "heart", "star", "cross", "hint", "settings", "home"))
                return 256;
            if (ContainsAny(fileName, "button", "frame", "bar", "board", "level"))
                return 512;
            if (ContainsAny(fileName, "capybara", "popup", "character"))
                return 1024;

            return 1024;
        }

        private static Vector2Int CalculateScaledSize(int width, int height, int percent)
        {
            var scale = Mathf.Max(1, percent) / 100f;
            return new Vector2Int(
                Mathf.Max(1, Mathf.RoundToInt(width * scale)),
                Mathf.Max(1, Mathf.RoundToInt(height * scale)));
        }

        private static bool ContainsAny(string value, params string[] terms)
        {
            for (var i = 0; i < terms.Length; i++)
            {
                if (value.IndexOf(terms[i], StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }

        private static Vector2Int CalculateTargetSize(int width, int height, int maxLongEdge, bool neverUpscale)
        {
            var currentLongEdge = Mathf.Max(width, height);
            if (neverUpscale && currentLongEdge <= maxLongEdge)
                return new Vector2Int(width, height);

            var scale = maxLongEdge / (float)currentLongEdge;
            return new Vector2Int(
                Mathf.Max(1, Mathf.RoundToInt(width * scale)),
                Mathf.Max(1, Mathf.RoundToInt(height * scale)));
        }

        private static Texture2D ResizeTexture(Texture2D sourceTexture, int targetWidth, int targetHeight)
        {
            var renderTexture = RenderTexture.GetTemporary(targetWidth, targetHeight, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var previousActive = RenderTexture.active;
            try
            {
                renderTexture.filterMode = FilterMode.Bilinear;
                Graphics.Blit(sourceTexture, renderTexture);
                RenderTexture.active = renderTexture;

                var resizedTexture = new Texture2D(targetWidth, targetHeight, TextureFormat.RGBA32, false);
                resizedTexture.ReadPixels(new Rect(0f, 0f, targetWidth, targetHeight), 0, 0);
                resizedTexture.Apply(false, false);
                return resizedTexture;
            }
            finally
            {
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(renderTexture);
            }
        }

        private bool ShouldOverwrite()
        {
            return outputMode == OutputMode.OverwriteOriginals || overwriteExistingCopies;
        }

        private string GetOutputAssetPath(string sourceAssetPath)
        {
            if (outputMode == OutputMode.OverwriteOriginals)
                return sourceAssetPath;

            return GetParentAssetPath(sourceAssetPath) + "/" + Path.GetFileNameWithoutExtension(sourceAssetPath) + ResizedSuffix + ".png";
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

        private string GetAbsoluteFolderPath()
        {
            var absolutePath = AssetPathToAbsolutePath(NormalizeAssetPath(folderPath));
            return Directory.Exists(absolutePath) ? absolutePath : UnityEngine.Application.dataPath;
        }

        private static string GetParentAssetPath(string assetPath)
        {
            var lastSlashIndex = assetPath.LastIndexOf('/');
            return lastSlashIndex < 0 ? string.Empty : assetPath.Substring(0, lastSlashIndex);
        }

        private static string NormalizeAssetPath(string path)
        {
            return string.IsNullOrEmpty(path) ? string.Empty : path.Replace('\\', '/').TrimEnd('/');
        }

        private static string AssetPathToAbsolutePath(string assetPath)
        {
            var projectRoot = Directory.GetParent(UnityEngine.Application.dataPath).FullName;
            return Path.GetFullPath(Path.Combine(projectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar)));
        }
    }
}
