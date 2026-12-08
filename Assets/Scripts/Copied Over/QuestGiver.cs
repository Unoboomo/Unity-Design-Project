using UnityEngine;
using TMPro;

public class QuestGiver : MonoBehaviour
{
    public GameObject questPanel;
    public TextMeshProUGUI dialogueText;
    private int index;
    public GameObject barrier;

    public string[] dialogueLines = new string[]
    {
        "I saw another corkscrew somewhere around here, It's blocked off though",
        "I used to know how to unblock it, but it's been a while",
        "There's an item in a cave to the east of hear along the mountains",
        "Grab that, it might help jog my memory",
    };
    public string[] dialogueKeyLines = new string[]
{
        "Great, you got it!",
        "Bibity Bopity Bo",
        "There we go, the barriers are down",
        "It's a straight shot up the west side, you'll have to make a leap of faith",
        "Good Luck",
};
    private bool talking;

    private void Start()
    {
        talking = false;
        
    }
    public void Talk(bool hasKey)
    {
        string[] currentDialogue;
        if (!hasKey)
        {
            currentDialogue = dialogueLines;
        }
        else
        {
            currentDialogue = dialogueKeyLines;
        }
        if (!talking)
        {
            talking = true;
            if (questPanel)
            {
                questPanel.SetActive(true);
            }
            index = 0;
            if (dialogueText)
            {
                dialogueText.text = currentDialogue[index];
            }
            return;
        }
        index++;
        if (index < currentDialogue.Length)
        {
            if (dialogueText)
            {
                dialogueText.text = currentDialogue[index];
            }
        }
        else
        {
            CloseDialogue();
            if (hasKey)
            {
                if (barrier)
                {
                    barrier.SetActive(false);
                }
            }
        }

    }
    public void CloseDialogue()
    {
        if (questPanel != null)
        {
            questPanel.SetActive(false);
            talking = false;
            index = 0;
        }
    }
}
