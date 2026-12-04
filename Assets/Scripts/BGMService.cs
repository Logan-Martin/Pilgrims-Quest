using UnityEngine;

public class BGMService : MonoBehaviour
{
    public GameObject playerRef;
    //
    public AudioSource backgroundMusicAudioSource; // DO AUDIO CLIP PER and overall PlayerAudio source?! AGHHH
    public AudioClip mainMenuMusic;
    public AudioClip grasslandsAmbience;
    public AudioClip cavernAmbience;
    public AudioClip mountainAmbience;

    public PlayerMovement PlayerMovement_ref;

    public void PlayCurrentAreaMusic()
    {
        PlayAreaMusic_ByName(PlayerMovement_ref.GetPlayerCurrentArea());
    }

    public void PauseCurrentMusic()
    {
        backgroundMusicAudioSource.Stop();
    }

    public void PlayAreaMusic_ByName(string areaGoneTo)
    {
        backgroundMusicAudioSource.Stop();
        //

        //string currArea = playerRef.GetComponent<PlayerMovement>().GetPlayerCurrentArea();
        if (areaGoneTo == "Cavern")
        {
            backgroundMusicAudioSource.clip = cavernAmbience;
        }
        else if (areaGoneTo == "Mountain")
        {
            backgroundMusicAudioSource.clip = mountainAmbience;
        }
        else
        {
            backgroundMusicAudioSource.clip = grasslandsAmbience;
        }

        backgroundMusicAudioSource.Play();
    }

    public void PlayPauseMusic()
    {
        backgroundMusicAudioSource.Stop();
        //
        backgroundMusicAudioSource.clip = mainMenuMusic;
        backgroundMusicAudioSource.Play();
    }

}
