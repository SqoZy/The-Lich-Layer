using UnityEngine;

public class GunSound : MonoBehaviour
{
    [SerializeField] private AudioSource src; // The PlayerSound component
    [SerializeField] private AudioClip shot; // The sound that plays when the gun is shot

    public void PlayShotSound() // Method for playing the shot sound
    {
        src.clip = shot; // Set the clip of the audio source to the shot sound
        src.Play(); // Play the audio source
    }
}