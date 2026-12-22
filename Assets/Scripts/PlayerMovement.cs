
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private float movement;

    void Update()
    {
        movement = 0f;

        // Keyboard
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
                movement = -1f;

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
                movement = 1f;
        }

        // C64 USB controller (digital axis)
        if (Joystick.current != null)
        {
            float axis = Joystick.current.stick.x.ReadValue();

            if (axis < -0.5f)
                movement = -1f;

            if (axis > 0.5f)
                movement = 1f;
        }

        // Gamepad D-pad
        if (Gamepad.current != null)
        {
            if (Gamepad.current.dpad.left.isPressed)
                movement = -1f;

            if (Gamepad.current.dpad.right.isPressed)
                movement = 1f;
        }

        transform.Translate(
            Vector3.right * movement * speed * Time.deltaTime
        );
    }
}
