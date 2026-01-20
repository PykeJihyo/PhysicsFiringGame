using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public int score;
    public TextMeshProUGUI scoreText;

    public void AddScore(float distance)
    {
        int points = Mathf.RoundToInt(distance * 10f);
        score += points;
        scoreText.text = "Score: " + score;
    }
}
