using UnityEngine;

public class MeteorColliderController : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mob"))
        {
            other.GetComponent<MobManager>().TakeDamage(999);
        }
    }
}
