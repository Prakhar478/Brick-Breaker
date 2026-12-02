using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public int powerType;
    public float fallSpeed = 3f;

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Paddle"))
        {
            Paddle paddle = collision.GetComponent<Paddle>();

            if (powerType == 1)
            {
                paddle.MultiBall();
            }
            else if (powerType == 2)
            {
                paddle.BigPaddle();
            }
            else if (powerType == 3)
            {
                paddle.ActivateMagnet();
            }
            else if (powerType == 4)
            {
                paddle.ActivateBottomBar();
            }

            Destroy(gameObject);
        }

        if (collision.CompareTag("DeathZone"))
        {
            Destroy(gameObject);
        }
    }
}