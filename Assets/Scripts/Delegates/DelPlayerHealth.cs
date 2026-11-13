using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelPlayerHealth : MonoBehaviour
{
    public delegate void DamageDelegate(float damage);
    public DamageDelegate OnDamageTaken;

    // public event DamageDelegate OnDamageTakenEvent;

    //public delegate void DamageAction(float blank);
    public Action<float> DamageAction;

    // the last type within the <> is the output type
    //public delegate float DamageFunc(int blank, bool blank1, etc);
    public Func<int, bool, float, double,
        string, char, GameObject, float> DamageFunc;

    public float health = 100f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(10f);
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        Debug.Log("Current Health: " + health);

        OnDamageTaken?.Invoke(damage);
    }
}
