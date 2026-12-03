using System.Collections;
using UnityEngine;

public class DestroyAllEnemiesScript : MonoBehaviour
{
    public GameObject enemyCloneContainer;

    // Called in PlrHealthSystem when player dies
    IEnumerator DestroyAllEnemies()
    {
        for (int i = enemyCloneContainer.transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = enemyCloneContainer.transform.GetChild(i).gameObject;
            Destroy(child);

            yield return new WaitForSeconds(0.1f);
        }
        print("done destroying all enemies!");
    }
}
