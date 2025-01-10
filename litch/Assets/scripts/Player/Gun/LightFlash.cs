using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightFlash : MonoBehaviour
{
    [SerializeField] private float disableTime = 0.1f; // Time in seconds before the GameObject is disabled

    void Start()
    {
        StartCoroutine(DisableAfterTime()); // Start the coroutine for disabling the GameObject
    }

    private IEnumerator DisableAfterTime()
    {
        yield return new WaitForSeconds(disableTime); // Wait for the disableTime
        gameObject.SetActive(false); // Disable the GameObject
    }

    private void OnEnable()
    {
        StartCoroutine(DisableAfterTime()); // Start the coroutine for disabling the GameObject when it is enabled
    }
}
