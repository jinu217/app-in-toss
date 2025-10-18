using UnityEngine;

public class Rock : InteractableObject
{
    [SerializeField]
    private float hardnessMultiplier = 2f;

    public void ApplyImpactDamage(float amount)
    {
        ApplyDamage(amount / Mathf.Max(0.01f, hardnessMultiplier));
    }
}
