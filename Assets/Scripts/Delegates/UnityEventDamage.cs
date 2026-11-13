using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnityEventDamage : MonoBehaviour
{
    public void DisplayDamage(float damage)
    {
        Debug.Log("Player received " + damage + " damage!");
    }
}
