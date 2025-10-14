using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class CardDrawEndUI : PopupUIBase
{
    //플레이어 인벤토리 생각해야함
    //SO 데이터? 카드? 
    
    [Header("버튼 그룹")]
    [SerializeField] private Button exitButton; // 나가기 버튼

    [Header("카드 스크롤 그룹")]
    [SerializeField] private Transform cardContentParent; // 카드가 생성될 부모 Transform (Content 오브젝트)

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

        //카드깡 인벤토리 초기화
        inventory = new List<GameObject>();

        //카드 모두 반납
        foreach (Transform child in cardContentParent)
        {
            ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardContentParent);
        }

        Debug.Log("drawPoint : " + drawPoint);

        CardDraw(drawPoint);

        inventory = InventoryInCard();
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
        if (set < 1) return;

        //CardDrawUI Transform 가져오기
        Transform tr = UIManager.Instance.GetUI<CardDrawUI>().cardContentParent;

        Dictionary<string, List<GameObject>> cardData = new Dictionary<string, List<GameObject>>();
        GameObject card = null;
        float delays = 0f;

        string[] keys = { "L", "H", "R", "N" };

        foreach (var key in keys)
        {
            cardData[key] = new List<GameObject>();
        }

        //갯수 세기
        int le = 0, he = 0, re = 0, no = 0;

        foreach (Transform child in tr)
        {
            if (child.name.StartsWith("L")) { le++; cardData["L"].Add(child.gameObject); }
            else if (child.name.StartsWith("H")) { he++; cardData["H"].Add(child.gameObject); }
            else if (child.name.StartsWith("R")) { re++; cardData["R"].Add(child.gameObject); }
            else if (child.name.StartsWith("N")) { no++; cardData["N"].Add(child.gameObject); }
        }

        Debug.Log($"Le : {le} He : {he} Re : {re} No : {no}");

        // 풀 생성
        if (!ObjectPoolManager.Instance.ContainsPool("L_Card", cardContentParent))
            ObjectPoolManager.Instance.CreatePool("L_Card", cardContentParent);

        if (!ObjectPoolManager.Instance.ContainsPool("H_Card", cardContentParent))
            ObjectPoolManager.Instance.CreatePool("H_Card", cardContentParent);

        if (!ObjectPoolManager.Instance.ContainsPool("R_Card", cardContentParent))
            ObjectPoolManager.Instance.CreatePool("R_Card", cardContentParent);

        if (!ObjectPoolManager.Instance.ContainsPool("N_Card", cardContentParent))
            ObjectPoolManager.Instance.CreatePool("N_Card", cardContentParent);

        for (int i = 0; i < set; i++)
        {
            float randomValue = Random.Range(0.01f, 100f);
            

            //확률 관련
            if (coinUse)
            {
                if (randomValue <= 0.01f)
                {
                    int rands = Random.Range(0, cardData["L"].Count);

                    //풀 생성할때 CardDraw에 있는 GameObject를 가져와서 하는방식이라
                    //해당 게임오브젝트에서 어드레서블 키값을 가져와서 해결해야할듯
                    //cardData["L"][rands] << 예시로 해당 오브젝트가 제대로된 카드 정보
                    //지금은 임시로 적용
                    card = ObjectPoolManager.Instance.GetPool("L_Card", cardContentParent);
                    CardAnimation(card,delays);
                }
                else if (randomValue > 0.01f && randomValue <= 3.0f)
                {
                    int rands = Random.Range(0, cardData["H"].Count);
                    card = ObjectPoolManager.Instance.GetPool("H_Card", cardContentParent);
                    CardAnimation(card, delays);
                }
                else if (randomValue > 3.0f && randomValue <= 15.0f)
                {
                    int rands = Random.Range(0, cardData["R"].Count);
                    card = ObjectPoolManager.Instance.GetPool("R_Card", cardContentParent);
                    CardAnimation(card, delays);
                }
                else if (randomValue > 15.0f && randomValue <= 100f)
                {
                    int rands = Random.Range(0, cardData["N"].Count);
                    card = ObjectPoolManager.Instance.GetPool("N_Card", cardContentParent);
                    CardAnimation(card, delays);
                }
            }
            else
            {
                if (randomValue <= 5.0f)
                {
                    int rands = Random.Range(0, cardData["R"].Count);
                    card = ObjectPoolManager.Instance.GetPool("R_Card", cardContentParent);
                    CardAnimation(card, delays);
                }
                else if (randomValue > 5.0f && randomValue <= 100.0f)
                {
                    int rands = Random.Range(0, cardData["N"].Count);
                    card = ObjectPoolManager.Instance.GetPool("N_Card", cardContentParent);
                    CardAnimation(card, delays);
                }
            }
            delays += 0.5f;
            drawPoint--;
        }
    }

    private void CardAnimation(GameObject caard,float delays,bool high = false)
    {
        Sequence cardAnimationSequence = DOTween.Sequence();

        cardAnimationSequence.Append(caard.transform.DOScale(Vector3.one * 1.5f, 0.3f).SetEase(Ease.OutBack).SetDelay(delays));
        cardAnimationSequence.Append(caard.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.InBack));
    }

    //활성화되어 있는 게임오브젝트 인벤토리에 넣기
    private List<GameObject> InventoryInCard()
    {
        foreach (Transform transforms in cardContentParent)
        {
            if (transform.gameObject.activeSelf)
            {
                inventory.Add(transforms.gameObject);
            }
        }

        return inventory;
    }
}
