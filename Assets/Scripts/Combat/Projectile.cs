using UnityEngine;

public class Projectile : MonoBehaviour
{
    public ProjectileData data;

    float timeLeft;

    void OnEnable()
    {
        timeLeft = data.lifeTime;
    }

    void Update()
    {
        transform.position += transform.forward * data.speed * Time.deltaTime;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            Pool.Despawn(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Hit(other);
    }

    protected virtual void Hit(Collider other)
    {
    }
}
