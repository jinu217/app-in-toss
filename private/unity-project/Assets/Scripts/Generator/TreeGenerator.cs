using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generates rows of interactable props (trees or rocks) while keeping the on-screen count capped.
/// Objects originate from ObjectPoolManager to avoid runtime allocations.
/// </summary>
public class TreeGenerator : Singleton<TreeGenerator>
{
    private const int TreesPerSegment = 2;
    private const int VisibleSegments = 4; // current choice + queued choices (total eight objects)

    [SerializeField]
    private string treePoolKey = "Tree";

    [SerializeField]
    private List<string> treeVariantPoolKeys = new();

    [SerializeField]
    private string rockPoolKey = "Rock";

    [SerializeField, Range(0f, 1f)]
    private float rockSpawnChance = 0.1f;

    [SerializeField]
    private Transform spawnRoot;

    [SerializeField]
    private Vector3 forwardDirection = Vector3.up;

    [SerializeField]
    private Vector3 horizontalDirection = Vector3.right;

    [SerializeField]
    private float forwardSpacing = 1.8f;

    [SerializeField]
    private float horizontalOffset = 3.5f;
    [SerializeField]
    private List<float> horizontalOffsetMultipliers = new() { 1f, 0.68f, 0.54f, 0.3f };

    [SerializeField]
    private List<float> verticalOffsetMultipliers = new() { 1f, 0.68f, 0.54f, 0.3f };

    [SerializeField]
    private int sortingOrderDepthStep = 5;

    [SerializeField]
    private float repositionSpeed = 10f;

    [SerializeField]
    private float rotationLerpSpeed = 10f;

    [SerializeField]
    private float spawnEntryOvershoot = 0.75f;

    [SerializeField]
    private float pullDuration = 0.2f;

    [SerializeField]
    private AnimationCurve pullCurve = AnimationCurve.EaseInOut(0f, 0f, 0.1f, 0.1f);

    [SerializeField]
    private AnimationCurve depthScaleCurve = new(
        new Keyframe(0f, 1f),
        new Keyframe(1f, 0.8f),
        new Keyframe(2f, 0.6f),
        new Keyframe(3f, 0.4f)
    );

    [Header("Boss Lane Settings")]
    [Tooltip("BossTree를 depth 측면에서 앞/뒤 트리 사이에 배치하기 위한 오프셋 (0.5면 중간)")]
    //[SerializeField] private float bossDepthOffset = 0f;

    private readonly List<TreeSlot> activeSlots = new();
    private readonly HashSet<int> bossSegments = new();


    private ObjectPoolManager poolManager;
    private Vector3 forwardNormalized;
    private Vector3 horizontalNormalized;
    private int currentSegmentIndex;
    private int nextSegmentToSpawn;
    private bool initialized;
    private bool isPulling;
    private float pullProgress;
    private float currentPullOffset;
    private const float ColliderDepthTolerance = 0.01f;
    

    public bool IsPulling => isPulling;
    

    // === BossTree에서 사용하기 위한 공개 프로퍼티들 ===
    public int VisibleSegmentCount => VisibleSegments;
    public Transform SpawnRoot => spawnRoot != null ? spawnRoot : transform;

    public override void Awake()
    {
        base.Awake();
        forwardNormalized = forwardDirection == Vector3.zero ? Vector3.up : forwardDirection.normalized;
        horizontalNormalized = horizontalDirection == Vector3.zero ? Vector3.right : horizontalDirection.normalized;
    }

    private IEnumerator Start()
    {
        yield return new WaitUntil(() => ObjectPoolManager.Instance != null && ObjectPoolManager.Instance.IsReady);

        poolManager = ObjectPoolManager.Instance;
        InitializePool();
    }

    private void Update()
    {
        if (!initialized)
        {
            return;
        }

        if (!isPulling && IsSegmentDepleted(currentSegmentIndex))
        {
            AdvanceChoice();
        }

        if (isPulling)
        {
            float duration = Mathf.Max(0.01f, pullDuration);
            pullProgress = Mathf.Min(1f, pullProgress + Time.deltaTime / duration);

            if (pullProgress >= 1f)
            {
                CompletePull();
            }
        }

        currentPullOffset = isPulling ? pullCurve.Evaluate(Mathf.Clamp01(pullProgress)) : 0f;

        UpdateTreeVisuals();
    }

    public GameObject CurrentLeft => FindTree(currentSegmentIndex, true);
    public GameObject CurrentRight => FindTree(currentSegmentIndex, false);
    public GameObject NextLeft => FindTree(currentSegmentIndex + 1, true);
    public GameObject NextRight => FindTree(currentSegmentIndex + 1, false);

