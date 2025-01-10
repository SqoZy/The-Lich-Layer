using UnityEngine;

public class AmmoBox : MonoBehaviour
{
    [SerializeField] private int ammoAmount = 30; // Amount of ammo to add

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Check if the collider belongs to the player
        {
            Gun gun = other.GetComponentInChildren<Gun>(); // Get the Gun component from the player
            if (gun != null) // Check if the Gun component is found
            {
                gun.AddAmmo(ammoAmount); // Add ammo to the player's gun
                Destroy(gameObject); // Destroy the ammo box
            }
        }
    }
}
