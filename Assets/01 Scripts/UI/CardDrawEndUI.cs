using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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

    public int drawPoint { get; private set; }
    private bool coinUse;

    public void CoinSetting(bool set,int coin)
    {
        darkPanel.DOFade(0f, 1f).From(1f);

        //코인사용유무 및 드로우 횟수 가져오기
        coinUse = set;
        drawPoint = coin;

        //카드 모두 반납
        foreach (Transform child in cardContentParent)
        {
            ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardContentParent);
        }

        Debug.Log("drawPoint : " + drawPoint);

        CardDraw(drawPoint);

        InventoryInCard();
    }


    protected override void OnOpen()
    {
        base.OnOpen();

        // 버튼에 기능 연결
        exitButton.onClick.AddListener(OnContinueButtonClicked);

    }

    protected override void OnClose()
    {
        base.OnClose();

        // 버튼 리스너를 제거하여 메모리 누수 방지
            exitButton.onClick.RemoveAllListeners();
    }

    private void OnContinueButtonClicked()
    {
        // UIManager에게 팝업을 닫아달라고 요청
            UIManager.Instance.ClosePopupUI();
    }


    private void CardDraw(int set)
    {
        //뽑기 횟수없으면 리턴
        if (set < 1) return;

        //CardDrawUI Transform 가져오기
        Transform tr = UIManager.Instance.GetUI<CardDrawUI>().cardContentParent;

        Dictionary<string, List<GameObject>> cardData = new Dictionary<string, List<GameObject>>();

        //빈 키 생성
        string[] keys = { "L", "E", "R", "C" };

        foreach (var key in keys)
        {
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

        // 풀 없을시 생성 (카드 껍데기만)
        if (!ObjectPoolManager.Instance.ContainsPool("L_Card", cardContentParent))
            ObjectPoolManager.Instance.CreatePool("L_Card", cardContentParent);

        if (!ObjectPoolManager.Instance.ContainsPool("E_Card", cardContentParent))
            ObjectPoolManager.Instance.CreatePool("E_Card", cardContentParent);

        if (!ObjectPoolManager.Instance.ContainsPool("R_Card", cardContentParent))
            ObjectPoolManager.Instance.CreatePool("R_Card", cardContentParent);

        if (!ObjectPoolManager.Instance.ContainsPool("C_Card", cardContentParent))
            ObjectPoolManager.Instance.CreatePool("C_Card", cardContentParent);

        for (int i = 0; i < set; i++)
        {
            //카드 확률
            float randomValue = Random.Range(0.01f, 100f);

            //카드 확률 등급 string 리턴
            string grade = CardGrades(randomValue, coinUse);

            //나온 카드 등급만큼 랜덤 수 찾기
            int randomCardGradeValue = Random.Range(0, cardData[grade].Count);

            GameObject cardObj = ObjectPoolManager.Instance.GetPool($"{grade}_Card", cardContentParent);

            //카드 스케일 초기화
            cardObj.transform.localScale = Vector3.one;

            CardData cardObjCardData = cardObj.GetComponent<CardData>();
            CardData copyData = cardData[grade][randomCardGradeValue].GetComponent<CardData>();

            cardObjCardData.cardScriptableObject = copyData.cardScriptableObject;
            cardObjCardData.soNumber = copyData.soNumber;
         }

        /*
        foreach (Transform dotweenObj in cardContentParent)
        {
            Transform current = dotweenObj;

            current.DOScale(Vector3.one * 1.5f, 0.3f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                current.DOScale(Vector3.one, 0.3f).SetEase(Ease.InBack).SetLink(current.gameObject);
             });
        }*/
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
                CardData gameObject = childTransform.GetComponent<CardData>();
                CardGrade grade = gameObject.GetCardGrade();

                Debug.Log(grade);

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
