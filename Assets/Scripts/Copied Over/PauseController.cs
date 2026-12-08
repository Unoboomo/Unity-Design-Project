using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    private bool paused;
    public GameObject pause_panel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        paused = false;
    }

    private void OnPause(InputValue value)
    {
        if (value.isPressed)
        {
            TogglePause();
        }
    }

    void TogglePause()
    {
        if (!paused)
        { 
            paused = true;
            pause_panel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            pause_panel.SetActive(false);
            Time.timeScale = 1.0f;
            paused = false;
        }
    }
}
