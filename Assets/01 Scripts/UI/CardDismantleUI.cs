using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardDismantleUI : PopupUIBase
{
    
    [SerializeField] private Button closeButton;
    [SerializeField] private Button cardDrawButton;

    [Header("UI")]
    [SerializeField] private Button CardManagementPanelButton;
    [SerializeField] private Button CardFusionPanelButton;

    private void Start()
    {
        closeButton.onClick.AddListener(OnInteractionFinished);
        cardDrawButton.onClick.AddListener(DrawCardUIButtonClicked);
        CardManagementPanelButton.onClick.AddListener(CardManagementUIButtonClicked);
        CardFusionPanelButton.onClick.AddListener(CardFusionPanelUIButton);
    }
    void OnInteractionFinished()
    {
        UIManager.Instance.CloseAllPopupUI();
    }

    private void DrawCardUIButtonClicked()
    {
        UIManager.Instance.OpenPopupUI<CardMenuUI>();
    }
    private void CardManagementUIButtonClicked()
    {
        UIManager.Instance.OpenPopupUI<CardManagementUI>();
    }
    private void CardFusionPanelUIButton()
    {
        UIManager.Instance.OpenPopupUI<CardFusionUI>();
    }
}
