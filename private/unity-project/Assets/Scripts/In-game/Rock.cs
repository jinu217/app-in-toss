using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class RockDebris : MonoBehaviour
{
    [Header("Debris FX (Rock hit)")]
    [SerializeField] private GameObject debrisPrefab;
    [SerializeField] private float debrisLifetime = 0.75f;
    [SerializeField] private float moveUpSpeed = 0.1f;
    [SerializeField] private Vector3 debrisOffset = Vector3.zero;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsChainsaw(other)) return;
        SpawnDebris();
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (!IsChainsaw(col.collider)) return;
        SpawnDebris();
    }

    private bool IsChainsaw(Collider2D col)
    {
        return col.GetComponentInParent<ChainSaw_Move>() != null;
    }

    private void SpawnDebris()
    {
        if (debrisPrefab == null) return;

        GameObject debris = Instantiate(debrisPrefab, transform.position + debrisOffset, Quaternion.identity);

        StartCoroutine(MoveUpAndDestroy(debris));
    }

    private IEnumerator MoveUpAndDestroy(GameObject debris)
    {
        float elapsed = 0f;
        Vector3 startPos = debris.transform.position;

        while (elapsed < debrisLifetime)
        {
            debris.transform.position = startPos + Vector3.up * (moveUpSpeed * elapsed);
            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(debris);
    }
}
