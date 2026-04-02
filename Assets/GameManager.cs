using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Win Settings")]
    [SerializeField] private int winScore = 10;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI gameOverText;

    [Header("Ball")]
    [SerializeField] private Rigidbody2D ballRb;
    [SerializeField] private Transform ballTransform;
    [SerializeField] private float launchForce = 8f;

    private int player1Score = 0;
    private int player2Score = 0;

    private Vector3 ballStartPos;
    private bool gameEnded = false;
    private bool resettingBall = false;

    

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ballStartPos = ballTransform.position;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateScoreUI();
        LaunchBall();
    }

   

    public void Player1Scored()
    {
        if (gameEnded || resettingBall) return;

        player1Score++;
        UpdateScoreUI();

        if (player1Score >= winScore)
        {
            EndGame("PLAYER 1 WINS!");
            return;
        }

        ResetBall();
    }

    public void Player2Scored()
    {
        if (gameEnded || resettingBall) return;

        player2Score++;
        UpdateScoreUI();

        if (player2Score >= winScore)
        {
            EndGame("PLAYER 2 WINS!");
            return;
        }

        ResetBall();
    }

    

    private void ResetBall()
    {
        resettingBall = true;

        
        ballRb.linearVelocity = Vector2.zero;

        
        ballTransform.position = ballStartPos;

        
        Invoke(nameof(LaunchBall), 1f);
    }

    private void LaunchBall()
    {
        if (gameEnded) return;

        resettingBall = false;

        Vector2 direction = new Vector2(
            Random.value > 0.5f ? 1 : -1,
            Random.Range(-1f, 1f)
        ).normalized;

        ballRb.linearVelocity = direction * launchForce;
    }

    

    private void EndGame(string message)
    {
        gameEnded = true;

        // Stop ball completely
        ballRb.linearVelocity = Vector2.zero;
        ballRb.simulated = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (gameOverText != null)
            gameOverText.text = message;
    }

    

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = player1Score + " : " + player2Score;
    }

    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ExitToMenu();
        }
    }

    private void ExitToMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}