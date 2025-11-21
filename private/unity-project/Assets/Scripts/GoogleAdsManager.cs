using UnityEngine;
using System;
using System.Runtime.InteropServices;

#if UNITY_ANDROID && !UNITY_EDITOR
using GoogleMobileAds.Api;
#endif

public class GoogleAdsManager : MonoBehaviour
{   
    public static GoogleAdsManager Instance { get; private set; }
    
    #if UNITY_ANDROID && !UNITY_EDITOR
    private RewardedAd rewardedAd;
    private string adUnitId = "ca-app-pub-3940256099942544/5224354917"; // 테스트용 리워드 광고 ID
    #endif
    
    #if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void AdMob_LoadAd(string adGroupId, string gameObjectName, string callbackMethod);
    
    [DllImport("__Internal")]
    private static extern void AdMob_ShowAd(string adGroupId, string gameObjectName, string callbackMethod);
    
    private string webGLAdGroupId = "ait.live.fe88487abe8240bb";
    private bool isAdLoaded = false;
    private bool isLoadingAd = false;
    private bool isShowingAd = false;
    private bool hasEarnedReward = false;
    #endif

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        #if UNITY_ANDROID && !UNITY_EDITOR
        MobileAds.Initialize(initStatus => {
            Debug.Log("Google Mobile Ads Initialized");
            LoadRewardedAd();
        });
        #elif UNITY_WEBGL && !UNITY_EDITOR
        Debug.Log("GoogleAdsManager initialized for WebGL");
        LoadRewardedAd();
        #endif
    }

    #if UNITY_ANDROID && !UNITY_EDITOR
    private void LoadRewardedAd()
    {
        AdRequest adRequest = new AdRequest();

        RewardedAd.Load(adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                rewardedAd = null;
                return;
            }
            rewardedAd = ad;

            rewardedAd.OnAdFullScreenContentOpened += () => {};
            rewardedAd.OnAdFullScreenContentClosed += () => {
                LoadRewardedAd();
            };
            rewardedAd.OnAdFullScreenContentFailed += (AdError error) =>
            {
                LoadRewardedAd();
            };
        });
    }
    #elif UNITY_WEBGL && !UNITY_EDITOR
    private void LoadRewardedAd()
    {
        if (isLoadingAd || isAdLoaded)
        {
            Debug.Log("[AdMob] Ad is already loading or loaded");
            return;
        }

        isLoadingAd = true;
        isAdLoaded = false;
        Debug.Log("[AdMob] Loading ad for WebGL");
        
        // Call the JavaScript plugin to load ad
        AdMob_LoadAd(webGLAdGroupId, gameObject.name, "OnAdLoadEvent");
    }
    
    // Callback method called from JavaScript for load events
    public void OnAdLoadEvent(string eventData)
    {
        Debug.Log("[AdMob] OnAdLoadEvent received: " + eventData);

        if (eventData.StartsWith("loadError:"))
        {
            isLoadingAd = false;
            isAdLoaded = false;
            Debug.LogError("[AdMob] Ad load error: " + eventData);
            return;
        }

        if (eventData == "loaded")
        {
            Debug.Log("[AdMob] Ad loaded successfully");
            isLoadingAd = false;
            isAdLoaded = true;
        }
    }
    #endif

    public void ShowAds()
    {
        if (Instance == null)
        {
            return;
        }

        #if UNITY_ANDROID && !UNITY_EDITOR
        if (rewardedAd == null)
        {
            LoadRewardedAd();
            return;
        }

        rewardedAd.Show((Reward reward) =>
        {
            HandleUserEarnedReward();
        });
        #elif UNITY_WEBGL && !UNITY_EDITOR
        if (!isAdLoaded)
        {
            Debug.LogWarning("[AdMob] Ad is not loaded yet. Please wait for ad to load.");
            // Try to load if not already loading
            if (!isLoadingAd)
            {
                LoadRewardedAd();
            }
            return;
        }

        if (isShowingAd)
        {
            Debug.Log("[AdMob] Ad is already showing");
            return;
        }

        isShowingAd = true;
        hasEarnedReward = false;
        Debug.Log("[AdMob] Showing ad for WebGL");
        
        AudioListener.volume = 0f;
        // Call the JavaScript plugin to show ad
        AdMob_ShowAd(webGLAdGroupId, gameObject.name, "OnAdShowEvent");
        #else
        // Editor or other platforms
        Debug.Log("[AdMob] Ad system not available in editor mode");
        // For testing in editor, directly give reward
        HandleUserEarnedReward();
        #endif
    }

    #if UNITY_WEBGL && !UNITY_EDITOR
    // Callback method called from JavaScript for show events
    public void OnAdShowEvent(string eventData)
    {
        Debug.Log("[AdMob] OnAdShowEvent received: " + eventData);

        if (eventData.StartsWith("error:"))
        {
            isShowingAd = false;
            isAdLoaded = false; // Mark ad as used/invalid
            Debug.LogError("[AdMob] Ad show error: " + eventData);
            // Reload ad for next time
            LoadRewardedAd();
            // Still give reward and proceed to avoid blocking player
            HandleUserEarnedReward();
            return;
        }

        switch (eventData)
        {
            case "requested":
                Debug.Log("[AdMob] Ad requested successfully");
                break;
            
            case "show":
                Debug.Log("[AdMob] Ad is showing");
                break;
            
            case "impression":
                Debug.Log("[AdMob] Ad impression recorded");
                break;
            
            case "clicked":
                Debug.Log("[AdMob] Ad was clicked");
                break;
            
            case "dismissed":
                AudioListener.volume = 1f;
                Debug.Log("[AdMob] Ad was dismissed");
                isShowingAd = false;
                isAdLoaded = false; // Mark ad as used
                
                // Reload ad for next time
                LoadRewardedAd();
                
                // Only give reward if user earned it
                if (hasEarnedReward)
                {
                    HandleUserEarnedReward();
                }
                break;
            
            case "failedToShow":
                Debug.LogError("[AdMob] Ad failed to show");
                isShowingAd = false;
                isAdLoaded = false; // Mark ad as used/invalid
                // Reload ad for next time
                LoadRewardedAd();
                break;
            
            default:
                // Check for userEarnedReward with data
                if (eventData.StartsWith("userEarnedReward:"))
                {
                    hasEarnedReward = true;
                    string[] parts = eventData.Split(':');
                    if (parts.Length >= 3)
                    {
                        string unitType = parts[1];
                        string unitAmount = parts[2];
                        Debug.Log($"[AdMob] User earned reward: {unitAmount} {unitType}");
                    }
                }
                break;
        }
    }
    #endif

    private void HandleUserEarnedReward()
    {
        Debug.Log("[AdMob] Giving reward to player");
        Time.timeScale = 1f;
        GameManager.Instance.AddInGameCoin(GameOverManager.rewardgold);
        GameManager.Instance.LoadSceneAsyncWithDelay("StartingScene");
    }
}