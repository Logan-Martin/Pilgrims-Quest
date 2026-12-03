using System;
using UnityEngine;
using UnityEngine.UI;

public class EndGameBehavior : MonoBehaviour
{
    public GameObject endOfGameUI;
    private static Button quitGameButton;
    public GameObject inGameUI;
    //
    public UISFXSystem UISFXSystem;
    //

    void Start()
    {
        quitGameButton = endOfGameUI.transform.GetChild(2).GetComponent<Button>();
    }
    public void QuitGame()
    {
        UISFXSystem.PlayUIClickSFX();
        Application.Quit();
    }

    public void EndGameFunc()
    {
        inGameUI.SetActive(false);
        endOfGameUI.SetActive(true);
    }
}
