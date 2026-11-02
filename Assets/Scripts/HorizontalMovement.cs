using UnityEngine;
using UnityEngine.InputSystem;

public class HorizontalMovement : MonoBehaviour
{
    [SerializeField] private float Sensibilitat = 0.1f;
    private float cursorX;
    private CursorLockMode lockMode = CursorLockMode.Locked;

    private InputSystem_Actions inputs;

    private void Awake()
    {
        inputs = new InputSystem_Actions();
    }

    private void Start()
    {
        Cursor.lockState = lockMode;
        Cursor.visible = false;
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
        Vector3 CursorPosition = Mouse.current.delta.ReadValue();

        cursorX += CursorPosition.x * Sensibilitat;

        transform.localEulerAngles = new Vector3(0f, cursorX);

    }


}