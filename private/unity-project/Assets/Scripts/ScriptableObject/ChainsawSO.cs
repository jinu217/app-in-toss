using UnityEngine;

[CreateAssetMenu(fileName = "NewChainsaw", menuName = "ScriptableObjects/Chainsaw")]
public class ChainsawSO : ScriptableObject
{
    public int grade;
    public float damageBonus;
    public float overhitBonus;
    public float kickbackBonus;
    public int goldBonus;
}

