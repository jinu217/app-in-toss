using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LeaderboardButton : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void Leaderboard_Open();
#endif

    private Button button;
    private Coroutine pulseRoutine;

    void Awake()
    {
        button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(OpenLeaderboard);

            // 🔥 여기서 버튼 커졌다 작아졌다 반복 시작
            pulseRoutine = StartCoroutine(PulseButton(button.transform, 1.1f, 1f, 1f));
        }
    }

    public void OpenLeaderboard()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Leaderboard_Open();
#else
        Debug.Log("[Leaderboard] Would open leaderboard");
#endif
    }

    // 🔥 추가: 버튼 펄스 코루틴
    private IEnumerator PulseButton(Transform target, float maxScale, float minScale, float duration)
    {
        Vector3 originalScale = target.localScale;

        while (true)
        {
            // 1) 커지기
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / duration;
                float scale = Mathf.Lerp(minScale, maxScale, t);
                target.localScale = originalScale * scale;
                yield return null;
            }

            // 2) 작아지기
            t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / duration;
                float scale = Mathf.Lerp(maxScale, minScale, t);
                target.localScale = originalScale * scale;
                yield return null;
            }
        }
    }
}
