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

    private readonly List<TreeSlot> activeSlots = new();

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
        // Maintain at most six objects (three segments * two lanes)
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

        Vector3 targetPosition = CalculatePosition(segmentIndex, isLeft, 0f);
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

            Vector3 targetPosition = CalculatePosition(slot.SegmentIndex, slot.IsLeft, currentPullOffset);
            tree.transform.position = Vector3.MoveTowards(tree.transform.position, targetPosition, positionStep);
            tree.transform.rotation = Quaternion.Slerp(tree.transform.rotation, parent.rotation, rotationStep);

            float depth = Mathf.Max(0f, (slot.SegmentIndex - currentSegmentIndex) - currentPullOffset);
            slot.LastDepth = depth;
            frontDepth = Mathf.Min(frontDepth, depth);
            float scaleFactor = depthScaleCurve != null && depthScaleCurve.length > 0 ? depthScaleCurve.Evaluate(depth)*depthScaleCurve.Evaluate(depth) : 1f;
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

    private Vector3 CalculatePosition(int segmentIndex, bool isLeft, float pullOffset)
    {
        Transform parent = spawnRoot != null ? spawnRoot : transform;

        float depthIndex = (segmentIndex - currentSegmentIndex) - pullOffset;

        float horizontalMultiplier = EvaluateHorizontalOffsetMultiplier(Mathf.Max(0f, depthIndex));
        float verticalMultiplier = EvaluateVerticalOffsetMultiplier(Mathf.Max(0f, depthIndex));

        Vector3 baseOffset = forwardNormalized * (depthIndex * forwardSpacing) * verticalMultiplier;
        Vector3 lateralOffset = horizontalNormalized * (isLeft ? -horizontalOffset : horizontalOffset) * horizontalMultiplier;

        return parent.position + baseOffset + lateralOffset;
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
        if (activeSlots.Count == 0)
        {
            return false;
        }

        GameObject left = FindTree(segmentIndex, true);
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
    }
}
