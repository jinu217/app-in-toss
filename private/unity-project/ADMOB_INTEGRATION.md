# AdMob 통합 가이드

## 개요
이 구현은 WebGL 빌드를 위한 apps-in-toss SDK를 사용하여 Google AdMob 리워드 광고를 통합하면서, 기존 Android GoogleMobileAds 구현과의 호환성을 유지합니다.

## 아키텍처

### 플랫폼 지원
- **Android**: Google Mobile Ads SDK (GoogleMobileAds.Api) 사용
- **WebGL**: JavaScript 플러그인을 통한 apps-in-toss GoogleAdMob SDK 사용
- **Unity 에디터**: 테스트용 폴백 구현 (자동으로 보상 지급)

### 구성 요소

#### 1. UnityCanvas.tsx (React)
**위치**: `src/components/UnityCanvas.tsx`

**목적**: apps-in-toss SDK의 GoogleAdMob 객체를 브라우저 window에 바인딩하여 Unity WebGL에서 접근할 수 있도록 합니다.

**핵심 코드**:
```typescript
import { GoogleAdMob } from '@apps-in-toss/web-framework';
window.GoogleAdMob = GoogleAdMob;
```

#### 2. admob.jslib (Unity WebGL 플러그인)
**위치**: `private/unity-project/Assets/Scripts/Plugins/admob.jslib`

**목적**: Unity C# 코드와 브라우저의 window.GoogleAdMob 객체를 연결하는 JavaScript 플러그인입니다.

**내보낸 함수**:
- `AdMob_LoadAd(adGroupId, gameObjectName, callbackMethod)`: 광고를 미리 로드하고 로드 완료 이벤트를 Unity로 전송
- `AdMob_ShowAd(adGroupId, gameObjectName, callbackMethod)`: 로드된 광고를 표시하고 이벤트를 Unity로 전송

**처리하는 이벤트 타입**:
- **로드 이벤트**: `loaded`, `loadError`
- **표시 이벤트**: `requested`, `show`, `impression`, `clicked`, `userEarnedReward`, `dismissed`, `failedToShow`, `error`

#### 3. GoogleAdsManager.cs (Unity)
**위치**: `private/unity-project/Assets/Scripts/GoogleAdsManager.cs`

**목적**: 여러 플랫폼에서 광고 로딩 및 표시를 관리합니다.

**플랫폼별 코드**:
```csharp
#if UNITY_ANDROID && !UNITY_EDITOR
    // GoogleMobileAds를 사용한 Android 구현
#elif UNITY_WEBGL && !UNITY_EDITOR
    // JavaScript 플러그인을 사용한 WebGL 구현
#else
    // 에디터 폴백
#endif
```

**WebGL 전용 필드**:
- `webGLAdGroupId`: apps-in-toss 콘솔에서 가져온 광고 그룹 ID (설정 필요)
- `isAdLoaded`: 광고 로드 완료 여부
- `isLoadingAd`: 광고 로딩 중 여부
- `isShowingAd`: 광고 표시 중 여부
- `hasEarnedReward`: 사용자가 보상을 획득했는지 추적

**주요 메서드**:
- `LoadRewardedAd()`: 광고를 미리 로드 (Start 시 자동 호출)
- `ShowAds()`: 게임에서 광고 표시를 위해 호출
- `OnAdLoadEvent(string eventData)`: JavaScript 플러그인의 로드 이벤트 콜백
- `OnAdShowEvent(string eventData)`: JavaScript 플러그인의 표시 이벤트 콜백

## 사용 흐름

### 1. 사용자 상호작용
```
사용자가 게임오버 화면에서 보상 버튼 클릭
    ↓
GameOverManager.GoldReward()
    ↓
GoogleAdsManager.Instance.ShowAds()
```

### 2. 플랫폼별 실행

#### Android:
```
ShowAds() → 광고 로드 확인 → 리워드 광고 표시 → 보상 지급
```

#### WebGL:
```
Start()
    ↓
LoadRewardedAd() - 광고 미리 로드
    ↓
AdMob_LoadAd(adGroupId, gameObject.name, "OnAdLoadEvent")
    ↓
JavaScript 플러그인이 window.GoogleAdMob.loadAppsInTossAdMob() 호출
    ↓
OnAdLoadEvent() 콜백으로 이벤트 전달
    ↓
"loaded" 이벤트 시: isAdLoaded = true

사용자가 버튼 클릭:
ShowAds()
    ↓
isAdLoaded 확인
    ↓
AdMob_ShowAd(adGroupId, gameObject.name, "OnAdShowEvent")
    ↓
JavaScript 플러그인이 window.GoogleAdMob.showAppsInTossAdMob() 호출
    ↓
OnAdShowEvent() 콜백으로 이벤트 전달
    ↓
"userEarnedReward" 이벤트 시: hasEarnedReward = true 설정
    ↓
"dismissed" 이벤트 시: hasEarnedReward가 true면 보상 지급 및 씬 로드
    ↓
새 광고 로드 (다음 사용을 위해)
```

