using UnityEngine;

public class TeleportSystem : MonoBehaviour
{
    public GameObject playerRef;
    public PlrHealthSystem plrHealthSystem;
    public PauseSystem pauseSystem;
    public BGMService backgroundMusicServiceScript;
    //
    public GameObject lastSpawnpoint;
    //
    public GameObject initSpawn_Grasslands;
    public GameObject initSpawn_Cavern;
    public GameObject initSpawn_Mountain;
    // ---- //

    private void InternalTeleportMethod(GameObject teleObj)
    {
        // Init:
        pauseSystem.SetGamePausedState(true, false);


        // main:
        playerRef.GetComponent<Rigidbody2D>().position = new Vector2(teleObj.transform.position.x, teleObj.transform.position.y);


        // Clean up:
        pauseSystem.SetGamePausedState(false, false);
    }


    public void PlayMusic_ShortHand(string areaToGo)
    {
        backgroundMusicServiceScript.PlayCurrentAreaMusic(areaToGo);
    }

    public void TeleportPlayerToArea(string areaToGo)
    {
        backgroundMusicServiceScript.PlayCurrentAreaMusic(areaToGo);
        if (areaToGo == "Grasslands")
        {
            InternalTeleportMethod(initSpawn_Grasslands);
        }
        else if (areaToGo == "Cavern")
        {
            InternalTeleportMethod(initSpawn_Cavern);
        }
        else if (areaToGo == "Mountain")
        {
            InternalTeleportMethod(initSpawn_Mountain);
        }
        else
        {
            print("Error! - wrong name for area given in teleport?");
        }


    }

    public void SetLastSpawnPoint(GameObject newSpawn)
    {
        lastSpawnpoint = newSpawn;
    }

    public GameObject GetLastSpawnPoint()
    {
        return lastSpawnpoint;
    }

    public void TeleportPlayerToLastSpawn()
    {
        InternalTeleportMethod(lastSpawnpoint);
    }
}
