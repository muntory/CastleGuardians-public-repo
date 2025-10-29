using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardSlotUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image img;
    [SerializeField] private Image InImg;
    [SerializeField] private TMP_Text quentityTxt;
    [SerializeField] GameObject quentityImg;

    [SerializeField] private int targetID;
    private int quentity;

    public Action<int, int> OnclickAction;

    public void OnPointerClick(PointerEventData eventData)
    {
        OnclickAction?.Invoke(targetID, quentity);
    }

    public async void SetCardData(int id, int quentity, bool isMatch, Action<int, int> onclick = null)
    {
        var data = await DataManager.Instance.GetSOData<StructureSO>(id);

        targetID = id;
        this.quentity = quentity;

        if(quentity > 1)
        {
            quentityTxt.text = $"x {quentity}";
            quentityImg.SetActive(true);
        }
        else
        {
            quentityImg.SetActive(false);
        }

        OnclickAction = onclick;

        img.sprite = await ResourceManager.Instance.Load<Sprite>(data.cardGrade.ToString());

        if (isMatch) 
        {
            img.color = Color.white;
        }
        else
        {
            img.color = Color.gray;
        }
        InImg.sprite = await ResourceManager.Instance.Load<Sprite>(data.SpriteID);
    }
}
