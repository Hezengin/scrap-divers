using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public enum PlayerState { Walking, Swimming };

    public PlayerState playerState;

    [Header("Movement")]
    public float speed = 5f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;
    [SerializeField] private float swimVerticalSpeed = 1.7f;
    [SerializeField] private float sinkSpeed = 1.0f; 

    [Header("Camera")]
    public Transform cameraPivot;
    public float sensitivity = 0.15f;

    private CharacterController controller;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float xRotation;
    private float yVelocity;

    private PlayerInput playerInput;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleLook();
        HandleMovement();

        if (Physics.Raycast(transform.position, -(transform.up), out RaycastHit hit, 100))
        {
            if (hit.collider.name == "water")
            {
                SwitchState(PlayerState.Swimming);
            }
            else
            {
                SwitchState(PlayerState.Walking);
            }
        }
    }

    private void HandleMovement()
    {
        if (playerState == PlayerState.Swimming)
        {
            HandleSwimming();
        }
        else if (playerState == PlayerState.Walking) 
        {
            gravity = -9.81f;
            if (controller.isGrounded && yVelocity < 0f)
            {
                yVelocity = -2f;
            }

            yVelocity += gravity * Time.deltaTime;

            Vector3 moveDirection =
                transform.forward * moveInput.y +
                transform.right * moveInput.x;

            moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

            Vector3 velocity = moveDirection * speed;
            velocity.y = yVelocity;

            controller.Move(velocity * Time.deltaTime);
        }
    }

    private void HandleSwimming()
    {
        Vector3 moveDirection =
            transform.forward * moveInput.y +
            transform.right * moveInput.x;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        Vector3 velocity = moveDirection * speed;

        float verticalInput = 0f;

        if (playerInput.actions["Jump"].IsPressed())
            verticalInput += 1f;

        if (playerInput.actions["Descend"].IsPressed())
            verticalInput -= 1f; // if we descend the gravity and everything is holding us back

        if (verticalInput != 0f)
            velocity.y = verticalInput * swimVerticalSpeed;
        else
            velocity.y = -sinkSpeed;

        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleLook()
    {
        float mouseX = lookInput.x * sensitivity;
        float mouseY = lookInput.y * sensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -89f, 89f);

        cameraPivot.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);

        lookInput = Vector2.zero;
    }

    public void SwitchState(PlayerState state)
    {
        playerState = state;
    }

    #region InputActionFunctions

    private void OnMove(InputValue inputValue)
    {
        moveInput = inputValue.Get<Vector2>();
    }

    private void OnLook(InputValue inputValue)
    {
        lookInput = inputValue.Get<Vector2>();
    }

    private void OnJump(InputValue inputValue)
    {
        if (inputValue.isPressed && controller.isGrounded)
        {
            yVelocity = jumpForce;
        }
        
    }

    #endregion
}