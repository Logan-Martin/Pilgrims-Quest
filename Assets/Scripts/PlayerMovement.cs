using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 10f;
    private Rigidbody2D rb;
    private InputSystem_Actions playerControls; // using new Unity input system
    private string currArea = "Grasslands";
    // Tutorial I (Logan) watched: https://www.youtube.com/watch?v=HmXU4dZbaMw (END of the video)
    //
    public Tilemap groundTilemap;
    //

    public string GetPlayerCurrentArea()
    {
        return currArea;
    }


    public GameObject SwordAttackHitbox;
    private PlrSwordAttack plrSwordAttackScript;
    public PlrWandAttackScript plrWandAttackScript;
    //
    public PauseSystem pauseSystemScript;
    //

    // Sound effects:
    public AudioSource plrAudioSource;
    public AudioClip footstepGrass;
    public AudioClip footstepGravel;
    public AudioClip footstepSnow;
    //
    public AudioClip swordAttackSfx1;
    //

    private Vector2 movementDirection;
    private InputAction move;
    private InputAction wandAttack;
    private InputAction swapWandSpell;
    private InputAction attack; // basically for right-click on mouse
    private InputAction pause; // calls pauseSystemScript
    private InputAction interact;
    private InputAction continueAction;
    private GameObject latestSignObj;

    // movement sprites:
    public Sprite mSpriteUp;
    public Sprite mSpriteDown;
    public Sprite mSpriteRight;
    private SpriteRenderer spriteRenderer;
    //

    public bool SetLatestSignObj(GameObject gameObj)
    {
        if (!gameObj.CompareTag("InfoSign")) { return false; } // if not "InfoSign" tagged game object, return false
        latestSignObj = gameObj;
        return latestSignObj != null;
    }

    // For playerControls set up
    private void Awake()
    {
        playerControls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        playerControls.Enable();

        move = playerControls.Player.Move;
        attack = playerControls.Player.Attack;
        pause = playerControls.Player.Pause;
        wandAttack = playerControls.Player.WandAttack;
        swapWandSpell = playerControls.Player.SwapWandSpell;
        interact = playerControls.Player.Interact;
        continueAction = playerControls.Player.ContinueAction;

        attack.performed += AttackFunction;
        wandAttack.performed += WandAttackFunction;
        pause.performed += ToggleFlipPausedState;
        swapWandSpell.performed += SwapWandSpellFunc;
        interact.performed += SendInteractRequest;
        continueAction.performed += SendContinueActionRequest;
    }
    private void OnDisable()
    {
        playerControls.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        plrSwordAttackScript = SwordAttackHitbox.GetComponent<PlrSwordAttack>();
        spriteRenderer = this.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }
        movementDirection = move.ReadValue<Vector2>();

        if (movementDirection != Vector2.zero) { // if player moving
            //
            Vector3Int cellPosition = groundTilemap.WorldToCell(this.transform.position);
            TileBase tile = groundTilemap.GetTile(cellPosition);

            if (tile != null)
            {
                if (tile.name.Contains("Cave"))
                {
                    plrAudioSource.clip = footstepGravel;
                }
                else if (tile.name.Contains("Snow"))
                {
                    plrAudioSource.clip = footstepSnow;
                }
                else
                {
                    plrAudioSource.clip = footstepGrass;
                }

                if (!plrAudioSource.isPlaying)
                {
                    plrAudioSource.Play();
                    //print("play!");
                }
            }
            //
        }
        else
        { 
            if (plrAudioSource.isPlaying) 
            {
                plrAudioSource.Stop();
                //print("STOP!");
            }
        }
    }

    private void FixedUpdate() // for movement stuff!
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }
        Vector2 directionVect = movementDirection.normalized;
        rb.MovePosition(rb.position + directionVect * movementSpeed * Time.fixedDeltaTime);

        // Switching sprite based on movement!:
        if (Mathf.Abs(directionVect.x) <= Mathf.Abs(directionVect.y))
        {
            spriteRenderer.flipX = false; // reset so up/down assets look as intended
                                          // Vertical dominates
            if (directionVect.y > 0)
            {
                spriteRenderer.sprite = mSpriteUp; // FACING UP
            }
            else
            {
                spriteRenderer.sprite = mSpriteDown; // FACING DOWN
            }
        }
        else // Horizontal
        {
            spriteRenderer.sprite = mSpriteRight;

            if (directionVect.x > 0)
            {
                spriteRenderer.flipX = false; // right
            }
            else
            {
                spriteRenderer.flipX = true;  // left
            }
        }
    }

    private void CallTogglePlayerAttackToFalse()
    {
        SwordAttackHitbox.GetComponent<PlrSwordAttack>().ToggleIsPlayerAttack(false);
        SwordAttackHitbox.GetComponent<SpriteRenderer>().color = new Color32(255,255,255, 36);
    }

    private void AttackFunction(InputAction.CallbackContext context)
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }

        if (!plrSwordAttackScript.GetIsPlayerAttacking())
        {
            plrAudioSource.PlayOneShot(swordAttackSfx1);
            //
            plrSwordAttackScript.ToggleIsPlayerAttack(true);
            SwordAttackHitbox.GetComponent<SpriteRenderer>().color = new Color32(255, 0, 0, 36);
            Invoke("CallTogglePlayerAttackToFalse", plrSwordAttackScript.attackCooldown);
        }
    }

    private void WandAttackFunction(InputAction.CallbackContext context)
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }
        plrWandAttackScript.UseWandAttack();      
    }

    private void SwapWandSpellFunc(InputAction.CallbackContext context)
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }
        print("swap spell attempt!");
        plrWandAttackScript.SwitchCurrentWandElementAttack();
    }


    private void ToggleFlipPausedState(InputAction.CallbackContext context)
    {
        pauseSystemScript.SetGamePausedState(!pauseSystemScript.GetGamePausedState(), true);
    }

    public Vector2 GetMovementDirection() { return movementDirection; }

    private void SendInteractRequest(InputAction.CallbackContext context)
    {
        //print("pressed e!");
        if (pauseSystemScript.GetGamePausedState()) { return; } //don't take interact request when paused!
        //print("check!");
        if (latestSignObj == null) { return; } // return if null ref
        latestSignObj.GetComponent<SignDialougeSystem>().TryToInteract();
    }
    private void SendContinueActionRequest(InputAction.CallbackContext context)
    {
        //print("pressed continue action!");
        if (latestSignObj == null) { return; } // return if null ref
        latestSignObj.GetComponent<SignDialougeSystem>().TryToContinue();
    }
}
