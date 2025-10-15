using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardSelectUI : PopupUIBase
{
    [SerializeField] private CardPanel beforeCard;
    [SerializeField] private CardPanel afterCard;

    [SerializeField] private Button closeBtn;
    [SerializeField] private Button applyBtn;

    [SerializeField] private Transform invenTrans;

    protected override void OnOpen()
    {
        base.OnOpen();
        closeBtn.onClick.AddListener(OnInteractionFinished);
    }

    protected override void OnClose()
    {
        base.OnClose();
        closeBtn.onClick.RemoveAllListeners();
    }

    public void UpdateUI(StructureSO before, StructureSO after = null)
    {
        beforeCard.UpdateUI(before);

        if(after != null)
        {
            afterCard.UpdateUI(after);
        }
    }
    void OnInteractionFinished()
    {
        UIManager.Instance.ClosePopupUI();
    }
}
