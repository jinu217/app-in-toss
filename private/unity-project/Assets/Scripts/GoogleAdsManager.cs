using UnityEngine;
using GoogleMobileAds.Api;
using System;

public class GoogleAdsManager : MonoBehaviour
{
    private RewardedAd rewardedAd;
    private string adUnitId = "ca-app-pub-3940256099942544/5224354917"; // 테스트용 리워드 광고 ID

    void Start()
    {
        MobileAds.Initialize(initStatus => {
            Debug.Log("Google Mobile Ads Initialized");
            LoadRewardedAd();
        });
    }

    private void LoadRewardedAd()
    {
        Debug.Log("Loading Rewarded Ad...");

        AdRequest adRequest = new AdRequest(); // ✅ Builder() 대신 단순 생성

        RewardedAd.Load(adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("Rewarded Ad Load Failed: " + error);
                return;
            }

            Debug.Log("Rewarded Ad Loaded Successfully!");
            rewardedAd = ad;

            // ✅ 이벤트 등록 (UserEarnedReward 제외)
            rewardedAd.OnAdFullScreenContentOpened += () => Debug.Log("리워드 광고 열림");
            rewardedAd.OnAdFullScreenContentClosed += () => {
                Debug.Log("리워드 광고 닫힘 — 다시 로드");
                LoadRewardedAd();
            };
            rewardedAd.OnAdFullScreenContentFailed += (AdError error) => Debug.LogError("광고 표시 실패: " + error);
        });
    }

    public void ShowAds()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Show((Reward reward) =>
            {
                Debug.Log($"🎁 리워드 획득! Type: {reward.Type}, Amount: {reward.Amount}");
                HandleUserEarnedReward(reward);
            });
        }
        else
        {
            Debug.LogWarning("리워드 광고가 아직 로드되지 않음 — 다시 로드합니다.");
            LoadRewardedAd();
        }
    }

    private void HandleUserEarnedReward(Reward reward)
    {
        // ✅ 실제 보상 지급 로직
        Debug.Log($"보상 지급 처리: {reward.Type}, {reward.Amount}");
    }
}
