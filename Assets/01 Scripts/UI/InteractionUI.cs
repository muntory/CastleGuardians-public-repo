using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InteractionUI : MonoBehaviour
{
    public static InteractionUI Instance { get; private set; }

    [Header("UI 요소 연결")]
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private List<Button> actionButtons;

    private IInteractable currentInteractable;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (interactionPanel != null)
            interactionPanel.SetActive(false);
    }
    
    public void ShowPanel(IInteractable interactable)
    {
        if (interactionPanel == null || interactable == null) return;

        currentInteractable = interactable;
        var data = currentInteractable.GetInteractionData();
        
        if (titleText != null) titleText.text = data.Title;
        if (descriptionText != null) descriptionText.text = data.Description;
        
        foreach (var button in actionButtons)
        {
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.gameObject.SetActive(false);
            }
        }
        
        for (int i = 0; i < data.ButtonActions.Count; i++)
        {
            if (i >= actionButtons.Count || actionButtons[i] == null) break; // 안전 확인

            Button currentButton = actionButtons[i];
            currentButton.gameObject.SetActive(true);
            
            TextMeshProUGUI btnText = currentButton.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
            {
                btnText.text = data.ButtonActions[i].buttonText;
            }
            
            currentButton.onClick.AddListener(data.ButtonActions[i].action);
        }

        interactionPanel.SetActive(true);
    }

    public void HidePanel()
    {
        if (interactionPanel != null)
            interactionPanel.SetActive(false);
        currentInteractable = null;
    }
}