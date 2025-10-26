using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardSelectDustFusionUI : PopupUIBase
{
    [Header("버튼")]
    [SerializeField] private Button closeButton;
    [SerializeField] private Button fusionButton;

    [Header("텍스트")]
    [SerializeField] private TextMeshProUGUI dustCountNumText;

    [Header("이미지")]
    [SerializeField] private Image fusionImage;
    [SerializeField] private Image shadowImage;

    private bool checkButton;

    protected override void OnOpen()
    {
        base.OnOpen();

        // 버튼에 기능 연결
        closeButton.onClick.AddListener(OnInteractionFinished);
        fusionButton.onClick.AddListener(FusionDust);
        CardCheck();
    }
    protected override void OnClose()
    {
        base.OnClose();

        // 버튼 리스너를 제거하여 메모리 누수 방지
        closeButton.onClick.RemoveAllListeners();
        fusionButton.onClick.RemoveAllListeners();
    }

    void OnInteractionFinished()
    {
        UIManager.Instance.ClosePopupUI();
    }

    private void FusionDust()
    {
        if (StageManager.data.cardDust < 10 && !checkButton) return;
        StageManager.data.cardDust -= 10;
        checkButton = true;

        StartCoroutine(DrawRandomCard());
    }

    private IEnumerator DrawRandomCard()
    {

        yield return true;

        shadowImage.enabled = true;

        yield return new WaitForSeconds(0.1f);

        //cardDrawSpecialUI.cardGrade = grade;
        //cardDrawSpecialUI.animationPlay = false;
        //cardDrawSpecialUI.cardDesciption = cardDescriptionText;
        UIManager.Instance.OpenPopupUI<CardDrawSpecialUI>();

        //yield return new WaitUntil(() => cardDrawSpecialUI.animationPlay == true);

        shadowImage.enabled = false;

        checkButton = false;
        CardCheck();
    }

    private void CardCheck()
    {
        bool check = StageManager.data.cardDust >= 10 ? true : false;

        if (check)
        {
            fusionImage.color = new Color32(255, 255, 255, 255);
            dustCountNumText.text = $"10\n(<color=#22B14C>{StageManager.data.cardDust}</color>)";
        }
        else
        {
            fusionImage.color = new Color32(125, 125, 125, 255);
            dustCountNumText.text = $"10\n(<color=#ED1C24>{StageManager.data.cardDust}</color>)";
        }

        
        
    }
}

