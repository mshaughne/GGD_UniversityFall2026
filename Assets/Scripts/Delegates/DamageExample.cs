using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageExample : MonoBehaviour
{
    public delegate void DamageDelegate(float damage);

    DamageDelegate damageAction;

    private void Start()
    {
        damageAction += DisplayDamage;
        damageAction += PlayDamageEffect;

        damageAction?.Invoke(25);
    }

    void PlayDamageEffect(float damage)
    {
        Debug.Log("Playing damage effect for " + damage + " damage");
    }

    void DisplayDamage(float damage)
    {
        Debug.Log("Damage taken: " + damage);
    }
}
