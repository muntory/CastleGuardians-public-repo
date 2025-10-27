using System.Collections;
using System.Collections.Generic;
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

        CardCheck();
        // 버튼에 기능 연결
        closeButton.onClick.AddListener(OnInteractionFinished);
        fusionButton.onClick.AddListener(FusionDust);
        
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

        if(checkButton)
            StartCoroutine(DrawRandomCard(RandCardSelect()));
    }

    private IEnumerator DrawRandomCard(int soNum)
    {
        
        yield return true;

        shadowImage.enabled = true;

        ScriptableObject data = DataManager.Instance.GetSOData<ScriptableObject>(soNum);

        string cardDecriptionText;

        if (data is StructureSO structure) cardDecriptionText = structure.Desciption;
        else if (data is BaseWeaponSO weapons) cardDecriptionText = weapons.Desciption;
        else cardDecriptionText = "";

        yield return new WaitForSeconds(0.1f);

        var drawUI = UIManager.Instance.GetUI<CardDrawSpecialUI>();
        drawUI.animationPlay = false;
        drawUI.fusionAnimation = true;
        drawUI.soNumber = soNum;
        drawUI.cardDesciption = cardDecriptionText;
        UIManager.Instance.OpenPopupUI<CardDrawSpecialUI>();

        yield return new WaitUntil(() => drawUI.animationPlay == true);
        Debug.Log("??");
        shadowImage.enabled = false;

        CardCheck();

        checkButton = false;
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

    private int RandCardSelect()
    {
        List<ScriptableObject> soData = GameManager.Instance.cardDatas;

        List<int> legenData = new();

        foreach (ScriptableObject so in soData)
        {
            if (so is StructureSO st) 
                if(st.cardGrade == CardGrade.Legendary)
                    legenData.Add(st.soNumber);
            else if (so is BaseWeaponSO we)
                    if (we.cardGrade == CardGrade.Legendary)
                        legenData.Add(we.soNumber); 
        }

        //카드 확률
        int raw = Random.Range(0, legenData.Count);

        return legenData[raw];

    }
}

