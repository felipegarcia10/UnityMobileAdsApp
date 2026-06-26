using System;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.LevelPlay;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private string appKey = "editor";

    [SerializeField] private string rewardedAdUnitId = "editor_rewarded";

    [SerializeField] private int rewardAmount = 50;

    public event Action<int> OnRewardEarned;

    public event Action<string> OnAdStatusChanged;

    private LevelPlayRewardedAd rewardedAd;
    private bool isInitialized;

    public bool AdsRemoved
    {
        get => PlayerPrefs.GetInt("AdsRemoved", 0) == 1;
        set
        {
            PlayerPrefs.SetInt("AdsRemoved", value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        InitializeAds();
    }

    private async void InitializeAds()
    {
        try
        {
            await UnityServices.InitializeAsync();
            Debug.Log("Unity Services initialized");
        }
        catch (Exception e)
        {
            Debug.LogError($"Unity Services init failed: {e.Message}");
            return;
        }

        LevelPlay.OnInitSuccess += OnInitSuccess;
        LevelPlay.OnInitFailed += OnInitFailed;

        LevelPlay.Init(appKey);

        Debug.Log("Initializing LevelPlay...");
    }

    private void OnInitSuccess(LevelPlayConfiguration configuration)
    {
        Debug.Log("LevelPlay initialized successfully");
        isInitialized = true;
        CreateRewardedAd();
    }

    private void OnInitFailed(LevelPlayInitError error)
    {
        Debug.LogError($"LevelPlay init failed: {error.ErrorMessage}");
        OnAdStatusChanged?.Invoke("Ad system failed to initialize");
    }

    private void CreateRewardedAd()
    {
        rewardedAd = new LevelPlayRewardedAd(rewardedAdUnitId);

        rewardedAd.OnAdLoaded += OnAdLoaded;
        rewardedAd.OnAdLoadFailed += OnAdLoadFailed;
        rewardedAd.OnAdDisplayed += OnAdDisplayed;
        rewardedAd.OnAdRewarded += OnAdRewarded;
        rewardedAd.OnAdClosed += OnAdClosed;

        rewardedAd.LoadAd();
        Debug.Log("Rewarded ad created, loading...");
    }

    public bool IsRewardedAdReady()
    {
        return isInitialized && rewardedAd != null && rewardedAd.IsAdReady();
    }

    public void ShowRewardedAd()
    {
        if (!isInitialized)
        {
            OnAdStatusChanged?.Invoke("Ads not ready yet");
            return;
        }

        if (IsRewardedAdReady())
        {
            rewardedAd.ShowAd();
        }
        else
        {
            Debug.Log("Rewarded ad not ready, reloading...");
            OnAdStatusChanged?.Invoke("Ad loading, try again in a moment");
            rewardedAd.LoadAd();
        }
    }

    private void OnAdLoaded(LevelPlayAdInfo adInfo)
    {
        Debug.Log("Rewarded ad loaded and ready");
        OnAdStatusChanged?.Invoke("Ad ready!");
    }

    private void OnAdLoadFailed(LevelPlayAdError error)
    {
        Debug.LogWarning($"Ad load failed: {error.ErrorMessage}");
        OnAdStatusChanged?.Invoke("Ad not available");
    }

    private void OnAdDisplayed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("Rewarded ad is being displayed");
    }

    private void OnAdRewarded(LevelPlayAdInfo adInfo, LevelPlayReward reward)
    {
        Debug.Log($"Player earned reward: {rewardAmount} coins");
        CoinManager.Instance.AddCoins(rewardAmount);
        OnRewardEarned?.Invoke(rewardAmount);
        OnAdStatusChanged?.Invoke($"+{rewardAmount} coins!");
    }

    private void OnAdClosed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("Ad closed, pre loading next ad");
        rewardedAd.LoadAd();
    }

    void OnDestroy()
    {
        rewardedAd?.DestroyAd();
    }
}
