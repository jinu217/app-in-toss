using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[System.Serializable]
public struct SkinData { public int skinType; public Sprite skinSprite; }

public class SkinManager : Singleton<SkinManager>
{
    override protected bool useDontDestroyOnLoad => false;

    [Header("Data")]
    [SerializeField] List<SkinData> skinDataList;

    [Header("UI Buttons (비워두면 자동 수집)")]
    [SerializeField] List<Button> skinButtonList = new List<Button>();

    [Header("Selection")]
    [SerializeField] int currentSkin = -1;                 
    [SerializeField] bool selectFirstOnStart = false;      

    [Header("Scale Effect")]
    [SerializeField] float pressedScale  = 0.9f;
    [SerializeField] float selectedScale = 1.05f;
    [SerializeField] float normalScale   = 1f;
    [SerializeField] float scaleDuration = 0.08f;

    [Header("SkinBox (테두리 오브젝트)")]
    [SerializeField] RectTransform skinBoxPrefabOrInstance;
    [SerializeField] bool useGreen = true;
    [SerializeField] bool useWhite = false;

    RectTransform skinBoxRT;
    GameObject skinBoxGreen, skinBoxWhite;

    bool hasAnySelection = false;

    readonly Dictionary<Transform, Coroutine> scaleRoutines = new();

    public override void Awake()
    {
        base.Awake();

        if (skinButtonList == null || skinButtonList.Count == 0)
            GetComponentsInChildren(true, skinButtonList);

        for (int i = 0; i < skinButtonList.Count; i++)
        {
            var btn = skinButtonList[i];
            if (!btn) continue;

            int index = i;
            btn.onClick.AddListener(() => SetCurrentSkin(index));

            var trigger = btn.gameObject.GetComponent<EventTrigger>() ?? btn.gameObject.AddComponent<EventTrigger>();
            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ => OnButtonPressed(btn));
            trigger.triggers.Add(down);
            var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            up.callback.AddListener(_ => OnButtonReleased(btn));
            trigger.triggers.Add(up);
        }
    }

    void Start()
    {
        hasAnySelection = false;
        currentSkin = selectFirstOnStart ? 0 : -1;

        if (skinBoxPrefabOrInstance != null)
        {
            skinBoxRT = skinBoxPrefabOrInstance.gameObject.scene.IsValid()
                ? skinBoxPrefabOrInstance
                : Instantiate(skinBoxPrefabOrInstance, transform);

            var le = skinBoxRT.GetComponent<LayoutElement>() ?? skinBoxRT.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;

            foreach (var img in skinBoxRT.GetComponentsInChildren<Image>(true))
                img.raycastTarget = false;

            skinBoxGreen = skinBoxRT.Find("Green")?.gameObject;
            skinBoxWhite = skinBoxRT.Find("White")?.gameObject;

            if (skinBoxGreen) skinBoxGreen.SetActive(false);
            if (skinBoxWhite) skinBoxWhite.SetActive(false);
            skinBoxRT.gameObject.SetActive(false); 
        }

        RefreshSkinButtons();
        ApplySelectionVisuals();
    }

    public void RefreshSkinButtons()
    {
        for (int i = 0; i < skinButtonList.Count; i++)
        {
            var btn = skinButtonList[i];
            if (!btn) continue;
            btn.interactable = IsUnlocked(i);
        }

        if (!IsValidIndex(currentSkin) || (currentSkin >= 0 && !IsUnlocked(currentSkin)))
        {
            currentSkin = -1;
            hasAnySelection = false; 
        }

        ApplySelectionVisuals();
    }

    public Sprite GetCurrentSkin()
        => skinDataList.FirstOrDefault(s => s.skinType == currentSkin).skinSprite;

    public void SetCurrentSkin(int index)
    {
        if (!IsValidIndex(index) || !IsUnlocked(index)) return;

        currentSkin = index;
        hasAnySelection = true;                 
        ApplySelectionVisuals();

        GameManager.Instance.SetCurrentSkin(GetCurrentSkin());
    }

    void ApplySelectionVisuals()
    {
        RectTransform targetRT = null;

        for (int i = 0; i < skinButtonList.Count; i++)
        {
            var btn = skinButtonList[i];
            if (!btn) continue;

            bool selected = hasAnySelection && (i == currentSkin) && btn.interactable;
            SmoothScale(btn.transform, selected ? selectedScale : normalScale, scaleDuration);
            if (selected) targetRT = btn.GetComponent<RectTransform>();
        }

        if (skinBoxRT == null) return;

        if (!hasAnySelection || targetRT == null)
        {
            if (skinBoxGreen) skinBoxGreen.SetActive(false);
            if (skinBoxWhite) skinBoxWhite.SetActive(false);
            skinBoxRT.gameObject.SetActive(false);
            return;
        }

        MoveSkinBoxBehind(targetRT);
        if (skinBoxGreen) skinBoxGreen.SetActive(useGreen);
        if (skinBoxWhite) skinBoxWhite.SetActive(useWhite);
        if (!skinBoxRT.gameObject.activeSelf)
            skinBoxRT.gameObject.SetActive(true);
    }

    void MoveSkinBoxBehind(RectTransform slot)
    {
        skinBoxRT.SetParent(slot.parent, false);
        skinBoxRT.anchoredPosition = slot.anchoredPosition;

        int slotIndex = slot.GetSiblingIndex();
        int behindIndex = Mathf.Max(0, slotIndex - 1);
        skinBoxRT.SetSiblingIndex(behindIndex);
    }

    void OnButtonPressed(Button btn)
    {
        if (!btn.interactable) return;
        SmoothScale(btn.transform, pressedScale, scaleDuration);
    }

    void OnButtonReleased(Button btn)
    {
        if (!btn.interactable) return;
        int idx = skinButtonList.IndexOf(btn);
        SmoothScale(btn.transform, (idx == currentSkin) ? selectedScale : normalScale, scaleDuration);
    }

    bool IsUnlocked(int index) => GameManager.Instance.damageLevel / 5 >= index;
    bool IsValidIndex(int idx) => idx >= 0 && idx < skinButtonList.Count;

    void SmoothScale(Transform t, float to, float duration)
    {
        if (!t) return;
        if (scaleRoutines.TryGetValue(t, out var c) && c != null) StopCoroutine(c);
        scaleRoutines[t] = StartCoroutine(ScaleRoutine(t, to, duration));
    }

    System.Collections.IEnumerator ScaleRoutine(Transform t, float to, float duration)
    {
        Vector3 a = t.localScale, b = Vector3.one * to;
        if (duration <= 0f) { t.localScale = b; yield break; }
        float e = 0f;
        while (e < duration)
        {
            e += Time.unscaledDeltaTime;
            t.localScale = Vector3.Lerp(a, b, Mathf.Clamp01(e / duration));
            yield return null;
        }
        t.localScale = b;
    }
}
