# AdMob Integration Guide

## Overview
This implementation integrates Google AdMob rewarded ads using the apps-in-toss SDK for WebGL builds, while maintaining compatibility with the existing Android GoogleMobileAds implementation.

## Architecture

### Platform Support
- **Android**: Uses Google Mobile Ads SDK (GoogleMobileAds.Api)
- **WebGL**: Uses apps-in-toss GoogleAdMob SDK via JavaScript plugin
- **Unity Editor**: Fallback implementation for testing (auto-grants rewards)

### Components

#### 1. UnityCanvas.tsx (React)
**Location**: `src/components/UnityCanvas.tsx`

**Purpose**: Binds the apps-in-toss SDK's GoogleAdMob object to the browser window for Unity WebGL to access.

**Key Code**:
```typescript
import { GoogleAdMob } from '@apps-in-toss/web-framework';
window.GoogleAdMob = GoogleAdMob;
```

#### 2. admob.jslib (Unity WebGL Plugin)
**Location**: `private/unity-project/Assets/Scripts/Plugins/admob.jslib`

**Purpose**: JavaScript plugin that bridges Unity C# code with the browser's window.GoogleAdMob object.

**Exported Function**:
- `AdMob_ShowAd(adGroupId, gameObjectName, callbackMethod)`: Shows an ad and sends events back to Unity

**Event Types Handled**:
- `requested`: Ad request sent to server
- `show`: Ad content displayed
- `impression`: Ad impression recorded
- `clicked`: User clicked the ad
- `userEarnedReward`: User watched ad and earned reward
- `dismissed`: Ad was closed
- `failedToShow`: Ad failed to display
- `error`: Error occurred

#### 3. GoogleAdsManager.cs (Unity)
**Location**: `private/unity-project/Assets/Scripts/GoogleAdsManager.cs`

**Purpose**: Manages ad loading and display across different platforms.

**Platform-Specific Code**:
```csharp
#if UNITY_ANDROID && !UNITY_EDITOR
    // Android implementation using GoogleMobileAds
#elif UNITY_WEBGL && !UNITY_EDITOR
    // WebGL implementation using JavaScript plugin
#else
    // Editor fallback
#endif
```

**WebGL-Specific Fields**:
- `webGLAdGroupId`: Ad group ID from apps-in-toss console (needs configuration)
- `isLoadingAd`: Prevents duplicate ad requests
- `hasEarnedReward`: Tracks if user earned the reward

**Key Methods**:
- `ShowAds()`: Called by game to display ad
- `OnAdEvent(string eventData)`: Callback from JavaScript plugin

## Usage Flow

### 1. User Interaction
```
User clicks reward button in GameOver screen
    ↓
GameOverManager.GoldReward()
    ↓
GoogleAdsManager.Instance.ShowAds()
```

### 2. Platform-Specific Execution

#### Android:
```
ShowAds() → Check if ad loaded → Show rewarded ad → Grant reward
```

#### WebGL:
```
ShowAds() 
    ↓
AdMob_ShowAd(adGroupId, gameObject.name, "OnAdEvent")
    ↓
JavaScript plugin calls window.GoogleAdMob.showAppsInTossAdMob()
    ↓
Events flow back to OnAdEvent() callback
    ↓
On "userEarnedReward": Set hasEarnedReward = true
    ↓
On "dismissed": If hasEarnedReward, grant reward and load scene
```

### 3. Event Handling

**Critical Events**:
1. `userEarnedReward` - Sets the flag that user watched the ad
2. `dismissed` - Only grants reward if `hasEarnedReward` is true

**Error Handling**:
- If ad fails or environment doesn't support ads, reward is still granted to avoid blocking player progress
- All errors are logged for debugging

## Configuration

### Required Setup

1. **Get Ad Group ID from apps-in-toss Console**
   - Log in to apps-in-toss developer console
   - Navigate to AdMob settings
   - Copy your Ad Group ID

2. **Update GoogleAdsManager.cs**
   ```csharp
   #if UNITY_WEBGL && !UNITY_EDITOR
   private string webGLAdGroupId = "YOUR_ACTUAL_AD_GROUP_ID"; // Replace this!
   #endif
   ```

3. **Android Ad Unit ID** (Already configured)
   ```csharp
   #if UNITY_ANDROID && !UNITY_EDITOR
   private string adUnitId = "ca-app-pub-3940256099942544/5224354917"; // Test ID
   #endif
   ```
   Replace with your production Ad Unit ID before release.

## Testing

### In Unity Editor
- Ads will automatically grant rewards without showing
- Check console for log messages

### In WebGL Build (apps-in-toss Sandbox)
1. Build WebGL from Unity
2. Place build output in `public/unity/`
3. Run `yarn dev`
4. Open in apps-in-toss sandbox
5. Trigger game over and click reward button
6. Check browser console for ad events

### In Android Build
- Build APK from Unity
- Test on physical device
- Google test ads should display

## Debugging

### Console Messages

**WebGL**:
```
[AdMob] Requesting ad for WebGL
[AdMob] OnAdEvent received: requested
[AdMob] OnAdEvent received: show
[AdMob] OnAdEvent received: impression
[AdMob] User earned reward: 1 coin
[AdMob] OnAdEvent received: dismissed
[AdMob] Giving reward to player
```

**Common Errors**:
```
[AdMob] GoogleAdMob is not available on window
→ Check that UnityCanvas.tsx properly binds GoogleAdMob

[AdMob] showAppsInTossAdMob is not supported in this environment
→ Running outside apps-in-toss environment (e.g., regular browser)

[AdMob] Ad error: ...
→ Network issue or invalid ad group ID
```

## Security Considerations

1. **Input Validation**: 
   - Ad group ID is passed as-is from C# to JavaScript
   - Should be a constant, not user input

2. **Reward Validation**:
   - Reward is only granted when `hasEarnedReward` flag is true
   - Flag is only set on `userEarnedReward` event from SDK

3. **Error Handling**:
   - Graceful fallback: If ads fail, reward is still granted
   - This prevents blocking player progress but could be exploited
   - Consider server-side validation for production

## Future Improvements

1. **Server-Side Validation**
   - Validate ad completion on server before granting rewards
   - Prevent client-side exploits

2. **Retry Logic**
   - Implement exponential backoff for failed ad loads
   - Show user feedback during loading

3. **Analytics**
   - Track ad performance (impressions, clicks, completion rate)
   - Monitor errors and failures

4. **User Feedback**
   - Show loading indicator while ad is loading
   - Display error message if ad fails
   - Currently only console logging

## References

- [apps-in-toss AdMob Documentation](https://developers-apps-in-toss.toss.im/bedrock/reference/framework/%EA%B4%91%EA%B3%A0/showAppsInTossAdMob.html)
- [Unity WebGL JavaScript Plugins](https://docs.unity3d.com/Manual/webgl-interactingwithbrowserscripting.html)
- [Google Mobile Ads Unity Plugin](https://developers.google.com/admob/unity/start)
