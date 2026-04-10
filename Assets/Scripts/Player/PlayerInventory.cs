using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Representa um inventário do jogador
/// </summary>
public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int maxSlots = 20;

    private List<string> items = new List<string>();
    private Dictionary<string, int> itemCount = new Dictionary<string, int>();

    private void Start()
    {
        items = new List<string>(maxSlots);
    }

    public bool AddItem(string itemName, int quantity = 1)
    {
        if (itemCount.ContainsKey(itemName))
        {
            itemCount[itemName] += quantity;
        }
        else if (items.Count < maxSlots)
        {
            items.Add(itemName);
            itemCount.Add(itemName, quantity);
        }
        else
        {
            Debug.Log("Inventário cheio!");
            return false;
        }

        Debug.Log($"Item adicionado: {itemName} x{quantity}");
        return true;
    }

    public bool RemoveItem(string itemName, int quantity = 1)
    {
        if (!itemCount.ContainsKey(itemName)) return false;

        itemCount[itemName] -= quantity;
        if (itemCount[itemName] <= 0)
        {
            items.Remove(itemName);
            itemCount.Remove(itemName);
        }

        return true;
    }

    public int GetItemCount(string itemName)
    {
        return itemCount.ContainsKey(itemName) ? itemCount[itemName] : 0;
    }

    public List<string> GetAllItems()
    {
        return new List<string>(items);
    }

    public bool HasItem(string itemName)
    {
        return itemCount.ContainsKey(itemName) && itemCount[itemName] > 0;
    }
}