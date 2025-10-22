using UnityEngine;

public static class Vibration
{
#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaObject vibrator;
#endif

    public static void Vibrate(long durationMs = 100)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            if (vibrator == null)
            {
                var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            }
            if (vibrator != null)
            {
                vibrator.Call("vibrate", durationMs);
                Debug.Log($"[Vibration] Success {durationMs}ms");
            }
        }
        catch { /* 실패 로그는 생략 요청 */ }
#elif UNITY_IOS
        Handheld.Vibrate();
#else
        // Editor/PC/WebGL은 무시
#endif
    }
}
