using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class GameFeel : MonoBehaviour
{
    public static GameFeel instance;

    public JuiceData data;
    public Volume postProcessing;

    Vector3 shakeOffset;
    float shakeStrength;
    float shakeTime;
    bool stopping;

    void Awake()
    {
        instance = this;
        Application.targetFrameRate = data.targetFrameRate;
    }

    void Start()
    {
        ApplyPostProcessing();
    }

    void Update()
    {
        if (shakeTime > 0f)
        {
            shakeTime -= Time.unscaledDeltaTime;
            shakeOffset = Random.insideUnitSphere * shakeStrength;
        }
        else
        {
            shakeOffset = Vector3.zero;
        }
    }

    void OnDestroy()
    {
        if (stopping) Time.timeScale = 1f;
    }

    static bool Ready()
    {
        return instance != null && SaveSystem.Data.effectsOn;
    }

    public void ApplyPostProcessing()
    {
        if (SaveSystem.Data.effectsOn) postProcessing.weight = 1f;
        else postProcessing.weight = 0f;
    }

    public static Vector3 CameraShake()
    {
        if (instance == null) return Vector3.zero;
        return instance.shakeOffset;
    }

    public static void OnEnemyHit(Vector3 position, Renderer[] renderers)
    {
        if (!Ready()) return;
        Instantiate(instance.data.hitEffect, position, Quaternion.identity);
        instance.StartCoroutine(instance.Flash(renderers));
    }

    public static void OnEnemyDeath(Vector3 position)
    {
        if (!Ready()) return;
        Instantiate(instance.data.deathEffect, position, Quaternion.identity);
        instance.Shake(instance.data.killShake, instance.data.killShakeTime);
        instance.HitStop();
    }

    public static void OnPlayerHurt(Vector3 position)
    {
        if (!Ready()) return;
        Instantiate(instance.data.hitEffect, position, Quaternion.identity);
        instance.Shake(instance.data.hurtShake, instance.data.hurtShakeTime);
        instance.HitStop();
    }

    public static void OnPickup(Vector3 position)
    {
        if (!Ready()) return;
        Instantiate(instance.data.pickupEffect, position, Quaternion.identity);
    }

    public static void OnDust(Vector3 position)
    {
        if (!Ready()) return;
        Instantiate(instance.data.dustEffect, position, Quaternion.identity);
    }

    public static void OnWin(Vector3 position)
    {
        if (!Ready()) return;
        Instantiate(instance.data.winEffect, position, Quaternion.identity);
    }

    void Shake(float strength, float time)
    {
        shakeStrength = strength;
        shakeTime = time;
    }

    void HitStop()
    {
        if (stopping || Time.timeScale == 0f) return;
        StartCoroutine(HitStopRoutine());
    }

    IEnumerator HitStopRoutine()
    {
        stopping = true;
        Time.timeScale = data.hitStopScale;
        yield return new WaitForSecondsRealtime(data.hitStopTime);
        if (Time.timeScale == data.hitStopScale) Time.timeScale = 1f;
        stopping = false;
    }

    IEnumerator Flash(Renderer[] renderers)
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        float time = 0f;
        while (time < data.flashTime)
        {
            time += Time.unscaledDeltaTime;
            SetFlash(renderers, block, 1f - time / data.flashTime);
            yield return null;
        }
        SetFlash(renderers, block, 0f);
    }

    void SetFlash(Renderer[] renderers, MaterialPropertyBlock block, float amount)
    {
        foreach (Renderer r in renderers)
        {
            if (r == null) continue;
            r.GetPropertyBlock(block);
            block.SetFloat("_FlashAmount", amount);
            r.SetPropertyBlock(block);
        }
    }
}
