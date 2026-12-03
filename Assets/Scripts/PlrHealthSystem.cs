using System;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class PlrHealthSystem : MonoBehaviour
{
    private float health;
    public float maxHealth = 100f;
    public TextMeshProUGUI healthTextComponent;
    public TeleportSystem teleportSystemScript;
    public GameObject playerRef;
    public DestroyAllEnemiesScript destroyAllEnemiesScript;
    // 
    public GameObject HealthUI_ResourceBarToMove;
    public GameObject HealthUI_BarRefrence;
    //
    private bool NeedToDoSlerp = false;
    private float timeCount = 0.0f;

    public event EventHandler OnPlayerDeath;
    //https://www.youtube.com/watch?v=OUDBGiAiOqA


    private void Start()
    {
        health = maxHealth;
        HealthUI_UpdateUI();
        //healthTextComponent.text = "Health: " + health + " / " + maxHealth;
    }

    public float GetHealth()
    {
        return health;
    }

    public float HealthUI_CalculatePercentage()
    {
        return (this.health / this.maxHealth);
    }

    private void HealthUI_UpdateUI()
    {
        float percent1 = HealthUI_CalculatePercentage();
        Vector3 old = HealthUI_BarRefrence.GetComponent<RectTransform>().localScale;
        Vector3 newRect = new Vector3(old.x * percent1, old.y, old.z);

        //Vector3 finalRes = Vector3.Slerp(old, newRect, timeCount);
        HealthUI_ResourceBarToMove.GetComponent<RectTransform>().transform.localPosition = newRect;
        //NeedToDoSlerp = true;
    }

    public void AddOrSubToHealth(float amount)
    {
        float tempCheck = health + amount;
        if (tempCheck > maxHealth)
        {
            tempCheck = maxHealth;
        }
        if (tempCheck < 0)
        {
            tempCheck = 0;
            ResetPlayer();
            return;
        }
        health = tempCheck;
        HealthUI_UpdateUI();
        //healthTextComponent.text = "Health: " + health + " / " + maxHealth;
    }

    private void ResetPlayer()
    {
        health = maxHealth;
        HealthUI_UpdateUI();
        //healthTextComponent.text = "Health: " + health + " / " + maxHealth;

        teleportSystemScript.TeleportPlayerToLastSpawn();
        destroyAllEnemiesScript.StartCoroutine("DestroyAllEnemies");

        // waits till above
        OnPlayerDeath?.Invoke(this, EventArgs.Empty);
        // ? for checking null ref. like if I have this invoke but nobody listens
        // if I didn't have that ?, it'd throw an error for that case
    }

    /*
    private void Update()
    {
        if (NeedToDoSlerp)
        {
            float percent1 = HealthUI_CalculatePercentage();
            Vector3 old = HealthUI_BarRefrence.GetComponent<RectTransform>().localScale;
            Vector3 newRect = new Vector3(old.x * percent1, old.y, old.z);
            //HealthUI_ResourceBarToMove.GetComponent<RectTransform>().transform.localScale = newRect;

            Vector3 finalRes = Vector3.Slerp(old, newRect, timeCount);
            HealthUI_ResourceBarToMove.GetComponent<RectTransform>().transform.localPosition = finalRes;
        }

        timeCount = timeCount + Time.deltaTime;
        if (timeCount >= 1)
        {
            NeedToDoSlerp = false;
            timeCount = 0;
        }
    }
    */
}
