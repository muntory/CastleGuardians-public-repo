using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardDismantleUI : PopupUIBase
{
    
    [SerializeField] private Button closeButton;
    [SerializeField] private Button cardSelectDismantleButton;

    [Header("UI")]
    [SerializeField] private Button CardManagementPanelButton;
    [SerializeField] private Button CardFusionPanelButton;

    [Header("버튼 사운드")]
    [SerializeField] private AudioClip onClickButtonSound;
    protected override void OnOpen()
    {
        base.OnOpen();
        
        closeButton.onClick.AddListener(OnInteractionFinished);
        cardSelectDismantleButton.onClick.AddListener(cardSelectDismantleButtonCliked);
        CardManagementPanelButton.onClick.AddListener(CardManagementUIButtonClicked);
        CardFusionPanelButton.onClick.AddListener(CardFusionPanelUIButton);
    }
    protected override void OnClose()
    {
        base.OnClose();

        // 버튼 리스너를 제거하여 메모리 누수 방지

        closeButton.onClick.RemoveAllListeners();
        cardSelectDismantleButton.onClick.RemoveAllListeners();
        CardManagementPanelButton.onClick.RemoveAllListeners();
        CardFusionPanelButton.onClick.RemoveAllListeners();
    }

    void OnInteractionFinished()
    {
        UIManager.Instance.CloseAllPopupUI();
        SoundManager.Instance.PlaySFX(onClickButtonSound);

    }

    private async void cardSelectDismantleButtonCliked()
    {
        await UIManager.Instance.OpenPopupUI<CardSelectDismantleUI>();
        SoundManager.Instance.PlaySFX(onClickButtonSound);


    }
    private async void CardManagementUIButtonClicked()
    {
        UIManager.Instance.ClosePopupUI();
        await UIManager.Instance.OpenPopupUI<CardManagementUI>();
        SoundManager.Instance.PlaySFX(onClickButtonSound);

    }
    private async void CardFusionPanelUIButton()
    {
        UIManager.Instance.ClosePopupUI();
        await UIManager.Instance.OpenPopupUI<CardFusionUI>();
        SoundManager.Instance.PlaySFX(onClickButtonSound);

    }


}
