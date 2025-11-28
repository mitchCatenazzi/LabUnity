using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private int score;

    [SerializeField] private GameObject destroy;

    void Start()
    {
        score = PlayerPrefs.GetInt("PlayerScore", 0);
        UpdateScoreText();
    }

    public void AddScore()
    {
        score += 1;

        PlayerPrefs.SetInt("PlayerScore", score);
        PlayerPrefs.Save();

        UpdateScoreText();

        Destroy(destroy);
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}