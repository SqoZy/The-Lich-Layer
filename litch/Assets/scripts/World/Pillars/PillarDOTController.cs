using System.Collections;
using UnityEngine;

public class PillarDOTController : MonoBehaviour
{
    
    private PillarController pillarParent;
    private PlayerController player;
    private float startingRadius = 30f;
    private bool isPlayerInside = false;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();

        StartCoroutine(DecreaseRadius());
    }

    public void setPillar(PillarController pillar) {
        pillarParent = pillar;
    }

    private IEnumerator DecreaseRadius()
    {
        while (startingRadius > 0)
        {
            startingRadius -= 0.1f;
            transform.localScale = new Vector3(startingRadius, 0.01f, startingRadius);
            yield return new WaitForSeconds(0.05f);
        }
        pillarParent.state = PillarController.PillarState.Active;
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
            StartCoroutine(DOT());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
        }
    }

    private IEnumerator DOT()
    {
        while (isPlayerInside)
        {
            player.TakeDamage(1);
            yield return new WaitForSeconds(0.25f);
        }
    }
}