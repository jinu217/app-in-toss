using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CoinPopup : MonoBehaviour
{
    [Header("UI References")]
    public Image coinImage;
    public TextMeshProUGUI goldText;

    [Header("Animation Settings")]
    public float moveUpDistance = 200f;
    public float duration = 0.7f;

    private CanvasGroup canvasGroup;
    private Vector3 startPos;
    private Vector3 targetPos;
    private float timer = 0f;
    private bool isAnimating = false;

    void Awake()
    {
        // CanvasGroup 없으면 자동 추가
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        canvasGroup.alpha = 1f;
    }

    public void Show(int goldAmount)
    {
        // 텍스트 표시
        goldText.text = $"+{goldAmount}";

        // 위치 초기화
        startPos = transform.localPosition;
        targetPos = startPos + Vector3.up * moveUpDistance;
        timer = 0f;
        canvasGroup.alpha = 1f;

        isAnimating = true;
    }

    void Update()
    {
        if (!isAnimating) return;

        timer += Time.deltaTime;
        float t = timer / duration;
        if (t > 1f) t = 1f;

        // 위로 이동 (Ease Out)
        float easedT = 1f - Mathf.Pow(1f - t, 2f);
        transform.localPosition = Vector3.Lerp(startPos, targetPos, easedT);

        // 페이드 아웃
        canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);

        // 애니메이션 종료
        if (t >= 1f)
        {
            isAnimating = false;
            Destroy(gameObject);
        }
    }
}
