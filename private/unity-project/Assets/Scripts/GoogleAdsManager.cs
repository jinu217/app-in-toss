using UnityEngine;
using GoogleMobileAds.Api;
using System;
using UnityEngine.SceneManagement;

public class GoogleAdsManager : MonoBehaviour
{   
    public static GoogleAdsManager Instance { get; private set; }
    private RewardedAd rewardedAd;
    private string adUnitId = "ca-app-pub-3940256099942544/5224354917"; // 테스트용 리워드 광고 ID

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
        MobileAds.Initialize(initStatus => {
            Debug.Log("Google Mobile Ads Initialized");
            LoadRewardedAd();
        });
    }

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

    public void ShowAds()
    {
        if (Instance == null)
        {
            return;
        }

        if (rewardedAd == null)
        {
            LoadRewardedAd();
            return;
        }

        rewardedAd.Show((Reward reward) =>
        {
            HandleUserEarnedReward(reward);
        });
    }

    private void HandleUserEarnedReward(Reward reward)
    {
        GameManager.Instance.AddInGameCoin(GameOverManager.rewardgold);
        GameManager.Instance.LoadSceneAsyncWithDelay("StartingScene");
    }
}