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

    public bool coinUse { get; private set; }

    private bool firstCheck = false;

    public void CoinSetting(bool set)
    {
        coinUse = set;

        if (!firstCheck)
        {
            //카드 모두 가져오기
            foreach (Transform child in cardContentParent)
            {
                ObjectPoolManager.Instance.GetPool(child.name, cardContentParent);
            }


            if (coinUse)
            {
                titleText.text = "<color=#98FFCA>코인 뽑기</color>";

            }
            else if (!coinUse)
            {
                titleText.text = "<color=#FFFF00>골드 뽑기</color>";

                //골드만 사용시 L, H 등급 표시 X
                foreach (Transform child in cardContentParent)
                {
                    if (child.name.StartsWith("L") || child.name.StartsWith("H"))
                        ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardContentParent);
                }
            }
            firstCheck = true;
        }
    }

    private void OnEnable()
    {
        if (firstCheck)
        {
            //카드 모두 가져오기
            foreach (Transform child in cardContentParent)
            {
                ObjectPoolManager.Instance.GetPool(child.name, cardContentParent);
            }


            if (coinUse)
            {
                titleText.text = "<color=#98FFCA>코인 뽑기</color>";

            }
            else if (!coinUse)
            {
                titleText.text = "<color=#FFFF00>골드 뽑기</color>";

                //골드만 사용시 L, H 등급 표시 X
                foreach (Transform child in cardContentParent)
                {
                    if (child.name.StartsWith("L") || child.name.StartsWith("H"))
                        ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardContentParent);
                }
            }
        }
    }

    private void Awake()
    {
        //카드 갯수만큼 생성 하면됨
        ObjectPoolManager.Instance.CreatePool("L_Card", cardContentParent, 3);
        ObjectPoolManager.Instance.CreatePool("H_Card", cardContentParent, 5);
        ObjectPoolManager.Instance.CreatePool("R_Card", cardContentParent, 10);
        ObjectPoolManager.Instance.CreatePool("N_Card", cardContentParent, 15);

        //풀로 생성된 카드들 데이터 SO 적용
        //카드 스크립트를 따로 생성해야되나..?
        CardSettings();
    }




    private void OnDisable()
    {
        //카드 모두 반납
        foreach (Transform child in cardContentParent)
        {
            ObjectPoolManager.Instance.ResivePool(child.name,child.gameObject, cardContentParent);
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
            /*
            if (StageManager.Instance.ConsumeGold(2))
            {
                oneButton.onClick.AddListener(() => OnButtonClicked(1));
            }
            else if (StageManager.Instance.ConsumeGold(2))
            {
                tenButton.onClick.AddListener(() => OnButtonClicked(10));
            }*/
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
        
        //음 일단 보류 UI 자세히 나오고
        foreach (Transform child in cardContentParent)
        {
            switch (child.name)
            {
                case "L_Card":

                    break;
                case "H_Card":

                    break;
                case "R_Card":

                    break;
                case "N_Card":

                    break;
            }
        }
    }

}
