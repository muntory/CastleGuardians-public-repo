using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;
using System.Collections;

public class LoadingUIAnimator : MonoBehaviour
{
    [Header("UI 요소")]
    [SerializeField] private RectTransform leftDoor;
    [SerializeField] private RectTransform rightDoor;
    [SerializeField] private RectTransform fullScreenBackground;
    [SerializeField] private RectTransform loadingIcon;
    [SerializeField] private Image loadingIconImage;

    [Header("애니메이션 세팅")]
    [SerializeField] private float doorCloseDuration = 0.5f;
    [SerializeField] private Ease doorCloseEase = Ease.OutExpo;
    [SerializeField] private float doorImpactOvershoot = 20f;
    [SerializeField] private float doorImpactDuration = 0.15f;
    [SerializeField] private Ease doorImpactEase = Ease.OutQuad;
    [SerializeField] private float backgroundSlideDuration = 0.6f;
    [SerializeField] private Ease backgroundSlideEase = Ease.OutCubic;
    [SerializeField] private float iconPopInDelay = 0.1f;
    [SerializeField] private float iconPopInScale = 1.2f;
    [SerializeField] private float iconPopInDuration = 0.3f;
    [SerializeField] private Ease iconPopInEase = Ease.OutBack;
    [SerializeField] private float iconRotateSpeed = -360f;
    [SerializeField] private float iconPopOutScale = 1.2f;
    [SerializeField] private float iconPopOutDuration = 0.3f;
    [SerializeField] private Ease iconPopOutEase = Ease.InBack;
    [SerializeField] private float doorOpenDelay = 0.1f;
    [SerializeField] private float doorOpenDuration = 0.5f;
    [SerializeField] private Ease doorOpenEase = Ease.InExpo;
    [SerializeField] private float doorRecoilOvershoot = 30f;
    [SerializeField] private float doorRecoilDuration = 0.2f;
    [SerializeField] private Ease doorRecoilEase = Ease.OutQuad;
    [SerializeField] private float backgroundSlideDownDuration = 0.6f;
    [SerializeField] private Ease backgroundSlideDownEase = Ease.InCubic;
    [SerializeField] private float finalFadeOutDuration = 0.3f; // 전체 페이드 아웃

    private Vector2 leftDoorClosedPos, rightDoorClosedPos, leftDoorOpenPos, rightDoorOpenPos;
    private Vector2 backgroundOpenedPos, backgroundClosedPos;
    private Sequence loadingIconRotateSequence;
    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        _canvasGroup = GetComponentInParent<CanvasGroup>(); // 부모의 CanvasGroup 참조

        // --- 초기 위치 계산 ---
        if (leftDoor != null)
        {
            leftDoorClosedPos = leftDoor.anchoredPosition;
            leftDoorOpenPos = new Vector2(leftDoorClosedPos.x - leftDoor.rect.width, leftDoorClosedPos.y);
            // 초기 상태는 열려 있도록 설정 (애니메이션 시작 시 적용)
        }
        if (rightDoor != null)
        {
            rightDoorClosedPos = rightDoor.anchoredPosition;
            rightDoorOpenPos = new Vector2(rightDoorClosedPos.x + rightDoor.rect.width, rightDoorClosedPos.y);
        }
        if (fullScreenBackground != null)
        {
            backgroundOpenedPos = fullScreenBackground.anchoredPosition;
            // 캔버스 높이 기반 계산 (이전 코드 참고)
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            float canvasHeight = 1920f; // 기본값
            if (parentCanvas != null && parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                CanvasScaler scaler = parentCanvas.GetComponent<CanvasScaler>();
                if (scaler != null && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
                {
                    canvasHeight = scaler.referenceResolution.y;
                }
                else { canvasHeight = parentCanvas.GetComponent<RectTransform>().rect.height; }
            }
            else if (parentCanvas != null) { canvasHeight = parentCanvas.GetComponent<RectTransform>().rect.height; }
            backgroundClosedPos = new Vector2(backgroundOpenedPos.x, backgroundOpenedPos.y - canvasHeight);
        }
    }

    // UI를 초기 상태로 설정
    public void SetInitialState()
    {
        // DOTween Kill은 LoadingUIManager가 담당
        if (leftDoor != null) leftDoor.anchoredPosition = leftDoorOpenPos;
        if (rightDoor != null) rightDoor.anchoredPosition = rightDoorOpenPos;
        if (fullScreenBackground != null) fullScreenBackground.anchoredPosition = backgroundClosedPos;
        if (loadingIconImage != null) loadingIconImage.color = new Color(loadingIconImage.color.r, loadingIconImage.color.g, loadingIconImage.color.b, 0f);
        if (loadingIcon != null) loadingIcon.localScale = Vector3.zero;
        if (loadingIconRotateSequence != null && loadingIconRotateSequence.IsActive()) loadingIconRotateSequence.Kill();
        loadingIconRotateSequence = null;
    }

