using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public ScoreManager scoreManager;
    public TextMeshProUGUI highScoreText;
    public float roundTime = 30f;

    private float timer;

    void Start()
    {
        timer = roundTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            EndRound();
        }
    }

    void EndRound()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (scoreManager.score > highScore)
        {
            highScore = scoreManager.score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        highScoreText.text = "High Score: " + highScore;
        Time.timeScale = 0f;
    }
}