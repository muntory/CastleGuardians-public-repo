using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingUI : PopupUIBase
{
    [Header("오디오 믹서")]
    [SerializeField] private AudioMixer mainMixer;

    [Header("아이콘 스프라이트")]
    [SerializeField] private Sprite soundOnIcon;
    [SerializeField] private Sprite soundOffIcon;

    [Header("배경음")]
    [SerializeField] private Button bgmMuteBtn;
    [SerializeField] private Slider bgmSlider;
    private Image bgmMuteIcon;

    [Header("효과음")]
    [SerializeField] private Button sfxMuteBtn;
    [SerializeField] private Slider sfxSlider;
    private Image sfxMuteIcon;

    [Header("진동")]
    [SerializeField] private Button hapticsMuteBtn;
    [SerializeField] private Slider hapticsSlider;
    private Image hapticsMuteIcon;

    [Header("프레임 설정")]
    [SerializeField] private Button frameLeftBtn;
    [SerializeField] private Button frameRightBtn;
    [SerializeField] private TextMeshProUGUI frameText;
    private readonly int[] frameRates = { 30, 60 }; // 지원 프레임 목록
    private int currentFrameIndex = 1;
     
    [Header("기타 버튼")]
    [SerializeField] private Button backButton;


    protected override void OnOpen()
    {
        base.OnOpen();

        // 버튼 이미지 찾기
        bgmMuteIcon = bgmMuteBtn.GetComponent<Image>();
        sfxMuteIcon = sfxMuteBtn.GetComponent<Image>();
        hapticsMuteIcon = hapticsMuteBtn.GetComponent<Image>();

        // UI가 열릴 때, 토글의 상태를 기본값으로 초기화합니다.
        InitializeSettings();

        // UI 리스너 연결
        bgmMuteBtn.onClick.AddListener(ToggleBgmMute);
        bgmSlider.onValueChanged.AddListener(OnBgmSliderChanged);

        //sfxMuteBtn.onClick.AddListener(ToggleSfxMute);
        //sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);

        //frameLeftBtn.onClick.AddListener(() => ChangeFrameRate(-1));
        //frameRightBtn.onClick.AddListener(() => ChangeFrameRate(1));
        
        backButton.onClick.AddListener(OnBackButtonClicked);

        // 토글의 상태가 변경될 때마다 호출될 함수를 연결합니다.
        //musicToggle.OnToggleChanged.AddListener(OnMusicToggleChanged);
        //sfxToggle.OnToggleChanged.AddListener(OnSFXToggleChanged);
        //hapticsToggle.OnToggleChanged.AddListener(OnHapticsToggleChanged);
    }

    protected override void OnClose()
    {
        base.OnClose();

        // 리스너 제거
        bgmMuteBtn.onClick.RemoveAllListeners();
        bgmSlider.onValueChanged.RemoveAllListeners();

        sfxMuteBtn.onClick.RemoveAllListeners();
        sfxSlider.onValueChanged.RemoveAllListeners();

        frameLeftBtn.onClick.RemoveAllListeners();
        frameRightBtn.onClick.RemoveAllListeners();

        backButton.onClick.RemoveAllListeners();

        // 연결했던 함수들을 깨끗하게 제거합니다.
        //musicToggle.OnToggleChanged.RemoveAllListeners();
        //sfxToggle.OnToggleChanged.RemoveAllListeners();
        //hapticsToggle.OnToggleChanged.RemoveAllListeners();
    }

    private void InitializeSettings()
    {
        // 일단 저장 기능이 없으니 계속 On 상태로 시작하도록 설정
        bgmSlider.value = 10;
        sfxSlider.value = 10;
        currentFrameIndex = 1; // 60프레임
        //musicToggle.SetState(true);
        //sfxToggle.SetState(true);
        //hapticsToggle.SetState(true);

        // 초기 상태에 맞춰 즉시 믹서 볼륨을 설정합니다.
        //OnMusicToggleChanged(true);
        //OnSFXToggleChanged(true);
        //OnHapticsToggleChanged(true);
        UpdateBgmVisuals(false);
        //updateSfxVisuals(false);
        //UpdateFrameRateVisual();
    }

    // ----- 배경음 -----
    private void ToggleBgmMute() => UpdateBgmVisuals(true);
    private void OnBgmSliderChanged(float value) => UpdateBgmVisuals(false);
    private void UpdateBgmVisuals(bool isTogglingMute)
    {
        bool isMuted = isTogglingMute ? (bgmSlider.value > 0) : false; // 0 이상이면 true
        bgmSlider.value = isMuted ? 0 : (bgmSlider.value == 0 ? 10 : bgmSlider.value);
    }

    // ----- 효과음 -----


    // ----- 진동 -----


    // 뒤로가기 버튼 기능
    private void OnBackButtonClicked()
    {
        UIManager.Instance.ClosePopupUI();
    }
    // =========== 슬라이더와 연결된 메서드들 ===========

    public void OnMusicToggleChanged(bool isOn)
    {
        // isOn 값(true/false)에 따라 믹서 볼륨을 0dB(ON) 또는 -80dB(OFF)로 설정합니다.
        mainMixer.SetFloat("BGMVolume", isOn ? 0f : -80f);
        //Debug.Log("음악 설정: " + (isOn ? "ON" : "OFF"));
    }

    public void OnSFXToggleChanged(bool isOn)
    {
        mainMixer.SetFloat("SFXVolume", isOn ? 0f : -80f);
        //Debug.Log("효과음 설정: " + (isOn ? "ON" : "OFF"));
    }

    public void OnHapticsToggleChanged(bool isOn)
    {
        // 진동 기능은 아직 구현하지 않았으므로, 상태 변경 로그만 남깁니다.
        //Debug.Log("진동 설정: " + (isOn ? "ON" : "OFF") + " (기능 미구현)");
    }

}
