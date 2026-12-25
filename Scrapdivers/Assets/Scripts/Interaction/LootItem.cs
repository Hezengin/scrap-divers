using UnityEngine;

public class LootItem : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemName;
    [SerializeField] private int amount = 1;

    public void Interact(GameObject interactor)
    {
        PlayerInventory inv = interactor.GetComponent<PlayerInventory>();

        if (inv != null)
        {
            inv.AddItem(itemName, amount);
            Destroy(gameObject);
        }
    }

    public string GetInteractionText()
    {
        return $"Collect {itemName}";
    }
}