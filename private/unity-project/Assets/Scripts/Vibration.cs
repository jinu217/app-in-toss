using UnityEngine;

public static class Vibration
{
#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaObject vibrator;
    static int sdkInt = -1;

    static void Init()
    {
        if (sdkInt < 0)
        {
            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                sdkInt = version.GetStatic<int>("SDK_INT");
        }
        if (vibrator == null)
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                var ctx = activity.Call<AndroidJavaObject>("getApplicationContext");
                using (var contextClass = new AndroidJavaClass("android.content.Context"))
                {
                    string service = contextClass.GetStatic<string>("VIBRATOR_SERVICE");
                    vibrator = ctx.Call<AndroidJavaObject>("getSystemService", service);
                }
            }
        }
    }
#endif

    public static void Vibrate(long durationMs = 100, int amplitude = -1)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            Init();
            if (vibrator == null) return;
            bool has = vibrator.Call<bool>("hasVibrator");
            if (!has) return;

            if (sdkInt >= 26)
            {
                using (var vibrationEffectClass = new AndroidJavaClass("android.os.VibrationEffect"))
                {
                    var effect = vibrationEffectClass.CallStatic<AndroidJavaObject>(
                        "createOneShot", durationMs, amplitude < 0 ? 255 : amplitude);
                    vibrator.Call("vibrate", effect);
                }
            }
            else vibrator.Call("vibrate", durationMs);
        }
        catch {}
#elif UNITY_IOS
        Handheld.Vibrate();
#endif
    }
}
