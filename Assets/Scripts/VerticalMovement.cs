using UnityEngine;


public class VerticalMovement: MonoBehaviour
{
    [SerializeField] private float Sensivility = 0.1f;
    [SerializeField] private float maxLookUp = 85f;
    [SerializeField] private float maxLookDown = 70f;

    private InputSystem_Actions inputs;

    private float currentPitchAngle;

    private void Awake()
    {
        inputs = new InputSystem_Actions();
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
        Vector2 lookDelta = inputs.Player.Look.ReadValue<Vector2>();

        currentPitchAngle -= lookDelta.y * Sensivility;
        currentPitchAngle = Mathf.Clamp(currentPitchAngle, -maxLookUp, maxLookDown);

        transform.localRotation = Quaternion.Euler(currentPitchAngle, 0f, 0f);
    }
}