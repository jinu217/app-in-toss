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
    private static extern void AdMob_ShowAd(string adGroupId, string gameObjectName, string callbackMethod);
    
    private string webGLAdGroupId = "YOUR_AD_GROUP_ID"; // TODO: Replace with actual ad group ID from apps-in-toss
    private bool isLoadingAd = false;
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
        if (isLoadingAd)
        {
            Debug.Log("[AdMob] Ad is already loading");
            return;
        }

        isLoadingAd = true;
        hasEarnedReward = false;
        Debug.Log("[AdMob] Requesting ad for WebGL");
        
        // Call the JavaScript plugin to show ad
        AdMob_ShowAd(webGLAdGroupId, gameObject.name, "OnAdEvent");
        #else
        // Editor or other platforms
        Debug.Log("[AdMob] Ad system not available in editor mode");
        // For testing in editor, directly give reward
        HandleUserEarnedReward();
        #endif
    }

    #if UNITY_WEBGL && !UNITY_EDITOR
    // Callback method called from JavaScript
    public void OnAdEvent(string eventData)
    {
        Debug.Log("[AdMob] OnAdEvent received: " + eventData);

        if (eventData.StartsWith("error:"))
        {
            isLoadingAd = false;
            Debug.LogError("[AdMob] Ad error: " + eventData);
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
                Debug.Log("[AdMob] Ad was dismissed");
                isLoadingAd = false;
                
                // Only give reward if user earned it
                if (hasEarnedReward)
                {
                    HandleUserEarnedReward();
                }
                break;
            
            case "failedToShow":
                Debug.LogError("[AdMob] Ad failed to show");
                isLoadingAd = false;
                // Still give reward to avoid blocking player
                HandleUserEarnedReward();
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
        GameManager.Instance.AddInGameCoin(GameOverManager.rewardgold);
        GameManager.Instance.LoadSceneAsyncWithDelay("StartingScene");
    }
}