
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int lives = 3;
    public TMP_Text livesText;

    private bool canTakeDamage = true;
    private bool gameOver = false;

    void Start()
    {
        Time.timeScale = 1f;
        UpdateLives();
    }

    void Update()
    {
        if (gameOver)
        {
            bool restart = false;

            if (Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                restart = true;
            }

            if (Joystick.current != null &&
                Joystick.current.trigger.wasPressedThisFrame)
            {
                restart = true;
            }

            if (restart)
            {
                Time.timeScale = 1f;

                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().buildIndex
                );
            }
        }
    }

    public bool TryTakeDamage()
    {
        if (!canTakeDamage || lives <= 0)
            return false;

        canTakeDamage = false;
        lives--;

        UpdateLives();

        Debug.Log("Lives remaining: " + lives);

        if (lives <= 0)
        {
            Debug.Log("GAME OVER!");
            gameOver = true;
            Time.timeScale = 0f;
        }

        return true;
    }

    public void AllowDamage()
    {
        canTakeDamage = true;
    }

    void UpdateLives()
    {
        if (livesText != null)
        {
            livesText.text = "LIVES: " + lives;
        }
    }
}