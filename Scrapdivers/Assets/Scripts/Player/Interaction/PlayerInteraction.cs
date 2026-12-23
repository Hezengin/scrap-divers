using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    private PlayerInput playerInput;
    private LayerMask interactableMask;

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        interactableMask = LayerMask.GetMask("Interactable");
    }

    void Update()
    {
        if (playerInput.actions["Interact"].WasPressedThisFrame())
        {
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, 3.0f, interactableMask))
            {
                GameObject hitColliderObj = hit.collider.gameObject;

                if (hitColliderObj.TryGetComponent<IInteractable>(out var interactable))
                {
                    interactable.Interact(gameObject);
                }
            }
        }
    }
}
