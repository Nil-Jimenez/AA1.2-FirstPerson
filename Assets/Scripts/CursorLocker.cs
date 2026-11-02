using UnityEngine;


public class CursorLock : MonoBehaviour
{
    private CursorLockMode lockMode = CursorLockMode.Locked;
    private bool cursorVisible = false;

    private void Start()
    {
        Cursor.lockState = lockMode;
        Cursor.visible = cursorVisible;
    }
}