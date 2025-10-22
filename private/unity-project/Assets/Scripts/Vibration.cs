using UnityEngine;

public static class Vibration
{
#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaObject vibrator;
#endif

    public static void Vibrate(long durationMs = 100)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (vibrator == null)
        {
            var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
        }
        vibrator?.Call("vibrate", durationMs);

#elif UNITY_IOS
        Handheld.Vibrate();

#else
        Debug.Log($"[Vibration] {durationMs}ms 진동 실행");
#endif
    }
}
