using UnityEngine;

class HealthPickup : MonoBehaviour {

    [SerializeField] private GameObject HealCirclePrefab;
    [SerializeField] private AudioClip healSound;
    
    private AudioSource audioSource;
    private HealthManager healthManager;
    private int healAmount = 20;

    void Start() {
        healthManager = FindObjectOfType<HealthManager>();
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Transform audioSourceTransform = player.transform.Find("PickupSounds");
        audioSource = audioSourceTransform.GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            if (healthManager != null) {
                healthManager.TakeDamage(true, -healAmount);
                audioSource.PlayOneShot(healSound);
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