using UnityEngine;

public class AmmoBox : MonoBehaviour
{
    [SerializeField] private GameObject ammoEffectPrefab;
    [SerializeField] private AudioClip ammoSound;

    private int ammoAmount = 30; // Amount of ammo to add
    private AudioSource audioSource;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player"); // Find the player
        Transform audioSourceTransform = player.transform.Find("PickupSounds"); // Find the audio source
        audioSource = audioSourceTransform.GetComponent<AudioSource>(); // Get the audio source component
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Check if the collider belongs to the player
        {
            Gun gun = other.GetComponentInChildren<Gun>(); // Get the Gun component from the player
            if (gun != null) // Check if the Gun component is found
            {
                gun.AddAmmo(ammoAmount); // Add ammo to the player's gun
                audioSource.PlayOneShot(ammoSound); // Play the ammo sound
                SpawnEffect();
            }
        }
    }

    private void SpawnEffect() {
        GameObject effect = Instantiate(ammoEffectPrefab, transform.position, Quaternion.identity);

        Destroy(effect, 0.25f);
        Destroy(gameObject);
    }
}
