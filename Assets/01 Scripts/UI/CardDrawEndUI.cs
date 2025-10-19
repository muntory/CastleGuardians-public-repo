using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CardDrawEndUI : PopupUIBase
{
    [Header("버튼 그룹")]
    [SerializeField] private Button exitButton; // 나가기 버튼

    [Header("카드 스크롤 그룹")]
    [SerializeField] private Transform cardContentParent; // 카드가 생성될 부모 Transform 

    public List<GameObject> inventory = new List<GameObject>();
    public Image darkPanel;

    private Dictionary<string, List<ScriptableObject>> cardData = new ();

    public int drawPoint { get; private set; }
    private bool coinUse;
    private bool clickCheck;

    public void CoinSetting(bool set,int coin)
    {
        clickCheck = false;

        //코인사용유무 및 드로우 횟수 가져오기
        coinUse = set;
        drawPoint = coin;

        Invoke("CardSettings", 0.3f);
    }

    protected override void OnOpen()
    {
        base.OnOpen();

        // 버튼에 기능 연결
        exitButton.onClick.AddListener(OnContinueButtonClicked);

    }

    protected override void OnClose()
    {
        if (!clickCheck) return;

        base.OnClose();
        // 버튼 리스너를 제거하여 메모리 누수 방지
            exitButton.onClick.RemoveAllListeners();
    }

    private void OnContinueButtonClicked()
    {
        if (!clickCheck) return;

        // UIManager에게 팝업을 닫아달라고 요청

        UIManager.Instance.ClosePopupUI();
    }

    private void CardSettings()
    {
        StartCoroutine(CardDraw(drawPoint));
    }

    private IEnumerator CardDraw(int set)
    {
        //뽑기 횟수없으면 리턴
        if (set < 1) yield break;

        if(cardContentParent.childCount > 0)
        //기존 카드 모두 반납
            foreach (Transform child in cardContentParent)
            {
                ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardContentParent);
            }

        //CardList SO Data 가져오기
        CardMenuUI getSOData = UIManager.Instance.GetUI<CardMenuUI>();
        List<ScriptableObject> soData = getSOData.cardDatas;

        //딕셔너리 초기화
        cardData = new ();

        //빈 키 생성
        string[] keys = { "L", "E", "R", "C" };

        foreach (var key in keys)
        {
            // 키 생성
            cardData[key] = new List<ScriptableObject>();
        }

        //갯수 세기
        int le = 0, he = 0, re = 0, no = 0;
        
        foreach (ScriptableObject so in soData)
        {
            if (so is StructureSO structure)
            {
                if (structure.cardGrade == CardGrade.Legendary) { le++; cardData["L"].Add(so); }
                else if (structure.cardGrade == CardGrade.Epic) { he++; cardData["E"].Add(so); }
                else if (structure.cardGrade == CardGrade.Rare) { re++; cardData["R"].Add(so); }
                else if (structure.cardGrade == CardGrade.Common) { no++; cardData["C"].Add(so); }

            }
            else if (so is BaseWeaponSO weapon)
            {
                if (weapon.cardGrade == CardGrade.Legendary) { le++; cardData["L"].Add(so); }
                else if (weapon.cardGrade == CardGrade.Epic)  { he++; cardData["E"].Add(so); }
                else if (weapon.cardGrade == CardGrade.Rare)  { re++; cardData["R"].Add(so); }
                else if (weapon.cardGrade == CardGrade.Common) { no++; cardData["C"].Add(so); }
            }
        }


        for (int i = 0; i < set; i++)
        {
            yield return new WaitForSeconds(0.02f);
            //카드 확률
            float randomValue = Random.Range(0f, 100f);

            //카드 확률 등급 string 리턴
            string grade = CardGrades(randomValue, coinUse);

            //나온 카드 등급만큼 랜덤 수 찾기
            int randomCardGradeValue = Random.Range(0, cardData[grade].Count);

            // 풀 없을시 생성
            if (!ObjectPoolManager.Instance.ContainsPool($"{grade}_Card", cardContentParent))
                ObjectPoolManager.Instance.CreatePool($"{grade}_Card", cardContentParent);

            GameObject cardObj = ObjectPoolManager.Instance.GetPool($"{grade}_Card", cardContentParent);

            cardObj.name = $"{grade}_Card_{i}";

            //카드 스케일 초기화
            cardObj.transform.localScale = Vector3.one;

            CardData cardObjCardData = cardObj.GetComponent<CardData>();

            cardObjCardData.cardScriptableObject = cardData[grade][randomCardGradeValue];

            //SoNumber 넣기
            if (cardData[grade][randomCardGradeValue] is StructureSO structure)
                cardObjCardData.soNumber = structure.soNumber;            
            else if (cardData[grade][randomCardGradeValue] is BaseWeaponSO weapon)
                cardObjCardData.soNumber = weapon.soNumber;

        }

        yield return null;
        InventoryInCard();
        clickCheck = true;
    }

    private string CardGrades(float value, bool iscoins)
    {
        if (iscoins)
        {
            if (value <= 0.01f) return "L";
            else if (value <= 3f) return "E";
            else if (value <= 15f) return "R";
            else return "C";
        }
        else
        {
            if (value <= 5f) return "R";
            else return "C";
        }
    }

 
    //활성화되어 있는 게임오브젝트 인벤토리에 넣기
    private void InventoryInCard()
    {
        inventory.Clear();

        ScriptableObject soData;

        foreach (Transform childTransform in cardContentParent)
        {
            soData = null;

            if (childTransform.gameObject.activeSelf)
            {
                string childName = childTransform.gameObject.name;
                int index = childName.LastIndexOf("_");
                if (index >= 0)
                {
                    childTransform.name = childName.Substring(0, index);
                }

                CardData gameObject = childTransform.GetComponent<CardData>();

                soData = Instantiate(gameObject.cardScriptableObject);

                char key = gameObject.GetCardGrade().ToString()[0];

                GameManager.Instance.cardList[key.ToString()].Add(soData);

                //확인용
                if(key.ToString() == "L") GameManager.Instance.lCard.Add(soData);
                else if (key.ToString() == "E") GameManager.Instance.eCard.Add(soData);
                else if (key.ToString() == "R") GameManager.Instance.rCard.Add(soData);
                else if (key.ToString() == "C") GameManager.Instance.cCard.Add(soData);

                //SO 키 있는지 확인
                if (GameManager.Instance.cardNumber.ContainsKey(gameObject.soNumber))
                {
                    GameManager.Instance.cardNumber[gameObject.soNumber]++;
                }
                else
                {
                    GameManager.Instance.cardNumber[gameObject.soNumber] = new();
                    GameManager.Instance.cardNumber[gameObject.soNumber]++;
                }
               
            }
        }
    }

}
