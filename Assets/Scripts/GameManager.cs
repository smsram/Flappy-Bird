using UnityEngine;
using TMPro; // Needed for TextMeshPro
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI References")]
    public TextMeshProUGUI scoreText;      // The big number at the top
    public TextMeshProUGUI highScoreText;  // The 'Best' on start screen
    public TextMeshProUGUI finalScoreText; // The result on Game Over

    [Header("Screens")]
    public GameObject startScreen;
    public GameObject gameOverScreen;

    private int score = 0;

    private void Awake()
    {
        // Singleton Setup
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        Time.timeScale = 0; // Pause game
        
        // Show Start Screen, Hide Game Over
        startScreen.SetActive(true);
        gameOverScreen.SetActive(false);
        scoreText.gameObject.SetActive(false); // Hide live score at start

        // Load High Score
        int bestScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "Best: " + bestScore.ToString();
    }

    public void StartGame()
    {
        score = 0;
        scoreText.text = "0";
        scoreText.gameObject.SetActive(true); // Show live score
        startScreen.SetActive(false);
        Time.timeScale = 1; // Unpause
    }

    public void AddScore()
    {
        score++;
        scoreText.text = score.ToString();
        // Optional: Play sound here
    }

    public void GameOver()
    {
        Time.timeScale = 0;
        gameOverScreen.SetActive(true);
        scoreText.gameObject.SetActive(false); // Hide live score

        // Check High Score
        int currentBest = PlayerPrefs.GetInt("HighScore", 0);
        if (score > currentBest)
        {
            PlayerPrefs.SetInt("HighScore", score);
        }

        finalScoreText.text = "Score: " + score.ToString();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Update()
    {
        // Restart logic
        if (gameOverScreen.activeSelf)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                RestartGame();
            }
        }
    }
}