using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeUpManager : MonoBehaviour
{
    public void RestartGame()
    {
        // Resume time (important, otherwise everything stays frozen)
        Time.timeScale = 1f;

        // Reload your active scene (so everything restarts cleanly)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // use your exact main menu scene name
    }
}
