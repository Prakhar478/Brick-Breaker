using UnityEngine;

public class Brick : MonoBehaviour
{
    public int health;

    private PowerUpManager powerUpManager;

    void Awake()
    {
        powerUpManager = FindAnyObjectByType<PowerUpManager>();

        if (CompareTag("Red"))
        {
            health = 1;
        }
        else if (CompareTag("Blue"))
        {
            health = 2;
        }
        else if (CompareTag("Purple"))
        {
            health = 3;
        }
        else if (CompareTag("Grey"))
        {
            health = 999;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            if (CompareTag("Grey"))
            {
                return;
            }

            health--;

            if (health <= 0)
            {
                powerUpManager.DropPowerUp(transform.position);

                Destroy(gameObject);
            }
        }
    }
}