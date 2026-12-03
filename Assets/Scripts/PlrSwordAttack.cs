using NUnit.Framework.Internal.Execution;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlrSwordAttack : MonoBehaviour
{
    public float attackDamage = 1f;
    public float attackCooldown = 1f; // in seconds
    private float timeSinceLastAttack;
    private bool isPlayerAttacking = false;
    private bool captchureTimeStopgap = false;
    //
    public AudioSource sfxAudioSource;
    public AudioClip hitSFX;
    //

    public PauseSystem pauseSystemScript;

    public void ToggleIsPlayerAttack(bool toggle)
    {
        isPlayerAttacking = toggle;
    }
    public bool GetIsPlayerAttacking() { return isPlayerAttacking; }

    private void Start()
    {
        timeSinceLastAttack = attackCooldown;
    }

    private void Update()
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }
        if (!isPlayerAttacking && captchureTimeStopgap)
        {
            captchureTimeStopgap = false;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (isPlayerAttacking)
            {
                float compareTime = 0f;
                if (!captchureTimeStopgap)
                {
                    captchureTimeStopgap = true;
                    compareTime = Time.time - timeSinceLastAttack;
                }
                if (compareTime >= attackCooldown)
                {
                    print("send attack!");
                    sfxAudioSource.PlayOneShot(hitSFX);

                    timeSinceLastAttack = Time.time;
                    collision.gameObject.GetComponent<EnemySystem>().AddOrSubToHealth(-attackDamage);
                    collision.gameObject.GetComponent<EnemySystem>().KnockbackEnemy();
                }
                // else on attack cooldown
            }
            // else player is not attacking rn
        }
    }
}
