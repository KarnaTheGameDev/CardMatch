using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject endPanel;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI movesText;

    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI finalMovesText;

    private DifficultyType selectedDifficulty = DifficultyType.Easy;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ShowStart();
    }

    public void ShowStart()
    {
        startPanel.SetActive(true);
        gamePanel.SetActive(false);
        endPanel.SetActive(false);
    }

    public void ShowGame()
    {
        startPanel.SetActive(false);
        gamePanel.SetActive(true);
        endPanel.SetActive(false);
        UpdateScore(0);
        UpdateMoves(0);
    }

    public void ShowEnd(int finalScore, int finalMoves)
    {
        startPanel.SetActive(false);
        gamePanel.SetActive(false);
        endPanel.SetActive(true);

        finalScoreText.text = "Final Score: " + finalScore;
        finalMovesText.text = "Moves: " + finalMoves;
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }

    public void UpdateMoves(int moves)
    {
        movesText.text = "Moves: " + moves;
    }

    public void SelectEasy()
    {
        selectedDifficulty = DifficultyType.Easy;
        OnStartButton();
    }

    public void SelectMedium()
    {
        selectedDifficulty = DifficultyType.Medium;
        OnStartButton();
    }

    public void SelectHard()
    {
        selectedDifficulty = DifficultyType.Hard;
        OnStartButton();
    }

    public void OnStartButton()
    {
        GameController.Instance.StartGameFlow(selectedDifficulty);
    }

    public void OnRestartButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
