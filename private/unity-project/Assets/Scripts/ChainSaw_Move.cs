using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChainSaw_Move : MonoBehaviour
{
    [Header("이동 목표 위치")]
    public Vector3 left = new Vector3(-5f, -1f, 0f);
    public Vector3 right = new Vector3(4f, -1f, 0f);

    [Header("이동 속도")]
    public float moveSpeed = 7f;

    [Header("공격 설정")]
    public float damage = 25f;
    public float damageInterval = 0.5f;
    private float damageTimer = 0f;

    private Vector3 originPos;
    private readonly List<Tree_> contacts = new List<Tree_>();
    private Tree_ currentTarget = null;

    [Header("오버히트 설정")]
    public float overhit = 0f;
    public float overhitRate = 5f;
    public float maxOverhit = 20f;
    public float coolTime = 5f;
    private float coolTimer = 0f;
    private bool isOverhited = false;

    [Header("킥백 설정")]
    [Range(0f, 100f)]
    public float kickback = 100f;         // 💥 게임오버 발생 확률 (기본 100%)
    public float kickbackForce = 3f;      // 밀려나는 거리
    public float gameOverDelay = 1.5f;    // 게임오버까지 딜레이
    private bool isGameOver = false;

    void Start()
    {
        originPos = transform.position;
    }

    void Update()
    {
        if (isGameOver)
            return;

        if (isOverhited)
        {
            transform.position = Vector3.MoveTowards(transform.position, originPos, moveSpeed * Time.deltaTime);

            coolTimer += Time.deltaTime;
            if (coolTimer >= coolTime)
            {
                isOverhited = false;
                coolTimer = 0f;
                overhit = 0f;
                Debug.Log("다시 작동 시작");
            }
            return;
        }

        bool holding = false;
        bool goRight = false;

        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
            {
                holding = true;
                goRight = t.position.x >= Screen.width * 0.5f;
            }
        }
        else if (Input.GetMouseButton(0))
        {
            holding = true;
            goRight = Input.mousePosition.x >= Screen.width * 0.5f;
        }

        if (holding)
        {
            overhit += overhitRate * Time.deltaTime * 2f;
            overhit = Mathf.Min(overhit, maxOverhit);

            if (overhit >= maxOverhit)
            {
                isOverhited = true;
                Debug.Log("오버히트로 3초간 정지!");
                return;
            }
        }
        else
        {
            overhit -= overhitRate * Time.deltaTime * 1.5f;
            overhit = Mathf.Max(overhit, 0f);
        }

        Vector3 target = holding ? (goRight ? right : left) : originPos;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        CleanContacts();
        Tree_ nearest = GetNearestTree();
        if (nearest != currentTarget)
        {
            currentTarget = nearest;
            damageTimer = 0f;
        }

        if (currentTarget != null)
        {
            bool pulling = TreeGenerator.Instance != null && TreeGenerator.Instance.IsPulling;
            if (pulling)
            {
                damageTimer = 0f;
            }
            else
            {
                damageTimer += Time.deltaTime;
                if (damageTimer >= damageInterval)
                {
                    currentTarget.ApplyChainsawDamage(damage);
                    damageTimer = 0f;
                }
            }
        }
    }

    private System.Collections.IEnumerator DoKickbackAndGameOver(Vector3 direction)
    {
        isGameOver = true;

        float timer = 0f;
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + direction * kickbackForce;

        while (timer < 0.3f)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, timer / 0.3f);
            timer += Time.deltaTime;
            yield return null;
        }

        Debug.Log("GAME OVER");
        yield return new WaitForSeconds(gameOverDelay);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var tree = other.GetComponent<Tree_>();
        if (tree != null && !contacts.Contains(tree))
            contacts.Add(tree);

        if (other.CompareTag("Rock") && !isGameOver)
        {
            Debug.Log("Rock과 충돌");

            float roll = Random.Range(0f, 100f);

            if (roll <= kickback)
            {
                Debug.Log("킥백 발동");
                Vector3 kickDir = (transform.position - other.transform.position).normalized;
                StartCoroutine(DoKickbackAndGameOver(kickDir));
            }
            else
            {
                Debug.Log("킥백 회피 성공");
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var tree = other.GetComponent<Tree_>();
        if (tree != null)
        {
            contacts.Remove(tree);
            if (currentTarget == tree)
            {
                currentTarget = null;
                damageTimer = 0f;
            }
        }
    }

    void CleanContacts()
    {
        for (int i = contacts.Count - 1; i >= 0; i--)
        {
            if (contacts[i] == null || !contacts[i].gameObject.activeInHierarchy)
                contacts.RemoveAt(i);
        }
    }

    Tree_ GetNearestTree()
    {
        Tree_ best = null;
        float bestSqr = float.PositiveInfinity;
        Vector3 p = transform.position;

        foreach (var t in contacts)
        {
            if (t == null) continue;
            float d2 = (t.transform.position - p).sqrMagnitude;
            if (d2 < bestSqr)
            {
                bestSqr = d2;
                best = t;
            }
        }
        return best;
    }
}
