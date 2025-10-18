using UnityEngine;

public class ChainSaw_Move : MonoBehaviour
{
    [Header("이동 목표 위치")]
    public Vector3 left  = new Vector3(-5f, -1f, 0f);
    public Vector3 right = new Vector3( 4f, -1f, 0f);

    [Header("이동 속도")]
    public float moveSpeed = 7f;

    [Header("공격 설정")]
    public int damagePerSecond = 1;
    private float damageTimer = 0f;

    private Vector3 originPos;
    private Tree touchingTree;

    void Start()
    {
        originPos = transform.position;
    }

    void Update()
    {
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

        Vector3 target = holding ? (goRight ? right : left) : originPos;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        if (touchingTree != null)
        {
            damageTimer += Time.deltaTime;
            if (damageTimer >= 1f)
            {
                touchingTree.TakeDamage(damagePerSecond);
                damageTimer = 0f;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Tree"))
        {
            touchingTree = other.GetComponent<Tree>();
            damageTimer = 0f;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Tree"))
        {
            if (touchingTree == other.GetComponent<Tree>())
                touchingTree = null;
            damageTimer = 0f;
        }
    }
}
