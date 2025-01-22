using UnityEngine;

public class MeteorController : MonoBehaviour
{
    [SerializeField] private GameObject hitWarningPrefab;
    [SerializeField] private GameObject shockwavePrefab;
    [SerializeField] private AudioClip meteorSound;

    private Transform playerTransform;
    private Rigidbody rb;
    private Vector3 spawnLocation;
    private GameObject hitWarning;
    private CameraShake cameraShake;
    private AudioSource audioSource;
    private float arcHeight = 5f;
    private float floorheight = 11.45f;
    private float circleOffset = 1f;
    private bool destroyed = false;

    void Start()
    {
        spawnLocation = new Vector3(transform.position.x, transform.position.y - circleOffset, transform.position.z);
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        audioSource = playerTransform.Find("AudioSource").GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
        cameraShake = FindObjectOfType<CameraShake>();

        CalculateThrow();
    }

    void CalculateThrow()
    {
        Vector3 targetPosition = playerTransform.position;

        Vector3 arcVelocity = CalculateArcVelocity(targetPosition, arcHeight);
        rb.velocity = arcVelocity;

        Vector3 hitWarningPosition = new Vector3(targetPosition.x, floorheight, targetPosition.z);
        hitWarning = Instantiate(hitWarningPrefab, hitWarningPosition, Quaternion.identity);
    }

    Vector3 CalculateArcVelocity(Vector3 target, float height)
    {
        float gravity = Physics.gravity.y; //Get gravity value.

        float displacementY = target.y - spawnLocation.y; //Calculate vertical distance between spawn and target locations.
        Vector3 displacementXZ = new Vector3(target.x - spawnLocation.x, 0, target.z - spawnLocation.z); //Calculate horizontal distance between spawn and target locations.

        float time = Mathf.Sqrt(-2 * height / gravity) + Mathf.Sqrt(2 * (displacementY - height) / gravity); //Calculate time to reach target.
        Vector3 velocityY = Vector3.up * Mathf.Sqrt(-2 * gravity * height); //Calculate vertical velocity to reach correct height.
        Vector3 velocityXZ = displacementXZ / time; //Calculate horizontal velocity to reach target.

        return velocityXZ + velocityY * -Mathf.Sign(gravity); //Combine horizontal and vertical velocities.
    }

    void OnCollisionEnter(Collision collision)
    {
        if (destroyed) return;
        if (collision.collider.CompareTag("Orb")) return;

        cameraShake.ShakeScreen();
        if (collision.collider.CompareTag("Ground"))
        {
            Vector3 shockwavePosition = new Vector3(transform.position.x, floorheight, transform.position.z);
            Instantiate(shockwavePrefab, shockwavePosition, shockwavePrefab.transform.rotation);
            destroyed = true;
        }
        else if (collision.collider.CompareTag("Player")) collision.collider.GetComponent<PlayerController>().TakeDamage(999);
        else if (collision.collider.CompareTag("Pillar")) collision.collider.GetComponent<PillarController>().DestroyPillar();

        DestroyMeteor();
    }

    private void DestroyMeteor()
    {
        audioSource.PlayOneShot(meteorSound);

        Destroy(hitWarning);
        Destroy(gameObject);
    }
}
