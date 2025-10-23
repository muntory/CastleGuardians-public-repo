using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : Singleton<TutorialManager>
{
    DialoguePopupUI dialoguePopupUI;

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
        
    }
    

    DialoguePopupUI GetDialoguePopupUI()
    {
        if (dialoguePopupUI == null)
        {
            dialoguePopupUI = UIManager.Instance.GetUI<DialoguePopupUI>();
        }

        return dialoguePopupUI;
    }
}
