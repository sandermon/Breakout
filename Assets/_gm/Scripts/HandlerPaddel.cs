using UnityEngine;

public class HandlerPaddel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 1000f;
    private float move;
    private Rigidbody2D rb;
    private Vector2 firtpaddlePoint;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        firtpaddlePoint = rb.position;

    }

    // Update is called once per frame
    void Update()
    {
        move = Input.GetAxisRaw("Horizontal");


    }

    void FixedUpdate()
    {
        Vector2 target = rb.position + Vector2.right * move * speed * Time.fixedDeltaTime;
        rb.MovePosition(target);
    }

    public void ResetPaddle()
    {
        rb.position = firtpaddlePoint;
        
    }
}
