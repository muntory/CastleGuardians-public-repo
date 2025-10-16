using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

    private StructureSO currentData;
    private StructureSO selectData;

    private StructureBase targetStructure;

    protected override void OnOpen()
    {
        base.OnOpen();
        closeBtn.onClick.AddListener(OnInteractionFinished);
        applyBtn.onClick.AddListener(OnClickConfirm);
    }

    protected override void OnClose()
    {
        base.OnClose();
        closeBtn.onClick.RemoveAllListeners();
        applyBtn.onClick.RemoveAllListeners();

        var ui = UIManager.Instance.GetUI<UpgradePopupUI>();
        ui.UpdateUI(targetStructure);

        foreach(var obj in objs)
        {
            ObjectPoolManager.Instance.ResivePool(cardPrefID, obj, transform);
        }
    }

    public void UpdateUI(StructureBase targetStructure, StructureSO before, StructureSO after = null)
    {
        this.targetStructure = targetStructure;
        currentData = before;
        UpdateSelectCard(before, after);

        SetCardDatas();
    }

    public void UpdateSelectCard(StructureSO before, StructureSO after = null)
    {
        beforeCard.UpdateUI(before);

        if (after != null)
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
        var cardDict = GameManager.Instance.cardNumber;
        var cards = cardDict.Keys.ToList();

        cards.Sort((a, b) =>
        {
            // 카드 유형이 맞으면
            if(currentData.soNumber / 10000 == b / 10000)
            {
                // 등급이 같으면
                if(currentData.soNumber / 1000 == b / 1000)
                {
                    return a - b;
                }
                // 등급이 다르면 등급 순으로
                return b - a;
            }
            return -1;
        });

        foreach (var card in cards)
        {
            var obj = ObjectPoolManager.Instance.GetPool(cardPrefID, transform);
            objs.Add(obj);
            obj.transform.SetParent(invenTrans, false);
            obj.GetComponent<CardSlotUI>().SetCardData(card, cardDict[card], OnClickCardSlot);
        }
    }

    private void OnClickCardSlot(int id, int quentity)
    {
        if (currentData.soNumber == id) return;

        if (currentData.soNumber / 10000 != id / 10000)
            return;

        var so = DataManager.Instance.GetSOData<StructureSO>(id);
        selectData = so;
        UpdateSelectCard(currentData, so);
    }

    public void OnClickConfirm()
    {
        if(selectData != null)
        {
            targetStructure.SetDataSO(selectData);
            UpdateSelectCard(selectData, null);
        }
    }
}
