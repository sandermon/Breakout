using NUnit.Framework.Internal;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Ball : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody2D rb;
    private Vector2 direction;
    public float speed = 400f;
    public GameObject outLine;
    // private Vector2 firtBallPoint;
    public Transform firtBallPoint;

    private bool isMoving = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        firtBallPoint.position = rb.position;
        
    }
    void Update()
    {
        if (!isMoving && Input.GetKeyDown(KeyCode.Space))
        {
            StartBall();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //reflection angle the ball
        if (collision.collider.GetComponent<HandlerPaddel>())
        {
            float impactArea = rb.position.x - collision.transform.position.x;

            BoxCollider2D padCol = collision.collider.GetComponent<BoxCollider2D>();
            float paddleWidth = padCol.bounds.size.x;
            float normalizedHit = impactArea / (paddleWidth / 2);


            float angle = Mathf.Clamp(normalizedHit, -1, 1);

            direction = new Vector2(angle, 1).normalized;
            rb.linearVelocity = direction * speed;

        }
        if (collision.collider.GetComponent<Brick>())
        {
            speed += 5f;
            speed = Mathf.Min(speed, 800f);

        }
    }


    //I could have left it out to follow the method, but to avoid complicating things, I did it right there.
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == outLine)
        {
            EventManager.OutBall?.Invoke(true);
        }

    }


    //Default vertical launch
    void StartBall()
    {
        direction = new Vector2(Mathf.Sin(0), Mathf.Cos(0)).normalized;
        rb.linearVelocity = direction * speed;
        isMoving = true;
    }

    public void ResettBall()
    {
        rb.position = firtBallPoint.position;
        rb.linearVelocity = new Vector2(0, 0);
        isMoving = false;

        
    }
}
