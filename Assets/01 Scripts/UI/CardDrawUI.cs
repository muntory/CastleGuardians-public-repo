using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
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
    [SerializeField] private ScrollRect scrollRect;

    public bool coinUse { get; private set; }

    private bool firstCheck = false;

    public void CoinSetting(bool set)
    {
        coinUse = set;

        //최초 1회만
        if (!firstCheck)
        {
            Invoke("CardSetting", 0.2f);
            firstCheck = true;
            Invoke("OnEnable", 0.25f);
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
                    if (!child.gameObject.activeSelf)
                        child.gameObject.SetActive(true);
                }
            }
            else if (!coinUse)
            {
                titleText.text = "<color=#FFFF00>골드 뽑기</color>";

                //골드만 사용시 L, H 등급 표시 X
                foreach (Transform child in cardContentParent)
                {
                    if (child.name.StartsWith("L") || child.name.StartsWith("E"))
                       child.gameObject.SetActive(false);
                }
            }
        }
        scrollRect.normalizedPosition = new Vector2(0, 1);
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

    private void CardSetting()
    {
        StartCoroutine(InitializeCardPools());
    }
    
    private IEnumerator InitializeCardPools()
    {
        foreach (CardGrade grade in Enum.GetValues(typeof(CardGrade)))
        {
            string cardName = $"{grade.ToString()[0]}_Card";

            if (!ObjectPoolManager.Instance.ContainsPool(cardName, cardContentParent))
                ObjectPoolManager.Instance.CreatePool(cardName, cardContentParent);

            yield return null;

            InputSODataStructure(cardName, grade, "WallSO", 340000);
            InputSODataStructure(cardName, grade, "BarrackSO", 330000);
            InputSODataStructure(cardName, grade, "BarrackSO", 330001);
            InputSODataStructure(cardName, grade, "TowerSO", 320000);
            InputSODataStructure(cardName, grade, "GoldMiningSO", 310000);
            InputSODataStructure(cardName, grade, "BasementSO", 300000);
            InputSODataStructure(cardName, grade, "BasementSO", 300001);
            InputSODataStructure(cardName, grade, "BasementSO", 300002);
            InputSODataStructure(cardName, grade, "BasementSO", 301000);
            InputSODataStructure(cardName, grade, "BasementSO", 302000);
            InputSODataStructure(cardName, grade, "BasementSO", 303000);

            // 무기
            //            InputSODataWeapon(cardName, grade, "Bow", 560001);
            //            InputSODataWeapon(cardName, grade, "Sword", 550002);

            scrollRect.normalizedPosition = new Vector2(0, 1);
        }
    }

    //카드 데이터 집어넣고 생성 건물쪽
    private void InputSODataStructure(string getpoolname, CardGrade grade, string classname, int sonumber)
    {
        StructureSO so = classname switch
        {
            "WallSO" => Instantiate(DataManager.Instance.GetSOData<WallSO>(sonumber)),
            "GoldMiningSO" => Instantiate(DataManager.Instance.GetSOData<GoldMiningSO>(sonumber)),
            "TowerSO" => Instantiate(DataManager.Instance.GetSOData<TowerSO>(sonumber)),
            "BarrackSO" => Instantiate(DataManager.Instance.GetSOData<BarrackSO>(sonumber)),
            "BasementSO" => Instantiate(DataManager.Instance.GetSOData<BasementSO>(sonumber)),
            _ => null
        };

        GameObject cardObj = ObjectPoolManager.Instance.GetPool(getpoolname, cardContentParent);
        CardData cardData = cardObj.GetComponent<CardData>();

        cardData.soNumber = so.soNumber;
        so.cardGrade = grade;
        cardData.cardScriptableObject = so;
    }

    private void InputSODataWeapon(string poolname, CardGrade grade, string weaponname, int sonumber)
    {
        BaseWeaponSO so = weaponname switch
        {
            "Bow" => Instantiate(DataManager.Instance.GetSOData<RangedWeaponSO>(sonumber)),
            "Sword" => Instantiate(DataManager.Instance.GetSOData<MeleeWeaponSO>(sonumber)),
            _ => null
        };

        GameObject cardObj = ObjectPoolManager.Instance.GetPool(poolname, cardContentParent);
        CardData cardData = cardObj.GetComponent<CardData>();

        cardData.soNumber = so.soNumber;
        so.cardGrade = grade;
        cardData.cardScriptableObject = so;

    }
}