    /// <summary>
    /// Begins pulling the next row forward when the current choice has been resolved.
    /// </summary>
    public void AdvanceChoice()
    {
        if (!initialized || isPulling)
        {
            return;
        }

        ReleaseSegment(currentSegmentIndex);

        isPulling = true;
        pullProgress = 0f;

        SpawnSegment(nextSegmentToSpawn, false);
        nextSegmentToSpawn++;
    }

    private void CompletePull()
    {
        isPulling = false;
        pullProgress = 0f;
        currentPullOffset = 0f;
        currentSegmentIndex++;
    }

    private void InitializePool()
    {
        if (poolManager == null)
        {
            Debug.LogError("TreeGenerator failed to locate ObjectPoolManager.");
            return;
        }

        currentSegmentIndex = 0;
        nextSegmentToSpawn = 0;
        activeSlots.Clear();

        for (int i = 0; i < VisibleSegments; i++)
        {
            SpawnSegment(nextSegmentToSpawn, true);
            nextSegmentToSpawn++;
        }

        initialized = true;
        UpdateTreeVisuals();
    }

    private void SpawnSegment(int segmentIndex, bool instantPosition)
    {
        // 🔥 이 줄이 가장 중요: 보스 전용 세그먼트면 일반 트리/바위는 스폰하지 않는다.
        if (bossSegments.Contains(segmentIndex))
            return;

        // 아래는 원래 있던 코드 그대로
        if (activeSlots.Count >= TreesPerSegment * VisibleSegments)
        {
            return;
        }

        bool rockAvailable = true;

        bool leftIsRock = SpawnTree(segmentIndex, true, instantPosition, rockAvailable);
        if (leftIsRock)
        {
            rockAvailable = false;
        }

        SpawnTree(segmentIndex, false, instantPosition, rockAvailable);
    }


    private bool SpawnTree(int segmentIndex, bool isLeft, bool instantPosition, bool allowRock)
    {
        string poolKey = ResolvePoolKey(allowRock, out bool isRock);

        if (string.IsNullOrWhiteSpace(poolKey))
        {
            Debug.LogError("TreeGenerator requires at least one valid pool key for object spawning.");
            return false;
        }

        GameObject tree = poolManager.GetGo(poolKey);
        if (tree == null)
        {
            Debug.LogWarning($"TreeGenerator failed to fetch an object from pool '{poolKey}'.");
            return false;
        }

        Transform parent = spawnRoot != null ? spawnRoot : transform;
        tree.transform.SetParent(parent, false);

        Vector3 targetPosition = CalculatePosition(segmentIndex, isLeft, 0f, isBoss: false);
        Quaternion targetRotation = parent.rotation;

        if (instantPosition)
        {
            tree.transform.position = targetPosition;
        }
        else
        {
            float overshoot = Mathf.Max(0f, spawnEntryOvershoot);
            // Vector3 spawnOffset = forwardNormalized * (forwardSpacing);
            tree.transform.position = targetPosition;
        }

        tree.transform.rotation = targetRotation;

        activeSlots.Add(new TreeSlot(segmentIndex, isLeft, tree));

        return isRock;
    }

    private void ReleaseSegment(int segmentIndex)
    {
        for (int i = activeSlots.Count - 1; i >= 0; i--)
        {
            TreeSlot slot = activeSlots[i];
            if (slot.SegmentIndex != segmentIndex)
            {
                continue;
            }

            GameObject tree = slot.Tree;

            if (tree != null && tree.TryGetComponent(out InteractableObject interactable))
            {
                if (!interactable.IsAlive)
                {
                    // Let defeated trees finish their launch animation; they release themselves later.
                    activeSlots.RemoveAt(i);
                    continue;
                }
            }

            ReleaseTree(tree);
            activeSlots.RemoveAt(i);
        }
    }

    private void ReleaseTree(GameObject tree)
    {
        if (tree == null)
        {
            return;
        }

        if (tree.TryGetComponent(out PoolAble poolAble))
        {
            poolAble.ReleaseObject();
        }
        else
        {
            tree.SetActive(false);
        }
    }

