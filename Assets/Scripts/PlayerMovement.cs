using UnityEngine;


public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    [SerializeField] private float forwardSpeedMultiplier = 1f;
    [SerializeField] private float sideSpeedMultiplier = 0.75f;
    [SerializeField] private float backwardSpeedMultiplier = 0.5f;

    [SerializeField] private float airSpeedMultiplier = 0.5f;
    [SerializeField] private float airAcceleration = 10f;
    [SerializeField] private float sprintSpeedMultiplier = 2f;

    [SerializeField] private float jumpForce = 5f;

    private InputSystem_Actions inputs;
    private Rigidbody playerRigidbody;

    private Vector3 localMoveDirection;
    private bool sprintRequested;
    private bool jumpRequested;

    private float airSpeedLimitSqr;


    [SerializeField] private Vector3 rayOriginLocalOffset = new Vector3(0f, 1f, 0f);
    [SerializeField] private LayerMask groundLayers;

 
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

   
    private void Update()
    {
        Vector2 dir = inputs.Player.Move.ReadValue<Vector2>();

        localMoveDirection = Vector3.zero;
        localMoveDirection.x = dir.x * sideSpeedMultiplier;
        localMoveDirection.z = dir.y * (dir.y > 0f ? forwardSpeedMultiplier : backwardSpeedMultiplier);

        sprintRequested = inputs.Player.Sprint.IsPressed() && dir.y > 0f;

        if (inputs.Player.Jump.WasPressedThisFrame())
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
       

        bool isGrounded = IsGrounded;

        MoveHorizontally(isGrounded);
        JumpIfRequested(isGrounded);

        jumpRequested = false;

        Vector3 rayOrigin = transform.TransformPoint(rayOriginLocalOffset);

        IsGrounded = Physics.Raycast(rayOrigin, Vector3.down, 1, groundLayers, QueryTriggerInteraction.Ignore);

        Debug.DrawRay(rayOrigin, Vector3.down * 1, IsGrounded ? Color.green : Color.red);
    }


    private void MoveHorizontally(bool isGrounded)
    {
        Vector3 worldDirection = transform.TransformDirection(localMoveDirection);
        Vector3 newVelocity = playerRigidbody.linearVelocity;

        if (isGrounded)
        {
            float currentSpeed = speed * (sprintRequested ? sprintSpeedMultiplier : 1f);
            newVelocity.x = worldDirection.x * currentSpeed;
            newVelocity.z = worldDirection.z * currentSpeed;

            SaveAirSpeedLimit(newVelocity);
        }
        else
        {
            newVelocity += worldDirection * airAcceleration * Time.fixedDeltaTime;
            newVelocity = LimitHorizontalSpeed(newVelocity);
        }

        playerRigidbody.linearVelocity = newVelocity;
    }

   
    private void SaveAirSpeedLimit(Vector3 groundVelocity)
    {
        float groundSpeedSqr = groundVelocity.x * groundVelocity.x + groundVelocity.z * groundVelocity.z;
        float baseAirSpeed = speed * airSpeedMultiplier;
    
        airSpeedLimitSqr = Mathf.Max(baseAirSpeed * baseAirSpeed, groundSpeedSqr);
    }

    private Vector3 LimitHorizontalSpeed(Vector3 velocity)
    {
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

        if (horizontalVelocity.sqrMagnitude <= airSpeedLimitSqr)
        {
            return velocity;
        }

        horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, Mathf.Sqrt(airSpeedLimitSqr));
        velocity.x = horizontalVelocity.x;
        velocity.z = horizontalVelocity.z;
        return velocity;
    }

    private void JumpIfRequested(bool isGrounded)
    {
        if (!jumpRequested || !isGrounded)
        {
            return;
        }

        playerRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
}