using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private TextMeshProUGUI textBox;
    private PlayerInput playerInput;
    private LayerMask interactableMask;

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        interactableMask = LayerMask.GetMask("Interactable");
    }

    void Update()
    {
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit1, 3.0f, interactableMask))
        {
            GameObject hitColliderObj = hit1.collider.gameObject;

            if (hitColliderObj.TryGetComponent<IInteractable>(out var interactable))
            {
                // later keys will be adjustable change hardcoded e to something else
                textBox.text = $"[E] {interactable.GetInteractionText()}";

                if (playerInput.actions["Interact"].WasPressedThisFrame())
                {
                    interactable.Interact(gameObject);
                }
            }
            else
            {
                textBox.text = "";
            }

        }
        else
        {
            textBox.text = "";
        }
    }
}
