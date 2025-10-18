using UnityEngine;

/// <summary>
/// Base contract for persisting play data. Platform-specific implementations derive from this class.
/// </summary>
public abstract class DataManager : Singleton<DataManager>
{
    public abstract void SaveData(string key, string value);

    public abstract string LoadData(string key);
}