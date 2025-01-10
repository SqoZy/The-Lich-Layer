using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportPad : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Console.WriteLine("Teleporting to CastleScene");
            SceneManager.LoadScene("CastleScene", LoadSceneMode.Single);
        }
    }
}
