using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradePopupUI : PopupUIBase
{
    [SerializeField] TMP_Text typeName;

    [SerializeField] Image cardImg;
    [SerializeField] TMP_Text cardName;
    [SerializeField] TMP_Text cardDescription;


    [SerializeField] private Button CardChangeBtn;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text consumeGoldText;
    [SerializeField] private Button closeButton;

    private UpgradeableObject currentObject;

    public void Initialize(UpgradeableObject targetObject)
    {
        currentObject = targetObject;
    }

    void Start()
    {
        upgradeButton.onClick.AddListener(OnInteractionFinished);
        closeButton.onClick.AddListener(OnInteractionFinished); 
    }

    void OnInteractionFinished()
    {
        if (currentObject != null)
        {
            currentObject.hasBeenInteractedWith = true;
        }

        UIManager.Instance.ClosePopupUI();
    }

    public void UpdateUI()
    {

    }
}