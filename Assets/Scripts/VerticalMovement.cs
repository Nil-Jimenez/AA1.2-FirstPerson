using UnityEngine;


public class VerticalMovement: MonoBehaviour
{
    [SerializeField] private float Sensibilitat = 0.1f;
    [SerializeField] private float maxLookUp = 85f;
    [SerializeField] private float maxLookDown = 70f;

    private InputSystem_Actions inputs;

    private float cursorY;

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
        Vector2 CursorPosition = inputs.Player.Look.ReadValue<Vector2>();

        cursorY -= CursorPosition.y * Sensibilitat;
        cursorY = Mathf.Clamp(cursorY, -maxLookUp, maxLookDown);

        transform.localRotation = Quaternion.Euler(cursorY, 0f, 0f);
    }
}