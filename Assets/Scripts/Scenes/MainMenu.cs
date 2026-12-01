using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string nextScene = "SelectNation";
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private UnityEngine.UI.Toggle fullscreenToggle;

    private void Start()
    {
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
    }

    private void Update()
    {
        if (optionsPanel != null && optionsPanel.activeSelf && UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame) CloseOptions();
    }

    public void LoadNextScene() => SceneManager.LoadScene(nextScene);
    public void OpenOptions() => optionsPanel.SetActive(true);
    public void CloseOptions() => optionsPanel.SetActive(false);
    public void SetFullscreen(bool enabled) => Screen.fullScreen = enabled;

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
