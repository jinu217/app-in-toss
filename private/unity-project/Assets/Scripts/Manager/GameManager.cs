
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using System.Runtime.InteropServices;

public class GameManager : Singleton<GameManager>
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void AIT_StartObserveVisibility(string goPtr, string methodPtr);

    [Serializable]
    private sealed class VisibilityPayload
    {
        public string state;
        public string eventType;
        public bool hidden;
        public long ts;
    }
#endif
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void GameNotice_Show();
#endif
    protected override bool useDontDestroyOnLoad
    {
        get { return true; }
    }

    public GameObject LoadingScreen;
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver,
        Store
    }

    // Backed by serialized inspector fields declared below so values show in Inspector
    public int overHeatLevel { get => inspector_overHeatLevel; private set => inspector_overHeatLevel = value; }
    public void enhanceOverHeatLevel()
    {
        overHeatLevel++;
        LocalDataManager.Instance.SaveData("overHeatLevel", overHeatLevel.ToString());
        NetworkManager.Instance.SendLevelData("overHeatLevel", overHeatLevel);
    }
    private static readonly float[] overHeatLevelTable = new float[]
    {
        0.0f, 3.1f, 6.1f, 9.2f, 12.2f, 15.3f, 18.4f, 21.4f, 24.5f, 27.5f,
        30.6f, 33.7f, 36.7f, 39.8f, 42.8f, 45.9f, 49.0f, 52.0f, 55.1f, 58.1f,
        61.2f, 64.3f, 67.3f, 70.4f, 73.4f, 76.5f, 79.6f, 82.6f, 85.7f, 88.7f,
        91.8f, 94.9f, 97.9f, 101.0f, 104.0f, 107.1f, 110.2f, 113.2f, 116.3f, 119.3f,
        122.4f, 125.5f, 128.5f, 131.6f, 134.6f, 137.7f, 140.8f, 143.8f, 146.9f, 149.9f
    };

    public float getMappedOverHeatLevel()
    {
        int idx = Mathf.Clamp(overHeatLevel, 0, overHeatLevelTable.Length - 1);
        return overHeatLevelTable[idx];
    }

    public float overhitBonus => getMappedOverHeatLevel();

    public int damageLevel { get => inspector_damageLevel; private set => inspector_damageLevel = value; }
    public void enhanceDamageLevel()
    {
        damageLevel++;
        LocalDataManager.Instance.SaveData("damageLevel", damageLevel.ToString());
        NetworkManager.Instance.SendLevelData("damageLevel", damageLevel);
    }
    private static readonly float[] damageLevelTable = new float[]
    {
        0f, 10f, 20f, 30f, 40f, 50f, 60f, 70f, 80f, 90f,
        100f, 110f, 120f, 130f, 150f, 270.8f, 300f, 316.7f, 400f, 483.3f,
        691.7f, 733.3f, 775f, 816.7f, 858.3f, 941.7f, 1066.7f, 1233.3f, 1400f, 1483.3f,
        1566.7f, 1816.7f, 2066.7f, 2316.7f, 2566.7f, 2816.7f, 3233.3f, 3483.3f, 3733.3f, 3900f,
        4066.7f, 4233.3f, 4733.3f, 5316.7f, 5733.3f, 6150f, 6566.7f, 6983.3f, 7400f, 7816.7f,
        8233.3f
    };



    public float getMappedDamageLevel()
    {
        int idx = Mathf.Clamp(damageLevel, 0, damageLevelTable.Length - 1);
        return damageLevelTable[idx];
    }

    public void ShowGameNotice()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        GameNotice_Show();
