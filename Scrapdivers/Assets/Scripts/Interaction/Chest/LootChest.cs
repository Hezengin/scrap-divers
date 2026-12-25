using UnityEngine;

/*
 Using localRotation and euler angles is important because otherwise different rotated chest may open wrong 
 */
public class LootChest : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform lid;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 45.0f;
    
    private bool isOpen; // bool for checking whether chest is opened
    private bool isOpening; // bool for animation finish

    Quaternion openRotation;
    Vector3 closedRotation;

    public void Interact(GameObject interactor)
    {
        if (!isOpen)
        {
            Debug.Log("Chest opened!");
            isOpen = true;
            isOpening = true;

            RandomLoot randomLootGenerator = gameObject.GetComponent<RandomLoot>();
            if(randomLootGenerator != null)
            {
                randomLootGenerator.GenerateRandomLoot();
            }

            gameObject.layer = LayerMask.NameToLayer("Default");
        }
        else
        {
            Debug.Log("Chest already openend");
        }
    }

    public string GetInteractionText()
    {
        return "Open Loot Chest";
    }

    void Start()
    {
        isOpen = false;
        closedRotation = lid.localEulerAngles;
        openRotation = Quaternion.Euler(closedRotation.x + openAngle, closedRotation.y, closedRotation.z);
    }

    void Update()
    {
        if (isOpening)
        {
            float angle = Quaternion.Angle(lid.localRotation, openRotation);

            if (angle > 0.01f)  
            {
                float step = openSpeed * Time.deltaTime;

                lid.localRotation = Quaternion.RotateTowards(lid.localRotation, openRotation, step);
            }
            else
            {
                lid.localRotation = openRotation;
                isOpening = false;
            }
        }
    }
}