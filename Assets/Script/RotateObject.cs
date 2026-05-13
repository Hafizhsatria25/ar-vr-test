using UnityEngine;
using UnityEngine.InputSystem;

public class RotateObject : MonoBehaviour
{
    public float speed = 0.2f;
    private Vector2 lastPosition;
    private bool dragging = false;

    void Update()
    {
        // Mouse (PC)
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                lastPosition = Mouse.current.position.ReadValue();
                dragging = true;
            }

            if (Mouse.current.leftButton.isPressed && dragging)
            {
                Vector2 currentPosition = Mouse.current.position.ReadValue();
                Vector2 delta = currentPosition - lastPosition;

                transform.Rotate(0, -delta.x * speed, 0);

                lastPosition = currentPosition;
            }

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                dragging = false;
            }
        }

        // Touch (HP)
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            Vector2 currentTouch = Touchscreen.current.primaryTouch.position.ReadValue();

            if (!dragging)
            {
                lastPosition = currentTouch;
                dragging = true;
            }
            else
            {
                Vector2 delta = currentTouch - lastPosition;
                transform.Rotate(0, -delta.x * speed, 0);
                lastPosition = currentTouch;
            }
        }
    }
}