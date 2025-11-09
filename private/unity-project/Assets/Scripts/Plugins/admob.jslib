mergeInto(LibraryManager.library, {
  AdMob_ShowAd: function(adGroupIdPtr, gameObjectNamePtr, callbackMethodPtr) {
    var adGroupId = UTF8ToString(adGroupIdPtr);
    var gameObjectName = UTF8ToString(gameObjectNamePtr);
    var callbackMethod = UTF8ToString(callbackMethodPtr);
    
    if (!window.GoogleAdMob) {
      console.error('[AdMob] GoogleAdMob is not available on window');
      if (gameObjectName && callbackMethod) {
        // Notify Unity about the error
        SendMessage(gameObjectName, callbackMethod, 'error:GoogleAdMob not available');
      }
      return;
    }

    // Check if the ad feature is supported
    if (window.GoogleAdMob.showAppsInTossAdMob && 
        typeof window.GoogleAdMob.showAppsInTossAdMob.isSupported === 'function' &&
        window.GoogleAdMob.showAppsInTossAdMob.isSupported() !== true) {
      console.warn('[AdMob] showAppsInTossAdMob is not supported in this environment');
      if (gameObjectName && callbackMethod) {
        SendMessage(gameObjectName, callbackMethod, 'error:not supported');
      }
      return;
    }

    if (!window.GoogleAdMob.showAppsInTossAdMob) {
      console.error('[AdMob] showAppsInTossAdMob method is not available');
      if (gameObjectName && callbackMethod) {
        SendMessage(gameObjectName, callbackMethod, 'error:method not available');
      }
      return;
    }

    // Show the ad
    window.GoogleAdMob.showAppsInTossAdMob({
      options: {
        adGroupId: adGroupId
      },
      onEvent: function(event) {
        console.log('[AdMob] Event:', event.type, event);
        
        if (gameObjectName && callbackMethod) {
          switch (event.type) {
            case 'requested':
              SendMessage(gameObjectName, callbackMethod, 'requested');
              break;
            
            case 'clicked':
              SendMessage(gameObjectName, callbackMethod, 'clicked');
              break;
            
            case 'dismissed':
              SendMessage(gameObjectName, callbackMethod, 'dismissed');
              break;
            
            case 'failedToShow':
              SendMessage(gameObjectName, callbackMethod, 'failedToShow');
              break;
            
            case 'impression':
              SendMessage(gameObjectName, callbackMethod, 'impression');
              break;
            
            case 'show':
              SendMessage(gameObjectName, callbackMethod, 'show');
              break;
            
            case 'userEarnedReward':
              // Send reward information to Unity
              var rewardData = 'userEarnedReward:' + event.data.unitType + ':' + event.data.unitAmount;
              SendMessage(gameObjectName, callbackMethod, rewardData);
              break;
          }
        }
      },
      onError: function(error) {
        console.error('[AdMob] Error showing ad:', error);
        if (gameObjectName && callbackMethod) {
          SendMessage(gameObjectName, callbackMethod, 'error:' + error.toString());
        }
      }
    });
  }
});
