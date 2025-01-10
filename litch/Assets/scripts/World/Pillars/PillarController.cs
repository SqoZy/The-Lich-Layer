using System.Collections;
using UnityEngine;

public class PillarController : MonoBehaviour
{
    public bool isDestroyed = false;

    private float activeTowerY = 0f;
    private float inactiveTowerY = -9f;


    public IEnumerator RespawnPillar() {
        while (transform.position.y < activeTowerY) {
            transform.position = new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z);
            yield return new WaitForSeconds(0.1f);
        }
        isDestroyed = false;
    }

    public void DestroyPillar()
    {
        if (isDestroyed) return;
        transform.position = new Vector3(transform.position.x, inactiveTowerY, transform.position.z);
        isDestroyed = true;
    }
}
