using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    public event Action OnInventoryChanged;

    private const string INVENTORY_KEY = "Inventory";

    private HashSet<string> ownedItems = new();

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        } 
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadInventory();
    }

    public bool HasItem(string itemId) => ownedItems.Contains(itemId);

    public void AddItem(string itemId)
    {
        if (ownedItems.Add(itemId))
        {
            SaveInventory();
            OnInventoryChanged?.Invoke();
        }
    }

    public List<string> GetOwnedItems() => new(ownedItems);

    private void SaveInventory()
    {
        InventoryData data = new(ownedItems);
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(INVENTORY_KEY, json);
        PlayerPrefs.Save();
    }

    private void LoadInventory()
    {
        string json = PlayerPrefs.GetString(INVENTORY_KEY, "");
        if (!string.IsNullOrEmpty(json))
        {
            InventoryData data = JsonUtility.FromJson<InventoryData>(json);
            if(data.itemIds != null) ownedItems = new HashSet<string>(data.itemIds);
        }
    }

    [Serializable]
    public struct InventoryData
    {
        public List<string> itemIds;

        public InventoryData(HashSet<string> items)
        {
            itemIds = new List<string>(items);
        }
    }

}
