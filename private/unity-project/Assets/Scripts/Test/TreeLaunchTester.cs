using UnityEngine;

/// <summary>
/// Utility component that can be hooked up to UI buttons to instantly fell the front trees for testing.
/// </summary>
public class TreeLaunchTester : MonoBehaviour
{
    [SerializeField]
    private TreeGenerator treeGenerator;

    [SerializeField]
    private float extraDamageMargin = 5f;

    /// <summary>
    /// Launches the left-side tree in the foremost segment if available.
    /// </summary>
    public void LaunchFrontLeft()
    {
        if (!TryLaunch(treeGenerator != null ? treeGenerator.CurrentLeft : null))
        {
            Debug.LogWarning("TreeLaunchTester: Left tree is unavailable.");
        }
    }

    /// <summary>
    /// Launches the right-side tree in the foremost segment if available.
    /// </summary>
    public void LaunchFrontRight()
    {
        if (!TryLaunch(treeGenerator != null ? treeGenerator.CurrentRight : null))
        {
            Debug.LogWarning("TreeLaunchTester: Right tree is unavailable.");
        }
    }

    /// <summary>
    /// Launches whichever side has a live tree in the foremost segment.
    /// </summary>
    public void LaunchFrontAny()
    {
        if (treeGenerator == null)
        {
            Debug.LogWarning("TreeLaunchTester: TreeGenerator reference is missing.");
            return;
        }

        if (TryLaunch(treeGenerator.CurrentLeft))
        {
            return;
        }

        if (TryLaunch(treeGenerator.CurrentRight))
        {
            return;
        }

        Debug.LogWarning("TreeLaunchTester: No front tree available to launch.");
    }

    private bool TryLaunch(GameObject treeObject)
    {
        if (treeObject == null)
        {
            return false;
        }

        if (!treeObject.TryGetComponent(out InteractableObject interactable))
        {
            return false;
        }

        if (!interactable.IsAlive)
        {
            return false;
        }

        float killDamage = Mathf.Max(interactable.MaxHealth + extraDamageMargin, 1f);
        interactable.ApplyDamage(killDamage);
        return true;
    }
}
