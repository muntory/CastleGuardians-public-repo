using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InPlayScene : SceneBase
{
    public override void OnSceneEnter()
    {
        ResourceManager.Instance.Create<GameObject>("InGame");
        GameManager.Instance.GameLoad();
    }

    public override void OnSceneExit()
    {
    }

    public override void SceneLoading()
    {
        ResourceManager.Instance.Load<GameObject>("InGame");
    }

}
