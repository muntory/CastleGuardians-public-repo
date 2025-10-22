using UnityEngine;
using UnityEngine.UI;

public class CardSelectFusionUI : PopupUIBase
{
    [Header("버튼")]
    [SerializeField] private Button closeButton;

    protected override void OnOpen()
    {
        base.OnOpen();

        // 버튼에 기능 연결
        closeButton.onClick.AddListener(OnInteractionFinished);
    }
    protected override void OnClose()
    {
        base.OnClose();

        // 버튼 리스너를 제거하여 메모리 누수 방지
        closeButton.onClick.RemoveAllListeners();
    }

    void OnInteractionFinished()
    {
        UIManager.Instance.ClosePopupUI();
    }
}
