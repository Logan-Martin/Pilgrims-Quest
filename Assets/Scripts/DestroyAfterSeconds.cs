using UnityEngine;

public class DestroyAfterSeconds : MonoBehaviour
{
    public float despawnTime = 8f;

    private void Awake()
    {
        Destroy(this.gameObject, despawnTime);
    }
}