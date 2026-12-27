using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    private Dictionary<string, int> items = new();
    private PlayerInput playerInput;
    [SerializeField] private GameObject inventory;
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private GameObject itemsListContent;

    private bool inventoryIsActive;

    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        inventoryIsActive = false;
    }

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

        UpdateContents();
    }

    private void UpdateContents()
    {
        for (int i = 0; i < itemsListContent.transform.childCount; i++)
        {
            Destroy(itemsListContent.transform.GetChild(i).gameObject);
        }

        foreach (var i in items)
        {
            GameObject item = Instantiate(itemPrefab, itemsListContent.transform);

            GameObject ItemNameText = item.transform.GetChild(0).gameObject;
            GameObject ItemCountText = item.transform.GetChild(1).gameObject;
            GameObject ItemImg = item.transform.GetChild(2).gameObject; // assign later if we decide

            ItemNameText.GetComponent<TextMeshProUGUI>().text = i.Key;
            ItemCountText.GetComponent<TextMeshProUGUI>().text = i.Value.ToString();

        }
    }

    private void Update()
    {
        if (playerInput.actions["Inventory"].WasPressedThisFrame())
        {
            if (inventoryIsActive)
            {
                inventoryIsActive = false;
                inventory.SetActive(false);
            }
            else
            {
                inventory.SetActive(true);
                inventoryIsActive = true;
            }
        }
    }
}
