using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSystem : MonoBehaviour
{
    public static GameSystem game_system;

    private CanvasSystem canvas_system;

    public bool player_has_slingshot = false;
    public int ammo_count = 0;
    public float time_limit;
    float time_remaining;
    bool game_over;

    public AudioSource sfx_source;
    public AudioClip pickup_sound;

    public void PlayPickup()
    {
        if (sfx_source != null && pickup_sound != null)
        {
            sfx_source.PlayOneShot(pickup_sound);
        }
    }
    void Awake()
    {
        game_system = this;
    }

    private void Start()
    {
        canvas_system = CanvasSystem.canvas_system;
        time_remaining = time_limit;
    }
    // Update is called once per frame
    void Update()
    {
        if (!game_over)
        {
            if (time_remaining > 0)
            {
                time_remaining -= Time.deltaTime;

            }
            else
            {
                time_remaining = 0;
                LoseGame();
            }
            canvas_system.SetTimer(time_remaining);
            canvas_system.SetAmmo(ammo_count);
        }

    }

    public void AddTime(float time_to_add)
    {
        if (game_over)
        {
            return;
        }
        time_remaining += time_to_add;
    }

    public void ChangeAmmoCount(int ammo_count)
    {
        if (game_over)
        {
            return;
        }
        this.ammo_count += ammo_count;
    }
    public void WinGame()
    {
        if (!game_over)
        {
            game_over = true;
            canvas_system.lose_screen.SetActive(false);
            canvas_system.win_screen.SetActive(true);
            Debug.Log("trigger game win");
        }
    }

    public void LoseGame()
    {
        if (!game_over)
        {
            game_over = true;
            canvas_system.lose_screen.SetActive(true);
            canvas_system.win_screen.SetActive(false);
        }
    }
    public bool GameOver()
    {
        return game_over;
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
