using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    //
    public PauseSystem pauseSystemScript;
    public AudioSource mainMenuMusic;
    //
    public UISFXSystem UISFXSystem;
    //
    public GameObject controlsMenuUI;
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitGameButton;
    [SerializeField] private Button quitGameButton_FromEndingUI;
    [SerializeField] private Button controlsButton;
    [SerializeField] private Button controlsCloseMenuButton;
    bool firstTimeClickingPlay = true;
    // ---- //
    public TeleportSystem teleportSystem;
    //

    void Start()
    {
        playButton.onClick.AddListener(PlayGame);
        quitGameButton.onClick.AddListener(QuitGame);
        quitGameButton_FromEndingUI.onClick.AddListener(QuitGame);
        controlsButton.onClick.AddListener(ToggleControlsMenu);
        controlsCloseMenuButton.onClick.AddListener(ToggleControlsMenu);
    }

    public void PlayGame()
    {
        UISFXSystem.PlayUIClickSFX();
        mainMenuMusic.Stop();
        pauseSystemScript.SetGamePausedState(false, true);

        if (firstTimeClickingPlay)
        {
            firstTimeClickingPlay = false;
            teleportSystem.TeleportPlayerToArea("Grasslands");
        }
    }

    public void QuitGame()
    {
        UISFXSystem.PlayUIClickSFX();
        Application.Quit();
    }

    public void ToggleControlsMenu()
    {
        UISFXSystem.PlayUIClickSFX();
        controlsMenuUI.SetActive(!controlsMenuUI.activeSelf);
    }
}
