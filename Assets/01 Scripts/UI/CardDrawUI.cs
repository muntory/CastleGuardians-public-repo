using System;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class CardDrawUI : PopupUIBase
{
    [SerializeField] private TextMeshProUGUI titleText;

    [Header("버튼 그룹")]
    [SerializeField] private Button exitButton; // 나가기 버튼
    [SerializeField] private Button oneButton;
    [SerializeField] private Button tenButton; 

    [Header("카드 스크롤 그룹")]
    public Transform cardContentParent; // 카드가 생성될 부모 Transform (Content 오브젝트)

    public bool coinUse { get; private set; }

    private bool firstCheck = false;

    private void Awake()
    {
        //풀로 생성된 카드들 데이터 SO 적용
        CardSettings();
    }

    public void CoinSetting(bool set)
    {
        coinUse = set;

        //최초 1회만
        if (!firstCheck)
        {

            if (coinUse)
            {
                titleText.text = "<color=#98FFCA>코인 뽑기</color>";

                foreach (Transform child in cardContentParent)
                {
                    Debug.Log($"게임오브젝트 액티브 : {child.gameObject.activeSelf} 게임오브젝트 스크립트 유무 : {child.gameObject.GetComponent<CardData>()}");
                    if (child.name.StartsWith("L") || child.name.StartsWith("E"))
                        //if (child.gameObject.GetComponent<CardData>() != null && !child.gameObject.activeSelf)
                            ObjectPoolManager.Instance.GetPool(child.name, cardContentParent);
                }

            }
            else if (!coinUse)
            {
                titleText.text = "<color=#FFFF00>골드 뽑기</color>";

                //골드만 사용시 L, H 등급 표시 X
                foreach (Transform child in cardContentParent)
                {
                    if (child.name.StartsWith("L") || child.name.StartsWith("E"))
                        ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardContentParent);
                }
            }
            firstCheck = true;
        }
    }

    private void OnEnable()
    {
        if (!firstCheck) return;

        if (firstCheck)
        {
            if (coinUse)
            {
                titleText.text = "<color=#98FFCA>코인 뽑기</color>";

                foreach (Transform child in cardContentParent)
                {
                    if (child.name.StartsWith("L") || child.name.StartsWith("E"))
                        //if(child.gameObject.GetComponent<CardData>() != null && !child.gameObject.activeSelf)
                            ObjectPoolManager.Instance.GetPool(child.name,cardContentParent);
                }
            }
            else if (!coinUse)
            {
                titleText.text = "<color=#FFFF00>골드 뽑기</color>";

                //골드만 사용시 L, H 등급 표시 X
                foreach (Transform child in cardContentParent)
                {
                    if (child.name.StartsWith("L") || child.name.StartsWith("E"))
                        ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardContentParent);
                }
            }
        }
    }

    protected override void OnOpen()
    {
        base.OnOpen();

        // 버튼에 기능 연결
        exitButton.onClick.AddListener(OnContinueButtonClicked);

        if (!coinUse)
        {
            //골드 소모 (값 변경 필요)
            //if (StageManager.Instance.ConsumeGold(2))
            {
                oneButton.onClick.AddListener(() => OnButtonClicked(1));
            }
            //else if (StageManager.Instance.ConsumeGold(2))
            {
                tenButton.onClick.AddListener(() => OnButtonClicked(10));
            }
            //else
            {
                //UI 골드 부족합니다 텍스트
            }
        }
        else if (coinUse)
        {
            //코인 소모 (값 변경 필요)
            
            //if (StageManager.Instance.ConsumeGold(2))
            {
                oneButton.onClick.AddListener(() => OnButtonClicked(1));
            }
            //else if (StageManager.Instance.ConsumeGold(2))
            {
                tenButton.onClick.AddListener(() => OnButtonClicked(10));
            }
        }
    }

    protected override void OnClose()
    {
        base.OnClose();

        // 버튼 리스너를 제거하여 메모리 누수 방지
        exitButton.onClick.RemoveAllListeners();
        oneButton.onClick.RemoveAllListeners();
        tenButton.onClick.RemoveAllListeners();
    }

    private void OnContinueButtonClicked()
    {
        // UIManager에게 팝업을 닫아달라고 요청
        UIManager.Instance.ClosePopupUI();
    }

    private void OnButtonClicked(int set)
    {
        UIManager.Instance.GetUI<CardDrawEndUI>().CoinSetting(coinUse,set);
        UIManager.Instance.OpenPopupUI<CardDrawEndUI>();
    }

    private void CardSettings()
    {
        foreach (CardGrade grade in Enum.GetValues(typeof(CardGrade)))
        {
            switch (grade)
            {
                case CardGrade.Legendary:
                    if(!ObjectPoolManager.Instance.ContainsPool("L_Card", cardContentParent))
                        ObjectPoolManager.Instance.CreatePool("L_Card", cardContentParent);
                    InputSODataStructure("L_Card", "WallSO", 340000, CardGrade.Legendary);
                    InputSODataStructure("L_Card", "BarrackSO", 330000, CardGrade.Legendary);
                    InputSODataStructure("L_Card", "TowerSO", 320000, CardGrade.Legendary);
                    InputSODataStructure("L_Card", "GoldMiningSO", 310000, CardGrade.Legendary);
                    InputSODataWeapon("L_Card", "Bow", 560001, CardGrade.Legendary);
                    InputSODataWeapon("L_Card", "Sword", 550002, CardGrade.Legendary);
                    break;
                case CardGrade.Epic:
                    if (!ObjectPoolManager.Instance.ContainsPool("E_Card", cardContentParent))
                        ObjectPoolManager.Instance.CreatePool("E_Card", cardContentParent);
                    InputSODataStructure("E_Card", "WallSO", 340000, CardGrade.Epic);
                    InputSODataStructure("E_Card", "BarrackSO", 330000, CardGrade.Epic);
                    InputSODataStructure("E_Card", "TowerSO", 320000, CardGrade.Epic);
                    InputSODataStructure("E_Card", "GoldMiningSO", 310000, CardGrade.Epic);
                    InputSODataWeapon("E_Card", "Bow", 560001, CardGrade.Epic);
                    InputSODataWeapon("E_Card", "Sword", 550002, CardGrade.Epic);
                    break;
                case CardGrade.Rare:
                    if (!ObjectPoolManager.Instance.ContainsPool("R_Card", cardContentParent))
                        ObjectPoolManager.Instance.CreatePool("R_Card", cardContentParent);
                    InputSODataStructure("R_Card", "WallSO", 340000, CardGrade.Rare);
                    InputSODataStructure("R_Card", "BarrackSO", 330000, CardGrade.Rare);
                    InputSODataStructure("R_Card", "TowerSO", 320000, CardGrade.Rare);
                    InputSODataStructure("R_Card", "GoldMiningSO", 310000, CardGrade.Rare);
                    InputSODataWeapon("R_Card", "Bow", 560001, CardGrade.Rare);
                    InputSODataWeapon("R_Card", "Sword", 550002, CardGrade.Rare);
                    break;
                case CardGrade.Common:
                    if (!ObjectPoolManager.Instance.ContainsPool("C_Card", cardContentParent))
                        ObjectPoolManager.Instance.CreatePool("C_Card", cardContentParent);
                    InputSODataStructure("C_Card", "WallSO", 340000, CardGrade.Common);
                    InputSODataStructure("C_Card", "BarrackSO", 330000, CardGrade.Common);
                    InputSODataStructure("C_Card", "TowerSO", 320000, CardGrade.Common);
                    InputSODataStructure("C_Card", "GoldMiningSO", 310000, CardGrade.Common);
                    InputSODataWeapon("C_Card", "Bow", 560001, CardGrade.Common);
                    InputSODataWeapon("C_Card", "Sword", 550002, CardGrade.Common);
                    break;
            }
        }
    }

    //카드 데이터 집어넣고 생성 건물쪽
    private void InputSODataStructure(string getpoolname,string classname,int sonumber,CardGrade cardgrade)
    {
        StructureSO so = null;
        switch (classname)

        {
            //베이스 SO 추가 해야함
            case "WallSO":
                so = Instantiate(DataManager.Instance.GetSOData<WallSO>(sonumber));
                break;
            case "GoldMiningSO":
                so = Instantiate(DataManager.Instance.GetSOData<GoldMiningSO>(sonumber));
                break;
            case "TowerSO":
                so = Instantiate(DataManager.Instance.GetSOData<TowerSO>(sonumber));
                break;
            case "BarrackSO":
                so = Instantiate(DataManager.Instance.GetSOData<BarrackSO>(sonumber));
                break;
            default: 
                return;
        }

        if (so == null)
        {
            Debug.LogError($"그거 못찾음 : {classname}, id: {sonumber}");
            return;
        }

        GameObject cardObj = ObjectPoolManager.Instance.GetPool(getpoolname, cardContentParent);
        CardData cardData = cardObj.GetComponent<CardData>();

        cardData.soNumber = so.soNumber;
        so.cardGrade = cardgrade;
        cardData.cardScriptableObject = so;

    }

    private void InputSODataWeapon(string getpoolname, string classname, int sonumber, CardGrade cardgrade)
    {
        BaseWeaponSO so = null;
        switch (classname)
        {
            //여러 무기 추가시 필요
            case "Bow":
                so = Instantiate(DataManager.Instance.GetSOData<RangedWeaponSO>(sonumber));
                break;
            case "Sword":
                so = Instantiate(DataManager.Instance.GetSOData<MeleeWeaponSO>(sonumber));
                break;
            default:
                return;
        }

        if (so == null)
        {
            Debug.LogError($"그거 못찾음 : {classname}, id: {sonumber}");
            return;
        }

        GameObject cardObj = ObjectPoolManager.Instance.GetPool(getpoolname, cardContentParent);
        CardData cardData = cardObj.GetComponent<CardData>();

        cardData.soNumber = so.soNumber;
        so.cardGrade = cardgrade;
        cardData.cardScriptableObject = so;

    }
}
