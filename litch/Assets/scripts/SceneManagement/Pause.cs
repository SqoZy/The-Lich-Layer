using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pause : MonoBehaviour
{
private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f; 
            Cursor.visible = true; 
            Cursor.lockState = CursorLockMode.None; 
        }
        else
        {
            Time.timeScale = 1f; 
            Cursor.visible = false; 
            Cursor.lockState = CursorLockMode.Locked; 
        }
    }
}
