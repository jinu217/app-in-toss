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
    private const int VisibleSegments = 3; // current choice + queued choices (total six objects)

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
    private float forwardSpacing = 5f;

    [SerializeField]
    private float horizontalOffset = 3.5f;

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
    private AnimationCurve depthScaleCurve = AnimationCurve.Linear(0f, 1f, 2f, 0.7f);

    [SerializeField]
    private float frontOvershootDistance = 0.5f;

    [SerializeField]
    private AnimationCurve frontOvershootCurve = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(0.7f, 1f),
        new Keyframe(1f, 0f)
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
    private float currentFrontOvershoot;

    public bool IsPulling => isPulling;

    private void Awake()
    {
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
        currentFrontOvershoot = 0f;

        if (isPulling && frontOvershootDistance > 0f && frontOvershootCurve != null && frontOvershootCurve.length > 0)
        {
            float curveValue = Mathf.Max(0f, frontOvershootCurve.Evaluate(Mathf.Clamp01(pullProgress)));
            currentFrontOvershoot = curveValue * frontOvershootDistance;
        }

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
        currentFrontOvershoot = 0f;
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
            Vector3 spawnOffset = forwardNormalized * (forwardSpacing * overshoot);
            tree.transform.position = targetPosition + spawnOffset;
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
            float scaleFactor = depthScaleCurve != null && depthScaleCurve.length > 0 ? depthScaleCurve.Evaluate(depth) : 1f;
            scaleFactor = Mathf.Max(0.01f, scaleFactor);
            tree.transform.localScale = slot.BaseScale * scaleFactor;
        }
    }

    private Vector3 CalculatePosition(int segmentIndex, bool isLeft, float pullOffset)
    {
        Transform parent = spawnRoot != null ? spawnRoot : transform;

        float depthIndex = (segmentIndex - currentSegmentIndex) - pullOffset;

        if (isPulling && segmentIndex == currentSegmentIndex + 1 && currentFrontOvershoot > 0f)
        {
            float normalizedOvershoot = currentFrontOvershoot / Mathf.Max(0.0001f, forwardSpacing);
            depthIndex -= normalizedOvershoot;
        }

        Vector3 baseOffset = forwardNormalized * (depthIndex * forwardSpacing);
        Vector3 lateralOffset = horizontalNormalized * (isLeft ? -horizontalOffset : horizontalOffset);

        return parent.position + baseOffset + lateralOffset;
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

    private sealed class TreeSlot
    {
        public TreeSlot(int segmentIndex, bool isLeft, GameObject tree)
        {
            SegmentIndex = segmentIndex;
            IsLeft = isLeft;
            Tree = tree;
            BaseScale = tree.transform.localScale;
        }

        public int SegmentIndex { get; }
        public bool IsLeft { get; }
        public GameObject Tree { get; }
        public Vector3 BaseScale { get; }
    }
}
