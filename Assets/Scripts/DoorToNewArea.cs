using UnityEngine;

public enum GameAreaEnum
{
    Grasslands,
    Cavern,
    Mountain
}

public class DoorToNewArea : MonoBehaviour
{
    public TeleportSystem teleSystem;
    public GameAreaEnum areaToTeleportTo = GameAreaEnum.Grasslands;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            teleSystem.TeleportPlayerToArea(areaToTeleportTo.ToString());
        }
    }
}