    private void UpdateTreeVisuals()
    {
        if (activeSlots.Count == 0)
        {
            return;
        }

        Transform parent = spawnRoot != null ? spawnRoot : transform;
        float positionStep = repositionSpeed * Time.deltaTime;
        float rotationStep = Mathf.Clamp01(rotationLerpSpeed * Time.deltaTime);
        float frontDepth = float.MaxValue;

        for (int i = activeSlots.Count - 1; i >= 0; i--)
        {
            TreeSlot slot = activeSlots[i];
            GameObject tree = slot.Tree;

            if (tree == null)
            {
                activeSlots.RemoveAt(i);
                continue;
            }

            Vector3 targetPosition = CalculatePosition(slot.SegmentIndex, slot.IsLeft, currentPullOffset, slot.IsBoss);
            tree.transform.position = Vector3.MoveTowards(tree.transform.position, targetPosition, positionStep);
            tree.transform.rotation = Quaternion.Slerp(tree.transform.rotation, parent.rotation, rotationStep);

            float depth = ComputeDepth(slot.SegmentIndex, slot.IsBoss, currentPullOffset);
            slot.LastDepth = depth;
            frontDepth = Mathf.Min(frontDepth, depth);
            float scaleFactor = depthScaleCurve != null && depthScaleCurve.length > 0 ? depthScaleCurve.Evaluate(depth) * depthScaleCurve.Evaluate(depth) : 1f;
            scaleFactor = Mathf.Max(0.01f, scaleFactor);
            tree.transform.localScale = slot.BaseScale * scaleFactor;
            UpdateSortingOrders(slot, depth);
        }

        if (frontDepth < float.MaxValue)
        {
            UpdateColliderStates(frontDepth);
        }
    }

    private void UpdateSortingOrders(TreeSlot slot, float depth)
    {
        if (slot.SpriteRenderers == null || slot.SpriteRenderers.Length == 0)
        {
            return;
        }

        int step = Mathf.Max(1, sortingOrderDepthStep);

        // 깊이가 작을수록 카메라에 가깝다.
        // Boss는 depth 계산에서 0.5 offset을 먹기 때문에,
        // 앞/뒤 일반 트리 사이에 자연스럽게 끼이게 된다.
        int depthOrder = Mathf.RoundToInt(depth * step);

        for (int i = 0; i < slot.SpriteRenderers.Length; i++)
        {
            SpriteRenderer renderer = slot.SpriteRenderers[i];
            if (renderer == null)
            {
                continue;
            }

            int baseOrder = i < slot.BaseSortingOrders.Length ? slot.BaseSortingOrders[i] : 0;
            renderer.sortingOrder = baseOrder - depthOrder;
        }
    }

    private void UpdateColliderStates(float frontDepth)
    {
        for (int i = 0; i < activeSlots.Count; i++)
        {
            TreeSlot slot = activeSlots[i];
            if (slot.BoxColliders == null || slot.BoxColliders.Length == 0 || slot.Tree == null)
            {
                continue;
            }

            bool enable = Mathf.Abs(slot.LastDepth - frontDepth) <= ColliderDepthTolerance;

            for (int j = 0; j < slot.BoxColliders.Length; j++)
            {
                BoxCollider2D collider = slot.BoxColliders[j];
                if (collider == null)
                {
                    continue;
                }

                collider.enabled = enable;
            }
        }
    }

    /// <summary>
    /// slot이 Boss인지 여부에 따라, 열 중앙에 배치되도록 계산
    /// </summary>
    private Vector3 CalculatePosition(int segmentIndex, bool isLeft, float pullOffset, bool isBoss)
    {
        Transform parent = spawnRoot != null ? spawnRoot : transform;

        float depthIndex = ComputeDepth(segmentIndex, isBoss, pullOffset);

        float horizontalMultiplier = EvaluateHorizontalOffsetMultiplier(Mathf.Max(0f, depthIndex));
        float verticalMultiplier = EvaluateVerticalOffsetMultiplier(Mathf.Max(0f, depthIndex));

        Vector3 baseOffset = forwardNormalized * (depthIndex * forwardSpacing) * verticalMultiplier;

        Vector3 lateralOffset;
        if (isBoss)
        {
            // Boss는 열 중앙 (가운데 X)
            lateralOffset = Vector3.zero;
        }
        else
        {
            lateralOffset = horizontalNormalized * (isLeft ? -horizontalOffset : horizontalOffset) * horizontalMultiplier;
        }

        return parent.position + baseOffset + lateralOffset;
    }

    /// <summary>
    /// Boss면 bossDepthOffset을 추가해서, 앞/뒤 트리 사이에 위치하게 함.
    /// </summary>
    private float ComputeDepth(int segmentIndex, bool isBoss, float pullOffset)
    {
        float depthIndex = (segmentIndex - currentSegmentIndex) - pullOffset;
        return Mathf.Max(0f, depthIndex);
    }

