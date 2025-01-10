using UnityEngine;

public class OrbController : MonoBehaviour
{
    private Rigidbody rb;
    private MobSpawner mobSpawner;
    private readonly float speed = 20f;
    private Vector3 moveDirection;
    private int mobType = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mobSpawner = GameObject.Find("MobSpawner").GetComponent<MobSpawner>();
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        moveDirection = (player.transform.position - transform.position).normalized;
    }

    void Update()
    {
        rb.velocity = moveDirection * speed;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Boss") || collision.collider.CompareTag("Barrier") || collision.collider.CompareTag("Meteor")) return;

        if (collision.collider.CompareTag("Ground") || collision.collider.CompareTag("Pillar"))
        {
            mobSpawner.SpawnMob(transform.position, mobType);
        }
        Destroy(gameObject);
    }
}
