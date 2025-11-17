using UnityEngine;

[CreateAssetMenu(fileName = "BossTreeConfig", menuName = "ScriptableObjects/BossTreeConfig")]
public class BossTreeConfig : ScriptableObject
{
    [System.Serializable]
    public class BossEntry
    {
        [Header("Boss Status")]
        public float health = 200f;   // HP
        public int score = 5;         // 점수 보상
        public int gold = 5;          // 골드 보상

        [Header("Sprites")]
        public Sprite sprite;         // 기본 보스 스프라이트 (normal)
        public Sprite hitSprite;      // 타격 시 깜빡일 스프라이트
    }

    [Header("Boss List (총 5개)")]
    public BossEntry[] bosses = new BossEntry[5];
}
