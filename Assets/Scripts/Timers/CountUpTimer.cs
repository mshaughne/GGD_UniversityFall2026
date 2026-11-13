using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CountUpTimer : MonoBehaviour
{
    bool isTimerRunning = true;
    [SerializeField] float timeElapsed = 0;
    [SerializeField] TextMeshProUGUI textField;

    // Update is called once per frame
    void Update()
    {
        if (isTimerRunning)
        {
            timeElapsed += Time.deltaTime;
            Debug.Log(FormatTime(timeElapsed));

            textField.text = FormatTime(timeElapsed);
        }
    }
    
    string FormatTime(float timeRemaining)
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
