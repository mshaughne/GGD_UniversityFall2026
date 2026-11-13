using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SimpleUnityEvent : MonoBehaviour
{
    public UnityEvent OnButtonPressed;

    public UnityEvent<float> OnDamageTaken;

    public float health = 100;

    private void Start()
    {
        //OnDamageTaken.AddListener(PrintText);

        //OnDamageTaken.RemoveListener(PrintText);

        //OnDamageTaken.RemoveAllListeners();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            //OnButtonPressed?.Invoke();
            TakeDamage(10);
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        OnDamageTaken?.Invoke(damage);
    }

    public void PrintText(float number)
    {
        Debug.Log("Hello " + number);
    }
}
