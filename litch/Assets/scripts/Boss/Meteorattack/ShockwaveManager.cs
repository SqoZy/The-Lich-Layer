using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShockwaveManager : MonoBehaviour
{
    private GameObject player;
    private PlayerController playerController;
    private ParticleSystem shockwave;
    private int shockwaveDamage = 10;
    private bool playerHit = false;

    void Start()
    {
        shockwave = GetComponent<ParticleSystem>();

        player = GameObject.FindGameObjectWithTag("Player");
        Collider playerCollider = player.GetComponent<Collider>();

        if (playerCollider != null)
        {
            shockwave.trigger.SetCollider(0, playerCollider);
        }

        playerController = player.GetComponent<PlayerController>();
    }

    void OnParticleTrigger() {
        if (playerHit) return;
        playerController.TakeDamage(shockwaveDamage);
        playerHit = true;
    }
}
