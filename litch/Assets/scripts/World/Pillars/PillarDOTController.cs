using System.Collections;
using UnityEngine;

public class PillarDOTController : MonoBehaviour
{
    [SerializeField] private GameObject visibleZonePrefab;

    private PillarController pillarParent;
    private PlayerController player;
    private GameObject visibleZone;

    private float currentRadius = 0.5f;
    private float visibleCurrentRadius = 0.25f;
    private float startingRadius = 30f;
    private float endingRadius = 0.5f;
    private float visibleStartingRadius = 12f;
    private float visibleEndingRadius = 0.25f;
    private float waitBetweenRadiusDecrease = 0.05f;
    private float sizeDecreaseRate = 0.1f;
    private float visibleSizeDecreaseRate;
    private bool isPlayerInside = false;

    void Awake() {
        visibleZone = Instantiate(visibleZonePrefab, transform.position, Quaternion.identity);
        transform.localScale = new Vector3(currentRadius, 0.01f, currentRadius);
        visibleZone.transform.localScale = new Vector3(visibleCurrentRadius, 0.01f, visibleCurrentRadius);
    }

    void Start()
    {
        player = FindObjectOfType<PlayerController>();

        CalculateRates();
        StartCoroutine(IncreaseRadius());
    }

    public void setPillar(PillarController pillar) {
        pillarParent = pillar;
    }

    private IEnumerator IncreaseRadius() {
        while (currentRadius < startingRadius) {
            currentRadius += sizeDecreaseRate;
            visibleCurrentRadius += visibleSizeDecreaseRate;

            transform.localScale = new Vector3(currentRadius, 0.01f, currentRadius);
            visibleZone.transform.localScale = new Vector3(visibleCurrentRadius, 0.01f, visibleCurrentRadius);

            yield return new WaitForSeconds(waitBetweenRadiusDecrease);
        }
        StartCoroutine(DecreaseRadius());
    }

    private IEnumerator DecreaseRadius()
    {
        while (startingRadius > endingRadius)
        {
            startingRadius -= sizeDecreaseRate;
            visibleStartingRadius -= visibleSizeDecreaseRate;

            transform.localScale = new Vector3(startingRadius, 0.01f, startingRadius);
            visibleZone.transform.localScale = new Vector3(visibleStartingRadius, 0.01f, visibleStartingRadius);

            yield return new WaitForSeconds(waitBetweenRadiusDecrease);
        }
        pillarParent.state = PillarController.PillarState.Active;
        Destroy(gameObject);
        Destroy(visibleZone);
    }

    private void CalculateRates() {
        float duration = (startingRadius - endingRadius) * waitBetweenRadiusDecrease / sizeDecreaseRate;
        visibleSizeDecreaseRate = (visibleStartingRadius - visibleEndingRadius) / duration * waitBetweenRadiusDecrease;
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