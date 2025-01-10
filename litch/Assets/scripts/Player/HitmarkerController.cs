using System.Collections;
using UnityEngine;

public class HitmarkerController : MonoBehaviour
{
    [SerializeField] private GameObject hitmarker;
    private float displayTime = 0.1f;
    private Coroutine displayHitmarkerCoroutine;

    private void Start() {
        hitmarker.SetActive(false);
    }

    private IEnumerator StartHitmarker() {
        hitmarker.SetActive(true);
        yield return new WaitForSeconds(displayTime);
        hitmarker.SetActive(false);
        displayHitmarkerCoroutine = null;
    }

    public void ShowHitmarker() {
        if (displayHitmarkerCoroutine != null) StopCoroutine(displayHitmarkerCoroutine);
        displayHitmarkerCoroutine = StartCoroutine(StartHitmarker());
    }
}
