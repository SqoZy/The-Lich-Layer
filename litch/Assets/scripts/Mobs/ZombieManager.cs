using UnityEngine;
using System.Collections;

public class ZombieManager : MobManager
{
    private Animator zombieAnimator;
    private float currentSpeed;
    private readonly float damage = 10;
    private readonly float waitForDamageAnimation = 1.433f;
    private readonly float waitForDeathAnimation = 1.48f;

    protected override void Start()
    {
        zombieAnimator = GetComponent<Animator>();
        base.Start();
        currentSpeed = speed;
        health = 100;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            speed = 0.5f;
            StartCoroutine(AttackAnimation());
            Invoke(nameof(ResetSpeed), 2f);
        }
    }

    private IEnumerator AttackAnimation()
    {
        zombieAnimator.SetTrigger("attack");
        yield return new WaitForSeconds(1f);

        if (Vector3.Distance(transform.position, target.position) < 2f) target.GetComponent<PlayerController>().TakeDamage(damage);
    }

    private void ResetSpeed() => speed = currentSpeed;

    public override void TakeDamage(float damage)
    {
        speed = 0;
        base.TakeDamage(damage);
        if (!dieAnimation) StartCoroutine(DamageAnimation());
    }

    private IEnumerator DamageAnimation()
    {
        zombieAnimator.Play("ZombieHit");
        yield return new WaitForSeconds(waitForDamageAnimation);
        ResetSpeed();
    }

    protected override void Die() => StartCoroutine(DieAnimation());

    private IEnumerator DieAnimation()
    {
        dieAnimation = true;
        zombieAnimator.SetTrigger("death");

        // Disable collider
        CapsuleCollider collider = GetComponent<CapsuleCollider>();
        if (collider != null) collider.enabled = false;

        // Disable gravity
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.useGravity = false;

        yield return new WaitForSeconds(waitForDeathAnimation);
        base.Die();
    }
}
