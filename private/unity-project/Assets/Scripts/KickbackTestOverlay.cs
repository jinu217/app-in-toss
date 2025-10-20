// KickbackTestOverlay.cs (지연 지원 버전)
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KickbackTestOverlay : MonoBehaviour
{
    private static KickbackTestOverlay _inst;
    private static readonly string OverlaySceneName = "KickbackTest";
    private Coroutine running;

    public static void Show(float visibleSeconds = 2f, float delaySeconds = 0f)
    {
        EnsureInstance();
        _inst.StartShow(visibleSeconds, delaySeconds);
    }

    private static void EnsureInstance()
    {
        if (_inst != null) return;
        var go = new GameObject("[KickbackTestOverlayRunner]");
        Object.DontDestroyOnLoad(go);
        _inst = go.AddComponent<KickbackTestOverlay>();
    }

    private void StartShow(float visibleSeconds, float delaySeconds)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(ShowRoutine(visibleSeconds, delaySeconds));
    }

    private IEnumerator ShowRoutine(float visibleSeconds, float delaySeconds)
    {
        // 🔹 지연(실시간) 대기
        if (delaySeconds > 0f)
        {
            float d = 0f;
            while (d < delaySeconds)
            {
                d += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        // 🔹 오버레이 씬 Additive 로드
        var overlayLoaded = SceneManager.GetSceneByName(OverlaySceneName).isLoaded;
        if (!overlayLoaded)
        {
            var op = SceneManager.LoadSceneAsync(OverlaySceneName, LoadSceneMode.Additive);
            while (!op.isDone) yield return null;
        }

        // 🔹 표시 시간(실시간) 유지
        float t = 0f;
        while (t < visibleSeconds)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        // 🔹 언로드
        var unloadOp = SceneManager.UnloadSceneAsync(OverlaySceneName);
        if (unloadOp != null)
        {
            while (!unloadOp.isDone) yield return null;
        }

        running = null;
    }
}
