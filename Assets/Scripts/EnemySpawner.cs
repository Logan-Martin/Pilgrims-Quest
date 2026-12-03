using System;
using System.Collections;
using UnityEngine;

public enum EnemyTypeEnum
{
    Slime,
    Skeleton,
    Yeti
}

public class EnemySpawner : MonoBehaviour
{
    public EnemyTypeEnum enemyTypeToSpawn = EnemyTypeEnum.Slime;
    public GameObject slimeEnemyPrefab;
    public GameObject skeletonEnemyPrefab;
    public GameObject yetiEnemyPrefab;

    public GameObject enemyCloneContainer;

    // have a method to delete enemies in the overall enemy clones folder
    // but this method would have to be called once from somewhere, not by each spawn

    public void SpawnEnemy()
    {
        GameObject thingToSpawn = null;
        if (enemyTypeToSpawn == EnemyTypeEnum.Slime)
        {
            thingToSpawn = slimeEnemyPrefab;
        }
        else if (enemyTypeToSpawn == EnemyTypeEnum.Skeleton)
        {
            thingToSpawn = skeletonEnemyPrefab;
        }
        else if (enemyTypeToSpawn == EnemyTypeEnum.Yeti)
        {
            thingToSpawn = yetiEnemyPrefab;
        }
        else
        {
            print("wrong enum for spawned?");
        }
        if (thingToSpawn == null) { return; }

        GameObject clonedEnemy = Instantiate(
            thingToSpawn,
            this.transform.position,
            this.transform.rotation,
            enemyCloneContainer.transform); //  parent (Transform)

    }

    private void Start()
    {
        SpawnEnemy();
    }

}
