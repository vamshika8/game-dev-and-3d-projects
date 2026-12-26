using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Loads the Game Scene (Build Index 2)
    public void LoadGameScene()
    {
        SceneManager.LoadScene(1);
        // or SceneManager.LoadScene("GAMESCENE");
    }

    // Loads the Help Scene (Build Index 1)
    public void LoadHelpScene()
    {
        SceneManager.LoadScene(2);
        // or SceneManager.LoadScene("HelpPage");
    }

    // Loads the Main Menu Scene (Build Index 0)
    public void LoadMainMenu()
    {
        SceneManager.LoadScene(0);
        // or SceneManager.LoadScene("MainMenu");
    }

    // Quits the game (for standalone builds)
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Closed!");
    }
}
