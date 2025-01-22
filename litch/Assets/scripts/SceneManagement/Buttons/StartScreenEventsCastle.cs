using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
public class StartScreenEventsCastle : MonoBehaviour
{
    private UIDocument _document;
    private List<Button> _menuButtons = new List<Button>();
    private AudioSource _audioSource;
    public string sceneName = "CastleScene";
    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _document = GetComponent<UIDocument>();

        _menuButtons = _document.rootVisualElement.Query<Button>().ToList();

        foreach (var button in _menuButtons)
        {
            button.RegisterCallback<ClickEvent>(OnAllButtonsClick);

            if (button.name == "PlayButton")
                button.RegisterCallback<ClickEvent>(evt => StartCoroutine(DelayedAction(OnPlayClick)));
            else if (button.name == "ExitGame")
                button.RegisterCallback<ClickEvent>(evt => StartCoroutine(DelayedAction(OnExitClick)));
            else if (button.name == "ContinueButton")
                button.RegisterCallback<ClickEvent>(evt => StartCoroutine(DelayedAction(OnContinueClick)));
        }
    }

    private void OnDisable()
    {
        foreach (var button in _menuButtons)
        {
            button.UnregisterCallback<ClickEvent>(OnAllButtonsClick);

            if (button.name == "PlayButton")
                button.UnregisterCallback<ClickEvent>(evt => StartCoroutine(DelayedAction(OnPlayClick)));
            else if (button.name == "ExitGame")
                button.UnregisterCallback<ClickEvent>(evt => StartCoroutine(DelayedAction(OnExitClick)));
            else if (button.name == "ContinueButton")
                button.UnregisterCallback<ClickEvent>(evt => StartCoroutine(DelayedAction(OnContinueClick)));
        }
    }

    private IEnumerator DelayedAction(System.Action action)
    {
        _audioSource.Play();
        yield return new WaitForSeconds(_audioSource.clip.length);
        action?.Invoke();
    }

    private void OnPlayClick()
    {
        SceneManager.LoadScene("CaveScene", LoadSceneMode.Single);
        UnityEngine.Cursor.visible = false;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnContinueClick()
    {
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }

    private void OnExitClick()
    {
        Application.Quit();
    }

    private void OnAllButtonsClick(ClickEvent evt)
    {
        _audioSource.Play();
    }
}
