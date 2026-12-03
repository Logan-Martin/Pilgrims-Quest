using UnityEngine;

public class MakeThisPlrSpawn : MonoBehaviour
{
    public TeleportSystem teleSystem;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            teleSystem.SetLastSpawnPoint(this.gameObject);
        }
    }
}
