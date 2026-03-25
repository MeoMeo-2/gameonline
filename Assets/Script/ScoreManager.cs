using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public TextMeshProUGUI scoreText;
    [SerializeField] private int enemyKillScore = 10;

    private int score;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        LoadScore();
        UpdateUI();
    }

    public void AddScore()
    {
        AddScore(enemyKillScore);
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
        SaveScore();
    }

    public void SaveScore()
    {
        PlayerPrefs.SetInt("Score", score);
        PlayerPrefs.Save();
        Debug.Log("Score Saved: " + score);
    }

    public void LoadScore()
    {
        score = PlayerPrefs.GetInt("Score", 0);
    }

    public void ResetScore()
    {
        score = 0;
        PlayerPrefs.DeleteKey("Score");
        UpdateUI();
        Debug.Log("Score Reset");
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
}
