using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float currentTime;
    public float maxTime;
    public bool started;
    public TMP_Text text;

    private void Start()
    {
        currentTime = maxTime;
        UpdateDisplay();
    }
    
    private void Update()
    {
        if (started)
        {
            currentTime -= Time.deltaTime;
            UpdateDisplay();
            if (currentTime <= 0)
            {
                TimeUp();
                started = false;
            }
        }
    }

    void UpdateDisplay()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        if (seconds <= 9)
        {
            text.text = minutes + ": 0" + seconds;
        }
        text.text = minutes + ":" + seconds;
    }

    private void TimeUp()
    {
        // whatever needs to be put here to make the game end and a retry pop-up comes.
    }

    [ContextMenu("Start Timer")]
    public void StartTimer()
    {
        currentTime = maxTime;
        started = true;
    }

    [ContextMenu("Continue/Pause Timer")]
    public void PauseContinue()
    {
        started = !started;
    }
}
