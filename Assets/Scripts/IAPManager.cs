using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;

public class IAPManager : MonoBehaviour
{
    public static IAPManager Instance { get; private set; }

    public const string COIN_PACK_500 = "coin_pack_500";
    public const string REMOVE_ADS = "remove_ads";

    [Header("Settings")]
    [SerializeField] private int coinPackAmount = 500;

    public event Action<string> OnPurchaseStatusChanged;

    private StoreController storeController;
    private bool isInitialized;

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
        InitializeIAP();
    }


    private async void InitializeIAP()
    {
        try
        {
            Debug.Log("Initializing IAP...");

            storeController = UnityIAPServices.StoreController();

            storeController.OnProductsFetched += OnProductsFetched;
            storeController.OnProductsFetchFailed += OnProductsFetchFailed;
            storeController.OnPurchasePending += OnPurchasePending;

            await storeController.Connect();

            var products = new List<ProductDefinition>
            {
                new(COIN_PACK_500, ProductType.Consumable),
                new(REMOVE_ADS, ProductType.NonConsumable)
            };
            storeController.FetchProducts(products);
        }
        catch (Exception e)
        {
            Debug.LogError($"Init failed: {e.Message}");
            OnPurchaseStatusChanged?.Invoke("Store unavailable");
        }
    }

    public void BuyCoinPack()
    {
        Purchase(COIN_PACK_500);
    }

    public void BuyRemoveAds()
    {
        Purchase(REMOVE_ADS);
    }

    private void Purchase(string productId)
    {
        if (!isInitialized)
        {
            OnPurchaseStatusChanged?.Invoke("Store not ready yet");
            return;
        }

        Debug.Log($"Initiating purchase: {productId}");
        storeController.PurchaseProduct(productId);
    }


    private void OnProductsFetched(List<Product> products)
    {
        Debug.Log($"Products fetched: {products.Count}");
        foreach (var product in products)
        {
            Debug.Log($"{product.definition.id} ({product.definition.type})");
        }

        isInitialized = true;
        OnPurchaseStatusChanged?.Invoke("Store ready");

        storeController.OnPurchasesFetched += OnPurchasesFetched;
        storeController.OnPurchasesFetchFailed += OnPurchasesFetchFailed;
        storeController.FetchPurchases();
    }

    private void OnProductsFetchFailed(ProductFetchFailed fetchFailed)
    {
        Debug.LogError($"Product fetch failed: {fetchFailed}");
        OnPurchaseStatusChanged?.Invoke("Could not load store");
    }

    private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription fetchFailed)
    {
        Debug.LogWarning($"Purchase restore failed: {fetchFailed}");
    }

    private void OnPurchasePending(PendingOrder order)
    {
        foreach (var item in order.CartOrdered.Items())
        {
            string productId = item.Product.definition.id;
            Debug.Log($"Processing purchase: {productId}");

            switch (productId)
            {
                case COIN_PACK_500:
                    CoinManager.Instance.AddCoins(coinPackAmount);
                    OnPurchaseStatusChanged?.Invoke($"+{coinPackAmount} coins!");
                    break;

                case REMOVE_ADS:
                    if (AdsManager.Instance != null)
                        AdsManager.Instance.AdsRemoved = true;
                    OnPurchaseStatusChanged?.Invoke("Ads removed forever!");
                    break;

                default:
                    Debug.LogWarning($"Unknown product: {productId}");
                    break;
            }
        }

        storeController.ConfirmPurchase(order);
    }

    private void OnPurchasesFetched(Orders orders)
    {
        Debug.Log("Restoring previous purchases...");

        foreach (var confirmedOrder in orders.ConfirmedOrders)
        {
            var firstItem = confirmedOrder.CartOrdered.Items().FirstOrDefault();
            if (firstItem == null) continue;

            string productId = firstItem.Product.definition.id;

            if (productId == REMOVE_ADS)
            {
                Debug.Log("Restored: Remove Ads");
                if (AdsManager.Instance != null)
                    AdsManager.Instance.AdsRemoved = true;
            }
        }
    }
}
