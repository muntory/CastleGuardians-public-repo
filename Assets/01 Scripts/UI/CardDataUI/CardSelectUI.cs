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

    [SerializeField] private string cardPrefID;
    private List<GameObject> objs = new();
    [SerializeField] private int cardCnt;
    protected override void OnOpen()
    {
        base.OnOpen();
        closeBtn.onClick.AddListener(OnInteractionFinished);
        SetCardDatas();
    }

    protected override void OnClose()
    {
        base.OnClose();
        closeBtn.onClick.RemoveAllListeners();
        
        foreach(var obj in objs)
        {
            ObjectPoolManager.Instance.ResivePool(cardPrefID, obj, transform);
        }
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

    private void SetCardDatas()
    {
        ObjectPoolManager.Instance.CreatePool(cardPrefID, transform);
        for(int i = 0; i < cardCnt; i++)
        {
            var obj = ObjectPoolManager.Instance.GetPool(cardPrefID, transform);
            objs.Add(obj);
            obj.transform.SetParent(invenTrans, false);

            // 카드 정보 초기화 추가

        }
    }
}
