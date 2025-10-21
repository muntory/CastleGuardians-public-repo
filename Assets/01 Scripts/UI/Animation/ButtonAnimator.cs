using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ButtonAnimator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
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
    private Vector3 originalLocalPosition;
    private Vector3 originalScale; // 원래 크기를 저장할 변수
    private Tween currentTween;
    private bool hasPositionBeenStored = false; // 위치가 저장됬는지 확인하는 변수

    private bool isPointerDown = false;     // 포인터가 현재 버튼을 누르고 있는지
    private bool isPointerInside = false;   // 포인터가 현재 버튼 범위 안에 있는지

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = transform.localScale;
    }

    //private void Start()
    //{
    //    transform.DOScale(originalScale * 1.5f, 1f).SetLoops(-1, LoopType.Yoyo); // 테스트 코드
    //    Debug.Log($"[{gameObject.name}] DoTween Test Fired!");
    //}

    private void OnEnable()
    {
        if(direction != AnimationDirection.None)
        {
            StartCoroutine(PlayEnableAnimationCoroutine());
        }
    }

    // 등장 애니메이션 (코루틴으로 1프레임 기다리면서 Layout Group의 계산을 완료한 후 초기 위치를 잡을 수 있도록 수정)
    public IEnumerator PlayEnableAnimationCoroutine()
    {
        CanvasGroup canvasGroup = GetComponentInParent<CanvasGroup>();
        if(canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0;

        yield return null;

        if(!hasPositionBeenStored)
        {
            originalLocalPosition = rectTransform.localPosition;
            hasPositionBeenStored = true;
        }

        Vector3 startPosition = GetStartPosition(originalLocalPosition);
        rectTransform.localPosition = startPosition;

        canvasGroup.alpha = 1;
        rectTransform.DOLocalMove(originalLocalPosition, enableDuration)
            .SetDelay(enableDelay)
            .SetEase(enableEaseType)
            .SetUpdate(true);
    }

    private Vector3 GetStartPosition(Vector3 origin)
    {
        Vector3 startPos = origin;
        float offScreenAmount = 100f;

        switch (direction)
        {
            case AnimationDirection.FromTop: startPos.y += offScreenAmount; break;
            case AnimationDirection.FromBottom: startPos.y -= offScreenAmount; break;
            case AnimationDirection.FromRight: startPos.x += offScreenAmount; break;
            case AnimationDirection.FromLeft: startPos.x -= offScreenAmount; break;
        }
        return startPos;
    }

    // 클릭 시 애니메이션
    public void OnPointerDown(PointerEventData eventData)
    {
        // 이전에 실행 중이던 애니메이션이 있다면 즉시 중지
        KillTween();
        currentTween = transform.DOScale(originalScale * scaleDown, pressDuration);

        isPointerDown = true;
        isPointerInside = true;
    }

    // 포인터가 버튼 영역 안으로 들어왔을 때
    public void OnPointerEnter(PointerEventData eventData)
    { 
        if(isPointerDown)
        {
            isPointerInside = true;
            KillTween();
            currentTween = transform.DOScale(originalScale * scaleDown, pressDuration);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(isPointerDown)
        {
            isPointerInside = false;
        }
    }

    // 클릭 종료 시 애니메이션
    public void OnPointerUp(PointerEventData eventData)
    {
        //KillTween();
        //currentTween = transform.DOPunchScale(punchScale, punchDuration, vibrato, elasticity)
        //    .OnComplete(() => {
        //        transform.localScale = originalScale;
        //        OnClickAnimationComplete?.Invoke();
        //    });
        if(isPointerDown && isPointerInside)
        {
            OnClickAnimationComplete?.Invoke(); // 기능 수행

            KillTween(); // 애니메이션 실행
            currentTween = transform.DOPunchScale(punchScale, pressDuration, vibrato, elasticity)
                .OnComplete(() => {
                transform.localScale = originalScale;
                });
        }
        else
        {
            // 드래그 오프 후 땠을 때는 기능 수행을 하지 않는다.
            KillTween();
            transform.localScale = originalScale;
        }

        isPointerDown = false;
        isPointerInside = false;
    }

    private void KillTween()
    {
        if (currentTween != null && currentTween.IsActive())
        {
            currentTween.Kill();
            transform.localScale = originalScale;
        }
    }

    // 오브젝트가 비활성화될 때, 실행 중인 트윈을 정리합니다.
    private void OnDisable()
    {
        KillTween();
    }
}
