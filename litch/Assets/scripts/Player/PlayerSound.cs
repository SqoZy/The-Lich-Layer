using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    [SerializeField] private AudioSource src; // This plays the sound
    [SerializeField] private AudioClip running;

    private void Start()
    {
        src.loop = true; 
    }

    public void PlayRunningSound()
    {
        if (!src.isPlaying)
        {
            src.clip = running;
            src.Play();
        }
    }

    public void StopRunningSound()
    {
        if (src.isPlaying)
        {
            src.Stop();
        }
    }
}
