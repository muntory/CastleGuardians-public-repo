using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ButtonAnimator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("애니메이션 설정")]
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

    private Tween currentTween;
    private Vector3 originalScale; // 원래 크기를 저장할 변수

    private void Awake()
    {
        originalScale = transform.localScale; 
    }

    
    public void OnPointerDown(PointerEventData eventData)
    {
        // 이전에 실행 중이던 애니메이션이 있다면 즉시 중지하고, 원래 크기로 되돌림 (중요!)
        if (currentTween != null && currentTween.IsActive())
        {
            currentTween.Kill();
            transform.localScale = originalScale;
        }

        currentTween = transform.DOScale(originalScale * scaleDown, pressDuration);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (currentTween != null && currentTween.IsActive())
        {
            currentTween.Kill();
            transform.localScale = originalScale;
        }

        currentTween = transform.DOPunchScale(punchScale, punchDuration, vibrato, elasticity)
            .OnComplete(() => {
                transform.localScale = originalScale;
                OnClickAnimationComplete?.Invoke();
            });
    }

    // 오브젝트가 비활성화될 때, 실행 중인 트윈을 정리합니다.
    private void OnDisable()
    {
        if (currentTween != null && currentTween.IsActive())
        {
            currentTween.Kill();
            transform.localScale = originalScale; // 애니메이션 중 끊겼을 때 원래 크기로 복원
        }
    }
}
