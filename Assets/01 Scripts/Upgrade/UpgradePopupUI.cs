using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradePopupUI : PopupUIBase
{
    [SerializeField] TMP_Text typeName;
    [SerializeField] TMP_Text structureLv;

    [SerializeField] Image cardImg;
    [SerializeField] TMP_Text cardName;
    [SerializeField] TMP_Text cardDescription;


    [SerializeField] private Button CardChangeBtn;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text consumeGoldText;
    [SerializeField] private Button closeButton;

    private UpgradeableObject currentObject;

    private StructureBase targetSTructure;
    private StructureTableSO goldTable;

    private Color[] enableColors;
    private Color[] disableColors;

    public void Initialize(UpgradeableObject targetObject)
    {
        currentObject = targetObject;
    }

    void Start()
    {
        closeButton.onClick.AddListener(OnInteractionFinished);
        upgradeButton.onClick.AddListener(TryUpgrade);
        enableColors = new Color[]
        {
            new Color(0xff, 0xff, 0xff)
        };
        disableColors = new Color[] { };
    }

    void OnInteractionFinished()
    {
        if (currentObject != null)
        {
            currentObject.hasBeenInteractedWith = true;
        }

        UIManager.Instance.ClosePopupUI();
    }

    public void TryUpgrade()
    {
        if(targetSTructure != null)
        {
            targetSTructure.TryStartUpgrade();
            UpdateUI(targetSTructure);
        }
    }

    public void UpdateUI(StructureBase structure)
    {
        targetSTructure = structure;
        if(goldTable == null)
        {
            goldTable = DataManager.Instance.GetSOData<StructureTableSO>(399999);
        }
        var type = structure.GetType();
        switch (type.Name)
        {
            case "Barrack":
                typeName.text = "병영";
                break;
            case "BasementStructure":
                typeName.text = "베이스";
                break;
            case "GoldMining":
                typeName.text = "집";
                break;
            case "Tower":
                typeName.text = "포탑";
                break;
            case "Wall":
                typeName.text = "성벽";
                break;
        }
        structureLv.text = $"Lv. {structure.structureData.CurrentLevel}";

        // 카드 이미지 로딩 후 적용해주기
//        cardImg.sprite = ResourceManager.Instance.Load<Sprite>(structure.GetSO().SpriteID);
        // 카드 이름 적용해주기
        cardName.text = structure.GetSO().CardName;
        // 카드 설명 적용해주기
        cardDescription.text = structure.GetSO().CardDesc;

        // 소모 골드 적용해주기
        consumeGoldText.text = $"{goldTable.GetUpgradeGold(structure.structureData.CurrentLevel)} G";

        

        ColorBlock colors = upgradeButton.colors;
        if (targetSTructure.IsCanUpgrade())
        {
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.9f);
        }
        else
        {
            colors.normalColor = Color.gray;
            colors.highlightedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        }
        upgradeButton.colors = colors;
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
    }

}