using System.Collections.Generic;
using UnityEngine;

public class SmartEnemy : Enemy
{
    protected Transform player;
    protected Animator anim;

    SmartEnemyStats senses;
    List<Material> materials = new List<Material>();
    List<Color> baseColors = new List<Color>();

    protected virtual void Start()
    {
        senses = (SmartEnemyStats)stats;
        player = GameObject.FindWithTag("Player").transform;
        anim = GetComponentInChildren<Animator>();

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            foreach (Material m in r.materials)
            {
                if (!m.HasProperty("_BaseColor")) continue;
                materials.Add(m);
                baseColors.Add(m.GetColor("_BaseColor"));
            }
        }
    }

    protected float DistanceToPlayer()
    {
        return Vector3.Distance(transform.position, player.position);
    }

    protected Vector3 PlayerChest()
    {
        return player.position + Vector3.up * senses.playerHeight;
    }

    protected bool CanSeePlayer()
    {
        Vector3 eye = transform.position + Vector3.up * senses.eyeHeight;
        Vector3 toPlayer = PlayerChest() - eye;

        if (toPlayer.magnitude > senses.visionRange) return false;

        Vector3 flat = new Vector3(toPlayer.x, 0f, toPlayer.z);
        if (Vector3.Angle(transform.forward, flat) > senses.visionAngle / 2f) return false;

        RaycastHit hit;
        if (Physics.Raycast(eye, toPlayer.normalized, out hit, senses.visionRange, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player;
        }
        return false;
    }

    protected bool OnScreen()
    {
        Vector3 v = Camera.main.WorldToViewportPoint(transform.position + Vector3.up * senses.eyeHeight);
        return v.z > 0f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f;
    }

    protected void FacePlayer()
    {
        Vector3 look = player.position;
        look.y = transform.position.y;
        transform.LookAt(look);
    }

    protected void HurtPlayer(int damage)
    {
        player.GetComponent<Health>().TakeDamage(damage);
    }

    protected void Warn()
    {
        Tint(senses.warnColor, senses.warnTint);
        SoundManager.Play(stats.windUpSound);
    }

    protected void ClearTint()
    {
        Tint(senses.warnColor, 0f);
    }

    protected void Tint(Color color, float amount)
    {
        for (int i = 0; i < materials.Count; i++)
        {
            materials[i].SetColor("_BaseColor", Color.Lerp(baseColors[i], color, amount));
        }
    }

    protected void Play(string clip)
    {
        anim.CrossFade(clip, senses.fadeTime);
    }
}
