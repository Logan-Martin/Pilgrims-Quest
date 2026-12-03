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
    private static Button playButton;
    private static Button quitGameButton;
    // ---- //
    public TeleportSystem teleportSystem;
    //

    void Start()
    {
        playButton = this.transform.GetChild(2).GetComponent<Button>();
        quitGameButton = this.transform.GetChild(3).GetComponent<Button>();

        //
        playButton.onClick.AddListener(PlayGame);
        quitGameButton.onClick.AddListener(QuitGame);
    }

    public void PlayGame()
    {
        UISFXSystem.PlayUIClickSFX();
        mainMenuMusic.Stop();
        pauseSystemScript.SetGamePausedState(false, true);
        teleportSystem.TeleportPlayerToArea("Grasslands");
    }

    public void QuitGame()
    {
        UISFXSystem.PlayUIClickSFX();
        Application.Quit();
    }
}
