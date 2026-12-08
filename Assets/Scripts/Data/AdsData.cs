using UnityEngine;

[CreateAssetMenu(menuName = "Bunny Sky/Ads Data")]
public class AdsData : ScriptableObject
{
    public string bannerId;
    public string interstitialId;
    public string rewardedId;
    public string bannerScene;
    public float interstitialGap;
    public float rewardSeconds;
}
