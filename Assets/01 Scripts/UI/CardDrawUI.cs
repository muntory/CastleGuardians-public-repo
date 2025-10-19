using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardDrawUI : PopupUIBase
{

    [Header("버튼 그룹")]
    [SerializeField] private Button exitButton; // 나가기 버튼
    [SerializeField] private Button drawButton;

    [Header("텍스트")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI probabilityText;

    [Header("이미지")]
    [SerializeField] private Image mainImage;

    public bool coinUse = false;
    public int drawPoint = 0;


    public void CoinSetting(bool set, int coin)
    {
        UIManager.Instance.GetUI<CardMenuUI>().ResetViewGoldCoin();

        //코인사용유무 및 드로우 횟수 가져오기
        coinUse = set;
        drawPoint = coin;

        //세팅
        string textSetting;
        string textSetting2;
        Sprite getImage;

        if (coinUse)
        {
            textSetting = "<color=#25FFE8>코인 뽑기</color>";
            textSetting2 = "<color=#D59434>전설</color> : 0.01% <color=#9A6BC5> 영웅</color> : 3% \n<color=#50946E>희귀</color> : 15%  <color=#7F7F7F>일반</color> : 81.99%";

            if (drawPoint >= 10)
                getImage = ResourceManager.Instance.Load<Sprite>("Card_3");
            else
                getImage = ResourceManager.Instance.Load<Sprite>("Card_2");
        }
        else
        {
            textSetting = "<color=#FFD300>골드 뽑기</color>";
            textSetting2 = "<color=#50946E>희귀</color> : 5%  <color=#7F7F7F>일반</color> : 95%";

            if (drawPoint >= 10)
                getImage = ResourceManager.Instance.Load<Sprite>("Card_1");
            else
                getImage = ResourceManager.Instance.Load<Sprite>("Card_0");
        }

        titleText.text = textSetting;
        probabilityText.text = textSetting2;
        mainImage.sprite = getImage;
    }

    protected override void OnOpen()
    {
        base.OnOpen();

        // 버튼에 기능 연결
        exitButton.onClick.AddListener(OnContinueButtonClicked);

        //뽑기
        //drawButton.onClick.AddListener(() => OnButtonClicked(1));

    }

    protected override void OnClose()
    {
        base.OnClose();

        // 버튼 리스너를 제거하여 메모리 누수 방지
        exitButton.onClick.RemoveAllListeners();
        drawButton.onClick.RemoveAllListeners();
    }

    private void OnContinueButtonClicked()
    {
        // UIManager에게 팝업을 닫아달라고 요청
        UIManager.Instance.ClosePopupUI();
    }

}
