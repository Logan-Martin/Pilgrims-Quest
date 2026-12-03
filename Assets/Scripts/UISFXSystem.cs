using UnityEngine;

public class UISFXSystem : MonoBehaviour
{
    public AudioSource UISFX_AudioSource;
    public AudioClip UIClickSFX;
    public AudioClip UIBeepSFX;

    public void PlayUIClickSFX()
    {
        UISFX_AudioSource.PlayOneShot(UIClickSFX);
    }

    public void PlayUIBeepSFX()
    {
        UISFX_AudioSource.PlayOneShot(UIBeepSFX);
    }
}
