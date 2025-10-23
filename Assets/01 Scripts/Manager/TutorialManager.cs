using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : Singleton<TutorialManager>
{
    DialoguePopupUI dialoguePopupUI;
    Vector3 destination;

    private void Awake()
    {
        
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            DialoguePopupUI dialoguePopupUI = UIManager.Instance.GetUI<DialoguePopupUI>();
            UIManager.Instance.OpenPopupUI<DialoguePopupUI>();
            dialoguePopupUI.StartTyping("대화창 열었음! 대화창 열었음! 대화창 열었음! 대화창 열었음! 대화창 열었음! 대화창 열었음! 대화창 열었음! 대화창 열었음! ");
        }

        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            UIManager.Instance.HighlightUIElement<GameplayUI>("Reincarnation_Btn");
        }
    }
    

    DialoguePopupUI GetDialoguePopupUI()
    {
        if (dialoguePopupUI == null)
        {
            dialoguePopupUI = UIManager.Instance.GetUI<DialoguePopupUI>();
        }

        return dialoguePopupUI;
    }

    public void GuideToDestination(Vector3 dest)
    {
        destination = dest;

    }
}
