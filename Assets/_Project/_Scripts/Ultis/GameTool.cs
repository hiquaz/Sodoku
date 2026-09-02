using System.Collections;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System;
using UnityEditor;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine.EventSystems;
using System.Text;
using Meowdoku.Runtime;
// using Cysharp.Threading.Tasks;
using UnityEngine.Networking;
using UnityEngine.UIElements;
using Debug = UnityEngine.Debug;

public static class GameTool
{   
    #region EXCUTE_FUNCTION
    public static void ChangeGameSpeed(float timeScale) => Time.timeScale = timeScale;
    public static void PauseGame() => Time.timeScale = 0;
    public static void ResumeGame() => Time.timeScale = 1;
    
    public static void Log(object message = null)
    {
        // LogCall(message);
        UnityEngine.Debug.Log(message);
    }
    // public static void LogCall(
    //     object message
    //     , [System.Runtime.CompilerServices.CallerLineNumber] int line = 0
    //     , [System.Runtime.CompilerServices.CallerMemberName] string memberName = ""
    //     , [System.Runtime.CompilerServices.CallerFilePath] string filePath = ""
    // )
    // {
    //     UnityEngine.Debug.Log($"{line} :: {memberName} :: {filePath} :: {message}");
    // }
    public static void ReloadCurrentScene()
    {
        if (SceneLoader.Instance != null)
            SceneLoader.Instance.ReloadCurrentScene();
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    
    public static bool IsNull(this object obj)
        => obj == null || ReferenceEquals(obj, null) || obj.Equals(null);
    public static Vector2 ZRotationToVector2(float z)
    {
        float fRotation = z * Mathf.Deg2Rad;
        float fX = Mathf.Sin(fRotation);
        float fY = Mathf.Cos(fRotation);

        return new Vector2(fY, fX); ;
    }
    public static float CalculateVelocity(float distance, float time)
    {
        return distance / time;
    }
    public static float CalculateAcceleration(float deltaVelocity, float deltaTime)
    {
        return deltaVelocity / deltaTime;
    }
    public static Vector2 GetRandomDirection()
    {
        float x = UnityEngine.Random.Range(-1.0f, 1.0f);
        float y;

        if (UnityEngine.Random.value < 0.5f)
        {
            y = 1.0f - Mathf.Abs(x);
        }
        else
        {
            y = -1.0f + Mathf.Abs(x);
        }

        return new Vector2(x, y).normalized;
    }
    public static void ResetOfflineTime(DateTime date)
    {
        PlayerPrefs.SetString("LastOffline", date.ToString());
    }
    public static T[] RemoveFirstArrayElement<T>(this T[] original)
    {
        if (original.Length == 0)
        {
            Debug.LogError("Array is empty");
        }
        return original.Skip(1).ToArray();
    }
    public static T[] RemoveArrayElement<T>(this T[] original, int index)
    {
        if (index < 0 || index >= original.Length)
        {
            Debug.LogError(" Index is out of range. Index: " + index + " Array Length: " + original.Length);
        }
        return original.Where((value, i) => i != index).ToArray();
    }
    public static void EnsureSize<T>(ref T[] array, int size)
    {
        if (array == null)
        {
            array = new T[size];
            return;
        }

        if (array.Length != size)
        {
            Array.Resize(ref array, size);
        }
    }
    public static T[] RemoveNulls<T>(this T[] original) where T : class
    {
        if (original == null) return null;
        return original.Where(item => !item.IsNull()).ToArray();
    }
    public static T[] AddItemToArray<T>(this T[] original, T itemToAdd)
    {
        return original.Concat(new[] { itemToAdd }).ToArray();
    }
    public static void AddValues<TKey>(this Dictionary<TKey, double> target, IReadOnlyDictionary<TKey, double> source)
    {
        foreach (var (key, value) in source) { target[key] = target.GetValueOrDefault(key) + value; }
    }
    public static bool UnityInternetAvailable()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    public static float GetRandomInRange(float value_1, float value_2)
    {
        return value_1 < value_2 ? UnityEngine.Random.Range(value_1, value_2) : UnityEngine.Random.Range(value_2, value_1);
    }
    public static T[] GetRandomElements<T>(T[] array, int count)
    {
        if (array == null || array.Length == 0 || count <= 0)
        {
            return new T[0];
        }

        if (count >= array.Length)
        {
            return array;
        }

        List<T> elements = array.ToList();
        List<T> result = new List<T>();

        System.Random random = new System.Random();

        for (int i = 0; i < count; i++)
        {
            int randomIndex = random.Next(0, elements.Count);
            result.Add(elements[randomIndex]);
            elements.RemoveAt(randomIndex);
        }

        return result.ToArray();
    }
    public static T GetRandomEnumValue<T>()
    {
        if (!typeof(T).IsEnum)
        {
            throw new ArgumentException("T must be an enumerated type");
        }

        T[] values = (T[])Enum.GetValues(typeof(T));
        int randomIndex = UnityEngine.Random.Range(0, values.Length);

        return values[randomIndex];
    }
    public static T[,] ConvertArrayTo2D<T>(T[] array, int rows, int columns)
    {
        if (array.Length != rows * columns)
        {
            throw new ArgumentException("Invalid array size");
        }

        T[,] result = new T[rows, columns];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                result[i, j] = array[i * columns + j];
            }
        }

