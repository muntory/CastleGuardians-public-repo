using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
// LoadingUIAnimator 컴포넌트가 필요함을 명시 (같은 오브젝트에 있어야 함)
[RequireComponent(typeof(LoadingUIAnimator))]
public class LoadingUIManager : Singleton<LoadingUIManager>
{
    [Header("연결 컴포넌트")]
    [SerializeField] private CanvasGroup canvasGroup; // 페이드용 (자신)
    [SerializeField] private LoadingUIAnimator loadingUIAnimator; // 애니메이션 담당

    [Header("타이밍")]
    [SerializeField] private float minLoadingTime = 1.5f; // 최소 로딩 시간
    [SerializeField] private float initialFadeInDuration = 0.3f; // 시작 시 페이드 인

    private AsyncOperation asyncOperation;
    private float closeAnimCompleteTime = 0f;
    private SceneType targetSceneType;
    private bool isLoading = false;
    private static SceneType pendingSceneToLoad; // 프리팹 로딩 중 목표 씬 저장

    private void Awake()
    {
        InitializeComponents();
    }

    // 컴포넌트 참조 및 초기 상태 설정
    private void InitializeComponents()
    {
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        if (loadingUIAnimator == null) loadingUIAnimator = GetComponent<LoadingUIAnimator>();
        canvasGroup.alpha = 0f;
        loadingUIAnimator?.SetInitialState();
    }

    public static void LoadSceneWithLoading(SceneType sceneToLoad)
    {
        // 이미 로딩 인스턴스가 존재하고 로딩 중이면 중복 실행 방지
        if (Instance != null && Instance.isLoading) return;

        pendingSceneToLoad = sceneToLoad;// 로드할 씬

        // 인스턴스가 없으면 리소스에서 프리팹 로드 후 생성
        if (Instance == null)
        {
            // "LoadingUIManager" 프리팹이 Resources 폴더에 있어야 함
            string addressableKey = "LoadingUIManager";
            Addressables.LoadAssetAsync<GameObject>(addressableKey).Completed +=
                handle => OnPrefabLoaded(handle, pendingSceneToLoad);
        }
        else
        {
            Instance.StartLoadingInternal(sceneToLoad);
        }
    }

    private static void OnPrefabLoaded(AsyncOperationHandle<GameObject> handle, SceneType sceneToLoad) // sceneToLoad 전달 시: (AsyncOperationHandle<GameObject> handle, SceneType sceneToLoad)
    {
        SceneLoadManager fallbackLoader = SceneLoadManager.Instance; // 폴백용

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            GameObject prefab = handle.Result;
            if (prefab != null)
            {
                // 프리팹 인스턴스화 (Awake가 호출되어 _instance 설정 시도)
                var instanceGO = Instantiate(prefab);

                LoadingUIManager instance = instanceGO.GetComponent<LoadingUIManager>();
                // 생성된 Instance 확인 (Awake가 성공적으로 _instance를 설정했는지)
                if (instance != null)
                {
                    // 생성된 인스턴스를 사용하여 로딩 시작
                    instance.StartLoadingInternal(sceneToLoad); // 콜백으로 전달받은 sceneToLoad 사용
                }
                else
                {
                    fallbackLoader?.LoadScene(sceneToLoad); // 폴백
                }
            }
            else // prefab 자체가 null인 경우
            {
                fallbackLoader?.LoadScene(sceneToLoad); // 폴백
            }
        }
        else // Addressables 로드 실패
        {
            fallbackLoader?.LoadScene(sceneToLoad); // 폴백
        }

        // 핸들 해제 (메모리 관리)
        Addressables.Release(handle);
    }

    // 로딩 및 애니메이션 시작
    private void StartLoadingInternal(SceneType sceneToLoad)
    {
        if (isLoading || loadingUIAnimator == null) return;
        isLoading = true;
        this.targetSceneType = sceneToLoad;

        // 컴포넌트 초기화 재확인 (Awake 이후 호출될 수 있으므로)
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
        if (loadingUIAnimator == null) loadingUIAnimator = GetComponent<LoadingUIAnimator>();

        loadingUIAnimator?.SetInitialState();
        canvasGroup.alpha = 0f;

        // 전체 UI 페이드 인 -> 완료 후 닫기 애니메이션 시작
        canvasGroup.DOFade(1f, initialFadeInDuration).SetUpdate(true)
            .OnComplete(() => {
                loadingUIAnimator?.PlayCloseAnimation(HandleCloseAnimComplete);
            });
    }

    // 닫기 애니메이션 완료 시 LoadingUIAnimator로부터 호출되는 콜백 함수
    private void HandleCloseAnimComplete()
    {
        closeAnimCompleteTime = Time.realtimeSinceStartup; // 완료 시간 기록

        // 실제 목표 씬 로딩 코루틴 시작
        StartCoroutine(LoadTargetSceneAsync());
    }

    // 목표 씬 비동기 로딩하는 코루틴
    private IEnumerator LoadTargetSceneAsync()
    {
        string targetSceneName = targetSceneType.ToString() + "Scene";

        asyncOperation = SceneManager.LoadSceneAsync(targetSceneName, LoadSceneMode.Single);
        if (asyncOperation == null)
        {
            DestroySelf(); // 오류 발생 시 자신 파괴
            yield break; // 코루틴 중단
        }

        asyncOperation.allowSceneActivation = false;

        // 최소 시간 + 로딩 완료(90%) 대기
        while (Time.realtimeSinceStartup < closeAnimCompleteTime + minLoadingTime || asyncOperation.progress < 0.9f)
        {
            yield return null;
        }

        // 열기 애니메이션 시작 (완료 시 DestroySelf 호출)
        loadingUIAnimator?.PlayOpenAnimation(DestroySelf);

        if (asyncOperation != null)
        {
            asyncOperation.allowSceneActivation = true;
        }
    }

    // 자체 파괴
    private void DestroySelf()
    {
        // 씬 활성화 허용 (열기 애니메이션이 거의 끝나갈 때쯤이므로)
        if (asyncOperation != null)
        {
            asyncOperation.allowSceneActivation = true;
        }

        isLoading = false; // 로딩 완료 플래그 해제

        // 싱글톤 인스턴스 참조 해제 및 게임 오브젝트 파괴
        // 베이스 클래스의 OnDestroy가 Instance = null 처리를 해준다고 가정
        Destroy(gameObject);
    }

    // OnDestroy (베이스 클래스가 Instance = null 처리 가정, 추가로 DOTween Kill)
    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null; // static 참조 해제
        }
         
        DOTween.Kill(gameObject); // 이 게임 오브젝트와 관련된 모든 DOTween 애니메이션 강제 종료
    }
}
