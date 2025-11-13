using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PanelPanelManager : MonoBehaviour
{
    [Header("References")]
    public GameObject panelRoot;         // 패널 전체 (X버튼으로 닫는 루트)
    public Button closeButton;           // 닫기 버튼
    public RectTransform maskArea;       // MaskArea (보이는 영역)
    public RectTransform pagesParent;    // 페이지 부모 (Page들이 들어있는 오브젝트)
    public GameObject dotEmptyPrefab;    // 비활성 DOT 프리팹
    public GameObject dotFilledPrefab;   // 활성 DOT 프리팹
    public Transform dotContainer;       // DOT들이 들어갈 부모

    [Header("Settings")]
    public float slideSpeed = 10f;       // 자동 스냅 속도
    public float swipeThreshold = 0.15f; // 화면의 몇 % 이상 드래그해야 넘길지

    private int currentPage = 0;
    private int totalPages;
    private float pageWidth;
    private bool isDragging = false;

    private Vector2 dragStartPos;
    private Vector2 dragCurrentPos;
    private Vector2 startAnchoredPos;

    private List<GameObject> dots = new List<GameObject>();

    void Start()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(() => panelRoot.SetActive(false));

        if (pagesParent == null || maskArea == null)
        {
            Debug.LogError("⚠️ pagesParent 또는 maskArea가 Inspector에서 연결되지 않았습니다!");
            return;
        }

        totalPages = pagesParent.childCount;
        pageWidth = maskArea.rect.width;

        CreateDots();
        UpdateDots();
        MoveToPageInstant(currentPage);
    }

    void Update()
    {
        HandleDrag();
    }

    private void HandleDrag()
    {
        // 마우스/터치 입력 공통 처리
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            dragStartPos = Input.mousePosition;
            dragCurrentPos = dragStartPos;
            startAnchoredPos = pagesParent.anchoredPosition;
        }

        if (isDragging && Input.GetMouseButton(0))
        {
            dragCurrentPos = Input.mousePosition;
            float deltaX = dragCurrentPos.x - dragStartPos.x;
            pagesParent.anchoredPosition = new Vector2(startAnchoredPos.x + deltaX, 0f);
        }

        if (isDragging && Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            float deltaX = dragCurrentPos.x - dragStartPos.x;
            float dragRatio = Mathf.Abs(deltaX) / pageWidth;

            if (dragRatio > swipeThreshold)
            {
                if (deltaX < 0)
                    currentPage = Mathf.Min(currentPage + 1, totalPages - 1);
                else
                    currentPage = Mathf.Max(currentPage - 1, 0);
            }

            StartCoroutine(SmoothMoveToPage(currentPage));
        }
    }

    private System.Collections.IEnumerator SmoothMoveToPage(int pageIndex)
    {
        float targetX = -pageIndex * pageWidth;
        Vector2 startPos = pagesParent.anchoredPosition;
        Vector2 targetPos = new Vector2(targetX, 0f);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * slideSpeed;
            pagesParent.anchoredPosition = Vector2.Lerp(startPos, targetPos, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        pagesParent.anchoredPosition = targetPos;
        UpdateDots(); // ✅ 페이지 이동 완료 후 DOT 갱신
    }

    private void MoveToPageInstant(int pageIndex)
    {
        float targetX = -pageIndex * pageWidth;
        pagesParent.anchoredPosition = new Vector2(targetX, 0f);
    }

    private void CreateDots()
    {
        // 이전 DOT 정리
        foreach (Transform child in dotContainer)
            Destroy(child.gameObject);
        dots.Clear();

        for (int i = 0; i < totalPages; i++)
        {
            GameObject dotObj = Instantiate(dotEmptyPrefab, dotContainer);
            dots.Add(dotObj);
        }

        
    }

    private void UpdateDots()
    {
        for (int i = 0; i < dots.Count; i++)
        {
            if (dots[i] == null) continue;

            // 기존 DOT 오브젝트 삭제
            Destroy(dots[i]);

            // 현재 페이지면 활성 프리팹, 아니면 비활성 프리팹 생성
            GameObject newDot = Instantiate(
                (i == currentPage) ? dotFilledPrefab : dotEmptyPrefab,
                dotContainer
            );

            // 리스트 갱신
            dots[i] = newDot;
        }
    }

}
