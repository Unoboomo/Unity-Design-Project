using TMPro;
using UnityEngine;

public class CanvasSystem : MonoBehaviour
{
    public static CanvasSystem canvas_system;

    public TMP_Text dialogue_box;

    public TMP_Text ammo_display_box;

    public TMP_Text timer;

    public GameObject win_screen;
    public GameObject lose_screen;
    void Awake()
    {
        canvas_system = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetTimer(float time)
    {
        int time_sec = (int) time;
        int minutes = time_sec / 60;
        int seconds = time_sec - (minutes * 60);
        timer.text = string.Format("Time Remaining: {0:00}:{1:00}", minutes, seconds);
    }
    public void SetAmmo(int ammo_count)
    {
        ammo_display_box.text = string.Format("Ammo Remaining: {0}", ammo_count);
    }
    public void DisplayDialogue(string text_to_display, float display_time)
    {
        dialogue_box.text = text_to_display;
        CancelInvoke(nameof(ClearDialogueBox));
        if (display_time > 0.0f)
        {
            Invoke(nameof(ClearDialogueBox), display_time);
        }
    }
    public void ClearDialogueBox()
    {
        dialogue_box.text = "";
    }


}
