using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerFall : MonoBehaviour
{
    public GameObject gameOverPanel;
    public float fallThreshold = -10f;

    void Update()
    {
        // Check if player fell below the threshold
        if (transform.position.y < fallThreshold)
        {
            ShowGameOver();
        }
    }

    void ShowGameOver()
    {
        // Show panel & pause game
        if (!gameOverPanel.activeSelf)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f; // Pause game
        }
    }

    public void RestartGame()
    {
        // ✅ Unpause before reloading
        Time.timeScale = 1f;

        // ✅ Reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        // Optional main menu
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
