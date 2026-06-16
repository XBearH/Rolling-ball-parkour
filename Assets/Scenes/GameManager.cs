using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject startMenu;
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private Transform player;

    private float score = 0f;
    private float highScore = 0f;
    private bool isGameStarted = false;
    private bool isGameOver = false;

    private void Awake()
    {
        // 单例模式初始化
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 检查关键引用是否为空
        if (startMenu == null) Debug.LogError("StartMenu未赋值！");
        if (gameOverMenu == null) Debug.LogError("GameOverMenu未赋值！");
        if (scoreText == null) Debug.LogError("ScoreText未赋值！");
        if (player == null) Debug.LogError("Player未赋值！");

        // 其他初始化代码...
    }

    private void Update()
    {
        if (isGameStarted && !isGameOver)
        {
            // 分数随玩家前进增加
            score = player.position.z;
            scoreText.text = "Score: " + score.ToString("0");
        }
    }

    public void StartGame()
    {
        startMenu.SetActive(false);
        isGameStarted = true;

        // 启用玩家控制
        player.GetComponent<PlayerController>().enabled = true;
    }

    public void GameOver()
    {
        isGameOver = true;
        gameOverMenu.SetActive(true);

        // 更新最高分
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetFloat("HighScore", highScore);
            highScoreText.text = "High Score: " + highScore.ToString("0");
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}