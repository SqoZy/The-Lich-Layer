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

    private float activeTowerY = 0f;
    private float inactiveTowerY = -9f;
    private float middleOffset = 1f;


    public IEnumerator RespawnPillar() {
        while (transform.position.y < activeTowerY) {
            transform.position = new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z);
            yield return new WaitForSeconds(0.1f);
        }
        state = PillarState.HasZone;
        spawnDotZone();
    }

    public void DestroyPillar()
    {
        if (state != PillarState.Active) return;
        transform.position = new Vector3(transform.position.x, inactiveTowerY, transform.position.z);
        state = PillarState.Inactive;
    }

    private void spawnDotZone() {
        Vector3 pillarMiddle = new Vector3(transform.position.x + middleOffset, 0.3f, transform.position.z - middleOffset);
        Vector3 zonePosition = pillarMiddle;
        GameObject dotZone = Instantiate(dotZonePrefab, zonePosition, Quaternion.identity);
        dotZone.GetComponent<PillarDOTController>().setPillar(this);
    }
}

