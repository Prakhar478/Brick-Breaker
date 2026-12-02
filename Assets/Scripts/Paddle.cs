using UnityEngine;
using System.Collections;

public class Paddle : MonoBehaviour
{
    public float speed = 8f;

    public GameObject ballPrefab;
    public GameObject bottomBarrier;

    private Rigidbody2D rb;
    private float move;

    private Vector3 normalScale;
    private bool magnetActive = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        normalScale = transform.localScale;

        bottomBarrier.SetActive(false);
    }

    void Update()
    {
        move = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(move * speed, 0);
    }

    public void BigPaddle()
    {
        StopCoroutine("BigPaddleTimer");
        StartCoroutine("BigPaddleTimer");
    }

    IEnumerator BigPaddleTimer()
    {
        transform.localScale = new Vector3(
            normalScale.x * 1.5f,
            normalScale.y,
            normalScale.z
        );

        yield return new WaitForSeconds(10f);

        transform.localScale = normalScale;
    }

    public void MultiBall()
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");

        foreach (GameObject currentBall in balls)
        {
            GameObject newBall = Instantiate(
                ballPrefab,
                currentBall.transform.position,
                Quaternion.identity
            );

            Ball ballScript = newBall.GetComponent<Ball>();

            float randomX = Random.Range(-1f, 1f);

            ballScript.MakeExtraBall(
                new Vector2(randomX, 1f)
            );
        }
    }

    public void ActivateMagnet()
    {
        StopCoroutine("MagnetTimer");
        StartCoroutine("MagnetTimer");
    }

    IEnumerator MagnetTimer()
    {
        magnetActive = true;

        yield return new WaitForSeconds(10f);

        magnetActive = false;
    }

    public bool IsMagnetActive()
    {
        return magnetActive;
    }

    public void ActivateBottomBar()
    {
        StopCoroutine("BottomBarTimer");
        StartCoroutine("BottomBarTimer");
    }

    IEnumerator BottomBarTimer()
    {
        bottomBarrier.SetActive(true);

        yield return new WaitForSeconds(10f);

        bottomBarrier.SetActive(false);
    }
}