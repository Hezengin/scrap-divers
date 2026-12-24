using UnityEngine;

public class LootItem : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemName;
    [SerializeField] private int amount = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact(GameObject interactor)
    {
        PlayerInventory inv = interactor.GetComponent<PlayerInventory>();

        if (inv != null)
        {
            inv.AddItem(itemName, amount);
            Destroy(gameObject);
        }
    }
}