using UnityEngine;

public class ChainSaw_Move : MonoBehaviour
{
    [Header("위치")]
    public Vector3 left = new Vector3(-0.8f, -3f, 0f);
    public Vector3 right = new Vector3(1.2f, -3f, 0f);

    [Header("속도")]
    public float moveSpeed = 7f;

    private Vector3 originPos;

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
            Touch t = Input.GetTouch(0);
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

        Vector3 target = originPos;
        if (holding)
            target = goRight ? right : left;

        transform.position = Vector3.MoveTowards(
            transform.position, target, moveSpeed * Time.deltaTime
        );
    }
}
