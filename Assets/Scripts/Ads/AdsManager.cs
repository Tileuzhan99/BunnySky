using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Api;

public class AdsManager : MonoBehaviour
{
    public static AdsManager instance;

    public AdsData data;

    BannerView banner;
    InterstitialAd interstitial;
    RewardedAd rewarded;
    System.Action onReward;
    float lastInterstitialTime;
    bool ready;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(OnInitialized);
    }

    void OnInitialized(InitializationStatus status)
    {
        ready = true;
        LoadInterstitial();
        LoadRewarded();
        UpdateBanner();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateBanner();
    }

    void UpdateBanner()
    {
        if (!ready) return;

        if (SceneManager.GetActiveScene().name == data.bannerScene)
        {
            if (banner == null)
            {
                banner = new BannerView(data.bannerId, AdSize.Banner, AdPosition.Bottom);
                banner.LoadAd(new AdRequest());
            }
            banner.Show();
        }
        else if (banner != null)
        {
            banner.Hide();
        }
    }

    void LoadInterstitial()
    {
        if (interstitial != null) interstitial.Destroy();
        InterstitialAd.Load(data.interstitialId, new AdRequest(), OnInterstitialLoaded);
    }

    void OnInterstitialLoaded(InterstitialAd ad, LoadAdError error)
    {
        if (error != null || ad == null) return;
        interstitial = ad;
        interstitial.OnAdFullScreenContentClosed += LoadInterstitial;
    }

    public static void TryShowInterstitial()
    {
        if (instance == null || instance.interstitial == null || !instance.interstitial.CanShowAd()) return;
        if (Time.realtimeSinceStartup - instance.lastInterstitialTime < instance.data.interstitialGap) return;

        instance.lastInterstitialTime = Time.realtimeSinceStartup;
        instance.interstitial.Show();
    }

    void LoadRewarded()
    {
        if (rewarded != null) rewarded.Destroy();
        RewardedAd.Load(data.rewardedId, new AdRequest(), OnRewardedLoaded);
    }

    void OnRewardedLoaded(RewardedAd ad, LoadAdError error)
    {
        if (error != null || ad == null) return;
        rewarded = ad;
        rewarded.OnAdFullScreenContentClosed += LoadRewarded;
    }

    public static bool ShowRewarded(System.Action reward)
    {
        if (instance == null || instance.rewarded == null || !instance.rewarded.CanShowAd()) return false;

        instance.onReward = reward;
        instance.rewarded.Show(instance.OnUserEarnedReward);
        return true;
    }

    void OnUserEarnedReward(Reward reward)
    {
        if (onReward != null) onReward();
        onReward = null;
    }
}
