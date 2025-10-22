using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CardSelectFusionUI : PopupUIBase
{
    [Header("버튼")]
    [SerializeField] private Button closeButton;
    [SerializeField] private Button fusionButton;

    [Header("카드 생성 위치")]
    [SerializeField] private Transform cardMain;
    [SerializeField] private Transform cardSelect;

    private int cardCount = 0;
    private string rememberGrade = null;

    private bool createPool;


    protected override void OnOpen()
    {
        base.OnOpen();

        if (!createPool)
        {
            createPool = true;
            //레전더리를 제외한 나머지 메인은 10장
            ObjectPoolManager.Instance.CreatePool("E_Card", cardMain, 10);
            ObjectPoolManager.Instance.CreatePool("R_Card", cardMain, 10);
            ObjectPoolManager.Instance.CreatePool("C_Card", cardMain, 10);

            //슬라이드쪽은 일단 20장씩
            ObjectPoolManager.Instance.CreatePool("E_Card", cardSelect, 20);
            ObjectPoolManager.Instance.CreatePool("R_Card", cardSelect, 20);
            ObjectPoolManager.Instance.CreatePool("C_Card", cardSelect, 20);
        }

        // 버튼에 기능 연결
        closeButton.onClick.AddListener(OnInteractionFinished);
        fusionButton.onClick.AddListener(() => FusionCard(cardCount));

        ViewPlayerCard();
    }
    protected override void OnClose()
    {
        base.OnClose();

        // 버튼 리스너를 제거하여 메모리 누수 방지
        closeButton.onClick.RemoveAllListeners();
        fusionButton.onClick.RemoveAllListeners();
        AllResivePool();
    }

    void OnInteractionFinished()
    {

        UIManager.Instance.ClosePopupUI();
    }

    private void ViewPlayerCard()
    {
        int countCheck = 0;

        foreach (int key in StageManager.data.cardInventory.Keys)
        {
            //키에 대한 SO 데이터 로드
            ScriptableObject scObj = DataManager.Instance.GetSOData<ScriptableObject>(key);

            // 설명 및 등급 가져오기
            string textDecription;
            string cardGrade;

            StructureSO stSO = null;
            BaseWeaponSO baSO = null;

            if (scObj is StructureSO structure)
            {
                textDecription = structure.Desciption;
                cardGrade = structure.cardGrade.ToString();
                stSO = structure;
            }
            else if (scObj is BaseWeaponSO weapon)
            {
                textDecription = weapon.Desciption;
                cardGrade = weapon.cardGrade.ToString();
                baSO = weapon;
            }
            else { cardGrade = null; textDecription = null; }

            //레전더리 등급 건너뛰기
            if (cardGrade == CardGrade.Legendary.ToString()) continue;

            //오브젝트 가져오기
            GameObject gameObject = ObjectPoolManager.Instance.GetPool($"{cardGrade.Substring(0, 1)}_Card", cardSelect);
            gameObject.name = gameObject.name.Replace("(Clone)", "");

            gameObject.transform.SetSiblingIndex(countCheck);

            CardData cardData = gameObject.GetComponent<CardData>();
            cardData.cardScriptableObject = stSO == null ? baSO : stSO;
            cardData.soNumber = key;
            cardData.gradeImage.color = new Color32(255, 255, 255, 255);

            cardData.CardDataSet(OnCardSlotClicked);

            if (StageManager.data.cardInventory[key] > 1)
            {
                cardData.cardCount.enabled = true;
                cardData.cardCount.text = "X" + StageManager.data.cardInventory[key].ToString();
            }
            else
                cardData.cardCount.enabled = false;

            cardData.textDescription.text = textDecription;

            countCheck++;
        }

    }

    public void OnCardSlotClicked(int id, GameObject gameObject, CardGrade cardGrade)
    {
        
        if (rememberGrade == null || rememberGrade == cardGrade.ToString() && cardCount < 10)
            rememberGrade = cardGrade.ToString()!;
        else return;

        StageManager.data.cardInventory[id]--;
        
        //풀 가져오기
        GameObject gameObj = ObjectPoolManager.Instance.GetPool($"{cardGrade.ToString().Substring(0, 1)}_Card", cardMain);
        gameObj.name = gameObj.name.Replace("(Clone)", "");
        gameObj.GetComponent<CardData>().soNumber = id;

        //갯수 다시 확인

        CardData cardData = gameObject.GetComponent<CardData>();

        if (StageManager.data.cardInventory[id] > 1)
        {
            cardData.cardCount.enabled = true;
            cardData.cardCount.text = "X" + StageManager.data.cardInventory[id].ToString();
        }
        else if (StageManager.data.cardInventory[id] == 1) cardData.cardCount.enabled = false;
        else if (StageManager.data.cardInventory[id] == 0)
         {
             //카드 인벤토리의 수가 0 일경우 풀 반납
            cardData.cardCount.enabled = false;
             ObjectPoolManager.Instance.ResivePool($"{cardGrade.ToString().Substring(0, 1)}_Card", gameObject, cardSelect);
         }
 

        foreach (Transform child in cardSelect)
        {
            CardData data = child.GetComponent<CardData>();

            //색상 변하게 다르면
            if (child.gameObject.activeSelf && rememberGrade != data.GetCardGrade().ToString()) 
                data.gradeImage.color = new Color32(125, 125, 125, 255);
        }
        cardCount++;

    }

    public void AllResivePool()
    {
        cardCount = 0;
        rememberGrade = null;

        foreach (Transform child in cardMain)
        {
            if (!child.gameObject.activeSelf) continue;

            //카운트 끄기
            CardData cardData = child.GetComponent<CardData>();
            
            cardData.cardCount.enabled = false;
            cardData.mainImage.color = new Color32(255, 255, 255, 255);

            StageManager.data.cardInventory[cardData.soNumber]++;

            ObjectPoolManager.Instance.ResivePool(child.name,child.gameObject,cardMain);
        }

        foreach (Transform child in cardSelect)
        {
            if (!child.gameObject.activeSelf) continue;

            //카운트 끄기
            CardData cardData = child.GetComponent<CardData>();

            cardData.cardCount.enabled = false;

            ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardSelect);
        }

        
    }

    public void FusionCard(int cardCount)
    {
        if (cardCount != 10) return;

        
    }
}
