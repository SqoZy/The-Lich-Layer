using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField]
    private float mouseSensitivity = 1000f;

    [SerializeField] private Transform playerBody;

    private float xRotation = 0f;
    private float yRotation = 0f;

    [HideInInspector] public float wantedCameraXRotation;
    [HideInInspector] public float wantedCameraYRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        yRotation += mouseX;

        // Apply recoil
        xRotation += wantedCameraXRotation;
        yRotation += wantedCameraYRotation;
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.localRotation = Quaternion.Euler(0f, yRotation, 0f);

        // Reset recoil values
        wantedCameraXRotation = 0f;
        wantedCameraYRotation = 0f;
    }
}