        return result;
    }

    public static T[] ConvertArrayTo1D<T>(T[,] array)
    {
        int rows = array.GetLength(0);
        int columns = array.GetLength(1);

        T[] result = new T[rows * columns];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                result[i * columns + j] = array[i, j];
            }
        }

        return result;
    }   
    public static T PickByFloat01Value<T>(this T[] array, float value01)
    {
        if (array == null || array.Length == 0)
            return default;

        int index = Mathf.Clamp(
            Mathf.FloorToInt(value01 * array.Length),
            0,
            array.Length - 1
        );

        return array[index];
    }
    public static void SetActive(this VisualElement element, bool active)
    {
        element.style.display = active ? DisplayStyle.Flex : DisplayStyle.None;
    }
    #if UNITY_EDITOR
    public static void Ping(this ScriptableObject so)
    {
        if (so != null)
        {
            EditorGUIUtility.PingObject(so);
            Selection.activeObject = so;
        }
        else
        {
            Debug.LogWarning("SO is null, cannot ping.");
        }
    }
    #endif
#endregion

    #region CONVERT
    public static string ConvertToTens(this int origin)
    {
        if (origin < 10)
        {
            return "0" + origin.ToString();
        }
        else
        {
            return origin.ToString();
        }
    }
    public static string MinuteToHour(this int minutes)
    {
        string time = "";
        if ((int)(minutes / 60.0f) >= 10)
        {
            time += ((int)(minutes / 60.0f)).ToString();
        }
        else
        {
            time += "0" + ((int)(minutes / 60.0f)).ToString();
        }
        if ((int)(minutes % 60) >= 10)
        {
            time += "h" + ((int)(minutes % 60)).ToString() + "m";
        }
        else
        {
            time += "h0" + ((int)(minutes % 60)).ToString() + "m";
        }
        return time;
    }
    public static string SecondsToMinute(this int seconds)
    {
        //if (seconds >= 60)
        //{
        //    return ((int)(seconds / 60.0f)).ToString() + "m" + ((int)(seconds % 60)).ToString() + "s";
        //}
        //return seconds.ToString() + "s";

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;
        return string.Format("{0:00}:{1:00}", minutes, remainingSeconds);
    }
    public static int ToMinute(this float seconds) => ((int) (seconds / 60f));
    public static string SecondsToHour(this int totalSeconds)
    {
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;
        return string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
    }
    public static string SecondsToDay(this int totalSeconds)
    {
        int days = totalSeconds / 86400;
        int hours = (totalSeconds % 86400) / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        if (days > 0)
        {
            // 1d 05:23:10
            return string.Format("{0}d {1:00}h", days, hours);
        }
        else if (hours > 0)
        {
            // 05:23:10
            return string.Format("{0:00}h {1:00}m", hours, minutes);
        }
        else if (minutes > 0)
        {
            // 23:10
            return string.Format("{0:00}m {1:00}s", minutes, seconds);
        }
        else
        {
            // 10s
            return string.Format("{0}s", seconds);
        }
    }
    public static string FormatTimeSpan(this TimeSpan ts)
    {
        if (ts.TotalSeconds < 0)
            ts = TimeSpan.Zero;

        if (ts.TotalDays >= 1)
            return $"{(int)ts.TotalDays}d {ts.Hours:D2}h";

        if (ts.TotalHours >= 1)
            return $"{(int)ts.TotalHours}h {ts.Minutes:D2}m";

        if (ts.TotalMinutes >= 1)
            return $"{(int)ts.TotalMinutes}m {ts.Seconds:D2}s";

        return $"{ts.Seconds}s";
    }


    static string[] prefixes = { "", "K", "M", "B", "T", "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT",
                                    "AU", "AV", "AW", "AX", "AY", "AZ", "BA", "BB", "BC", "BD", "BE", "BF", "BG", "BH", "BI", "BJ", "BK", "BL", "BM", "BN", "BO", "BP", "BQ", "BR", "BS", "BT",
                                    "BU", "BV", "BW", "BX", "BY", "BZ"};
    public static string ToMoney(this double money)
    {
        if (money < 1000)
            return Math.Round(money).ToString();

        int index = 0;
        double value = money;

        while (value >= 1000 && index < prefixes.Length - 1)
        {
            value /= 1000;
            index++;
        }
        return $"{value:0.#}{prefixes[index]}";
    }
    public static string ToMoney(this float money)
    {
        if (money == 0) return "0";

        bool isNegative = money < 0;
        float value = Mathf.Abs(money);

        if (value < 1000f)
            return (isNegative ? "-" : "") + Mathf.Round(value).ToString("N0");

        int index = 0;

        while (value >= 1000f && index < prefixes.Length - 1)
        {
            value /= 1000f;
            index++;
        }

        return $"{(isNegative ? "-" : "")}{value:0.#}{prefixes[index]}";
    }
    public static string RankIntToText(this int index)
    {
        switch (index + 1)
        {
            case 1:
                return "1st";
            case 2:

                return "2nd";
            case 3:

                return "3rd";
            default:
                return index.ToString() + "th";
        }
    }
    public static float ConvertPixelsToDp(float px)
    {
        float density = Screen.dpi / 160f;
        return px / density;
    }
    public static string StringToUnicode(string input)
    {
        //int utf32 = char.ConvertToUtf32(input, 0);
        //return $"{utf32:X4}".ToLower();
        StringBuilder unicodeString = new StringBuilder();
        int i = 0;
        while (i < input.Length)
        {
            char c = input[i];
            int utf32 = char.ConvertToUtf32(input, i);
            if (utf32 > 0xFFFF)
            {
                unicodeString.AppendFormat("{0:X4}-", utf32);
                i++;
            }
            else
            {
                unicodeString.AppendFormat("{0:X4}-", utf32);
            }
            i++;
        }
        return unicodeString.ToString().TrimEnd('-').ToLower();
    }
    public static Vector2 GetInCanvasAnchorPos(RectTransform rectTransform) // require root is canvas
    {
        var canvasRectTransform = rectTransform.root.GetComponent<RectTransform>();
        Vector3 worldPosition = rectTransform.position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform, 
            RectTransformUtility.WorldToScreenPoint(Camera.main, worldPosition),
            Camera.main, 
            out Vector2 canvasLocalPosition
        );
        return canvasLocalPosition;
    }
    public static string FormatToTitleCase(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;
        return char.ToUpper(input[0]) + input.Substring(1);
    }
    public static string FormatToLowerWithoutSpaces(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;
        string result = input.Replace('_', ' ').Replace(" ", "");
        return result.ToLower();
    }
    
    public static string ToReadable(this Enum value)
    {
        var s = value.ToString();
        s = System.Text.RegularExpressions.Regex.Replace(
            s,
            "([A-Z]+)([A-Z][a-z])",
            "$1 $2"
        );
        s = System.Text.RegularExpressions.Regex.Replace(
            s,
            "([a-z])([A-Z])",
            "$1 $2"
        );
        return s;
    }



    #endregion
    
    #region Check mouse on UI element
    public static bool IsPointerOverUIObject()
    {
        PointerEventData eventDataCurrentPosition = new(EventSystem.current)
        {
            position = new Vector2(Input.mousePosition.x, Input.mousePosition.y)
        };
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
        return results.Count > 0;
    }

    public static bool IsPointerOverUIElement()
    {
        return IsPointerOverUIElement(GetEventSystemRaycastResults());
    }
    ///Returns 'true' if we touched or hovering on Unity UI element.
    public static bool IsPointerOverUIElement(List<RaycastResult> eventSystemRaysastResults)
    {
        foreach (RaycastResult curRaysastResult in eventSystemRaysastResults)
        {
            if (curRaysastResult.gameObject.layer == LayerMask.NameToLayer("UI"))
            {
                return true;
            }

        }

        return false;
    }
    ///Gets all event systen raycast results of current mouse or touch position.
    public static List<RaycastResult> GetEventSystemRaycastResults()
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };
        List<RaycastResult> raysastResults = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, raysastResults);
        return raysastResults;
    }
