using UnityEngine;

public class TvController : MonoBehaviour
{

    public string[] tv_voicelines = { };
    public float text_display_time = 3.0f;
    private int current_voiceline_index = 0;
    public void TalkToTV()
    {

        if (tv_voicelines.Length <= 0)
        {
            Debug.Log("Error here, no voicelines for tv");
            return;
        }
        if (current_voiceline_index >= tv_voicelines.Length)
        {
            return;
        }

        CanvasSystem.canvas_system.DisplayDialogue(tv_voicelines[current_voiceline_index], text_display_time);
        current_voiceline_index++;
        if (current_voiceline_index == tv_voicelines.Length && text_display_time <= 0)
        {
            CanvasSystem.canvas_system.Invoke(nameof(CanvasSystem.canvas_system.ClearDialogueBox), 6.0f);
        }
    }
}
