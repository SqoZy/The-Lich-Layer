using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GunUI : MonoBehaviour
{
    public Label ammoCounter { get; private set; }
    public Label ammoRemaining { get; private set; }

    private void Awake()
    {
        var uiDocument = GetComponent<UIDocument>(); // Get the UIDocument component
        var root = uiDocument.rootVisualElement; // Get the root visual element of the UI document

        ammoCounter = root.Q<Label>("AmmoCounter"); // Get the label for the ammo counter
        ammoRemaining = root.Q<Label>("AmmoRemaining"); // Get the label for the ammo remaining
    }

    public void UpdateAmmoCounter(int currentAmmo, int maxAmmo) // Method for updating the ammo counter
    {
        if (ammoCounter == null) return;
        ammoCounter.text = currentAmmo.ToString(); // Set the text of the ammo counter to the current ammo
        ammoRemaining.text = $"/{maxAmmo}"; // Set the text of the ammo remaining to the max ammo
    }

    // From here are the methods for animations, these are shake and font size animations

    public void AnimateGunUI(Label label, float startSize, float endSize, float duration, float magnitude) // Method for animating the font size of a label
    {
        StartCoroutine(AnimateGunUIOnce(label, startSize, endSize, duration, magnitude)); // Start the coroutine for animating the font size
        StartCoroutine(AnimateGunUIOnce(label, endSize, startSize, duration, magnitude)); // Start the coroutine for animating the font size
    }


    private IEnumerator AnimateGunUIOnce(Label label, float startSize, float endSize, float duration, float magnitude) // Coroutine for animating the font size of a label once
    {
        float elapsed = 0f; // The time that has passed since the animation started
        Vector2 originalPos = label.transform.position; // The original position of the label

        while (elapsed < duration) // The animation will last for the duration
        {
            float newSize = Mathf.Lerp(startSize, endSize, elapsed / duration); // Calculate the new font size
            label.style.fontSize = newSize; // Set the font size of the label to the new size
            float x = Random.Range(-1f, 1f) * magnitude; // Randomize the shake
            float y = Random.Range(-1f, 1f) * magnitude; // Randomize the shake
            label.transform.position = new Vector2(originalPos.x + x, originalPos.y + y); // Shake the label from its original position

            elapsed += Time.deltaTime; // Add the time since the last frame to the elapsed time
            yield return null; // Wait for the next frame
        }
        label.style.fontSize = endSize; // Set the font size of the label to the end size
        label.transform.position = originalPos; // Reset the position of the label to its original position
    }
}
