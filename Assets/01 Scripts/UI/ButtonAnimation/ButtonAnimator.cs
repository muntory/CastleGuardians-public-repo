using DG.Tweening;
using System.Collections;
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
    private Vector3 originalLocalPosition;
    private Vector3 originalScale; // 원래 크기를 저장할 변수
    private Tween currentTween;
    private bool hasPositionBeenStored = false; // 위치가 저장됬는지 확인하는 변수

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

    // 오브젝트가 비활성화될 때, 실행 중인 트윈을 정리합니다.
    private void OnDisable()
    {
        KillTween();
    }
}