#endif
    }

    public float damageBonus => getMappedDamageLevel();

    public int kickbackLevel { get => inspector_kickbackLevel; private set => inspector_kickbackLevel = value; }
    public void enhanceKickbackLevel()
    {
        kickbackLevel++;
        LocalDataManager.Instance.SaveData("kickbackLevel", kickbackLevel.ToString());
        NetworkManager.Instance.SendLevelData("kickbackLevel", kickbackLevel);
    }

    private static readonly float[] kickbackLevelTable = new float[]
    {
        0.0f, 0.4f, 0.8f, 1.2f, 1.6f, 2.0f, 2.4f, 2.9f, 3.3f, 3.7f,
        4.1f, 4.5f, 4.9f, 5.3f, 5.7f, 6.1f, 6.5f, 6.9f, 7.3f, 7.8f,
        8.2f, 8.6f, 9.0f, 9.4f, 9.8f, 10.2f, 10.6f, 11.0f, 11.4f, 11.8f,
        12.2f, 12.7f, 13.1f, 13.5f, 13.9f, 14.3f, 14.7f, 15.1f, 15.5f, 15.9f,
        16.3f, 16.7f, 17.1f, 17.6f, 18.0f, 18.4f, 18.8f, 19.2f, 19.6f, 20.0f
    };

    public float getMappedKickbackLevel()
    {
        int idx = Mathf.Clamp(kickbackLevel, 0, kickbackLevelTable.Length - 1);
        return kickbackLevelTable[idx];
    }

    public float kickbackBonus => getMappedKickbackLevel();

    public int attackSpeedLevel { get => inspector_attackSpeedLevel; private set => inspector_attackSpeedLevel = value; }
    public void enhanceAttackSpeedLevel()
    {
        attackSpeedLevel++;
        LocalDataManager.Instance.SaveData("attackSpeedLevel", attackSpeedLevel.ToString());
        NetworkManager.Instance.SendLevelData("attackSpeedLevel", attackSpeedLevel);
    }

    private static readonly float[] attackSpeedLevelTable = new float[]
    {
        0f, 3f, 6f, 9f, 12f, 15f, 18f, 21f, 24f, 27f,
        30f, 33f, 36f, 39f, 42f, 45f, 48f, 52f, 56f, 60f, 65f
    };

    public float getMappedAttackSpeedLevel()
    {
        int idx = Mathf.Clamp(attackSpeedLevel, 0, attackSpeedLevelTable.Length - 1);
        return attackSpeedLevelTable[idx];
    }

    public float attackSpeedBonus => getMappedAttackSpeedLevel();


    [Header("Variables Display")]

    [SerializeField] private int inspector_score = 0;
    [SerializeField] private int inspector_maxScore = 0;
    [SerializeField] private int inspector_coin = 0;
    [SerializeField] private int inspector_inGameCoin = 0;

    [SerializeField] private float loadingDelay = 0.5f;

    [Header("Enhancements")]
    [SerializeField] private int inspector_overHeatLevel = 0;
    [SerializeField] private int inspector_damageLevel = 0;
    [SerializeField] private int inspector_kickbackLevel = 0;
    [SerializeField] private int inspector_attackSpeedLevel = 0;

    // Keep same public API but backed by serialized fields so values show in inspector
    public int score { get => inspector_score; private set => inspector_score = value; }
    public int maxScore { get => inspector_maxScore; private set => inspector_maxScore = value; }
    public int coin { get => inspector_coin; private set => inspector_coin = value; }
    public int inGameCoin { get => inspector_inGameCoin; private set => inspector_inGameCoin = value; }

    public GameState gameState { get; private set; } = GameState.MainMenu;

    [SerializeField] public Sprite currentSkin;



    int coinMultiplier = 1;
    int scoreMultiplier = 1;
    private float _originTimeScale = 1f;

    override public void Awake()
    {
        base.Awake();
        LoadData();
        Initialize();
        //DontDestroyOnLoad(gameObject);

    }

    private void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            AIT_StartObserveVisibility(gameObject.name, nameof(HandleVisibilityChange));
            Debug.Log("[SystemManager] Visibility observer registered for WebGL background audio.");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SystemManager] Failed to start visibility observer: {ex.Message}");
        }
#endif
        // Initialize NetworkManager for data synchronization
        NetworkManager.Instance.Initialize();
    }
    // C# 코드
    public void OnFocus(bool isFocus)
    {
        Debug.Log($"[SystemManager] OnFocus({isFocus})");

        if (isFocus) // Foreground
        {
            // 사운드 Resume
            AudioListener.pause = false;

            // 게임 Resume
            if (_originTimeScale <= 0f)
            {
                _originTimeScale = 1f;
            }

            Time.timeScale = _originTimeScale;

        }
        else // Background
        {
            // 사운드 Pause
            AudioListener.pause = true;

            // 게임 Pause
            if (!Mathf.Approximately(Time.timeScale, 0f))
            {
                _originTimeScale = Time.timeScale;
            }
            Time.timeScale = 0;

        }
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    public void HandleVisibilityChange(string payloadJson)
    {
        if (string.IsNullOrEmpty(payloadJson))
        {
            return;
        }

        try
        {
            var payload = JsonUtility.FromJson<VisibilityPayload>(payloadJson);
            if (payload == null)
            {
                return;
            }

            Debug.Log($"[SystemManager] Visibility payload => state: {payload.state}, hidden: {payload.hidden}, eventType: {payload.eventType}, ts: {payload.ts}");

            // true when tab is visible/foreground
            var isFocus = !payload.hidden;
            OnFocus(isFocus);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SystemManager] Failed to parse visibility payload: {ex.Message}\n{payloadJson}");
        }
    }
