using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generates rows of trees (current + queued choices) while keeping the on-screen count capped.
/// Trees originate from ObjectPoolManager to avoid runtime allocations.
/// </summary>
public class TreeGenerator : MonoBehaviour
{
    private const int TreesPerSegment = 2;
    private const int VisibleSegments = 3; // current choice + queued choices (total six trees)

    [SerializeField]
    private string treePoolKey = "Tree";

    [SerializeField]
    private List<string> treeVariantPoolKeys = new();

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
    private float repositionSpeed = 6f;

    [SerializeField]
    private float rotationLerpSpeed = 10f;

    [SerializeField]
    private float spawnEntryOvershoot = 0.75f;

    private readonly List<TreeSlot> activeSlots = new();

    private ObjectPoolManager poolManager;
    private Vector3 forwardNormalized;
    private Vector3 horizontalNormalized;
    private int currentSegmentIndex;
    private int nextSegmentToSpawn;
    private bool initialized;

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

        if (IsSegmentDepleted(currentSegmentIndex))
        {
            AdvanceChoice();
        }

        UpdateTreePositions();
    }

    /// <summary>Provides access to the active left tree for the current choice row, if any.</summary>
    public GameObject CurrentLeft => FindTree(currentSegmentIndex, true);

    /// <summary>Provides access to the active right tree for the current choice row, if any.</summary>
    public GameObject CurrentRight => FindTree(currentSegmentIndex, false);

    /// <summary>Provides access to the active left tree for the upcoming choice row, if any.</summary>
    public GameObject NextLeft => FindTree(currentSegmentIndex + 1, true);

    /// <summary>Provides access to the active right tree for the upcoming choice row, if any.</summary>
    public GameObject NextRight => FindTree(currentSegmentIndex + 1, false);

    /// <summary>
    /// Releases the current row and spawns a new row so that a total of six trees remain active.
    /// </summary>
    public void AdvanceChoice()
    {
        if (!initialized)
        {
            return;
        }

        ReleaseSegment(currentSegmentIndex);
        currentSegmentIndex++;

        SpawnSegment(nextSegmentToSpawn, false);
        nextSegmentToSpawn++;

        RecalculateTargets();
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

        RecalculateTargets();
        UpdateTreePositions();
    }

    private void SpawnSegment(int segmentIndex, bool instantPosition)
    {
        if (activeSlots.Count >= TreesPerSegment * VisibleSegments)
        {
            return;
        }

        SpawnTree(segmentIndex, true, instantPosition);
        SpawnTree(segmentIndex, false, instantPosition);
    }

    private void SpawnTree(int segmentIndex, bool isLeft, bool instantPosition)
    {
        string poolKey = ResolvePoolKey();

        if (string.IsNullOrWhiteSpace(poolKey))
        {
            Debug.LogError("TreeGenerator requires at least one valid pool key for tree spawning.");
            return;
        }

        GameObject tree = poolManager.GetGo(poolKey);
        if (tree == null)
        {
            Debug.LogWarning($"TreeGenerator failed to fetch a tree from pool '{poolKey}'.");
            return;
        }

        Transform parent = spawnRoot != null ? spawnRoot : transform;
        tree.transform.SetParent(parent, false);

        Vector3 targetPosition = CalculatePosition(segmentIndex, isLeft);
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

        activeSlots.Add(new TreeSlot(segmentIndex, isLeft, tree, targetPosition, targetRotation));
    }

    private void ReleaseSegment(int segmentIndex)
    {
        for (int i = activeSlots.Count - 1; i >= 0; i--)
        {
            if (activeSlots[i].SegmentIndex != segmentIndex)
            {
                continue;
            }

            ReleaseTree(activeSlots[i].Tree);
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

    private Vector3 CalculatePosition(int segmentIndex, bool isLeft)
    {
        Transform parent = spawnRoot != null ? spawnRoot : transform;

        float relativeIndex = segmentIndex - currentSegmentIndex;
        Vector3 baseOffset = forwardNormalized * (relativeIndex * forwardSpacing);
        Vector3 lateralOffset = horizontalNormalized * (isLeft ? -horizontalOffset : horizontalOffset);

        return parent.position + baseOffset + lateralOffset;
    }

    private void RecalculateTargets()
    {
        Transform parent = spawnRoot != null ? spawnRoot : transform;

        for (int i = 0; i < activeSlots.Count; i++)
        {
            if (activeSlots[i].Tree == null)
            {
                continue;
            }

            activeSlots[i].TargetPosition = CalculatePosition(activeSlots[i].SegmentIndex, activeSlots[i].IsLeft);
            activeSlots[i].TargetRotation = parent.rotation;
        }
    }

    private void UpdateTreePositions()
    {
        if (activeSlots.Count == 0)
        {
            return;
        }

        float positionStep = repositionSpeed * Time.deltaTime;
        float rotationStep = Mathf.Clamp01(rotationLerpSpeed * Time.deltaTime);

        for (int i = 0; i < activeSlots.Count; i++)
        {
            GameObject tree = activeSlots[i].Tree;
            if (tree == null)
            {
                continue;
            }

            tree.transform.position = Vector3.MoveTowards(tree.transform.position, activeSlots[i].TargetPosition, positionStep);
            tree.transform.rotation = Quaternion.Slerp(tree.transform.rotation, activeSlots[i].TargetRotation, rotationStep);
        }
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

        return IsTreeInactive(left) || IsTreeInactive(right);
    }

    private static bool IsTreeInactive(GameObject tree)
    {
        return tree == null || !tree.activeInHierarchy;
    }

    private string ResolvePoolKey()
    {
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
        public TreeSlot(int segmentIndex, bool isLeft, GameObject tree, Vector3 targetPosition, Quaternion targetRotation)
        {
            SegmentIndex = segmentIndex;
            IsLeft = isLeft;
            Tree = tree;
            TargetPosition = targetPosition;
            TargetRotation = targetRotation;
        }

        public int SegmentIndex { get; }
        public bool IsLeft { get; }
        public GameObject Tree { get; }
        public Vector3 TargetPosition { get; set; }
        public Quaternion TargetRotation { get; set; }
    }
}
