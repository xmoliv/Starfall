
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletSpeed = 12f;

    void Update()
    {
        bool shoot = false;

        // Keyboard
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            shoot = true;
        }

        // C64 USB controller - Trigger button
        if (Joystick.current != null &&
            Joystick.current.trigger.wasPressedThisFrame)
        {
            shoot = true;
        }

        if (shoot)
        {
            GameObject bullet = Instantiate(
                bulletPrefab,
                transform.position,
                Quaternion.identity
            );

            bullet.GetComponent<Rigidbody2D>().linearVelocity =
                Vector2.up * bulletSpeed;
        }
    }
}
