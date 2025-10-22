using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[System.Serializable]
public struct SkinData
{
    public int skinType;
    public Sprite skinSprite;
}

public class SkinManager : Singleton<SkinManager>
{
    override protected bool useDontDestroyOnLoad => false;

    [Header("Data")]
    [SerializeField] List<SkinData> skinDataList;

    [Header("UI Buttons (비워두면 자동 수집)")]
    [SerializeField] List<Button> skinButtonList = new List<Button>();

    [Header("Selection Visuals")]
    [SerializeField] int currentSkin = -1;
    [SerializeField] Color outlineColor = Color.green;
    [SerializeField] Vector2 outlineDistance = new Vector2(2f, -2f);

    [Header("Scale Effect")]
    [SerializeField] float pressedScale = 0.9f;
    [SerializeField] float selectedScale = 1.05f;
    [SerializeField] float normalScale = 1f;
    [SerializeField] float scaleDuration = 0.08f;

    private readonly Dictionary<Transform, Coroutine> scaleRoutines = new Dictionary<Transform, Coroutine>();

    public override void Awake()
    {
        base.Awake();

        if (skinButtonList == null || skinButtonList.Count == 0)
            GetComponentsInChildren(true, skinButtonList);

        for (int i = 0; i < skinButtonList.Count; i++)
        {
            int index = i;
            var btn = skinButtonList[i];
            if (btn == null) continue;

            btn.onClick.AddListener(() => SetCurrentSkin(index));

            // PointerDown/Up 이벤트 추가
            var trigger = btn.gameObject.AddComponent<EventTrigger>();

            // PointerDown (누를 때)
            var entryDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            entryDown.callback.AddListener((_) => OnButtonPressed(btn));
            trigger.triggers.Add(entryDown);

            // PointerUp (뗄 때)
            var entryUp = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            entryUp.callback.AddListener((_) => OnButtonReleased(btn));
            trigger.triggers.Add(entryUp);
        }
    }

    void Start()
    {
        for (int i = 0; i < skinButtonList.Count; i++)
            EnsureOutline(skinButtonList[i], false);

        RefreshSkinButtons();
        ApplySelectionVisuals();
    }

    public void RefreshSkinButtons()
    {
        for (int i = 0; i < skinButtonList.Count; i++)
        {
            var btn = skinButtonList[i];
            if (btn == null) continue;

            btn.interactable = IsUnlocked(i);
        }

        if (!IsValidIndex(currentSkin) || (currentSkin >= 0 && !IsUnlocked(currentSkin)))
            currentSkin = -1;

        ApplySelectionVisuals();
    }

    public Sprite GetCurrentSkin()
    {
        return skinDataList.FirstOrDefault(s => s.skinType == currentSkin).skinSprite;
    }

    public void SetCurrentSkin(int index)
    {
        if (!IsValidIndex(index)) return;
        if (!IsUnlocked(index)) return;

        currentSkin = index;
        ApplySelectionVisuals();
        GameManager.Instance.SetCurrentSkin(GetCurrentSkin());
    }

    private void ApplySelectionVisuals()
    {
        for (int i = 0; i < skinButtonList.Count; i++)
        {
            var btn = skinButtonList[i];
            if (btn == null) continue;

            var outline = GetOutline(btn);
            if (outline == null) { EnsureOutline(btn, false); outline = GetOutline(btn); }
            if (outline != null)
            {
                if (!btn.interactable) outline.enabled = false;
                else outline.enabled = (i == currentSkin);
            }

            var t = btn.transform;
            if (t == null) continue;

            float to = (i == currentSkin && btn.interactable) ? selectedScale : normalScale;
            SmoothScale(t, to, scaleDuration);
        }
    }

    private void OnButtonPressed(Button btn)
    {
        if (!btn.interactable) return;
        SmoothScale(btn.transform, pressedScale, scaleDuration);
    }

    private void OnButtonReleased(Button btn)
    {
        if (!btn.interactable) return;

        // 눌렀던 버튼이 현재 선택된 버튼이 아니면 원래 크기로
        int index = skinButtonList.IndexOf(btn);
        float to = (index == currentSkin) ? selectedScale : normalScale;
        SmoothScale(btn.transform, to, scaleDuration);
    }

    private bool IsUnlocked(int index)
    {
        return GameManager.Instance.damageLevel / 5 >= index;
    }

    private bool IsValidIndex(int idx) => idx >= 0 && idx < skinButtonList.Count;

    private void EnsureOutline(Button btn, bool enabled)
    {
        var outline = GetOutline(btn);
        if (outline == null)
        {
            var graphic = btn.targetGraphic != null ? btn.targetGraphic : btn.GetComponent<Graphic>();
            if (graphic == null) return;
            outline = graphic.gameObject.AddComponent<Outline>();
        }
        outline.effectColor = outlineColor;
        outline.effectDistance = outlineDistance;
        outline.enabled = enabled;
    }

    private Outline GetOutline(Button btn)
    {
        if (btn == null) return null;
        var graphic = btn.targetGraphic != null ? btn.targetGraphic : btn.GetComponent<Graphic>();
        if (graphic == null) return null;
        return graphic.GetComponent<Outline>();
    }

    // 부드러운 스케일 전환
    private void SmoothScale(Transform t, float to, float duration)
    {
        if (t == null) return;

        if (scaleRoutines.TryGetValue(t, out var running) && running != null)
            StopCoroutine(running);

        scaleRoutines[t] = StartCoroutine(ScaleRoutine(t, to, duration));
    }

    private System.Collections.IEnumerator ScaleRoutine(Transform t, float to, float duration)
    {
        Vector3 start = t.localScale;
        Vector3 end = Vector3.one * to;

        if (duration <= 0f)
        {
            t.localScale = end;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(elapsed / duration);
            t.localScale = Vector3.Lerp(start, end, p);
            yield return null;
        }

        t.localScale = end;
    }
}
