using UnityEngine;

public class LevelFinish : MonoBehaviour
{
    [SerializeField] private AudioSource finishSound;   // Drag Audio Source here
    [SerializeField] private GameObject gameOverPanel;  // Drag GameOverPanel here
    private bool finished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !finished)
        {
            finished = true;

            // Play finish sound
            if (finishSound != null)
            {
                finishSound.Play();
            }
            else
            {
                Debug.LogWarning("Finish sound is not assigned!");
            }

            // Show GameOver panel after 1.5 seconds (so sound can play)
            if (gameOverPanel != null)
            {
                Invoke(nameof(ShowGameOverPanel), 1.5f);
            }
            else
            {
                Debug.LogWarning("GameOverPanel not assigned!");
            }

            // Optional: stop player movement
            var playerControls = other.GetComponent<PlayerControls>();
            if (playerControls != null)
                playerControls.enabled = false;
        }
    }

    private void ShowGameOverPanel()
    {
        gameOverPanel.SetActive(true);
    }
}
