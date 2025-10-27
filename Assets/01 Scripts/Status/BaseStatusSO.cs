using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseStatusSO : ScriptableObject
{
    [Header("카드 등급")]
    public CardGrade cardGrade = CardGrade.Common;

    [Header("기본 능력치")]
    public float currentHealth;
    public float maxHealth;

    public float moveSpeed;

    [Header("업그레이드 정보")]
    public int upgradeDataID;

    public CardGrade GetRank()
    {
        return cardGrade;
    }

    public void GetStatusData(int level, out StatusData data)
    {
        var upgrade = DataManager.Instance.GetSOData<UpgradeDataSO>(upgradeDataID);

        data.maxHealth = maxHealth;
        data.moveSpeed = moveSpeed;
        data.maxHealth += (level - 1) * upgrade.maxHealthIncrease;
        data.currentHealth = data.maxHealth;
    }
}
