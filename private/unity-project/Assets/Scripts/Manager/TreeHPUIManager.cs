using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TreeHPUIManager : MonoBehaviour
{
    public static TreeHPUIManager Instance;

    [Header("UI")]
    public GameObject hpUIRoot;      // HP UI 전체 오브젝트
    public Image fillImage;          // fillAmount로 채워지는 HP바

    private Tree_ targetTree = null;
    private CanvasGroup canvasGroup;
    private Tween fadeTween;

    void Awake()
    {
        Instance = this;
        canvasGroup = hpUIRoot.GetComponent<CanvasGroup>();

        // 처음엔 꺼져 있어야 함
        hpUIRoot.SetActive(false);
        canvasGroup.alpha = 0f;
    }

    void Update()
    {
        if (targetTree == null || !targetTree.IsAlive)
            return;

        if (targetTree == null || !targetTree.IsAlive)
            return;

        float hp = Mathf.Clamp(targetTree.CurrentHealth, 0f, targetTree.MaxHealth);
        float ratio = hp / targetTree.MaxHealth;

        fillImage.fillAmount = ratio;
    }

    public void ShowZeroThenFadeOut()
    {
        if (fillImage != null)
            fillImage.fillAmount = 0f; // 잔상 100% 제거

        FadeOutUI(); // 기존 fadeOut 로직 호출
    }
    public void SetTarget(Tree_ tree)
    {
        if (tree == targetTree)
            return;

        targetTree = tree;

        if (targetTree == null)
        {
            FadeOutUI();
        }
        else
        {
            FadeInUI();
        }
    }

    private void FadeInUI()
    {
        hpUIRoot.SetActive(true);

        fadeTween?.Kill();
        fadeTween = canvasGroup.DOFade(1f, 0.25f).SetEase(Ease.OutQuad);
    }

    private void FadeOutUI()
    {
        fadeTween?.Kill();
        fadeTween = canvasGroup
            .DOFade(0f, 0.25f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                hpUIRoot.SetActive(false);
            });
    }

    public void HideImmediately()
    {
        if (fadeTween != null)
            fadeTween.Kill();

        canvasGroup.alpha = 0f;
        hpUIRoot.SetActive(false);
        targetTree = null;
    }

}
