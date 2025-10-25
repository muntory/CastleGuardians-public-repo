using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleScene : SceneBase
{
    public override void SceneLoading()
    {
        // Todo: UIManager로 타이틀 UI 불러오기
        UIManager.Instance.GetUI<TitleUI>();
        // Todo: 배경음악? 로드
    }

    public override void OnSceneEnter()
    {
        // Todo: 타이틀 UI 열기
        UIManager.Instance.OpenUI<TitleUI>();
        // Todo: 배경음악 재생
    }

    public override void OnSceneExit()
    {
        // Todo: 배경음악 정지
    }
}
