using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro를 사용하기 위해 필요합니다.
using System.Collections.Generic;

public class InteractionUI : MonoBehaviour
{
    // 싱글톤 인스턴스는 보통 대문자로 시작하는 것이 표준입니다. (instance -> Instance)
    public static InteractionUI Instance { get; private set; }

    [Header("UI 요소 연결")]
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    
    // 여러 버튼을 관리할 수 있도록 리스트(List)로 변경합니다.
    [SerializeField] private List<Button> actionButtons; 

    // 이제 ConstructureSeed가 아닌, IInteractable 규칙을 따르는 모든 오브젝트를 저장합니다.
    private IInteractable currentInteractable; 

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        interactionPanel.SetActive(false);
    }
    
    public void ShowPanel(IInteractable interactable)
    {
        currentInteractable = interactable;
        var data = currentInteractable.GetInteractionData();
        
        titleText.text = data.Title;
        descriptionText.text = data.Description;
        
        foreach (var button in actionButtons)
        {
            button.onClick.RemoveAllListeners();
            button.gameObject.SetActive(false);
        }
        
        for (int i = 0; i < data.ButtonActions.Count; i++)
        {
            if (i >= actionButtons.Count) break;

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
        currentInteractable = null;
        interactionPanel.SetActive(false);
    }
}