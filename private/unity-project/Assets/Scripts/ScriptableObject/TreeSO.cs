using UnityEngine;

[CreateAssetMenu(fileName = "NewTree", menuName = "ScriptableObjects/Tree")]
public class TreeSO : ScriptableObject
{
    public float health;
    public int grade;
    public int gold;
    public int score;  
    public Sprite treeSprite;
}

