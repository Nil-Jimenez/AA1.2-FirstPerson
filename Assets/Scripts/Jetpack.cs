using UnityEngine;
using UnityEngine.UI;

public class Jetpack : MonoBehaviour
{
    [SerializeField] private float Acceleration = 25f;
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float fuelDuration = 1f;
    [SerializeField] private float RechargeDuration = 0.5f;
    [SerializeField] private float Delay = 0.5f;

    public float FuelNormalized { get; private set; } = 1f;

    private InputSystem_Actions inputs;
    private Rigidbody playerRigidbody;
    private PlayerMovement groundDetector;

    private float fuelBurnPerSecond;
    private float fuelRechargePerSecond;

    private bool thrustRequested;
    private bool rechargeDelayPending;
    private float rechargeDelayTimer;

    [SerializeField] private Image fuelImage;

    private void Awake()
    {
        inputs = new InputSystem_Actions();
        playerRigidbody = GetComponent<Rigidbody>();
        groundDetector = GetComponent<PlayerMovement>();

        fuelBurnPerSecond = 1f / fuelDuration;
        fuelRechargePerSecond = 1f / RechargeDuration;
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
        fuelImage.fillAmount = FuelNormalized;

        if (!inputs.Player.Jump.IsPressed())
        {
            thrustRequested = false;
            return;
        }

        if (inputs.Player.Jump.WasPressedThisFrame() && !groundDetector.IsGrounded)
        {
            thrustRequested = true;
        }

    }

    private void FixedUpdate()
    {
        if (playerRigidbody == null || groundDetector == null)
        {
            return;
        }

        if (groundDetector.IsGrounded)
        {
            HandleGround();
            return;
        }

        HandleAir();
    }


    private void HandleGround()
    {
        thrustRequested = false;

        //si el combustible se a acabad empieza el delay
        if (rechargeDelayPending)
        {
            rechargeDelayTimer = Delay;
            rechargeDelayPending = false;
        }

        if (rechargeDelayTimer > 0f)
        {
            rechargeDelayTimer -= Time.fixedDeltaTime;
            return;
        }
        //recarga el combustible sin superar el máximo
        FuelNormalized = Mathf.Min(FuelNormalized + fuelRechargePerSecond * Time.fixedDeltaTime, 1f);
    }

    private void HandleAir()
    {
        rechargeDelayTimer = 0f;

        if (thrustRequested && FuelNormalized > 0f)
        {
            ApplyThrust();
        }

        if (FuelNormalized <= 0f)
        {
            rechargeDelayPending = true;
        }
    }

    private void ApplyThrust()
    {
        FuelNormalized = Mathf.Max(FuelNormalized - fuelBurnPerSecond * Time.fixedDeltaTime, 0f);

        if (playerRigidbody.linearVelocity.y < maxSpeed)
        {
            playerRigidbody.AddForce(Vector3.up * Acceleration, ForceMode.Acceleration);
        }
    }
}