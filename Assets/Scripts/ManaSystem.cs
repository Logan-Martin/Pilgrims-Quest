using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ManaSystem : MonoBehaviour
{
    private float currMana = 100f;
    private float maxMana = 100f;
    //public TextMeshProUGUI manaTextComponent;
    public GameObject ManaUI_ResourceBarToMove;
    public GameObject ManaUI_BarRefrence;
    //
    public PauseSystem pauseSystemScript;
    private float timeSinceLastAutoManaAdd = 0;
    // ---- //

    private void Start()
    {
        currMana = maxMana;
        ManaUI_UpdateUI();
    }

    public float GetMana()
    {
        return currMana;
    }


    public void SetMana(float val)
    {
        if (val > maxMana)
        {
            val = maxMana;
        }
        if (val < 0)
        {
            val = 0;
        }
        currMana = val;

        ManaUI_UpdateUI();
        //manaTextComponent.text = "Mana: " + currMana + " / " + maxMana;
    }

    public void IncrementOrDecrementMana(float valToAdd)
    {
        float tempCheck = currMana + valToAdd;
        if (tempCheck > maxMana)
        {
            tempCheck = maxMana;
        }
        if (tempCheck < 0)
        {
            tempCheck = 0;
        }
        currMana = tempCheck;
        ManaUI_UpdateUI();
    }

    public float ManaUI_CalculatePercentage()
    {
        return (this.currMana / this.maxMana);
    }

    private void ManaUI_UpdateUI()
    {
        float percent1 = ManaUI_CalculatePercentage();
        Vector3 localScale_temp = ManaUI_BarRefrence.GetComponent<RectTransform>().localScale;
        Vector3 toSet = new Vector3(localScale_temp.x * percent1, localScale_temp.y, localScale_temp.z);

        ManaUI_ResourceBarToMove.GetComponent<RectTransform>().transform.localScale = toSet;
    }


    private void Update()
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }

        if (currMana < maxMana)
        {
            float check = Time.time - timeSinceLastAutoManaAdd;
            if (check >= 1f)
            {
                IncrementOrDecrementMana(+2);
                timeSinceLastAutoManaAdd = Time.time;
            }
        }
    }
}
