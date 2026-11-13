using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageAudio : MonoBehaviour
{
    public DelPlayerHealth player;

    private void OnEnable()
    {
        player.OnDamageTaken += PlayDamageSound;

        //player.OnDamageTaken?.Invoke(25);
        //player.OnDamageTakenEvent?.Invoke(25);
    }

    private void OnDisable()
    {
        player.OnDamageTaken -= PlayDamageSound;
    }

    void PlayDamageSound(float damage)
    {
        Debug.Log("Play damage sound");
    }
}
