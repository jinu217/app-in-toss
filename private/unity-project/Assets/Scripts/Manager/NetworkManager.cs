using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// NetworkManager handles server data transmission for user statistics and analytics.
/// Manages user key retrieval and data synchronization with the backend server.
/// </summary>
public class NetworkManager : Singleton<NetworkManager>
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void Network_GetUserKey(string gameObjectName, string callbackMethod);
    [DllImport("__Internal")] private static extern void Network_SendData(string userKey, string dataType, string dataValue, string gameObjectName, string callbackMethod);
    [DllImport("__Internal")] private static extern void Network_SendBulkData(string userKey, string dataJson, string gameObjectName, string callbackMethod);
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
        Debug.Log("[NetworkManager] Initial sync marked as completed");
    }

    /// <summary>
    /// Initialize the NetworkManager, retrieve user key, and perform initial sync if needed
    /// </summary>
    public void Initialize()
    {
        Debug.Log("[NetworkManager] Initializing...");
        GetUserKey((userKey) =>
        {
            if (!string.IsNullOrEmpty(userKey))
            {
                Debug.Log("[NetworkManager] User key retrieved, checking sync status");
                if (!IsSyncCompleted)
                {
                    PerformInitialSync();
                }
            }
            else
            {
                Debug.LogWarning("[NetworkManager] Failed to retrieve user key");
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
        Network_GetUserKey(gameObject.name, nameof(OnUserKeyReceived));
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

        if (string.IsNullOrEmpty(result))
        {
            Debug.LogError("[NetworkManager] Received empty user key result");
        }
        else if (result.StartsWith("success:"))
        {
            _userKey = result.Substring(8);
            userKeyResult = _userKey;
            Debug.Log("[NetworkManager] User key received successfully");
        }
        else if (result.StartsWith("error:"))
        {
            string error = result.Substring(6);
            Debug.LogError($"[NetworkManager] Error getting user key: {error}");
        }
        else
        {
            Debug.LogError($"[NetworkManager] Unknown user key response: {result}");
        }

        // Invoke all pending callbacks
        foreach (var callback in _pendingCallbacks)
        {
            callback?.Invoke(userKeyResult);
        }
        _pendingCallbacks.Clear();
    }

    /// <summary>
    /// Perform initial synchronization - sends all game data to server
    /// </summary>
    private void PerformInitialSync()
    {
        Debug.Log("[NetworkManager] Performing initial sync...");

        if (string.IsNullOrEmpty(_userKey))
        {
            Debug.LogError("[NetworkManager] Cannot perform initial sync without user key");
            return;
        }

        // Get current game data from GameManager
        var gameManager = GameManager.Instance;
        if (gameManager == null)
        {
            Debug.LogError("[NetworkManager] GameManager not found");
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
            Debug.Log($"[NetworkManager] Initial sync data: {dataJson}");

#if UNITY_WEBGL && !UNITY_EDITOR
            Network_SendBulkData(_userKey, dataJson, gameObject.name, nameof(OnInitialSyncComplete));
#else
            // In editor, simulate success
            OnInitialSyncComplete("success:bulk");
#endif
        }
        catch (Exception ex)
        {
            Debug.LogError($"[NetworkManager] Error during initial sync: {ex.Message}");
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
            Debug.Log("[NetworkManager] Initial sync completed successfully");
        }
        else
        {
            Debug.LogError($"[NetworkManager] Initial sync failed: {result}");
        }
    }

    /// <summary>
    /// Check if network operations can be performed
    /// </summary>
    private bool CanSendData(string operation)
    {
        if (!IsSyncCompleted)
        {
            Debug.LogWarning($"[NetworkManager] Cannot send {operation} - initial sync not completed");
            return false;
        }
        if (string.IsNullOrEmpty(_userKey))
        {
            Debug.LogWarning($"[NetworkManager] Cannot send {operation} - no user key");
            return false;
        }
        return true;
    }

    /// <summary>
    /// Send coin data to server
    /// </summary>
    public void SendCoinData(int coin)
    {
        if (!CanSendData("coin data"))
        {
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        Network_SendData(_userKey, "coin", coin.ToString(), gameObject.name, nameof(OnDataSent));
#else
        Debug.Log($"[NetworkManager] (Editor) Sending coin data: {coin}");
        OnDataSent("success:coin");
#endif
    }

    /// <summary>
    /// Send max score data to server
    /// </summary>
    public void SendMaxScoreData(int maxScore)
    {
        if (!CanSendData("max score data"))
        {
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        Network_SendData(_userKey, "maxScore", maxScore.ToString(), gameObject.name, nameof(OnDataSent));
#else
        Debug.Log($"[NetworkManager] (Editor) Sending max score data: {maxScore}");
        OnDataSent("success:maxScore");
#endif
    }

    /// <summary>
    /// Send level data to server
    /// </summary>
    public void SendLevelData(string levelType, int level)
    {
        if (!CanSendData("level data"))
        {
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        Network_SendData(_userKey, levelType, level.ToString(), gameObject.name, nameof(OnDataSent));
#else
        Debug.Log($"[NetworkManager] (Editor) Sending level data: {levelType}={level}");
        OnDataSent($"success:{levelType}");
#endif
    }

    /// <summary>
    /// Callback for data sending operations
    /// </summary>
    public void OnDataSent(string result)
    {
        if (result.StartsWith("success:"))
        {
            string dataType = result.Substring(8);
            Debug.Log($"[NetworkManager] Data sent successfully: {dataType}");
        }
        else
        {
            Debug.LogError($"[NetworkManager] Error sending data: {result}");
        }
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
