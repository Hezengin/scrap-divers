using UnityEngine;
using UnityEngine.InputSystem;

//Try implementing the following yourself:

//-Create a Water layer.
//- Create a Box Collider covering the underwater area.
//- Enable Is Trigger and assign the Water layer.
//- Add a LayerMask variable to PlayerMovement.
//- Create a method called HandleWaterDetection().
//- Use Physics.CheckSphere() around the player's waist to determine the movement state.
//- Call water detection before HandleMovement().

//Here is the function signature you'll need:

//Physics.CheckSphere(
//    position,
//    radius,
//    layerMask,
//    QueryTriggerInteraction.Collide
//);

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public enum PlayerState { Walking, Swimming };

    public PlayerState playerState;
    private LayerMask waterLayerMask;
    public float playerWaistRadius = 0.1f;

    [Header("Movement")]
    public float speed = 5f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;
    [SerializeField] private float swimSpeed = 2f;
    [SerializeField] private float swimVerticalSpeed = 1.7f;
    [SerializeField, Min(0f)] private float sinkSpeed = 0.3f;
    [SerializeField] private float maxSwimHeight = 6f;

    [Header("Camera")]
    public Transform cameraPivot;
    public float sensitivity = 0.15f;

    private CharacterController charController;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float xRotation;
    private float yVelocity;

    private PlayerInput playerInput;

    private void Awake()
    {
        charController = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        waterLayerMask = LayerMask.GetMask("Water");
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleLook();

        if (HandleWaterDetection())
        {
            SwitchState(PlayerState.Swimming);
        }
        else
        {
            SwitchState(PlayerState.Walking);
        }

        Debug.Log(playerState);

        HandleMovement();
    }

    private void HandleMovement()
    {
        if (playerState == PlayerState.Swimming)
        {
            HandleSwimming();
        }
        else if (playerState == PlayerState.Walking) 
        {
            if (charController.isGrounded && yVelocity < 0f)
            {
                yVelocity = -2f;
            }

            yVelocity += gravity * Time.deltaTime;

            Vector3 moveDirection = transform.forward * moveInput.y + transform.right * moveInput.x;

            moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

            Vector3 velocity = moveDirection * speed;
            velocity.y = yVelocity;

            charController.Move(velocity * Time.deltaTime);
        }

        Debug.Log($"grounded: {charController.isGrounded}, yvel: {yVelocity}, transformy: {transform.position.y}");
    }

    private bool HandleWaterDetection()
    {
        return Physics.CheckSphere(
            transform.TransformPoint(charController.center),
            playerWaistRadius,
            waterLayerMask,
            QueryTriggerInteraction.Collide
        );
    }

    private void HandleSwimming()
    {
        Vector3 moveDirection = cameraPivot.forward * moveInput.y + cameraPivot.right * moveInput.x;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        Vector3 velocity = moveDirection * swimSpeed;

        float verticalInput = 0f;

        if (playerInput.actions["Jump"].IsPressed())
            verticalInput += 1f;

        if (playerInput.actions["Descend"].IsPressed())
            verticalInput -= 1f;

        if (verticalInput != 0f)
        {
            velocity.y += verticalInput * swimVerticalSpeed;
        }
        else
        {
            velocity.y -= sinkSpeed;
        }

        maxSwimHeight = 6f;

        Vector3 displacement = velocity * Time.deltaTime;

        if (displacement.y > 0f)
        {
            float remainingHeight = maxSwimHeight - transform.position.y;

            displacement.y = Mathf.Clamp(
                displacement.y,
                0f,
                Mathf.Max(0f, remainingHeight)
            );
        }

        charController.Move(displacement);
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
        if (playerState == state)
            return;

        playerState = state;
        yVelocity = 0f;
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
        if (inputValue.isPressed && charController.isGrounded && playerState == PlayerState.Walking)
        {
            yVelocity = jumpForce;
        }
    }

    #endregion
}