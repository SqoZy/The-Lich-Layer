
using UnityEngine;

[CreateAssetMenu(fileName = "New Gun", menuName = "Weapon/Gun")] // Create a new gun in the weapon menu
public class GunData : ScriptableObject
{
    [Header("Info")]
    public new string name; // The name of the gun
    [Header("Shooting")]
    public float damage; // The damage that the gun does
    public float maxDistance; // The maximum distance that the gun can shoot
    public float fireRate; // The fire rate of the gun
    public float drawTime; // The time it takes to draw the gun
    public bool semiAutomatic;
    [Header("Reloading")]
    public int currentAmmo; // The current ammo in the gun
    public int magSize; // The magazine size of the gun
    public int totalAmmo; // The total ammo that the player has
    public int startingAmmo; // The starting ammo of the gun
    public float reloadTime; // The reload time of the gun
    [HideInInspector]
    public bool reloading; // Is the gun currently reloading
}
