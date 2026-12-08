using UnityEngine;

public class Pooled : MonoBehaviour
{
    public GameObject prefab;

    void OnParticleSystemStopped()
    {
        Pool.Despawn(gameObject);
    }
}
