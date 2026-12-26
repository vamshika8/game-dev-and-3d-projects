using UnityEngine;
using TMPro; // this is important for TMP

public class TimeLeft : MonoBehaviour
{
    public float timeRemaining = 30f;
    public TextMeshProUGUI timeText;
    public GameObject timeUpPanel;
    private bool isTimeRunning = true;

    void Start()
    {
        timeUpPanel.SetActive(false); // hide the panel at start
        UpdateTimeDisplay();
    }

    void Update()
    {
        if (isTimeRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimeDisplay();
            }
            else
            {
                timeRemaining = 0;
                isTimeRunning = false;
                TimeUp();
            }
        }
    }

    void UpdateTimeDisplay()
    {
        timeText.text = "Time Left: " + Mathf.CeilToInt(timeRemaining);
    }

    void TimeUp()
    {
        timeUpPanel.SetActive(true);
        Time.timeScale = 0f; // pause the game
    }
}
