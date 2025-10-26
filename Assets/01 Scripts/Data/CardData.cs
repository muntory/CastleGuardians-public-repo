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
        else if (cardScriptableObject is BaseWeaponSO baseWeapon)
        {
            return baseWeapon.GetRank();
        }
        else return CardGrade.Common;
    }



}
