using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingUI : PopupUIBase
{
    [Header("오디오 믹서")]
    [SerializeField] private AudioMixer mainMixer;

    [Header("아이콘 스프라이트")]
    [SerializeField] private Sprite bgmOnIcon;
    [SerializeField] private Sprite bgmOffIcon;
    [SerializeField] private Sprite sfxOnIcon;
    [SerializeField] private Sprite sfxOffIcon;
    [SerializeField] private Sprite hapticsOnIcon;      // 진동 마땅한 아이콘이 없습니다.
    [SerializeField] private Sprite hapticsOffIcon;

    [Header("배경음")]
    [SerializeField] private ButtonAnimator bgmMuteBtn;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Image bgmMuteIcon;

    [Header("효과음")]
    [SerializeField] private ButtonAnimator sfxMuteBtn;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Image sfxMuteIcon;

    [Header("진동")]
    [SerializeField] private ButtonAnimator hapticsToggleBtn;
    [SerializeField] private Image hapticsToggleIcon;
    private bool isHapticsOn = true;

    [Header("프레임 설정")]
    [SerializeField] private ButtonAnimator frameLeftBtn;
    [SerializeField] private ButtonAnimator frameRightBtn;
    [SerializeField] private TextMeshProUGUI frameText;
    private readonly int[] frameRates = { 30, 60 }; // 지원 프레임 목록
    private int currentFrameIndex = 1;

    //[Header("게임 언어")]
    //[SerializeField] private Button languageLeftBtn;
    //[SerializeField] private Button languageRightBtn;
    //[SerializeField] private TextMeshProUGUI languageText;
    //private readonly string[] languages = { "한국어", "English" };
    //private int currentLanguageIndex = 0; // 기본 '한국어'

    [Header("기타 버튼")]
    [SerializeField] private ButtonAnimator backButton;
    [SerializeField] private Button bgBackButton;

    [Header("버튼 사운드")]
    [SerializeField] private AudioClip onClickButtonSound;

    [Header("저장 로드 버튼")]
    [SerializeField] private ButtonAnimator saveButton;
    [SerializeField] private ButtonAnimator loadButton;

    protected override void OnOpen()
    {
        base.OnOpen();

        // UI가 열릴 때, 토글의 상태를 기본값으로 초기화합니다.
        InitializeSettings();

        // UI 리스너 연결
        //bgmMuteBtn.onClick.AddListener(ToggleBgmMute);
        //bgmSlider.onValueChanged.AddListener(OnBgmSliderChanged);

        //sfxMuteBtn.onClick.AddListener(ToggleSfxMute);
        //sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);

        //hapticsMuteBtn.onClick.AddListener(ToggleHapticsMute);
        //hapticsSlider.onValueChanged.AddListener(OnHapticsSliderChanged);

        //frameLeftBtn.onClick.AddListener(() => ChangeFrameRate(-1));
        //frameRightBtn.onClick.AddListener(() => ChangeFrameRate(1));

        //backButton.onClick.AddListener(OnBackButtonClicked);
        if (bgmMuteBtn != null) bgmMuteBtn.OnClickAnimationComplete.AddListener(ToggleBgmMute);
        if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(OnBgmSliderChanged);

        if (sfxMuteBtn != null) sfxMuteBtn.OnClickAnimationComplete.AddListener(ToggleSfxMute);
        if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);

        if (hapticsToggleBtn != null) hapticsToggleBtn.OnClickAnimationComplete.AddListener(ToggleHaptics);

        if (frameLeftBtn != null) frameLeftBtn.OnClickAnimationComplete.AddListener(() => ChangeFrameRate(-1));
        if (frameRightBtn != null) frameRightBtn.OnClickAnimationComplete.AddListener(() => ChangeFrameRate(1));

        if (backButton != null) backButton.OnClickAnimationComplete.AddListener(OnBackButtonClicked);
        if (bgBackButton != null) bgBackButton.onClick.AddListener(OnBackButtonClicked);

        if (saveButton != null) saveButton.OnClickAnimationComplete.AddListener(GameManager.Instance.GameSave);
        if (loadButton != null) loadButton.OnClickAnimationComplete.AddListener(GameManager.Instance.GameLoad);
    }

    protected override void OnClose()
    {
        base.OnClose();

        // 리스너 제거
        //bgmMuteBtn.onClick.RemoveAllListeners();
        //bgmSlider.onValueChanged.RemoveAllListeners();

        //sfxMuteBtn.onClick.RemoveAllListeners();
        //sfxSlider.onValueChanged.RemoveAllListeners();

        //hapticsMuteBtn.onClick.RemoveAllListeners();
        //hapticsSlider.onValueChanged.RemoveAllListeners();

        //frameLeftBtn.onClick.RemoveAllListeners();
        //frameRightBtn.onClick.RemoveAllListeners();

        //backButton.onClick.RemoveAllListeners();

        if (bgmMuteBtn != null) bgmMuteBtn.OnClickAnimationComplete.RemoveAllListeners();
        if (bgmSlider != null) bgmSlider.onValueChanged.RemoveAllListeners();

        if (sfxMuteBtn != null) sfxMuteBtn.OnClickAnimationComplete.RemoveAllListeners();
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveAllListeners();

        if (hapticsToggleBtn != null) hapticsToggleBtn.OnClickAnimationComplete.RemoveAllListeners();

        if (frameLeftBtn != null) frameLeftBtn.OnClickAnimationComplete.RemoveAllListeners();
        if (frameRightBtn != null) frameRightBtn.OnClickAnimationComplete.RemoveAllListeners();

        if (backButton != null) backButton.OnClickAnimationComplete.RemoveAllListeners();
    }

    private void InitializeSettings()
    {
        // 일단 저장 기능이 없으니 계속 On 상태로 시작하도록 설정
        isHapticsOn = true;
        bgmSlider.value = 0.5f;
        sfxSlider.value = 0.5f;
        currentFrameIndex = 1; // 60프레임

        UpdateBgmVisuals(false);
        UpdateSfxVisuals(false);
        UpdateHapticsVisuals();
        UpdateFrameRateVisual();
    }

    // ----- 배경음 -----
    private void ToggleBgmMute() => UpdateBgmVisuals(true);
    private void OnBgmSliderChanged(float value) => UpdateBgmVisuals(false);
    private void UpdateBgmVisuals(bool isTogglingMute)
    {
        if(isTogglingMute)
        {
            bgmSlider.value = (bgmSlider.value > 0) ? 0 : 1;
            SoundManager.Instance.PlaySFX(onClickButtonSound);

        }

        bgmMuteIcon.sprite = bgmSlider.value > 0 ? bgmOnIcon : bgmOffIcon; // 슬라이더가 0보다 크면 아이콘 변경
        SoundManager.Instance.SetVolume(bgmSlider.value, SoundManager.VolumeType.Music);
        //float volume = bgmSlider.value > 0 ? Mathf.Lerp(-40f, 0f, bgmSlider.value / 10f ) : -80f;
        //mainMixer.SetFloat("BGMVolume", volume);
    }

    // ----- 효과음 -----
    private void ToggleSfxMute() => UpdateSfxVisuals(true);
    private void OnSfxSliderChanged(float value) => UpdateSfxVisuals(false);
    private void UpdateSfxVisuals(bool isTogglingMute)
    {
        if (isTogglingMute)
        {
            sfxSlider.value = (sfxSlider.value > 0) ? 0 : 1;
            SoundManager.Instance.PlaySFX(onClickButtonSound);

        }

        sfxMuteIcon.sprite = sfxSlider.value > 0 ? sfxOnIcon : sfxOffIcon; // 슬라이더가 0보다 크면 아이콘 변경
        SoundManager.Instance.SetVolume(sfxSlider.value, SoundManager.VolumeType.SFX);
        //float volume = sfxSlider.value > 0 ? Mathf.Lerp(-40f, 0f, sfxSlider.value / 10f) : -80f;
        //mainMixer.SetFloat("SFXVolume", volume);
    }

    // ----- 진동 -----
    // 진동 기능 메서드
    private void ToggleHaptics()
    {
        isHapticsOn = !isHapticsOn; // 상태 반전
        UpdateHapticsVisuals();
        // Todo: 햅틱 기능 구현
    }

    // UI에 업데이트
    private void UpdateHapticsVisuals()
    {
        if (hapticsToggleIcon != null)
            hapticsToggleIcon.sprite = isHapticsOn ? hapticsOnIcon : hapticsOffIcon;
    }

    // ----- 프레임 설정 -----
    private void ChangeFrameRate(int direction)
    {
        SoundManager.Instance.PlaySFX(onClickButtonSound);

        currentFrameIndex += direction;
        if (currentFrameIndex < 0) currentFrameIndex = frameRates.Length - 1;
        if (currentFrameIndex >= frameRates.Length) currentFrameIndex = 0;

        UpdateFrameRateVisual();
    }

    private void UpdateFrameRateVisual()
    {
        int targetFrame = frameRates[currentFrameIndex];
        Application.targetFrameRate = targetFrame;
        frameText.text = targetFrame.ToString();
    }

    // ----- 게임 언어 설정 -----
    //private void ChangeLanguage(int direction)
    //{
    //    currentLanguageIndex = (currentLanguageIndex + direction + languages.Length) % languages.Length;
    //    UpdateLanguageVisual();
    //}

    //private void UpdateLanguageVisual()
    //{
    //    string targetLanguage = languages[currentLanguageIndex];
    //    languageText.text = targetLanguage;
    //    // Todo: 실제 게임 언어 변경 시스템 호출
    //}

    // ----- 뒤로가기 버튼 기능 -----
    private void OnBackButtonClicked()
    {
        UIManager.Instance.ClosePopupUI();
        SoundManager.Instance.PlaySFX(onClickButtonSound);

    }
}
