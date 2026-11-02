using UnityEngine;
using UnityEngine.InputSystem;

public class HorizontalMovement : MonoBehaviour
{
    [SerializeField] private float Sensibilitat = 0.1f;
    private float cursorX;

    private InputSystem_Actions inputs;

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
        Vector2 CursorPosition = Mouse.current.delta.ReadValue();

        cursorX += CursorPosition.x * Sensibilitat;

        transform.localEulerAngles = new Vector2(0f, cursorX);

    }
}