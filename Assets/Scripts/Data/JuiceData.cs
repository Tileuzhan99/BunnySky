using UnityEngine;

[CreateAssetMenu(menuName = "Bunny Sky/Juice Data")]
public class JuiceData : ScriptableObject
{
    public int targetFrameRate;
    public GameObject hitEffect;
    public GameObject deathEffect;
    public GameObject pickupEffect;
    public GameObject dustEffect;
    public GameObject winEffect;
    public float hurtShake;
    public float hurtShakeTime;
    public float killShake;
    public float killShakeTime;
    public float hitStopTime;
    public float hitStopScale;
    public float flashTime;
}
