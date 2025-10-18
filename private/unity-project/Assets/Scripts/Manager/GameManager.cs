using System;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class GameManager : Singleton<GameManager>
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver,
        Store
    }
    public int score { get; private set; } = 0;
    public int coin { get; private set; } = 0;

    [SerializeField] private Sprite currentSkin;

    public GameState gameState { get; private set; } = GameState.MainMenu;

    int coinMultiplier = 1;
    int scoreMultiplier = 1;

    void Start()
    {
        LoadData();
        Initialize();
    }

    public void AddScore(int amount)
    {
        score += amount * scoreMultiplier;
    }
    public void AddCoin(int amount)
    {
        coin += amount * coinMultiplier;
        LocalDataManager.Instance.SaveData("coin", coin.ToString());
    }
    public void MinusCoin(int amount)
    {
        coin -= amount * coinMultiplier;
        LocalDataManager.Instance.SaveData("coin", coin.ToString());
    }

    public void Initialize()
    {
        score = 0;
    }

    public void LoadData()
    {
        coin = LocalDataManager.Instance.LoadData("coin") != null ? int.Parse(LocalDataManager.Instance.LoadData("coin")) : 0;
    }
    

    // 비동기로 씬을 호출하는 함수
    public void LoadSceneAsyncWithDelay(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("LoadSceneAsyncWithDelay was called with an empty scene name.");
            return;
        }
        if(sceneName == "StartingScene")
        {
            // 점수 초기화
            score = 0;
            gameState = GameState.MainMenu;
        }
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    private System.Collections.IEnumerator LoadSceneCoroutine(string sceneName)
    {
        // 비동기 씬 로드를 바로 시작
        var asyncOp = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        asyncOp.allowSceneActivation = false;
        // 로딩중 텍스트 표시 (예시: UIManager가 있다고 가정)
        //UIManager.Instance.ShowLoadingText("Loading...");
        float timer = 0f;
        while (timer < 2f)
        {
            timer += Time.deltaTime;
            Debug.Log("Loading... " + timer);
            yield return null;
        }
        // 2초 후 바로 씬 이동
        asyncOp.allowSceneActivation = true;
        // 로딩 텍스트 숨기기
        //UIManager.Instance.HideLoadingText();
    }

    public void SetCurrentSkin(Sprite skin)
    {
        currentSkin = skin;
    }




}
