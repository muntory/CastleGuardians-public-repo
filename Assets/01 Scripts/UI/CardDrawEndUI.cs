using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CardDrawEndUI : PopupUIBase
{
    //플레이어 인벤토리 생각해야함
    //SO 데이터? 카드? 

    [Header("버튼 그룹")]
    [SerializeField] private Button exitButton; // 나가기 버튼

    [Header("카드 스크롤 그룹")]
    [SerializeField] private Transform cardContentParent; // 카드가 생성될 부모 Transform 

    public List<GameObject> inventory = new List<GameObject>();
    public Image darkPanel;

    private Dictionary<string, List<GameObject>> cardData = new ();

    public int drawPoint { get; private set; }
    private bool coinUse;
    private bool clickCheck;


    public void CoinSetting(bool set,int coin)
    {
        clickCheck = false;
        darkPanel.DOFade(0f, 1f).From(1f);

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

        //기존 카드 모두 반납
        foreach (Transform child in cardContentParent)
        {
            string childName = child.gameObject.name;
            int index = childName.LastIndexOf("_");
            if (index >= 0)
            {
                child.name = childName.Substring(0, index);
            }
            ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardContentParent);
        }

        //CardList Transform 가져오기
        //CardMenuUI tr = UIManager.Instance.GetUI<CardMenuUI>();
        Transform tr = transform;

        //딕셔너리 초기화
        cardData = new ();

        //빈 키 생성
        string[] keys = { "L", "E", "R", "C" };

        foreach (var key in keys)
        {
            // 키 생성
            cardData[key] = new List<GameObject>();
        }

        //갯수 세기
        int le = 0, he = 0, re = 0, no = 0;

        foreach (Transform child in tr)
        {
            if (child.name.StartsWith("L")) { le++; cardData["L"].Add(child.gameObject); }
            else if (child.name.StartsWith("E")) { he++; cardData["E"].Add(child.gameObject); }
            else if (child.name.StartsWith("R")) { re++; cardData["R"].Add(child.gameObject); }
            else if (child.name.StartsWith("C")) { no++; cardData["C"].Add(child.gameObject); }
        }

        List<GameObject> aabbxx = new ();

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
            aabbxx.Add(cardObj);

            //카드 스케일 초기화
            cardObj.transform.localScale = Vector3.one;

            CardData cardObjCardData = cardObj.GetComponent<CardData>();
            CardData copyData = cardData[grade][randomCardGradeValue].GetComponent<CardData>();

            cardObjCardData.cardScriptableObject = copyData.cardScriptableObject;
            cardObjCardData.soNumber = copyData.soNumber;
        }

        foreach (GameObject cardObj in aabbxx)
        {
            Debug.Log($"이름 : {cardObj.name}, 스크립터블 오브젝트 : {cardObj.GetComponent<CardData>().cardScriptableObject}, 위치 : {cardObj.transform.position}/{cardObj.transform.parent}");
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

        foreach (Transform childTransform in cardContentParent)
        {
            if (childTransform.gameObject.activeSelf)
            {
                string childName = childTransform.gameObject.name;
                int index = childName.LastIndexOf("_");
                if (index >= 0)
                {
                    childTransform.name = childName.Substring(0, index);
                }

                CardData gameObject = childTransform.GetComponent<CardData>();
                CardGrade grade = gameObject.GetCardGrade();

                switch (grade)
                {
                    case CardGrade.Legendary:
                        GameManager.Instance.cardList["L"].Add(childTransform.gameObject);
                        break;
                    case CardGrade.Epic:
                        GameManager.Instance.cardList["E"].Add(childTransform.gameObject);
                        break;
                    case CardGrade.Rare:
                        GameManager.Instance.cardList["R"].Add(childTransform.gameObject);
                        break;
                    case CardGrade.Common:
                        GameManager.Instance.cardList["C"].Add(childTransform.gameObject);
                        break;
                    default:
                        break;
                }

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
