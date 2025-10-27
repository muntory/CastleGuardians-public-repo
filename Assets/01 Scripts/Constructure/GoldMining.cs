using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class GoldMining : StructureBase
{
    //   private GoldMiningSO data;
    [SerializeField] private GoldMiningData goldMiningdata;
    private bool isDestroy;
    public override void CopyStatusData(BaseStatusSO statData)
    {
        GoldMiningSO so = statData as GoldMiningSO;
        goldMiningdata.AddGoldDropRate = so.AddGoldDropRate;
        goldMiningdata.AddGoldGetRate = so.AddGoldGetRate;
        goldMiningdata.AddClearGoldP = so.AddClearGoldP;
    }

    public override void SetDataSO(StructureSO statData)
    {
        //        DestroyEffect();
        RemoveGoldStat();
        base.SetDataSO(statData);
        
        BuildEffect();
    }

    protected override void BuildEffect()
    {
        base.BuildEffect();
        isDestroy = false;
        // 골드 획득량 증가 처리
        IncreaseGoldStat();
    }

    protected override void DestroyEffect()
    {
        base.DestroyEffect();
        RemoveGoldStat();
        isDestroy = true;
        // 골드 획득량 감소 처리
    }

    protected override void Revive()
    {
        base.Revive();
        if(isDestroy)   
            IncreaseGoldStat();
    }

    private void IncreaseGoldStat()
    {
        StageManager.data.AddGoldDropRate += goldMiningdata.AddGoldDropRate;
        StageManager.data.AddGoldGetRate += goldMiningdata.AddGoldGetRate;
        StageManager.data.AddClearGoldP += goldMiningdata.AddClearGoldP;
    }

    private void RemoveGoldStat()
    {
        StageManager.data.AddGoldDropRate -= goldMiningdata.AddGoldDropRate;
        StageManager.data.AddGoldGetRate -= goldMiningdata.AddGoldGetRate;
        StageManager.data.AddClearGoldP -= goldMiningdata.AddClearGoldP;
    }

    public override void UpgradeApplyConcreteStructure()
    {
        SetLevelStatus(structureData.CurrentLevel);
    }

    public override void SetLevelStatus(int level)
    {
        var upgradeSO = DataManager.Instance.GetSOData<GoldminingUpgradeSO>(statData.upgradeDataID);
        if (upgradeSO == null) return;

        int increaseLevels = level - lastLevel;
        if (increaseLevels <= 0) return;

        float totalIncrease = 0f;

        for (int i = lastLevel + 1; i <= level; i++)
        {
            int tier = (i - 1) / 10; // 0, 1, 2, 3 ...
                                     // 10레벨마다 증가량이 선형적으로 커짐
            float tieredIncrease = upgradeSO.IncreaseClearGoldP + upgradeSO.Level10IncreaseClearGoldP * tier;

            totalIncrease += tieredIncrease;
        }

        goldMiningdata.AddClearGoldP += (int)totalIncrease;
        lastLevel = level;
    }

    public override void DrawDescriptText(CardPanel descPanel, TMP_Text cardDescTxt, TMP_Text tipsTxt)
    {
        base.DrawDescriptText(descPanel, cardDescTxt, tipsTxt);

        StringBuilder[] builders = new StringBuilder[3];
        for (int i = 0; i < builders.Length; i++)
        {
            builders[i] = new();
        }
    }
}

[Serializable]
public struct GoldMiningData
{
    public float AddGoldDropRate;
    public float AddGoldGetRate;
    public float AddClearGoldP;
}