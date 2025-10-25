#if UNITY_IOS
using System.Runtime.InteropServices;

public static class NativeCloudSaveWrapper
{
    #region Extern 'C'

    [DllImport("__Internal")]
    private static extern void _SaveJSONToiCloud(string key, string jsonString);

    [DllImport("__Internal")]
    private static extern string _LoadJSONFromiCloud(string key, string defaultValue);

    [DllImport("__Internal")]
    private static extern void _iCloudSaveIntValue(string key, int value);

    [DllImport("__Internal")]
    private static extern int _iCloudGetIntValue(string key, int defaultValue);

    [DllImport("__Internal")]
    private static extern void _iCloudSaveBoolValue(string key, bool value);

    [DllImport("__Internal")]
    private static extern bool _iCloudGetBoolValue(string key, bool defaultValue);

    [DllImport("__Internal")]
    private static extern void _iCloudSaveStringValue(string key, string value);

    [DllImport("__Internal")]
    private static extern string _iCloudGetStringValue(string key, string defaultValue);

    #endregion



    #region CS Methods

    public static void SaveJson(string key, string jsonString) => _SaveJSONToiCloud(key, jsonString);
    
    public static string LoadJson(string key, string defaultValue = null) => _LoadJSONFromiCloud(key, defaultValue);
    
    public static void SaveInt(string key, int value) => _iCloudSaveIntValue(key, value);
    
    public static int LoadInt(string key, int defaultValue = 0) => _iCloudGetIntValue(key, defaultValue);
    
    public static void SaveBool(string key, bool value) => _iCloudSaveBoolValue(key, value);
    
    public static bool LoadBool(string key, bool defaultValue = false) => _iCloudGetBoolValue(key, defaultValue);
    
    public static void SaveString(string key, string value) => _iCloudSaveStringValue(key, value);
    
    public static string LoadString(string key, string defaultValue = "") => _iCloudGetStringValue(key, defaultValue);

    #endregion
}
#endif