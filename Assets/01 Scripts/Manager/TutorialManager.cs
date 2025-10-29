using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class TutorialManager : Singleton<TutorialManager>
{
    DialoguePopupUI dialoguePopupUI;
    Vector3 destination;

    bool isReached = false;
    public bool doNextTutorial = false;
    SO_TutorialData tutorialData;


    private void Update()
    {
/*
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            tutorialData = ResourceManager.Instance.Load<SO_TutorialData>("Tutorial2");
            Debug.Log($"tutorial data count : {tutorialData.Data.Count}");
            StartTutorial(tutorialData);
        }
        

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            GenerateDestination(Vector3.zero);
        }
*/
    }

    public void StartTutorial(SO_TutorialData tutorialData)
    {
        if (tutorialData == null || tutorialData.Data.Count < 1) return;

        StartCoroutine(RunTutorial(tutorialData));
    }

    IEnumerator RunTutorial(SO_TutorialData tutorialData)
    {
        for (int i = 0; i < tutorialData.Data.Count; ++i)
        {
            if (tutorialData.Data[i].ShouldOpenUIName.Length > 0)
            {
                while (UIManager.Instance.FindChildByNameInRoot(tutorialData.Data[i].ShouldOpenUIName) == null)
                {
                    Debug.Log($"{tutorialData.Data[i].ShouldOpenUIName}가 열리기를 기다리는 중..");
                    yield return null;
                }
            }

            ProcessTutorialData(tutorialData.Data[i]);
            while (!doNextTutorial) yield return null;
        }
    }

    void ProcessTutorialData(TutorialPageData tutorialData)
    {
        doNextTutorial = false;

        if (tutorialData.TutorialType == TutorialType.Dialogue)
        {
            DialoguePopupUI dialoguePopupUI = UIManager.Instance.GetUI<DialoguePopupUI>();
            UIManager.Instance.OpenPopupUI<DialoguePopupUI>(true);
            dialoguePopupUI.StartTyping(tutorialData.Dialogue);
            return;
        }

        if (tutorialData.TutorialType == TutorialType.Destination)
        {
            GenerateDestination(tutorialData.DestinationPosition);
            return;
        }

        if (tutorialData.TutorialType == TutorialType.ClickUI)
        {
            UIManager.Instance.HighlightUIElement(tutorialData.TargetUIElementName);
            return;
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

    public void GenerateDestination(Vector3 pos)
    {
        GameObject go = ResourceManager.Instance.Create<GameObject>("Destination");
        Destination dest = go.GetComponent<Destination>();
        dest.transform.position = pos;
        dest.InitDestination(() => { 
            doNextTutorial = true;
            GameManager.Instance.Player.GetComponent<PlayerInput>().enabled = true;
            GameManager.Instance.Player.GetComponent<NavMeshAgent>().ResetPath();

        }, Vector3.one * 0.3f);

        GameManager.Instance.Player.GetComponent<PlayerInput>().enabled = false;
        GameManager.Instance.Player.GetComponent<NavMeshAgent>().SetDestination(pos);

    }
}
