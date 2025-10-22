using UnityEngine;

public class LogoMoving : MonoBehaviour
{
    [Header("Oscillation")]
    public float amplitude = 0.5f; // how far up/down
    public float speed = 1f; // oscillation speed

    private Vector3 startPos;
    private float timeElapsed = 0f;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        timeElapsed += Time.deltaTime * speed;
        float y = Mathf.Sin(timeElapsed) * amplitude;
        transform.localPosition = startPos + new Vector3(0f, y, 0f);
        //Debug.Log(transform.localPosition);
    }

}
