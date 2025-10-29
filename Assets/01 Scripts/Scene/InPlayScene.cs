using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InPlayScene : SceneBase
{
    public override void OnSceneEnter()
    {
        ResourceManager.Instance.Create<GameObject>("InGame");
        
#if UNITY_EDITOR
#else
        GameManager.Instance.GameLoad();
#endif
        if (StageManager.data.ShouldTutorial)
        {
            TutorialManager.Instance.StartTutorial();
        }
    }

    public override void OnSceneExit()
    {
    }

    public override void SceneLoading()
    {
        ResourceManager.Instance.Load<GameObject>("InGame");
    }

}
