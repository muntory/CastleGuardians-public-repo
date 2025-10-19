using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardMenuUI : PopupUIBase
{
    [SerializeField] private TextMeshProUGUI titleText;

    [Header("버튼 그룹")]
    [SerializeField] private Button goldButton; // 골드
    [SerializeField] private Button goldButton2; // 골드
    [SerializeField] private Button coinButton; // 코인
    [SerializeField] private Button coinButton2; // 코인
    [SerializeField] private Button exitButton; // 나가기 버튼

    [Header("재화")]
    [SerializeField] private TextMeshProUGUI goldText; 
    [SerializeField] private TextMeshProUGUI coinText;

    [Header("카드 위치")]
    public Transform cardList;

    private void OnEnable()
    {
        goldText.text = StageManager.data.Gold.ToString();
        //코?인
        //coinText.text = StageManager.data.;
    }



    protected override void OnOpen()
    {
        base.OnOpen();

        // 버튼에 기능 연결
        exitButton.onClick.AddListener(OnContinueButtonClicked);

        //골드 
        goldButton.onClick.AddListener(() => OnButtonClicked(1));
        goldButton2.onClick.AddListener(() => OnButtonClicked(10));

        //코인
        coinButton.onClick.AddListener(() => OnButtonClicked(1,true));
        coinButton2.onClick.AddListener(() => OnButtonClicked(10,true));

    }

    private void OnButtonClicked(int set,bool coin = false)
    {
        //골드,코인 소모
        //if (!coin && StageManager.Instance.ConsumeGold(2 * set) )
        {
            
            UIManager.Instance.GetUI<CardDrawUI>().CoinSetting(coin, set);
            UIManager.Instance.OpenPopupUI<CardDrawUI>();
        }
        //else if (coin && * StageManager.Instance.ConsumeCoin(1 * set))
        {
           // UIManager.Instance.GetUI<CardDrawUI>().CoinSetting(coin, set);
           //UIManager.Instance.OpenPopupUI<CardDrawUI>();
        }
        //else 
        {
            //코인 또는 골드가 없다
            //그럼 UI에 표기
        }
    }

    protected override void OnClose()
    {
        base.OnClose();

        // 버튼 리스너를 제거하여 메모리 누수 방지
        exitButton.onClick.RemoveAllListeners();
        goldButton.onClick.RemoveAllListeners();
        goldButton2.onClick.RemoveAllListeners();
        coinButton.onClick.RemoveAllListeners();
        coinButton2.onClick.RemoveAllListeners();
    }

    private void OnContinueButtonClicked()
    {
        // UIManager에게 팝업을 닫아달라고 요청
        UIManager.Instance.ClosePopupUI();
    }

    public void ResetViewGoldCoin()
    {
        goldText.text = StageManager.data.Gold.ToString();
        //코?인
        //coinText.text = StageManager.data.;
    }

}
