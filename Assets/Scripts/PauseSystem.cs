using UnityEngine;

public class PauseSystem : MonoBehaviour
{
    private bool isGamePaused = true;
    public GameObject pauseMenuUI;
    //public BGMService backgroundMusicServiceScript;

    public void SetGamePausedState(bool state, bool togglePauseMenu)
    {
        isGamePaused = state;
        if (state == true)
        {
            //backgroundMusicServiceScript.PlayPauseMusic();
        }
        else
        {
            //backgroundMusicServiceScript.PlayCurrentAreaMusic();
        }

        if (togglePauseMenu)
        {
            pauseMenuUI.SetActive(state);
        }
    }
    public bool GetGamePausedState()
    {
        return isGamePaused;
    }
}
