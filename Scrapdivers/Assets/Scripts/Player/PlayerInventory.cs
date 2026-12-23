using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    private Dictionary<string, int> items = new();

    public void AddItem(string itemName, int amount)
    {
        if (items.TryGetValue(itemName, out int val))
        {
            items[itemName] = val + amount;
        }
        else
        {
            items.Add(itemName, amount);
        }

        Debug.Log($"Item: {itemName}, quantity: {items[itemName]}");
    }
}
