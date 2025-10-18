using UnityEngine;

public class Tree : MonoBehaviour
{
    [Header("Tree Settings")]
    public int hp = 10;

    public void TakeDamage(int amount)
    {
        hp -= amount;
        Debug.Log($"Tree HP: {hp}");

        if (hp <= 0)
        {
            Destroy(gameObject);
        }
    }
}
