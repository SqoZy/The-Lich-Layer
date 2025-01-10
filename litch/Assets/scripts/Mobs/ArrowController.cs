using UnityEngine;

public class ArrowController : MonoBehaviour
{
    private Rigidbody rb;
    private GameObject player;
    private readonly float speed = 50.0f;
    private readonly float damage = 10;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        player = GameObject.FindGameObjectWithTag("Player");
        SetDirection();
    }

    private void SetDirection()
    {
        Vector3 direction = (player.transform.position - transform.position).normalized;
        rb.velocity = direction * speed;

        transform.rotation = Quaternion.LookRotation(direction);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) other.GetComponent<PlayerController>().TakeDamage(damage);
        Destroy(gameObject);
    }
}
