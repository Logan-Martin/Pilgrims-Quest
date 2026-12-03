using UnityEngine;

public class HurtEnemyOnContact : MonoBehaviour
{
    public PauseSystem pauseSystemScript;
    public float damageAmount = 1f;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (pauseSystemScript.GetGamePausedState()) { return; }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemySystem enemySystemScript = collision.gameObject.GetComponent<EnemySystem>();
            //print(enemySystemScript);
            enemySystemScript.AddOrSubToHealth(-damageAmount);
            if (this.CompareTag("FireBullet"))
            {
                Destroy(this);
            }
        }
    }
}
