using UnityEngine;

public class GunSound : MonoBehaviour
{
    [SerializeField] private AudioSource src; // This plays the sound
    [SerializeField] private AudioClip shot;
    [SerializeField] private AudioClip emptyMag;
    [SerializeField] private AudioClip reload;

    public void PlayShotSound()
    {
        src.PlayOneShot(shot); // Play the shot sound without cutting off previous sounds
    }

    public void PlayReloadSound()
    {
        src.clip = reload;
        src.Play();
    }

    public void PlayEmptyMagSound()
    {
        src.clip = emptyMag;
        src.Play();
    }

}
