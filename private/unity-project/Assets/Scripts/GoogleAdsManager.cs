using UnityEngine;
using GoogleMobileAds.Api;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.Events;
using System;

public class GoogleAdsManager : MonoBehaviour
{
    void Start()
    {
        MobileAds.Initialize(InitStatus => {});

        AdRequest request = new AdRequest.Builder().Build();
        this.rewardedAd = new AdRewardedAd(adUnitId);
        this.rewardedAd.LoadAd(request);

        adUnitId = "ca-app-pub-3940256099942544/5224354917";

        this.rewardedAd.OnAdLoaded += HandleRewardedAdLoaded;
        this.rewardedAd.OnAdFailedToLoad += HandleRewardedFailedToLoad;
        this.rewardedAd.OnAdOpening += HandleRewardedAdOpening;
        this.rewardedAd.OnAdFailedToShow += HandleRewardedAdFailedToShow;
        this.rewardedAd.OnUserEarnedReward += HandleUserEarnedReward;
        this.rewardedAd.OnAdClosed += HandleRewardedAdClosed;
    }

    public void HandleRewardedAdLoaded(object sender, EventArgs args) {}

    public void HandleRewardedFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {

    }

    public void HandleRewardedAdOpening(object sender, EventArgs args) {}

    public void HandleRewardedAdFailedToShow(object sender, EventArgs args) {}

    public void HandleRewardedAdClosed(object sender, EventArgs args) {}

    public void HandleUserEarnedReward(object sender, Reward args)
    {

    }

    public void ShowAds()
    {
        if (this.rewardedAd.IsLoaded())
        {
            this.rewardedAd.Show();
        }
    }
}
