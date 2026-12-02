using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 6f;

    private Rigidbody2D rb;
    private Transform paddle;
    private GameManager gameManager;

    private bool attachedToPaddle = true;
    private bool ballLost = false;

    private float stickOffsetX = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        paddle = GameObject.FindGameObjectWithTag("Paddle").transform;
        gameManager = FindAnyObjectByType<GameManager>();
    }

    void Update()
    {
        if (attachedToPaddle)
        {
            transform.position = new Vector2(
                paddle.position.x + stickOffsetX,
                paddle.position.y + 0.6f
            );

            if (Input.GetKeyDown(KeyCode.Space))
            {
                LaunchBall();
            }
        }
    }

    void FixedUpdate()
    {
        if (!attachedToPaddle && rb.linearVelocity != Vector2.zero)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }

    void LaunchBall()
    {
        attachedToPaddle = false;

        Vector2 direction = new Vector2(stickOffsetX, 1f);

        if (stickOffsetX == 0)
        {
            direction = new Vector2(1f, 1f);
        }

        rb.linearVelocity = direction.normalized * speed;

        stickOffsetX = 0f;
    }

    public void ResetBall()
    {
        ballLost = false;
        attachedToPaddle = true;
        stickOffsetX = 0f;

        rb.linearVelocity = Vector2.zero;

        transform.position = new Vector2(
            paddle.position.x,
            paddle.position.y + 0.6f
        );
    }

    public void StopBall()
    {
        attachedToPaddle = true;
        rb.linearVelocity = Vector2.zero;
    }

    public void MakeExtraBall(Vector2 direction)
    {
        attachedToPaddle = false;
        rb.linearVelocity = direction.normalized * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            Paddle paddleScript = collision.gameObject.GetComponent<Paddle>();

            if (paddleScript.IsMagnetActive())
            {
                StickToPaddle();
            }
            else
            {
                BounceFromPaddle(collision);
            }
        }
    }

    void BounceFromPaddle(Collision2D collision)
    {
        float paddleX = collision.transform.position.x;
        float ballX = transform.position.x;

        float difference = ballX - paddleX;

        Vector2 direction = new Vector2(difference, 1f);

        rb.linearVelocity = direction.normalized * speed;
    }

    void StickToPaddle()
    {
        attachedToPaddle = true;
        rb.linearVelocity = Vector2.zero;

        stickOffsetX = transform.position.x - paddle.position.x;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("DeathZone") && !ballLost)
        {
            ballLost = true;
            BallLost();
        }
    }

    void BallLost()
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");

        if (balls.Length > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            gameManager.LoseLife(this);
        }
    }
}