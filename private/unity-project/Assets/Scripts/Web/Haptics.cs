using System.Runtime.InteropServices;
using UnityEngine;

public static class Haptics
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void Haptics_Generate(string type);
#endif

    /// <summary>
    /// type 예시: "tickWeak", "tickStrong", "impactLight", "success", 등
    /// </summary>
    public static void Generate(string type = "tickWeak")
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Haptics_Generate(type);
#else
        Debug.Log($"[HAPTIC] simulate in Editor/Android/iOS build: {type}");
#endif
    }
}
