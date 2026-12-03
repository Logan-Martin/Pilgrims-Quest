using Unity.VisualScripting;
using UnityEngine;


public class EnemySystem : MonoBehaviour
{
    private float health = 2f;
    private float maxHealth = 2f;
    public float movementSpeed = 2f;
    //
    public float attackAmount = 5f;
    public float attackCooldown = 1f; // in seconds
    private float timeSinceLastAttack;
    //
    public AudioSource sfxAudioSource;
    public AudioClip slimeAttackSFX;
    public AudioClip skeletonAttackSFX;
    public AudioClip yetiAttackSFX;
    //

    public PauseSystem pauseSystemScript;

    [SerializeField] static public float mass = 1f;
    private float knockBackForce = 5f; // max should prob be 10f and min should be 1f or something

    public GameObject playerRef;
    private Rigidbody2D rb;
    SpriteRenderer spriteRenderer;

    private float distanceToPlayer;
    public float distanceToBeAwake = 20;
    public float distanceToMoveTowardPlayer = 8f;
    private bool isEnemyBeingKnockedback = false;
    private Vector2 directionFromEnemyToPlayer;

    // movement sprites:
    public Sprite mSpriteUp;
    public Sprite mSpriteDown;
    public Sprite mSpriteRight;
    public bool forceLeftDefault = false;
    //

    public float GetHealth()
    {
        return health;
    }

    private void SetEnemyColorBackToNormal()
    {
        this.gameObject.GetComponent<SpriteRenderer>().color = new Color32(255, 255, 255, 255);
    }

    public void AddOrSubToHealth(float amount)
    {
        if (amount < 0)
        {
            this.gameObject.GetComponent<SpriteRenderer>().color = new Color32(255, 0, 0, 255);
            Invoke("SetEnemyColorBackToNormal", 1f);
        }

        float tempCheck = health + amount;
        if (tempCheck > maxHealth)
        {
            tempCheck = maxHealth;
        }
        if (tempCheck < 0)
        {
            tempCheck = 0;
        }
        health = tempCheck;

        //print(health);

        if (health <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    private void Awake()
    {
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        timeSinceLastAttack = attackCooldown;
        spriteRenderer = this.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = mSpriteUp;
    }

    private void FixedUpdate()
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }

        // Vector from A to B is B - A:
        directionFromEnemyToPlayer = (Vector2)playerRef.transform.position - rb.position;
        distanceToPlayer = directionFromEnemyToPlayer.sqrMagnitude;
        // using .sqrMagnitude for optimization, assuming we'll have a lot of enemies -LM
        // thus its not 10 distance, it'd be 10 * 10 distance check

        if (!isEnemyBeingKnockedback)
        {
            if (distanceToPlayer <= (distanceToBeAwake * distanceToBeAwake))
            {
                if (distanceToPlayer <= (distanceToMoveTowardPlayer * distanceToMoveTowardPlayer))
                {
                    // Switching sprite based on movement!:
                    Vector2 directionVect = directionFromEnemyToPlayer.normalized;
                    if (Mathf.Abs(directionVect.x) <= Mathf.Abs(directionVect.y))
                    {
                        spriteRenderer.flipX = forceLeftDefault; // reset so up/down assets look as intended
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
                            spriteRenderer.flipX = forceLeftDefault; // right
                        }
                        else
                        {
                            spriteRenderer.flipX = !forceLeftDefault;  // left
                        }
                    }

                    // AND ACTUALLY MAKE ENEMY RUN TO PLAYER
                    // OR OTHER BEHAVIOR

                    Vector2 vectorToMoveSTEP = directionVect * this.movementSpeed * Time.fixedDeltaTime;
                    rb.MovePosition(rb.position + vectorToMoveSTEP);
                }
                else
                {
                    // PLAY IDLE ANIMATION -- I ASSUME LOOPING ONE
                }
            }
        }
    }

    private void MakeKnockbackValFalse()
    {
        isEnemyBeingKnockedback = false;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }
    public void KnockbackEnemy()
    {
        print("KOCKBACK!");
        isEnemyBeingKnockedback = true;
        rb.AddForce(directionFromEnemyToPlayer.normalized * -1 * knockBackForce, ForceMode2D.Impulse);
        Invoke("MakeKnockbackValFalse", 1f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }

        if (collision.gameObject.CompareTag("Player"))
        {
            float compareTime = Time.time - timeSinceLastAttack;
            if (compareTime >= attackCooldown)
            {
                //
                if (this.gameObject.name == "Slime")
                {
                    sfxAudioSource.PlayOneShot(slimeAttackSFX);
                }
                else if (this.gameObject.name == "Skeleton")
                {
                    sfxAudioSource.PlayOneShot(skeletonAttackSFX);
                }
                else
                {
                    sfxAudioSource.PlayOneShot(yetiAttackSFX);
                }
                //

                timeSinceLastAttack = Time.time;
                playerRef.GetComponent<PlrHealthSystem>().AddOrSubToHealth(-attackAmount);
            }
            // else on attack cooldown
        }
    }
}



public class Skeleton : EnemySystem
{
    public void UseAttack()
    {
        // custom logic
    }
}
