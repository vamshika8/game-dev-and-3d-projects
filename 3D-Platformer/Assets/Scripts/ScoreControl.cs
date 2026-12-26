using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // needed for checking scene name

public class ScoreControl : MonoBehaviour
{
    public static int totalScore = 0;  // Shared score value
    public TMP_Text scoreText;         // Drag UI text here in Inspector

    void Start()
    {
        // Reset score when the game scene starts
        if (SceneManager.GetActiveScene().name == "Gamescene")
        {
            totalScore = 0;
        }

        UpdateScoreText();
    }

    void Update()
    {
        UpdateScoreText();
    }

    public void UpdateScoreText()
    {
        scoreText.text = "SCORE: " + totalScore;
    }
}
