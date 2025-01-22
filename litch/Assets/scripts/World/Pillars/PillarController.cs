using System.Collections;
using UnityEngine;

public class PillarController : MonoBehaviour
{
    [SerializeField] private GameObject dotZonePrefab;

    public enum PillarState
    {
        Active,
        HasZone,
        Inactive
    }

    public PillarState state = PillarState.Active;

    private PickupController pickupController;
    private float activeTowerY = 0f;
    private float inactiveTowerY = 11.3f;
    private float middleOffset = 1f;

    void Start()
    {
        pickupController = FindObjectOfType<PickupController>();
    }


    public IEnumerator RespawnPillar()
    {
        spawnDotZone();
        state = PillarState.HasZone;
        while (transform.position.y < activeTowerY)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y + 0.06f, transform.position.z);
            yield return new WaitForSeconds(0.1f);
        }
    }

    public void DestroyPillar()
    {
        if (state != PillarState.Active) return;

        transform.position = new Vector3(transform.position.x, inactiveTowerY, transform.position.z);
        state = PillarState.Inactive;

        Vector3 pickupPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        pickupController.SpawnPickup(pickupPosition, PickupController.PickupType.Health);
        pickupController.SpawnPickup(pickupPosition, PickupController.PickupType.Ammo);
    }

    private void spawnDotZone()
    {
        Vector3 pillarMiddle = new Vector3(transform.position.x + middleOffset, transform.position.y, transform.position.z - middleOffset);
        GameObject dotZone = Instantiate(dotZonePrefab, pillarMiddle, Quaternion.identity);
        dotZone.GetComponent<PillarDOTController>().setPillar(this);
    }
}

