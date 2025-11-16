using UnityEngine;

public class BossTreeManager : Singleton<BossTreeManager>
{
    override protected bool useDontDestroyOnLoad
    {
        get { return false; }
    }

    [Header("Boss Config")]
    [SerializeField] private BossTreeConfig bossConfig;

    [Header("Boss Prefab")]
    [SerializeField] private BossTree bossTreePrefab;

    [Header("Spawn Rules")]
    [Tooltip("일반 트리를 몇 개 쓰러뜨렸을 때 보스를 소환할지")]
    [SerializeField] private int[] spawnThresholds = new int[] { 20, 50, 70, 100, 150 };

    [Tooltip("보스가 처음 등장할 때, 현재 맨 앞 줄에서 얼마나 뒤에 둘지 (0=맨앞 줄, 3=4행 밖에서 시작)")]
    [SerializeField] private int initialDepthFromFront = 4;

    private int normalTreeFelledCount = 0;
    private int spawnedBossCount = 0;

    private BossTree activeBoss = null;

    public bool HasActiveBoss => activeBoss != null && activeBoss.IsAlive;

    /// <summary>
    /// 일반 Tree_가 쓰러질 때마다 호출해줄 함수
    /// </summary>
    public void OnNormalTreeFelled()
    {
        normalTreeFelledCount++;

        if (spawnedBossCount >= spawnThresholds.Length)
            return;

        if (normalTreeFelledCount >= spawnThresholds[spawnedBossCount])
        {
            SpawnBoss(spawnedBossCount);
            spawnedBossCount++;
        }
    }

    /// <summary>
    /// BossTree가 쓰러질 때 알려주는 함수
    /// </summary>
    public void OnBossFelled(BossTree boss)
    {
        if (activeBoss == boss)
        {
            activeBoss = null;
        }
    }

    private void SpawnBoss(int bossIndex)
    {
        if (HasActiveBoss)
        {
            // 이미 보스가 있으면 새로 소환 안 함
            return;
        }

        if (bossTreePrefab == null)
        {
            Debug.LogError("[BossTreeManager] bossTreePrefab이 설정되어 있지 않습니다.");
            return;
        }

        if (TreeGenerator.Instance == null)
        {
            Debug.LogError("[BossTreeManager] TreeGenerator.Instance 가 없습니다.");
            return;
        }

        // 인스턴스 생성 (풀 대신 Instantiate 사용)
        BossTree bossInstance = Instantiate(bossTreePrefab);
        activeBoss = bossInstance;

        // Config에서 데이터 꺼내서 설정
        BossTreeConfig.BossEntry entry = null;
        if (bossConfig != null && bossConfig.bosses != null && bossIndex >= 0 && bossIndex < bossConfig.bosses.Length)
        {
            entry = bossConfig.bosses[bossIndex];
        }

        bossInstance.Configure(entry, bossIndex);

        // TreeGenerator에 등록해서 일반 트리와 동일한 이동/정렬/스케일 방식 공유
        TreeGenerator.Instance.RegisterExternalTree(bossInstance.gameObject, initialDepthFromFront);

        Debug.Log($"[BossTreeManager] Boss #{bossIndex + 1} 소환 (일반 트리 처치 수: {normalTreeFelledCount})");
    }
}
