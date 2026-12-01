using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyStats stats;

    protected int hp;

    Renderer[] renderers;
    Collider body;

    protected virtual void Awake()
    {
        hp = stats.maxHp;
        renderers = GetComponentsInChildren<Renderer>();
        body = GetComponent<Collider>();
    }

    public virtual void TakeHit(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            SoundManager.Play(stats.deathSound);
            GameFeel.OnEnemyDeath(body.bounds.center);
            Die();
        }
        else
        {
            SoundManager.Play(stats.hitSound);
            GameFeel.OnEnemyHit(body.bounds.center, renderers);
        }
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!stats.touchDamage) return;

        Health health = collision.gameObject.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(stats.contactDamage);
        }
    }
}
