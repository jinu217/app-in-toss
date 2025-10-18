#if !UNITY_WEBGL || UNITY_EDITOR
using UnityEngine;

/// <summary>
/// Persists play data via PlayerPrefs while running in the editor or non-WebGL targets.
/// </summary>
public class LocalDataManager : DataManager
{
    public override void SaveData(string key, string value)
    {
        if (string.IsNullOrEmpty(key))
        {
            Debug.LogWarning("LocalDataManager.SaveData was called with an empty key.");
            return;
        }

        PlayerPrefs.SetString(key, value ?? string.Empty);
        PlayerPrefs.Save();
    }

    public override string LoadData(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            Debug.LogWarning("LocalDataManager.LoadData was called with an empty key.");
            return null;
        }

        return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;
    }
}
#endif