    // 창문 닫기 애니메이션
    public void PlayCloseAnimation(Action onComplete)
    {
        Sequence closeSequence = DOTween.Sequence().SetUpdate(true);

        // 문 닫기 (Overshoot)
        if (leftDoor != null) closeSequence.Join(leftDoor.DOAnchorPosX(leftDoorClosedPos.x + doorImpactOvershoot, doorCloseDuration).SetEase(doorCloseEase));
        if (rightDoor != null) closeSequence.Join(rightDoor.DOAnchorPosX(rightDoorClosedPos.x - doorImpactOvershoot, doorCloseDuration).SetEase(doorCloseEase));
        // 배경 올리기
        if (fullScreenBackground != null) closeSequence.Join(fullScreenBackground.DOAnchorPos(backgroundOpenedPos, backgroundSlideDuration).SetEase(backgroundSlideEase));
        // 문 충돌
        if (leftDoor != null) closeSequence.Append(leftDoor.DOAnchorPosX(leftDoorClosedPos.x, doorImpactDuration).SetEase(doorImpactEase));
        if (rightDoor != null) closeSequence.Join(rightDoor.DOAnchorPosX(rightDoorClosedPos.x, doorImpactDuration).SetEase(doorImpactEase));
        // 별 등장 (팝핀 + 회전)
        if (loadingIcon != null && loadingIconImage != null)
        {
            closeSequence.AppendInterval(iconPopInDelay);
            closeSequence.AppendCallback(() => {
                Sequence iconAppear = DOTween.Sequence().SetUpdate(true);
                iconAppear.Append(loadingIconImage.DOFade(1f, iconPopInDuration * 0.5f));
                iconAppear.Join(loadingIcon.DOScale(iconPopInScale, iconPopInDuration).SetEase(iconPopInEase));
                iconAppear.AppendCallback(StartLoadingIconRotate);
                iconAppear.Play();
            });
        }

        closeSequence.OnComplete(() => onComplete?.Invoke()); // 완료 시 콜백 호출
        closeSequence.Play();
    }

    public void PlayOpenAnimation(Action onComplete)
    {
        Sequence allOpenSequence = DOTween.Sequence().SetUpdate(true); // 전체 시퀀스

        // 1. 별 사라짐 애니메이션
        Sequence iconDisappearSequence = DOTween.Sequence().SetUpdate(true);
        if (loadingIcon != null && loadingIconImage != null)
        {
            if (loadingIconRotateSequence != null && loadingIconRotateSequence.IsActive()) loadingIconRotateSequence.Kill();
            iconDisappearSequence.Append(loadingIcon.DOScale(iconPopOutScale, iconPopOutDuration * 0.5f).SetEase(Ease.OutQuad));
            iconDisappearSequence.Append(loadingIcon.DOScale(0f, iconPopOutDuration * 0.5f).SetEase(iconPopOutEase));
            iconDisappearSequence.Join(loadingIconImage.DOFade(0f, iconPopOutDuration));
        }

        // 2. 문 열기 (반동) + 배경 내리기
        Sequence openSequence = DOTween.Sequence().SetUpdate(true);
        openSequence.PrependInterval(doorOpenDelay); // 약간 딜레이 후 시작
        if (leftDoor != null)
        {
            openSequence.Append(leftDoor.DOAnchorPosX(leftDoorOpenPos.x - doorRecoilOvershoot, doorOpenDuration).SetEase(doorOpenEase));
            openSequence.Append(leftDoor.DOAnchorPosX(leftDoorOpenPos.x, doorRecoilDuration).SetEase(doorRecoilEase));
        }
        if (rightDoor != null)
        {
            openSequence.Join(rightDoor.DOAnchorPosX(rightDoorOpenPos.x + doorRecoilOvershoot, doorOpenDuration).SetEase(doorOpenEase));
            openSequence.Join(rightDoor.DOAnchorPosX(rightDoorOpenPos.x, doorRecoilDuration).SetEase(doorRecoilEase));
        }
        if (fullScreenBackground != null)
        {
            openSequence.Join(fullScreenBackground.DOAnchorPos(backgroundClosedPos, backgroundSlideDownDuration).SetEase(backgroundSlideDownEase));
        }

        // 별 사라짐과 문/배경 열기를 전체 시퀀스에 추가 (동시 시작 가능)
        allOpenSequence.Append(iconDisappearSequence);
        allOpenSequence.Join(openSequence); // Join으로 동시에 시작 (또는 Append로 순차)

        // 3. 마지막 전체 페이드 아웃 (문/배경 애니메이션과 동시에 시작 가능)
        if (_canvasGroup != null)
        {
            // 문/배경 열기 시작과 동시에 페이드 아웃 시작
            allOpenSequence.Join(_canvasGroup.DOFade(0f, finalFadeOutDuration).SetUpdate(true).SetDelay(doorOpenDelay));
        }


        allOpenSequence.OnComplete(() => onComplete?.Invoke()); // 모든 애니메이션 완료 시 콜백 호출
        allOpenSequence.Play();
    }

    // 로딩 아이콘 회전 시작
    private void StartLoadingIconRotate()
    {
        if (loadingIcon == null) return;
        if (loadingIconRotateSequence != null && loadingIconRotateSequence.IsActive()) loadingIconRotateSequence.Kill();
        loadingIconRotateSequence = DOTween.Sequence().SetUpdate(true);
        float duration = Mathf.Abs(360f / iconRotateSpeed);
        loadingIconRotateSequence.Append(loadingIcon.DORotate(new Vector3(0, 0, iconRotateSpeed < 0 ? -360 : 360), duration, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
        loadingIconRotateSequence.SetLoops(-1, LoopType.Restart);
    }
}
