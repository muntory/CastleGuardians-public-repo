using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardData : MonoBehaviour, IPointerClickHandler
{
    [Header("ScriptableObject")]
    public ScriptableObject cardScriptableObject;

    [Header("SO Number")]
    public int soNumber;

    [Header("텍스트 및 이미지")]
    public Image mainImage;
    public Image gradeImage;
    public GameObject lockImage;
    public TextMeshProUGUI cardCount;
    public TextMeshProUGUI textDescription;

    public int count = 0;

    public Action<int,GameObject, CardGrade> onclickAction;

    public bool cardSelect;

    public void OnPointerClick(PointerEventData eventData)
    {
        onclickAction?.Invoke(soNumber,gameObject, GetCardGrade());
    }

    public void CardDataSet(Action<int, GameObject, CardGrade> set = null)
    {
        onclickAction = set;
    }

    public CardGrade GetCardGrade()
    {
        if (cardScriptableObject is BaseStatusSO baseStatus)
        {
            return baseStatus.GetRank();
        }
        else if (cardScriptableObject is WeaponDataSO baseWeapon) // 무기 데이터 변경에 맞게 수정했습니다. (정진규, 10.27)
        {
            return baseWeapon.cardGrade;
        }
        else return CardGrade.Common;
    }

    public async void SetCardData(int soNumber)
    {
        this.soNumber = soNumber;
        var data = await DataManager.Instance.GetSOData<StructureSO>(soNumber);
        mainImage.sprite = await ResourceManager.Instance.Load<Sprite>(data.SpriteID);
    }
}
