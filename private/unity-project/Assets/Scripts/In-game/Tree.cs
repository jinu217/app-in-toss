using UnityEngine;

public class Tree : InteractableObject
{
    [SerializeField]
    private float chainsawDamageMultiplier = 1f;

    public void ApplyChainsawDamage(float amount)
    {
        ApplyDamage(amount * Mathf.Max(0.01f, chainsawDamageMultiplier));
    }

}
