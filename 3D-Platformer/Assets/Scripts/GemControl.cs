using UnityEngine;

public class GemControl : MonoBehaviour
{
    [SerializeField] int rotateSpeed = 2;
    [SerializeField] AudioSource gemCollect;
    [SerializeField] int gemScore = 100; // set in Inspector for red=100, blue=200, black=-100

    void Update()
    {
        // Rotate the gem for animation
        transform.Rotate(0, rotateSpeed, 0, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Update total score
            ScoreControl.totalScore += gemScore;

            // Prevent score from going negative
            if (ScoreControl.totalScore < 0)
                ScoreControl.totalScore = 0;

            // Debug info
            Debug.Log($"{gameObject.name} collected! New score = {ScoreControl.totalScore}");

            // Play collection sound
            if (gemCollect != null && gemCollect.clip != null)
                AudioSource.PlayClipAtPoint(gemCollect.clip, transform.position);

            // Destroy gem
            Destroy(gameObject);
        }
    }
}
