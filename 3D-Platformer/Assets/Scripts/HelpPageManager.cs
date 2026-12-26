using UnityEngine;
using UnityEngine.SceneManagement;

public class HelpPageManager : MonoBehaviour
{
    public void BackToMainMenu()
    {
        Debug.Log("Back button pressed! Trying to load MainMenu...");
        SceneManager.LoadScene("MainMenu"); // Use name, not index
    }
}
