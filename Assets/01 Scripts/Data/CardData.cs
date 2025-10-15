using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardData : MonoBehaviour
{
    [Header("ScriptableObject")]
    public ScriptableObject cardScriptableObject;

    [Header("SO Number")]
    public int soNumber;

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
