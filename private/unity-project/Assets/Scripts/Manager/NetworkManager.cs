using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SocialPlatforms;

/// <summary>
/// NetworkManager handles server data transmission for user statistics and analytics.
/// Manages user key retrieval and data synchronization with the backend server.
/// All network operations run silently in the background without blocking the game.
/// </summary>
public class NetworkManager : Singleton<NetworkManager>
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void Network_GetUserKey(string gameObjectName, string callbackMethod);
    [DllImport("__Internal")] private static extern void Network_SendData(string userKey, string dataType, string dataValue, string gameObjectName, string callbackMethod);
    [DllImport("__Internal")] private static extern void Network_SendBulkData(string userKey, string dataJson, string gameObjectName, string callbackMethod);
    [DllImport("__Internal")] private static extern void Network_GetData(string userKey, string gameObjectName, string callbackMethod);
#endif

    private const string SYNC_FLAG_KEY = "serverSyncCompleted";

    protected override bool useDontDestroyOnLoad
    {
        get { return true; }
    }

    private string _userKey = null;
    private bool _isUserKeyLoading = false;
    private readonly List<Action<string>> _pendingCallbacks = new List<Action<string>>();

    /// <summary>
    /// Check if initial sync has been completed
    /// </summary>
    public bool IsSyncCompleted
    {
        get
        {
            string syncFlag = LocalDataManager.Instance.LoadData(SYNC_FLAG_KEY);
            return syncFlag == "true";
        }
    }

    /// <summary>
    /// Mark initial sync as completed
    /// </summary>
    private void SetSyncCompleted()
    {
        LocalDataManager.Instance.SaveData(SYNC_FLAG_KEY, "true");
    }

    /// <summary>
    /// Initialize the NetworkManager, retrieve user key, and perform initial sync if needed
    /// </summary>
    public void Initialize()
    {
        GetUserKey((userKey) =>
        {
            if (!string.IsNullOrEmpty(userKey))
            {
                if (!IsSyncCompleted)
                {
                    PerformInitialSync();
                }
            }
        });
    }

    /// <summary>
    /// Retrieves the user key from the JavaScript bridge
    /// </summary>
    public void GetUserKey(Action<string> callback)
    {
        if (!string.IsNullOrEmpty(_userKey))
        {
            callback?.Invoke(_userKey);
            return;
        }

        if (_isUserKeyLoading)
        {
            if (callback != null)
            {
                _pendingCallbacks.Add(callback);
            }
            return;
        }

        _isUserKeyLoading = true;
        if (callback != null)
        {
            _pendingCallbacks.Add(callback);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        // Network_GetUserKey(gameObject.name, nameof(OnUserKeyReceived));
#else
        // In editor, use a mock user key for testing
        OnUserKeyReceived("success:editor_test_user_key");
#endif
    }

    /// <summary>
    /// Callback for user key retrieval from JavaScript
    /// </summary>
    public void OnUserKeyReceived(string result)
    {
        _isUserKeyLoading = false;

        string userKeyResult = null;

        if (!string.IsNullOrEmpty(result) && result.StartsWith("success:"))
        {
            _userKey = result.Substring(8);
            userKeyResult = _userKey;
        }

        // Invoke all pending callbacks
        foreach (var callback in _pendingCallbacks)
        {
            callback?.Invoke(userKeyResult);
        }
        _pendingCallbacks.Clear();
    }

    /// <summary>
    /// Perform initial synchronization - first loads data from server, then sends local data
    /// </summary>
    private void PerformInitialSync()
    {
        if (string.IsNullOrEmpty(_userKey))
        {
            return;
        }

        // First, try to load data from server
#if UNITY_WEBGL && !UNITY_EDITOR
        // Network_GetData(_userKey, gameObject.name, nameof(OnGameDataReceived));
#else
        // In editor, simulate no server data found
        OnGameDataReceived("error:no data");
#endif
    }

    /// <summary>
    /// Callback for receiving game data from server
    /// </summary>
    public void OnGameDataReceived(string result)
    {
        if (!string.IsNullOrEmpty(result) && result.StartsWith("success:"))
        {
            try
            {
                string jsonData = result.Substring(8);
                var serverData = JsonUtility.FromJson<InitialSyncData>(jsonData);

                if (serverData != null)
                {
                    LocalDataManager.Instance.SaveData("overHeatLevel", serverData.overHeatLevel.ToString());
                    LocalDataManager.Instance.SaveData("damageLevel", serverData.damageLevel.ToString());
                    LocalDataManager.Instance.SaveData("kickbackLevel", serverData.kickbackLevel.ToString());
                    LocalDataManager.Instance.SaveData("attackSpeedLevel", serverData.attackSpeedLevel.ToString());
                    LocalDataManager.Instance.SaveData("maxScore", serverData.maxScore.ToString());
                    LocalDataManager.Instance.SaveData("coin", serverData.coin.ToString());
                }
            }
            catch
            {
                // Silently ignore parse errors
            }
        }

        // After loading (or failing to load) server data, send current local data
        SendLocalDataToServer();
    }

    /// <summary>
    /// Send current local game data to server
    /// </summary>
    private void SendLocalDataToServer()
    {
        if (string.IsNullOrEmpty(_userKey))
        {
            return;
        }

        // Get current game data from GameManager
        var gameManager = GameManager.Instance;
        if (gameManager == null)
        {
            return;
        }

        try
        {
            // Create bulk data for initial sync
            var initialData = new InitialSyncData
            {
                overHeatLevel = gameManager.overHeatLevel,
                damageLevel = gameManager.damageLevel,
                kickbackLevel = gameManager.kickbackLevel,
                attackSpeedLevel = gameManager.attackSpeedLevel,
                maxScore = gameManager.maxScore,
                coin = gameManager.coin
            };

            string dataJson = JsonUtility.ToJson(initialData);

#if UNITY_WEBGL && !UNITY_EDITOR
            // Network_SendBulkData(_userKey, dataJson, gameObject.name, nameof(OnInitialSyncComplete));
#else
            // In editor, simulate success
            OnInitialSyncComplete("success:bulk");
#endif
        }
        catch
        {
            // Silently ignore errors
        }
    }

    /// <summary>
    /// Callback for initial sync completion
    /// </summary>
    public void OnInitialSyncComplete(string result)
    {
        if (result.StartsWith("success:"))
        {
            SetSyncCompleted();
        }
        // Silently ignore failures
    }

    /// <summary>
    /// Check if network operations can be performed
    /// </summary>
    private bool CanSendData()
    {
        return IsSyncCompleted && !string.IsNullOrEmpty(_userKey);
    }

    /// <summary>
    /// Send coin data to server
    /// </summary>
    public void SendCoinData(int coin)
    {
        if (!CanSendData())
        {
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        // Network_SendData(_userKey, "coin", coin.ToString(), gameObject.name, nameof(OnDataSent));
#else
        OnDataSent("success:coin");
#endif
    }

    /// <summary>
    /// Send max score data to server
    /// </summary>
    public void SendMaxScoreData(int maxScore)
    {
        if (!CanSendData())
        {
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        // Network_SendData(_userKey, "maxScore", maxScore.ToString(), gameObject.name, nameof(OnDataSent));
#else
        OnDataSent("success:maxScore");
#endif
    }

    /// <summary>
    /// Send level data to server
    /// </summary>
    public void SendLevelData(string levelType, int level)
    {
        if (!CanSendData())
        {
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        // Network_SendData(_userKey, levelType, level.ToString(), gameObject.name, nameof(OnDataSent));
#else
        OnDataSent($"success:{levelType}");
#endif
    }

    /// <summary>
    /// Callback for data sending operations - silently handles all results
    /// </summary>
    public void OnDataSent(string result)
    {
        // Silently ignore all results - no feedback to user
    }

    /// <summary>
    /// Data structure for initial sync
    /// </summary>
    [Serializable]
    private class InitialSyncData
    {
        public int overHeatLevel;
        public int damageLevel;
        public int kickbackLevel;
        public int attackSpeedLevel;
        public int maxScore;
        public int coin;
    }
}
