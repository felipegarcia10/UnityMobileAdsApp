using System;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    public event Action<int> OnCoinChanged;

    [SerializeField] private int startingCoins = 100;

    private const string COINS_KEY = "secureKey";

    private int coins;

    public int Coins => coins;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadCoins();
    }

    private void LoadCoins()
    {
        coins = PlayerPrefs.GetInt(COINS_KEY, startingCoins);
    }
    private void SaveCoins()
    {
        PlayerPrefs.SetInt(COINS_KEY, coins);
        PlayerPrefs.Save();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        coins += amount;
        SaveCoins();
        OnCoinChanged.Invoke(coins);
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || coins < amount) return false;

        coins -= amount;
        SaveCoins();
        OnCoinChanged.Invoke(coins);
        return true;
    }

    public bool CanAfford(int amount) => coins >= amount;

    public void ResetCoins()
    {
        coins = startingCoins;
        SaveCoins();
        OnCoinChanged?.Invoke(coins);
    }
}