    private float EvaluateVerticalOffsetMultiplier(float depthIndex)
    {
        if (verticalOffsetMultipliers == null || verticalOffsetMultipliers.Count == 0)
        {
            return 1f;
        }

        if (verticalOffsetMultipliers.Count == 1)
        {
            return verticalOffsetMultipliers[0];
        }

        depthIndex = Mathf.Max(0f, depthIndex);
        int maxIndex = verticalOffsetMultipliers.Count - 1;

        if (depthIndex >= maxIndex)
        {
            return verticalOffsetMultipliers[maxIndex];
        }

        int lowerIndex = Mathf.FloorToInt(depthIndex);
        int upperIndex = Mathf.Clamp(lowerIndex + 1, 0, maxIndex);
        float t = Mathf.Clamp01(depthIndex - lowerIndex);

        float lowerValue = verticalOffsetMultipliers[Mathf.Clamp(lowerIndex, 0, maxIndex)];
        float upperValue = verticalOffsetMultipliers[upperIndex];

        return Mathf.Lerp(lowerValue, upperValue, t);
    }

    private bool IsSegmentDepleted(int segmentIndex)
    {

        if (bossSegments.Contains(segmentIndex))
        {
            //bool anySlot  = false;
            bool anyAlive = false;

            for (int i = 0; i < activeSlots.Count; i++)
            {
                var slot = activeSlots[i];
                if (slot.SegmentIndex != segmentIndex)
                    continue;

                //anySlot = true;

                var tree = slot.Tree;
                if (tree == null)
                    continue;

                if (tree.TryGetComponent(out InteractableObject io) && io.IsAlive)
                {
                    anyAlive = true;
                    break;
                }
            }

            // ✅ 살아있는 보스(또는 다른 InteractableObject)가 하나도 없으면
            //    - 보스가 죽어있거나
            //    - UnregisterTree로 슬롯이 이미 제거됐거나
            //  => 이 줄은 해결된 줄로 보고 true 리턴
            return !anyAlive;
        }

        // 2) 일반 줄은 기존 로직 그대로 (왼/오른쪽 중 하나만 쓰러져도 다음 줄로 이동)
        GameObject left  = FindTree(segmentIndex, true);
        GameObject right = FindTree(segmentIndex, false);

        if (left == null && right == null)
        {
            return false;
        }

        return HasTreeResolved(left) || HasTreeResolved(right);
    }



    private static bool HasTreeResolved(GameObject tree)
    {
        if (tree == null || !tree.activeInHierarchy)
        {
            return true;
        }

        if (tree.TryGetComponent(out InteractableObject interactable))
        {
            return !interactable.IsAlive;
        }

        return false;
    }

    private string ResolvePoolKey(bool allowRock, out bool isRock)
    {
        isRock = false;

        bool spawnRock = allowRock && !string.IsNullOrWhiteSpace(rockPoolKey) && Random.value < rockSpawnChance;
        if (spawnRock)
        {
            isRock = true;
            return rockPoolKey;
        }

        if (treeVariantPoolKeys != null && treeVariantPoolKeys.Count > 0)
        {
            int index = Random.Range(0, treeVariantPoolKeys.Count);
            return treeVariantPoolKeys[index];
        }

        return treePoolKey;
    }

    private GameObject FindTree(int segmentIndex, bool isLeft)
    {
        for (int i = 0; i < activeSlots.Count; i++)
        {
            if (activeSlots[i].SegmentIndex == segmentIndex && activeSlots[i].IsLeft == isLeft)
            {
                return activeSlots[i].Tree;
            }
        }

        return null;
    }

    private float EvaluateHorizontalOffsetMultiplier(float depthIndex)
    {
        if (horizontalOffsetMultipliers == null || horizontalOffsetMultipliers.Count == 0)
        {
            return 1f;
        }

        if (horizontalOffsetMultipliers.Count == 1)
        {
            return horizontalOffsetMultipliers[0];
        }

        depthIndex = Mathf.Max(0f, depthIndex);
        int maxIndex = horizontalOffsetMultipliers.Count - 1;

        if (depthIndex >= maxIndex)
        {
            return horizontalOffsetMultipliers[maxIndex];
        }

        int lowerIndex = Mathf.FloorToInt(depthIndex);
        int upperIndex = Mathf.Clamp(lowerIndex + 1, 0, maxIndex);
        float t = Mathf.Clamp01(depthIndex - lowerIndex);

        float lowerValue = horizontalOffsetMultipliers[Mathf.Clamp(lowerIndex, 0, maxIndex)];
        float upperValue = horizontalOffsetMultipliers[upperIndex];

        return Mathf.Lerp(lowerValue, upperValue, t);
    }

