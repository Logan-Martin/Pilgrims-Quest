using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class SignDialougeSystem : MonoBehaviour
{
    public GameObject playerRef;
    public Collider2D plrCollider2dRef;
    //
    public UISFXSystem UISFXSystem;
    //
    public EndGameBehavior endGameBehavior;
    //
    public GameObject dialougeUI;
    public TextMeshProUGUI mainTextTMP;
    public TextMeshProUGUI npcName_TextTMP;
    public AudioSource pageTurnSfx;
    public BoxCollider2D interactHitbox;
    public PauseSystem pauseSystem;

    public string npcSignName = "";
    //
    private bool inDialogue = false;

    private int currMessageIndex = 0;
    [SerializeField] private List<string> privStrMsgList = new List<string>();


    private void ShowCurrentMessage()
    {
        mainTextTMP.text = privStrMsgList[currMessageIndex];

        if (pageTurnSfx != null)
        {
            pageTurnSfx.Play();
        }
    }

    public void TryToInteract() // This means player pressed E to interact! // code for that in PlayerMovement
    {
        // if player inside interact hitbox after trying to interact
        if (interactHitbox.IsTouching(plrCollider2dRef))
        {
            //print("Yay!");
            pauseSystem.SetGamePausedState(true, false);
            dialougeUI.SetActive(true);

            npcName_TextTMP.text = npcSignName;
            currMessageIndex = 0;
            inDialogue = true;
            ShowCurrentMessage();

            //print("done! shoulda shown UI and current message");
        }
        else
        {
            print("failed to interact cause player not inside current sign hitbox!");
            //return false;
        }
    }

    private void CleanUpDialougeStuff()
    {
        pauseSystem.SetGamePausedState(false, false);
        dialougeUI.SetActive(false);
        inDialogue = false;
    }

    public void TryToContinue()
    {
        if (!inDialogue)
            return;

        if (privStrMsgList.Count == 0) return;


        currMessageIndex++;

        if (currMessageIndex >= privStrMsgList.Count)
        {
            if (this.gameObject.name == "EndGameSign" )
            {
                endGameBehavior.EndGameFunc();
            }
            else
            {
                CleanUpDialougeStuff();
            }
        }
        else
        {
            ShowCurrentMessage();
        }
        UISFXSystem.PlayUIClickSFX();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        playerRef.GetComponent<PlayerMovement>().SetLatestSignObj(this.gameObject);
        //print("Update plrMovement script to be this sign!");
    }
}
