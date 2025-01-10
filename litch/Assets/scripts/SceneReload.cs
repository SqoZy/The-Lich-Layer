using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneReload : MonoBehaviour
{

    public void RestartGame()
    {
        SceneManager.LoadScene("Bossfight"); 
    }
}
