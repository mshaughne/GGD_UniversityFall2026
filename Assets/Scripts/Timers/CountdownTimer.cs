using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    bool isTimerRunning = true;
    [SerializeField] float timeRemaining = 10;
    [SerializeField] TextMeshProUGUI textField;

    // Update is called once per frame
    void Update()
    {
        if(isTimerRunning && timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            Debug.Log(FormatTime(timeRemaining));

            textField.text = FormatTime(timeRemaining);
        }
        else if (isTimerRunning && timeRemaining <= 0)
        {
            Debug.Log("Time is up");
            isTimerRunning = false;
        }
    }

    int TimeToMinutes(float time)
    {
        return Mathf.FloorToInt(time / 60);
    }

    int TimeToSeconds(float time)
    {
        return Mathf.FloorToInt(time % 60);
    }

    string FormatTime(float timeRemaining)
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
