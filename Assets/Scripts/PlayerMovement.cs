using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;

    [SerializeField] private float sideMultiplier = 0.75f;
    [SerializeField] private float backwardMultiplier = 0.5f;

    [SerializeField] private float airMultiplier = 0.5f;
    [SerializeField] private float sprintMultiplier = 2f;

    [SerializeField] private LayerMask groundLayers;

    private InputSystem_Actions inputs;
    private Rigidbody playerRigidbody;

    private Vector2 moveInput;
    private bool jumpRequested;
    private bool sprintHeld;

    public bool IsGrounded { get; private set; }

    private void Awake()
    {
        inputs = new InputSystem_Actions();
        playerRigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        inputs.Enable();
    }

    private void OnDisable()
    {
        inputs.Disable();
    }

    //inputs de move wasd y  sprint
    private void Update()
    {
        moveInput = inputs.Player.Move.ReadValue<Vector2>();
        sprintHeld = inputs.Player.Sprint.IsPressed();

        if (inputs.Player.Jump.WasPressedThisFrame())
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        CheckGrounded();
        Move();
        JumpIfRequested();

        jumpRequested = false;
    }

    private void Move()
    {
       
        float forwardSpeed;

        //multiplico el x o la y por el multiplicador correspondiente para que vaya mas rapido en ciertas direcciones
        if (moveInput.y >= 0)
        {
            forwardSpeed = moveInput.y * speed;
        }
        else
        {
            forwardSpeed = moveInput.y * speed * backwardMultiplier;
        }

        float sideSpeed = moveInput.x * speed * sideMultiplier;

      
        if (IsGrounded && sprintHeld && moveInput.y > 0)
        {
            forwardSpeed *= sprintMultiplier;
            sideSpeed *= sprintMultiplier;
        }

        Vector3 velocity = transform.forward * forwardSpeed + transform.right * sideSpeed;

       
        if (!IsGrounded)
        {
            velocity *= airMultiplier;
        }

        velocity.y = playerRigidbody.linearVelocity.y;
        playerRigidbody.linearVelocity = velocity;
    }

    //funcion que aplica un addforce si se ha detectado el salto
    private void JumpIfRequested()
    {
        if (!jumpRequested || !IsGrounded)
        {
            return;
        }

        playerRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void CheckGrounded()
    {
        Vector3 rayOrigin = transform.position + Vector3.up;

        IsGrounded = Physics.Raycast(rayOrigin, Vector3.down, 1, groundLayers, QueryTriggerInteraction.Ignore);

        Debug.DrawRay(rayOrigin, Vector3.down * 1, IsGrounded ? Color.green : Color.red);
    }
}