    public void RegisterExternalTree(GameObject tree, int depthFromFront)
    {
        if (tree == null) return;

        Transform parent = spawnRoot != null ? spawnRoot : transform;
        tree.transform.SetParent(parent, false);

        int segmentIndex = currentSegmentIndex + Mathf.Max(0, depthFromFront);

        // 이 세그먼트는 보스 전용 줄
        bossSegments.Add(segmentIndex);

        // 보스가 들어갈 줄에 이미 있던 일반 트리/바위 전부 제거
        RemoveNonBossInSegment(segmentIndex, tree);

        // 슬롯 생성
        TreeSlot slot = new TreeSlot(segmentIndex, false, tree); // isLeft는 보스에선 의미 없음

        // ➜ 일반 트리와 동일한 깊이/스케일/소팅을 즉시 적용해서
        //    "한 프레임 동안 1배였다가 갑자기 줄어드는" 현상을 없앤다.
        float depth = ComputeDepth(slot.SegmentIndex, slot.IsBoss, currentPullOffset);
        float scaleFactor = 1f;

        if (depthScaleCurve != null && depthScaleCurve.length > 0)
        {
            float v = depthScaleCurve.Evaluate(depth);
            scaleFactor = Mathf.Max(0.01f, v * v);   // UpdateTreeVisuals와 동일한 방식
        }

        tree.transform.localScale = slot.BaseScale * scaleFactor;
        slot.LastDepth = depth;

        Vector3 pos = CalculatePosition(slot.SegmentIndex, slot.IsLeft,
                                        currentPullOffset, slot.IsBoss);
        tree.transform.position = pos;

        // 정렬도 바로 맞춰주기
        UpdateSortingOrders(slot, depth);

        activeSlots.Add(slot);
    }

    public void UnregisterTree(GameObject tree)
    {
        if (tree == null) return;

        for (int i = activeSlots.Count - 1; i >= 0; i--)
        {
            if (activeSlots[i].Tree == tree)
            {
                activeSlots.RemoveAt(i);
                break;
            }
        }
    }

    public void RemoveNonBossInSegment(int segmentIndex, GameObject bossObject = null)
    {
        for (int i = activeSlots.Count - 1; i >= 0; i--)
        {
            var slot = activeSlots[i];

            if (slot.SegmentIndex != segmentIndex)
                continue;

            // 슬롯에 연결된 오브젝트가 없으면 그냥 리스트에서 제거
            if (slot.Tree == null)
            {
                activeSlots.RemoveAt(i);
                continue;
            }

            // 보스 자신은 남겨둔다
            if (bossObject != null && slot.Tree == bossObject)
                continue;

            // (TreeSlot에 IsBoss 필드가 있으면 slot.IsBoss 체크 한 번 더 가능하지만 필수는 아님)

            ReleaseTree(slot.Tree);
            activeSlots.RemoveAt(i);
        }
    }


    // =======================

    private sealed class TreeSlot
    {
        public TreeSlot(int segmentIndex, bool isLeft, GameObject tree)
        {
            SegmentIndex = segmentIndex;
            IsLeft = isLeft;
            Tree = tree;
            BaseScale = tree.transform.localScale;
            SpriteRenderers = tree.GetComponentsInChildren<SpriteRenderer>(true);
            BoxColliders = tree.GetComponentsInChildren<BoxCollider2D>(true);

            // BossTree 여부 판단
            IsBoss = tree.GetComponent<BossTree>() != null;

            if (SpriteRenderers != null && SpriteRenderers.Length > 0)
            {
                BaseSortingOrders = new int[SpriteRenderers.Length];
                for (int i = 0; i < SpriteRenderers.Length; i++)
                {
                    BaseSortingOrders[i] = SpriteRenderers[i] != null ? SpriteRenderers[i].sortingOrder : 0;
                }
            }
            else
            {
                BaseSortingOrders = new int[0];
            }

            if (BoxColliders != null && BoxColliders.Length > 0)
            {
                for (int i = 0; i < BoxColliders.Length; i++)
                {
                    if (BoxColliders[i] != null)
                    {
                        BoxColliders[i].enabled = false;
                    }
                }
            }
        }

        public int SegmentIndex { get; }
        public bool IsLeft { get; }
        public GameObject Tree { get; }
        public Vector3 BaseScale { get; }
        public SpriteRenderer[] SpriteRenderers { get; }
        public int[] BaseSortingOrders { get; }
        public BoxCollider2D[] BoxColliders { get; }
        public float LastDepth { get; set; }

        public bool IsBoss { get; }
    }
}
