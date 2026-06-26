using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button buyButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private TextMeshProUGUI buyButtonText;

    private ShopItem _shopItem;
    private Action<ShopItem> _onBuyClicked;

    public void Setup(ShopItem item, Action<ShopItem> buyCallback)
    {
        _shopItem = item;
        _onBuyClicked = buyCallback;

        nameText.text = item.itemName;
        priceText.text = $"{item.price} coins";

        if (descriptionText != null) descriptionText.text = item.description;
            
        if(item.icon  && iconImage != null) iconImage.sprite = item.icon;

        buyButton.onClick.AddListener(OnBuyPressed);
        UpdateState();
    }

    public void UpdateState()
    {
        if (_shopItem == null) return;

        bool owned = _shopItem.isOneTimePurchase && InventoryManager.Instance.HasItem(_shopItem.itemId);

        bool canAfford = CoinManager.Instance.CanAfford(_shopItem.price);

        if (owned)
        {
            buyButton.interactable = false;
            buyButtonText.text = "Owned";
        }
        else
        {
            buyButton.interactable = canAfford;
            buyButtonText.text = canAfford ? "Buy" : "Can't afford";
        }

    }

    private void OnBuyPressed()
    {
        _onBuyClicked?.Invoke(_shopItem);
    }

}
