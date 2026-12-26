using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public GameOverManager gameOverManager;
    public float fallLimitY = -5f;

    void Update()
    {
        // Detect if player falls off the platform
        if (transform.position.y < fallLimitY)
        {
            gameOverManager.ShowGameOver();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // Detect collision with obstacles
        if (collision.collider.CompareTag("Obstacle"))
        {
            gameOverManager.ShowGameOver();
        }
    }
}