#endregion

    #region PLAYER_DATA
    private static string UserDataSaveFile = "UserData.es3";
    public static UserData LoadUserData()
    {
        UserData userData = ES3.Load("UserData", UserDataSaveFile, new UserData());
        userData.CheckNullableObject();

        return userData;
    }
    public static void SaveUserData(UserData data)
    {
        ES3.Save("UserData", data, UserDataSaveFile);
    }
    public static void ResetUserData()
    {
        ES3.DeleteKey("UserData", UserDataSaveFile);
    }
    #endregion
    
    #region Editor

#if UNITY_EDITOR
    public static List<T> GetAllSOInFolder<T>(string saveFolder) where T : ScriptableObject
    {
        List<T> allSO = new List<T>();
        string[] filePaths = System.IO.Directory.GetFiles(saveFolder);

        foreach (string filePath in filePaths)
        {
            string fileName = System.IO.Path.GetFileName(filePath);
            if (fileName.EndsWith(".asset"))
            {
                T so = AssetDatabase.LoadAssetAtPath<T>(filePath);
                if (so != null)
                {
                    allSO.Add(so);
                }
            }
        }
        Debug.Log(allSO.Count + " ScriptableObject(s) found in " + saveFolder);
        return allSO;
    }
#endif
    #endregion

    #region 3rd Party

    public static void OpenAppStoreGame() // for android only, in ios, call apple API
    {
#if UNITY_ANDROID
        Application.OpenURL("market://details?id=" + Application.identifier);
#endif
    }
    #endregion
}
