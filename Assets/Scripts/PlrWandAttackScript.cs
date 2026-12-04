using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum All_Magic_Attacks
{
    Nature,
    Fire,
    Water,
}

[System.Serializable]
public class WandSpellClass
{
    public float spellMainVarAmount = 50f;
    public float attackCooldown;
    public float timeSinceLastAttack;
    public bool isUsingThisAttack = false;

    // CS 211 note: a static class can be called with
    // new Outer.Inner(); without instantiating Outer (new Outer and then new that.Inner)
}

public class PlrWandAttackScript : MonoBehaviour
{   
    private All_Magic_Attacks currentMagicAttack = All_Magic_Attacks.Nature;
    // ---- //
    public ParticleSystem natureParticle; // healing thing for player?
    public GameObject fireAttackGameObj; // projectile
        private float projSpawnAwayFromPlrDistance = 1f;
        private float projFireSpeed = 3f;
    public GameObject playerRef;
    public GameObject waterAttackGameObj; // splash damage thing
    public PauseSystem pauseSystemScript;
    public PlayerMovement plrMovementScript;
    public GameObject containerForMagicObjs;
    public ManaSystem manaSystemScript;
    // --- //
    public Image SpellUI_ImageToSet;
    public Sprite SpellIcon_FireAttack;
    public Sprite SpellIcon_WaterAttack;
    public Sprite SpellIcon_NatureAttack;
    // ---- //
    public AudioSource sfxAudioSource;
    public AudioClip natureSpellSFX;
    public AudioClip fireSpellSFX;
    public AudioClip waterSpellSFX;
    //
    public float cost_FireSpell = 10f;
    public float cost_WaterSpell = 30f;
    public float cost_NatureSpell = 20f;
    //

    public WandSpellClass natureSpell;

    private void Start()
    {
        natureSpell.attackCooldown = 0;
    }

    // ---- //



    public All_Magic_Attacks SwitchCurrentWandElementAttack()
    {
        //sfxAudioSource.PlayOneShot(waterSpellSFX); // for if switching sfx
        switch (currentMagicAttack)
        {
            case All_Magic_Attacks.Nature:
                currentMagicAttack = All_Magic_Attacks.Fire;
                SpellUI_ImageToSet.sprite = SpellIcon_FireAttack;
                break;
            case All_Magic_Attacks.Fire:
                currentMagicAttack = All_Magic_Attacks.Water;
                SpellUI_ImageToSet.sprite = SpellIcon_WaterAttack;
                break;
            case All_Magic_Attacks.Water:
                currentMagicAttack = All_Magic_Attacks.Nature;
                SpellUI_ImageToSet.sprite = SpellIcon_NatureAttack;
                break;
            default:
                //currentSpellTEXT_TMP.text = "Spell: ERROR";
                print("Error - wand switch element not possible?");
                break;
        }
        return currentMagicAttack;
    }


    public void UseWandAttack()
    {
        // ---- //
        if (currentMagicAttack == All_Magic_Attacks.Nature)
        {
            if (manaSystemScript.GetMana() < cost_NatureSpell) { return; }
            sfxAudioSource.PlayOneShot(natureSpellSFX);
            UseNatureAttack();
        }
        else if (currentMagicAttack == All_Magic_Attacks.Fire) {
            if (manaSystemScript.GetMana() < cost_FireSpell) { return; }
            sfxAudioSource.PlayOneShot(fireSpellSFX);
            UseFireAttack();
        }
        else if (currentMagicAttack == All_Magic_Attacks.Water)
        {
            if (manaSystemScript.GetMana() < cost_WaterSpell) { return; }
            sfxAudioSource.PlayOneShot(waterSpellSFX);
            UseWaterAttack();
        }
        else
        {
            print("error in wand attack. Enum wrong?");
        }
    }


    private void UseNatureAttack()
    {
        print("use NATURE attack!");
        manaSystemScript.IncrementOrDecrementMana(-cost_NatureSpell);
        // have SFX
        // have particle:
        natureParticle.Play();

        //GameObject copiedObj = Instantiate(
        //    natureAttackGameObj,
        //    playerRef.transform.position,
        //    playerRef.transform.rotation,
        //    containerForMagicObjs.transform); //  parent (Transform)

        // sheild player? invulnerability?
        playerRef.GetComponent<PlrHealthSystem>().AddOrSubToHealth(50f);
    }
    private void UseFireAttack()
    {
        print("use FIRE attack!");
        // Location stuff:
        manaSystemScript.IncrementOrDecrementMana(-cost_FireSpell);

        Vector3 mouseCursorToWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 vectorToMousePosFromPlr = ((Vector2)(mouseCursorToWorldPos - this.transform.position)).normalized;


        Vector2 spawnPos = (Vector2)this.transform.position + (vectorToMousePosFromPlr * projSpawnAwayFromPlrDistance);
        float angle = Mathf.Atan2(vectorToMousePosFromPlr.y, vectorToMousePosFromPlr.x) * Mathf.Rad2Deg;
        Quaternion spawnRot = Quaternion.Euler(0, 0, angle);

        // copy / instantiate new fire game obj
        GameObject copiedObj = Instantiate(
            fireAttackGameObj,
            spawnPos,
            spawnRot,
            containerForMagicObjs.transform); //  parent (Transform)

        copiedObj.GetComponent<HurtEnemyOnContact>().pauseSystemScript = pauseSystemScript;
        copiedObj.GetComponent<HurtEnemyOnContact>().enabled = true;

        // apply force over time?
        copiedObj.GetComponent<Rigidbody2D>().AddForce(vectorToMousePosFromPlr * projFireSpeed, ForceMode2D.Impulse);
    }
    private void UseWaterAttack()
    {
        print("use WATER attack!");
        manaSystemScript.IncrementOrDecrementMana(-cost_WaterSpell);

        // Position
        // get player position:
        Transform plrTransform = this.gameObject.transform.parent.transform;


        // copy / instantiate new water obj
        // it'll have a growing hitbox that will damage whatever based on that
        // have a particle play for that

        GameObject copiedObj = Instantiate(
            waterAttackGameObj,
            plrTransform.position,
            this.transform.parent.rotation,
            containerForMagicObjs.transform); //  parent (Transform)

        copiedObj.GetComponent<HurtEnemyOnContact>().pauseSystemScript = pauseSystemScript;
        copiedObj.GetComponent<HurtEnemyOnContact>().enabled = true;
    }
}
