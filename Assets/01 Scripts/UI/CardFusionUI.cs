using UnityEngine;
using UnityEngine.UI;

public class CardFusionUI : PopupUIBase
{

    [SerializeField] private Button closeButton;
    [SerializeField] private Button cardDrawButton;

    [Header("UI")]
    [SerializeField] private Button CardManagementPanelButton;
    [SerializeField] private Button CardDismantlePanelButton;

    private void Start()
    {
        closeButton.onClick.AddListener(OnInteractionFinished);
        cardDrawButton.onClick.AddListener(DrawCardUIButtonClicked);
        CardManagementPanelButton.onClick.AddListener(CardManagementUIButtonClicked);
        CardDismantlePanelButton.onClick.AddListener(CardDismantleUIButtonClicked);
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
    private void CardDismantleUIButtonClicked()
    {
        UIManager.Instance.OpenPopupUI<CardDismantleUI>();
    }
}