#endif

    /// <summary>
    /// Unity 내장 포커스 콜백 - JavaScript visibility 이벤트가 실패할 경우 대비 백업용
    /// </summary>
    private void OnApplicationFocus(bool hasFocus)
    {
        Debug.Log($"[SystemManager] OnApplicationFocus({hasFocus})");
        OnFocus(hasFocus);
    }

    /// <summary>
    /// Unity 내장 일시정지 콜백 - JavaScript visibility 이벤트가 실패할 경우 대비 백업용
    /// </summary>
    private void OnApplicationPause(bool pauseStatus)
    {
        Debug.Log($"[SystemManager] OnApplicationPause({pauseStatus})");
        // pauseStatus가 true면 백그라운드(일시정지), false면 포그라운드(재개)
        OnFocus(!pauseStatus);
    }
    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.D))
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("PlayerPrefs Deleted");
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            AddCoin(10000);
            Debug.Log("Added 10000 Coins");
        }
#endif
    }

    public void AddScore(int amount)
    {
        score += amount * scoreMultiplier;
        if (score > maxScore)
        {
            maxScore = score;
            LocalDataManager.Instance.SaveData("maxScore", maxScore.ToString());
            NetworkManager.Instance.SendMaxScoreData(maxScore);
        }
    }

    public void AddCoin(int amount)
    {
        coin += amount * coinMultiplier;
        LocalDataManager.Instance.SaveData("coin", coin.ToString());
        NetworkManager.Instance.SendCoinData(coin);
        Debug.Log("Added Coins: " + amount + ", Total Coins: " + coin);
    }
    public bool MinusCoin(int amount)
    {
        if (coin < amount * coinMultiplier)
        {
            Debug.LogWarning("Not enough coins to deduct.");
            return false;
        }
        coin -= amount * coinMultiplier;
        LocalDataManager.Instance.SaveData("coin", coin.ToString());
        NetworkManager.Instance.SendCoinData(coin);
        return true;
    }
    public void AddInGameCoin(int amount)
    {
        inGameCoin += amount;
    }

    public void Initialize()
    {
        score = 0;
        inGameCoin = 0;
    }

    public void LoadData()
    {
        maxScore = LocalDataManager.Instance.LoadData("maxScore") != null ? int.Parse(LocalDataManager.Instance.LoadData("maxScore")) : 0;
        coin = LocalDataManager.Instance.LoadData("coin") != null ? int.Parse(LocalDataManager.Instance.LoadData("coin")) : 0;
        overHeatLevel = LocalDataManager.Instance.LoadData("overHeatLevel") != null ? int.Parse(LocalDataManager.Instance.LoadData("overHeatLevel")) : 0;
        damageLevel = LocalDataManager.Instance.LoadData("damageLevel") != null ? int.Parse(LocalDataManager.Instance.LoadData("damageLevel")) : 0;
        kickbackLevel = LocalDataManager.Instance.LoadData("kickbackLevel") != null ? int.Parse(LocalDataManager.Instance.LoadData("kickbackLevel")) : 0;
        attackSpeedLevel = LocalDataManager.Instance.LoadData("attackSpeedLevel") != null ? int.Parse(LocalDataManager.Instance.LoadData("attackSpeedLevel")) : 0;

    }



    // 비동기로 씬을 호출하는 함수
    public void LoadSceneAsyncWithDelay(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("LoadSceneAsyncWithDelay was called with an empty scene name.");
            return;
        }

        //if (gameState == GameState.Playing && sceneName != "Game") 일단 주석처리. 큰 차이는 없을듯.
        // 게임 종료시에 한꺼번에 전체 골드에 반영하고 playerprefs로 저장함.
        AddCoin(inGameCoin);


        if (sceneName == "StartingScene")
        {
            gameState = GameState.MainMenu;
        }
        if (sceneName == "Game")
        {
            gameState = GameState.Playing;
        }
        if (sceneName == "StoreScene")
        {
            gameState = GameState.Store;
        }
        Initialize();
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    private System.Collections.IEnumerator LoadSceneCoroutine(string sceneName)
    {
        // 비동기 씬 로드를 바로 시작
        var asyncOp = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        asyncOp.allowSceneActivation = false;
        // 로딩중 텍스트 표시 (예시: UIManager가 있다고 가정)
        //UIManager.Instance.ShowLoadingText("Loading...")
        //Instantiate(LoadingScreen, Vector3.zero, Quaternion.identity);
        float timer = 0f;
        while (timer < loadingDelay)
        {
            timer += Time.deltaTime;
            Debug.Log("Loading... " + timer);

            yield return null;
        }
        asyncOp.allowSceneActivation = true;
        // 로딩 텍스트 숨기기
        //UIManager.Instance.HideLoadingText();
    }


    public void SetCurrentSkin(Sprite skinSprite)
    {
        currentSkin = skinSprite;
    }
    public Sprite GetCurrentSkin()
    {
        return currentSkin;
    }
}
