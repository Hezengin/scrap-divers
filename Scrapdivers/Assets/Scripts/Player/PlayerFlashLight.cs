using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFlashLight : MonoBehaviour
{
    private PlayerInput playerInput;
    [SerializeField] private Light flashlight;

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        flashlight.enabled = false;
    }

    void Update()
    {
        if (playerInput.actions["Flashlight"].WasPressedThisFrame())
        {
            flashlight.enabled = !flashlight.enabled;
        }
    }
}
