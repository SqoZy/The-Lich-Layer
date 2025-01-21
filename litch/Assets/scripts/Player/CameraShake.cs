using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public void ShakeScreen() => StartCoroutine(Shake(0.1f));

    public IEnumerator Shake(float shakeMagnitude)
    {
        Debug.Log("Shake");
        float duration = 0.3f; // The duration of the shake
        Vector3 originalPos = transform.localPosition; // The original position of the camera
        float elapsed = 0.0f; // The time that has passed since the shake started

        while (elapsed < duration) // The shake will last for the duration
        {
            float x = Random.Range(-0.1f, 0.1f) * shakeMagnitude; // Randomize the shake
            float y = Random.Range(-0.1f, 0.1f) * shakeMagnitude; // Randomize the shake

            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z); // Shake the camera from its original position

            elapsed += Time.deltaTime; // Add the time since the last frame to the elapsed time

            yield return null; // Wait for the next frame
        }

        transform.localPosition = originalPos; // Reset the camera position to its original position
    }
}
