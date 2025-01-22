using UnityEngine;

class HealthPickup : MonoBehaviour {

    [SerializeField] private GameObject HealCirclePrefab;
    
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
                SpawnCircle();
            }
        }
    }

    private void SpawnCircle() {
        GameObject healingCircle = Instantiate(HealCirclePrefab, transform.position, Quaternion.identity);

        Destroy(healingCircle, 1f);
        Destroy(gameObject);
    }
}