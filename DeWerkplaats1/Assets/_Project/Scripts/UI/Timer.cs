using UnityEngine;
using System.Collections;
using TMPro;

public class Timer : MonoBehaviour
{
    public float currentTime;
    public float maxTime;
    public bool started;
    public bool failed;
    public TMP_Text text;
    public GameManager gm;

    private void Start()
    {
        currentTime = maxTime;
        UpdateDisplay();
    }
    
    private void Update()
    {
        if(started == true)
        {
            currentTime -= Time.deltaTime;
            if(currentTime <= 0)
            {
                started = false;
                failed = true;
                gm.FailGame();
            }
        }
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        bool a = true;
        if (failed == false)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            if (seconds <= 9)
            {
                text.text = minutes + ":0" + seconds;
            }
            else 
            {
                text.text = minutes + ":" + seconds;
            }
        }
        else
        {
            if(a == true)
            {
                text.text = "!?:!?";
                StartCoroutine(Wait());
                a = false;
            }
            if(a == false)
            {
                text.text = "?!:?!";
                StartCoroutine(Wait());
                a = true;
            }
            
        }
    }


    [ContextMenu("Start Timer")]
    public void StartTimer()
    {
        currentTime = maxTime;
        started = true;
        failed = false;
    }

    [ContextMenu("Continue/Pause Timer")]
    public void PauseContinue()
    {
        started = !started;
    }
    IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.3f);
    }
}