### 3. 이벤트 처리

**중요 이벤트**:
1. `loaded` - 광고가 성공적으로 로드됨
2. `userEarnedReward` - 사용자가 광고를 시청했음을 나타내는 플래그 설정
3. `dismissed` - `hasEarnedReward`가 true인 경우에만 보상 지급

**오류 처리**:
- 광고 실패 또는 환경이 광고를 지원하지 않는 경우, 플레이어가 차단되지 않도록 보상을 지급합니다
- 모든 오류는 디버깅을 위해 로그에 기록됩니다

## 설정

### 필수 설정

1. **apps-in-toss 콘솔에서 광고 그룹 ID 가져오기**
   - apps-in-toss 개발자 콘솔에 로그인
   - AdMob 설정으로 이동
   - 광고 그룹 ID 복사

2. **GoogleAdsManager.cs 업데이트**
   ```csharp
   #if UNITY_WEBGL && !UNITY_EDITOR
   private string webGLAdGroupId = "실제_광고_그룹_ID"; // 이 부분을 변경하세요!
   #endif
   ```

3. **Android 광고 단위 ID** (이미 설정됨)
   ```csharp
   #if UNITY_ANDROID && !UNITY_EDITOR
   private string adUnitId = "ca-app-pub-3940256099942544/5224354917"; // 테스트 ID
   #endif
   ```
   릴리스 전에 프로덕션 광고 단위 ID로 교체하세요.

## 테스트

### Unity 에디터에서
- 광고 없이 자동으로 보상을 지급합니다
- 콘솔에서 로그 메시지를 확인하세요

### WebGL 빌드에서 (apps-in-toss 샌드박스)
1. Unity에서 WebGL 빌드
2. 빌드 결과물을 `public/unity/`에 배치
3. `yarn dev` 실행
4. apps-in-toss 샌드박스에서 열기
5. 게임오버를 트리거하고 보상 버튼 클릭
6. 브라우저 콘솔에서 광고 이벤트 확인

### Android 빌드에서
- Unity에서 APK 빌드
- 실제 기기에서 테스트
- Google 테스트 광고가 표시되어야 합니다

## 디버깅

### 콘솔 메시지

**WebGL**:
```
[AdMob] Loading ad for WebGL
[AdMob Load] Event: loaded
[AdMob] Ad loaded successfully
[AdMob] Showing ad for WebGL
[AdMob Show] Event: requested
[AdMob Show] Event: show
[AdMob Show] Event: impression
[AdMob] User earned reward: 1 coin
[AdMob Show] Event: dismissed
[AdMob] Giving reward to player
[AdMob] Loading ad for WebGL (다음 사용을 위해)
```

**일반적인 오류**:
```
[AdMob] GoogleAdMob is not available on window
→ UnityCanvas.tsx가 GoogleAdMob을 제대로 바인딩하는지 확인

[AdMob] loadAppsInTossAdMob is not supported in this environment
→ apps-in-toss 환경 외부에서 실행 중 (예: 일반 브라우저)

[AdMob] Ad load error: ...
→ 네트워크 문제 또는 잘못된 광고 그룹 ID

[AdMob] Ad is not loaded yet
→ 광고가 아직 로드되지 않음, 로드 완료 대기 필요
```

## 보안 고려사항

1. **입력 검증**: 
   - 광고 그룹 ID는 C#에서 JavaScript로 그대로 전달됩니다
   - 상수여야 하며 사용자 입력이 아니어야 합니다

2. **보상 검증**:
   - `hasEarnedReward` 플래그가 true일 때만 보상이 지급됩니다
   - 플래그는 SDK의 `userEarnedReward` 이벤트에서만 설정됩니다

3. **오류 처리**:
   - 우아한 폴백: 광고가 실패하면 보상을 지급합니다
   - 플레이어 진행을 차단하지 않지만 악용될 수 있습니다
   - 프로덕션에서는 서버 측 검증을 고려하세요

## 향후 개선사항

1. **서버 측 검증**
   - 보상을 지급하기 전에 서버에서 광고 완료를 검증
   - 클라이언트 측 악용 방지

2. **재시도 로직**
   - 실패한 광고 로드에 대한 지수 백오프 구현
   - 로딩 중 사용자 피드백 표시

3. **분석**
   - 광고 성능 추적 (노출, 클릭, 완료율)
   - 오류 및 실패 모니터링

4. **사용자 피드백**
   - 광고 로딩 중 로딩 인디케이터 표시
   - 광고 실패 시 오류 메시지 표시
   - 현재는 콘솔 로깅만 사용

## 참고 자료

- [apps-in-toss AdMob 문서](https://developers-apps-in-toss.toss.im/bedrock/reference/framework/%EA%B4%91%EA%B3%A0/showAppsInTossAdMob.html)
- [Unity WebGL JavaScript 플러그인](https://docs.unity3d.com/Manual/webgl-interactingwithbrowserscripting.html)
- [Google Mobile Ads Unity 플러그인](https://developers.google.com/admob/unity/start)
