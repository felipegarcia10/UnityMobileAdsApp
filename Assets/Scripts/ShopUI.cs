using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private List<ShopItem> shopItems = new();

    [SerializeField] private Transform itemContainer;
    [SerializeField] private GameObject shopItemPrefab;
    [SerializeField] private TextMeshProUGUI coinsDisplay;
    [SerializeField] private GameObject shopPanel;

    [SerializeField] private TextMeshProUGUI feedbackText;

    [SerializeField] private int coinsPerClick = 10;

    private readonly List<ShopItemUI> itemUIs = new();

    private void Start()
    {
        PopulateShop();
        UpdateCoinDisplay(CoinManager.Instance.Coins);

        CoinManager.Instance.OnCoinChanged += UpdateCoinDisplay;
        InventoryManager.Instance.OnInventoryChanged += RefreshAllItems;

        if (feedbackText != null) feedbackText.text = "";
        if (shopPanel != null) shopPanel.SetActive(false);
    }

    private void RefreshAllItems()
    {
        foreach (ShopItemUI ui in itemUIs)
        {
            ui.UpdateState();
        }
    }

    private void UpdateCoinDisplay(int newCoins)
    {
        if (coinsDisplay != null) coinsDisplay.text = $"Coins {newCoins}";
    }

    private void PopulateShop()
    {
        foreach (ShopItem item in shopItems)
        {
            GameObject card = Instantiate(shopItemPrefab, itemContainer);
            ShopItemUI ui = card.GetComponent<ShopItemUI>();
            ui.Setup(item, OnBuyItem);
            itemUIs.Add(ui);
        }
    }

    private void OnBuyItem(ShopItem item)
    {
        if (item.isOneTimePurchase && InventoryManager.Instance.HasItem(item.itemId))
        {
            ShowFeedback("You already own this item");
            return;
        }

        if (CoinManager.Instance.SpendCoins(item.price))
        {
            InventoryManager.Instance.AddItem(item.itemId);
            ShowFeedback($"Purchased {item.itemName}!!!!");
        }
        else
        {
            ShowFeedback("Not enough coins.");
        }
    }

    private void ShowFeedback(string message)
    {
        if(feedbackText != null) feedbackText.tag = message;

        CancelInvoke(nameof(ClearFeedback));
        Invoke(nameof(ClearFeedback), 2f);
    }

    private void ClearFeedback()
    {
        if (feedbackText != null) feedbackText.text = "";
    }

    private void OnDestroy()
    {
        if (CoinManager.Instance != null) CoinManager.Instance.OnCoinChanged -= UpdateCoinDisplay;
        if (InventoryManager.Instance != null) InventoryManager.Instance.OnInventoryChanged -= RefreshAllItems;
    }

    public void OnClickForCoins()
    {
        CoinManager.Instance.AddCoins(coinsPerClick);
        ShowFeedback($"{coinsPerClick} coins");
    }


    public void ToggleShop()
    {
        if(shopPanel != null)
        {
            shopPanel.SetActive(!shopPanel.activeSelf);
        }
    }

    public void ClearShop()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
    }

    public void ResetAll()
    {
        CoinManager.Instance.ResetCoins();
        ShowFeedback("All data reset");
    }
}
