using System;
using UnityEngine;

public class RespawnEnemyOnPlrDeath : MonoBehaviour
{
    public PlrHealthSystem plrHealthSystem;
    public EnemySpawner enemySpawnerScript;
    public bool respawnThisEnemyOnPlrDeath = true;

    private void Start()
    {
        if (respawnThisEnemyOnPlrDeath)
        {
            plrHealthSystem.OnPlayerDeath += RespawnEnemy;
        }
    }

    private void RespawnEnemy(object sender, EventArgs e)
    {
        enemySpawnerScript.SpawnEnemy();
    }
}
