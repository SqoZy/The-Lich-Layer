using UnityEngine;

class HealthPickup : MonoBehaviour {
    
    private HealthManager healthManager;
    private int healAmount = 20;

    void Start() {
        healthManager = FindObjectOfType<HealthManager>();
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            if (healthManager != null) {
                Debug.Log("Healing player for " + healAmount + " health");
                healthManager.TakeDamage(true, -healAmount);
                Destroy(gameObject);
            }
        }
    }
}