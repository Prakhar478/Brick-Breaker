using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int currentLevel = 1;
    public int lives = 3;

    public LevelGenerator levelGenerator;

    public GameObject levelCompletePanel;
    public GameObject gameOverPanel;

    private bool levelFinished = false;
    private bool gameOver = false;

    void Start()
    {
        currentLevel = PlayerPrefs.GetInt("SelectedLevel", 1);

        levelCompletePanel.SetActive(false);
        gameOverPanel.SetActive(false);

        levelGenerator.GenerateLevel(currentLevel);
    }

    void Update()
    {
        if (!levelFinished && !gameOver)
        {
            CheckLevelComplete();
        }
    }

    void CheckLevelComplete()
    {
        GameObject[] redBricks = GameObject.FindGameObjectsWithTag("Red");
        GameObject[] blueBricks = GameObject.FindGameObjectsWithTag("Blue");
        GameObject[] purpleBricks = GameObject.FindGameObjectsWithTag("Purple");

        int bricksLeft =
            redBricks.Length +
            blueBricks.Length +
            purpleBricks.Length;

        if (bricksLeft == 0)
        {
            WinLevel();
        }
    }

    void WinLevel()
    {
        levelFinished = true;

        StopAllBalls();

        levelCompletePanel.SetActive(true);
    }

    public void NextLevel()
    {
        if (currentLevel >= 50)
        {
            MainMenu();
            return;
        }

        currentLevel++;

        PlayerPrefs.SetInt("SelectedLevel", currentLevel);

        SceneManager.LoadScene("Game");
    }

    public void LoseLife(Ball lostBall)
    {
        if (gameOver || levelFinished)
        {
            return;
        }

        lives--;

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            lostBall.ResetBall();
        }
    }

    void GameOver()
    {
        gameOver = true;

        StopAllBalls();

        gameOverPanel.SetActive(true);
    }

    void StopAllBalls()
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");

        foreach (GameObject currentBall in balls)
        {
            Rigidbody2D ballRB = currentBall.GetComponent<Rigidbody2D>();

            if (ballRB != null)
            {
                ballRB.linearVelocity = Vector2.zero;
            }
        }
    }

    public void RetryLevel()
    {
        SceneManager.LoadScene("Game");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public bool IsGameOver()
    {
        return gameOver;
    }
}