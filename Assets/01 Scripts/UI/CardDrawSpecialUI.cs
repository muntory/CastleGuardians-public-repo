using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class CardDrawSpecialUI : PopupUIBase
{
    [Header("버튼 그룹")]
    [SerializeField] private Button exitButton; // 나가기 버튼
    [SerializeField] private Button cardClickButton; 

    [Header("텍스트")]
    [SerializeField] private TextMeshProUGUI textSet;

    [Header("카드 이미지 Object")]
    [SerializeField] private GameObject image;

    [Header("카드 부모 Object")]
    [SerializeField] private GameObject targetUI;

    [Header("끄는 오브젝트")]
    [SerializeField] private GameObject exitObject;

    private RectTransform rectTransform;
    private Image cardImage;
    private Animator animator;

    private Image targeImage;
        
    private bool clickCheck;
    private bool firstCheck;

    [Header("설정")]
    public bool animationPlay;
    public string cardGrade;
    public string cardDesciption;

    private Tween shakeTween;

    private void OnEnable()
    {
        if (firstCheck)
        {
            clickCheck = false;
            StartShaking();
        }
        else
        {
            rectTransform = image.GetComponent<RectTransform>();
            targeImage = targetUI.GetComponent<Image>();
            cardImage = image.GetComponent<Image>();
            animator = image.GetComponent<Animator>();
        }
    }

    protected override void OnOpen()
    {
        base.OnOpen();

        if (!firstCheck) return;
        // 버튼에 기능 연결
        exitButton.onClick.AddListener(OnContinueButtonClicked);
        cardClickButton.onClick.AddListener(CardClicked);

    }
    protected override void OnClose()
    {
        base.OnClose();

        if (!firstCheck)
        {
            firstCheck = true;
            return;
        }
        // 버튼 리스너를 제거하여 메모리 누수 방지

        exitButton.onClick.RemoveAllListeners();
        cardClickButton.onClick.RemoveAllListeners();
    }

    private void OnContinueButtonClicked()
    {
        if (!clickCheck) return;

        // UIManager에게 팝업을 닫아달라고 요청
        animationPlay = true;
        UIManager.Instance.ClosePopupUI();
    }

    private void StartShaking()
    {
        Debug.Log("흔들기");
        textSet.enabled = false;
        exitObject.SetActive(false);

        cardImage.sprite = ResourceManager.Instance.Load<Sprite>("FlibCard_E");

        shakeTween = rectTransform
    .DORotateQuaternion(
        Quaternion.Euler(0, 0, 7f), 0.3f)
    .SetLoops(-1, LoopType.Yoyo)
    .SetEase(Ease.InOutSine);
    }

    public void CardClicked()
    {
        if (shakeTween != null && shakeTween.IsActive())
        {
            shakeTween.Kill(); // 트윈 종료
            rectTransform.rotation = Quaternion.identity; // 회전 초기화

            targeImage.enabled = false;
            animator.enabled = true;

            //애니메이션 실행
            if (cardGrade == "L")
                cardImage.sprite = ResourceManager.Instance.Load<Sprite>("FlibCard_L");

            animator.Play("CardFlib0", 0);
            StartCoroutine(ChangeImage(0.5f));
        }
    }
    
    private IEnumerator ChangeImage(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (cardGrade == "L")
            cardImage.sprite = ResourceManager.Instance.Load<Sprite>("Legendary");
        else if (cardGrade == "E")
            cardImage.sprite = ResourceManager.Instance.Load<Sprite>("Epic");
        else if (cardGrade == "R")
            cardImage.sprite = ResourceManager.Instance.Load<Sprite>("Rare");
        else
            cardImage.sprite = ResourceManager.Instance.Load<Sprite>("Common");

        Debug.Log("카드변경");

        yield return new WaitForSeconds(0.3f);

        Debug.Log(cardDesciption);

        animator.enabled = false;
        textSet.enabled = true;

        //카드 정보
        textSet.text = cardDesciption;

        targeImage.enabled = true;
        clickCheck = true;

        exitObject.SetActive(true);
    }
}
