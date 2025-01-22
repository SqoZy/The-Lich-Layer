using UnityEngine;
using System.Collections;

public class SkeletonManager : MobManager
{
    private Animator archerAnimator;
    private float currentSpeed;
    private readonly float stopDistance = 15f;
    private readonly float attackSpeed = 2f;
    private readonly float waitForAnimation = 1.433f;

    private float lastShotTime;

    [SerializeField] private GameObject arrowPrefab;

    protected override void Start()
    {
        archerAnimator = GetComponent<Animator>();
        base.Start();
        currentSpeed = speed;
        health = 20;
    }

    protected override void Update()
    {
        if (dieAnimation) return;

        LookAtPlayer();

        if (target == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, target.position);

        if (distanceToPlayer > stopDistance) Move();
        else Shoot();
    }

    private void Shoot()
    {
        if (Time.time > attackSpeed + lastShotTime)
        {
            StartCoroutine(AtackAnimation());
            Instantiate(arrowPrefab, transform.position + Vector3.up, Quaternion.identity);

            lastShotTime = Time.time;
        }
    }

    private IEnumerator AtackAnimation()
    {
        archerAnimator.SetTrigger("attack");
        yield return new WaitForSeconds(waitForAnimation);
    }

    public override void TakeDamage(float damage)
    {
        speed = 0;
        base.TakeDamage(damage);
        if (!dieAnimation) StartCoroutine(DamageAnimation());
    }

    private IEnumerator DamageAnimation()
    {
        archerAnimator.Play("ArcherHit");
        yield return new WaitForSeconds(waitForAnimation);
    }

    private void ResetSpeed() => speed = currentSpeed;

    protected override void Die() => StartCoroutine(DieAnimation());

    private IEnumerator DieAnimation()
    {
        dieAnimation = true;
        archerAnimator.SetTrigger("death");

        // Disable collider
        CapsuleCollider collider = GetComponent<CapsuleCollider>();
        if (collider != null) collider.enabled = false;
        // Disable gravity
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.useGravity = false;

        yield return new WaitForSeconds(waitForAnimation);
        base.Die();
    }
}
