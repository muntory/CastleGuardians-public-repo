using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ButtonAnimator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum AnimationDirection
    {
        FromTop,
        FromBottom,
        FromLeft, 
        FromRight,
        None // 등장 애니메이션 사용 X
    }
    [Header("등장 애니메이션")]
    [SerializeField] 
    private AnimationDirection direction = AnimationDirection.None;
    [SerializeField]
    private float enableDuration = 0.8f;
    [SerializeField] 
    private float enableDelay = 0f;
    [SerializeField] 
    private Ease enableEaseType = Ease.OutBounce;

    [Header("클릭 다운 애니메이션 설정")]
    //[SerializeField] 
    private float scaleDown = 0.90f; 
    //[SerializeField] 
    private float pressDuration = 0.1f; 

    [Header("펀치 애니메이션 설정")]
    //[SerializeField] 
    private Vector3 punchScale = new Vector3(0.2f, 0.2f, 0.2f);
    //[SerializeField] 
    private float punchDuration = 0.15f; // 펀치 애니메이션 총 시간
    //[SerializeField] 
    private int vibrato = 1;
    //[SerializeField] 
    private float elasticity = 0.5f; 

    public UnityEvent OnClickAnimationComplete;

    private RectTransform rectTransform;
    private Vector2 originalPosition;
    private Vector3 originalScale; // 원래 크기를 저장할 변수
    private Tween currentTween;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = transform.localScale;
        originalPosition = rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        if(direction != AnimationDirection.None)
        {
            PlayEnableAnimation();
        }
    }

    // 등장 애니메이션
    public void PlayEnableAnimation()
    {
        Vector2 startPosition = GetStartPosition();
        rectTransform.anchoredPosition = startPosition;

        rectTransform.DOAnchorPos(originalPosition, enableDuration)
            .SetDelay(enableDelay)
            .SetEase(enableEaseType)
            .SetUpdate(true);
    }

    // 클릭 시 애니메이션
    public void OnPointerDown(PointerEventData eventData)
    {
        // 이전에 실행 중이던 애니메이션이 있다면 즉시 중지
        KillTween();
        currentTween = transform.DOScale(originalScale * scaleDown, pressDuration);
    }

    // 클릭 종료 시 애니메이션
    public void OnPointerUp(PointerEventData eventData)
    {
        KillTween();
        currentTween = transform.DOPunchScale(punchScale, punchDuration, vibrato, elasticity)
            .OnComplete(() => {
                transform.localScale = originalScale;
                OnClickAnimationComplete?.Invoke();
            });
    }

    private void KillTween()
    {
        if (currentTween != null && currentTween.IsActive())
        {
            currentTween.Kill();
            transform.localScale = originalScale;
        }
    }

    private Vector2 GetStartPosition()
    {
        Vector2 startPos = originalPosition;
        RectTransform canvasRect = transform.root.GetComponent<RectTransform>();

        if (canvasRect == null) return startPos;

        float offScreenAmountX = canvasRect.rect.width / 2 + rectTransform.rect.width / 2;
        float offScreenAmountY = canvasRect.rect.height / 2 + rectTransform.rect.height / 2;

        switch (direction)
        {
            case AnimationDirection.FromTop: startPos.y += offScreenAmountY; break;
            case AnimationDirection.FromBottom: startPos.y -= offScreenAmountY; break;
            case AnimationDirection.FromRight: startPos.y += offScreenAmountX; break;
            case AnimationDirection.FromLeft: startPos.y -= offScreenAmountX; break;
        }
        return startPos;
    }

    // 오브젝트가 비활성화될 때, 실행 중인 트윈을 정리합니다.
    private void OnDisable()
    {
        KillTween();
    }
}
