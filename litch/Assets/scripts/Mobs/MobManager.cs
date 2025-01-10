using UnityEngine;

public abstract class MobManager : MonoBehaviour
{
    protected float health;
    protected float speed = 2f;
    protected Transform target;
    protected bool dieAnimation;

    protected virtual void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        dieAnimation = false;
    }

    public virtual void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0) Die();
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    protected virtual void Move()
    {
        if (target == null) return;

        Vector3 moveDirection = (target.position - transform.position).normalized;
        transform.position += moveDirection * speed * Time.deltaTime;
    }

    protected void LookAtPlayer()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }

    protected virtual void Update()
    {
        if (dieAnimation) return;

        Move();
        LookAtPlayer();
    }
}
