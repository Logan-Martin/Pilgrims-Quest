using UnityEngine;

public class DisableRendererOnPlay : MonoBehaviour
{
    void Start()
    {
        this.GetComponent<SpriteRenderer>().enabled = false;
    }
}
