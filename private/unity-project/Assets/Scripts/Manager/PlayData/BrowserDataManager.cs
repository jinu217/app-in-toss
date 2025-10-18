#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// Persists play data to browser LocalStorage when running as a WebGL build.
/// </summary>
public class BrowserDataManager : DataManager
{
    [DllImport("__Internal", EntryPoint = "SaveData")]
    private static extern void WebGL_SaveData(string key, string value);

    [DllImport("__Internal", EntryPoint = "LoadData")]
    private static extern string WebGL_LoadData(string key);

    public override void SaveData(string key, string value)
    {
        if (string.IsNullOrEmpty(key))
        {
            Debug.LogWarning("BrowserDataManager.SaveData was called with an empty key.");
            return;
        }

        WebGL_SaveData(key, value ?? string.Empty);
    }

    public override string LoadData(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            Debug.LogWarning("BrowserDataManager.LoadData was called with an empty key.");
            return null;
        }

        return WebGL_LoadData(key);
    }
}
#endif