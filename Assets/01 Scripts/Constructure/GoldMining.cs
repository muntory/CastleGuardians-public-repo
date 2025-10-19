using System;
using System.Collections;
using System.Collections.Generic;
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
    }

    private void RemoveGoldStat()
    {
        StageManager.data.AddGoldDropRate -= goldMiningdata.AddGoldDropRate;
        StageManager.data.AddGoldGetRate -= goldMiningdata.AddGoldGetRate;
    }

    public override void UpgradeApplyConcreteStructure()
    {
        SetLevelStatus(structureData.CurrentLevel);
    }

    public override void SetLevelStatus(int level)
    {

    }
}

[Serializable]
public struct GoldMiningData
{
    public float AddGoldDropRate;
    public float AddGoldGetRate;
}