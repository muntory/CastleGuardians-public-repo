using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardData : MonoBehaviour
{
    [Header("ScriptableObject")]
    public ScriptableObject cardScriptableObject;

    [Header("SO Number")]
    public int soNumber;

    [Header("텍스트 및 이미지")]
    public Image mainImage;
    public GameObject lockImage;
    public TextMeshProUGUI cardCount;
    public TextMeshProUGUI textDescription;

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
