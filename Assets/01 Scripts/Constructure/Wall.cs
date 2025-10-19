using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wall : StructureBase
{
    protected override void Revive()
    {
        base.Revive();
        StageManager.Instance.Stage.WallEnable(this);
    }

    protected override void DestroyEffect()
    {
        base.DestroyEffect();
        StageManager.Instance.Stage.WallDisable(this);
    }

    public override void CopyStatusData(BaseStatusSO statData)
    {

    }

    public override void UpgradeApplyConcreteStructure()
    {
        SetLevelStatus(structureData.CurrentLevel);
    }

    public override void SetLevelStatus(int level)
    {

    }
}
