using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class CardMenuUI : PopupUIBase
{
    [SerializeField] private TextMeshProUGUI titleText;

    [Header("버튼 그룹")]
    [SerializeField] private Button goldButton; // 골드
    [SerializeField] private Button coinButton; // 코인
    [SerializeField] private Button exitButton; // 나가기 버튼

    private float colorTime = 1f;

    void OnEnable()
    {
        InvokeRepeating("ColorChange", 0f, 1f);
        titleText.transform.DOScale(1.1f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
    }

    void OnDisable()
    {
        DOTween.Kill(titleText);
    }

    protected override void OnOpen()
    {
        base.OnOpen();

        // 버튼에 기능 연결
        exitButton.onClick.AddListener(OnContinueButtonClicked);
        goldButton.onClick.AddListener(() => OnGCButtonClicked(false));
        coinButton.onClick.AddListener(() => OnGCButtonClicked(true));
    }

    protected override void OnClose()
    {
        base.OnClose();

        // 버튼 리스너를 제거하여 메모리 누수 방지
        exitButton.onClick.RemoveAllListeners();
        goldButton.onClick.RemoveAllListeners();
        coinButton.onClick.RemoveAllListeners();
    }

    private void OnContinueButtonClicked()
    {
        // UIManager에게 팝업을 닫아달라고 요청
        UIManager.Instance.ClosePopupUI();
    }

    private void OnGCButtonClicked(bool set)
    {
        UIManager.Instance.GetUI<CardDrawUI>().CoinSetting(set);
        UIManager.Instance.OpenPopupUI<CardDrawUI>();
        

    }

    private void ColorChange()
    {
        titleText.DOColor(new Color(Random.value, Random.value, Random.value), colorTime)
                 .SetEase(Ease.Linear);
       
    }

}
