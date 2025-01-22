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
    private float activeTowerY = 11.25f;
    private float inactiveTowerY = 2.5f;
    private float middleOffset = 1f;
    private float THISISACTUALLYZERO = 11.35f;

    void Start()
    {
        pickupController = FindObjectOfType<PickupController>();
    }


    public IEnumerator RespawnPillar()
    {
        SpawnDotZone();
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

        Vector3 pickupPosition = new Vector3(transform.position.x, 11.1f, transform.position.z);
        pickupController.SpawnPickup(pickupPosition, PickupController.PickupType.Health);
        pickupController.SpawnPickup(pickupPosition, PickupController.PickupType.Ammo);
    }

    private void SpawnDotZone()
    {
        Vector3 pillarMiddle = new Vector3(transform.position.x + middleOffset, THISISACTUALLYZERO, transform.position.z - middleOffset);
        GameObject dotZone = Instantiate(dotZonePrefab, pillarMiddle, Quaternion.identity);
        dotZone.GetComponent<PillarDOTController>().setPillar(this);
    }
}

