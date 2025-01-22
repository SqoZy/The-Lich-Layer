using UnityEngine;

class PickupController : MonoBehaviour {

    public enum PickupType {
        Health,
        Ammo
    }

    [SerializeField] private GameObject HealthPickupPrefab;
    [SerializeField] private GameObject AmmoBoxPrefab;

    private float randomOffset = 4f;
    private float heightOffset = 0.12f;

    public void SpawnPickup(Vector3 baseLocation, PickupType type) {
        GameObject pickupPrefab = null;
        switch (type) {
            case PickupType.Health:
                pickupPrefab = HealthPickupPrefab;
                break;
            case PickupType.Ammo:
                pickupPrefab = AmmoBoxPrefab;
                break;
        }

        if (pickupPrefab != null) {
            Vector3 spawnLocation = new Vector3(baseLocation.x + Random.Range(-randomOffset, randomOffset), baseLocation.y + heightOffset, baseLocation.z + Random.Range(-randomOffset, randomOffset));    
            Instantiate(pickupPrefab, spawnLocation, Quaternion.identity);
        }
    }
}