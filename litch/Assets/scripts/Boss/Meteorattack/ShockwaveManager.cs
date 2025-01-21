using UnityEngine;

public class ShockwaveManager : MonoBehaviour
{
    [SerializeField] private GameObject visibleShockwavePrefab;

    private GameObject player;
    private PlayerController playerController;
    private ParticleSystem shockwave;
    
    private int shockwaveDamage = 10;
    private bool playerHit = false;
    private float despawnTimer = 1.2f;

    void Awake() {
        GameObject visibleShockwaveObject = Instantiate(visibleShockwavePrefab, transform.position, transform.rotation);

        Destroy(visibleShockwaveObject, despawnTimer);
        Destroy(gameObject, despawnTimer);
    }

    void Start() {
        shockwave = GetComponent<ParticleSystem>();

        player = GameObject.FindGameObjectWithTag("Player");
        Collider playerCollider = player.GetComponent<Collider>();

        if (playerCollider != null)
        {
            shockwave.trigger.SetCollider(0, playerCollider);
        }

        playerController = player.GetComponent<PlayerController>();
    }

    void OnParticleTrigger() {
        if (playerHit) return;
        playerController.TakeDamage(shockwaveDamage);
        playerHit = true;
    }
}
