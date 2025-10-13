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
    [SerializeField] private Transform cardContentParent; // 카드가 생성될 부모 Transform (Content 오브젝트)
    [SerializeField] private GameObject cardSlotPrefab;   // 카드 UI 프리팹 (아직 없음)

    public bool coinUse = false;

    private void Awake()
    {
        ObjectPoolManager.Instance.CreatePool("L_Card", cardContentParent, 3);
        ObjectPoolManager.Instance.CreatePool("H_Card", cardContentParent, 5);
        ObjectPoolManager.Instance.CreatePool("R_Card", cardContentParent, 10);
        ObjectPoolManager.Instance.CreatePool("N_Card", cardContentParent, 15);
    }

    private void OnEnable()
    {
        //카드 모두 가져오기
        foreach (Transform child in cardContentParent)
        {
            ObjectPoolManager.Instance.GetPool(child.name, cardContentParent);
        }

        Debug.Log(coinUse);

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
}
