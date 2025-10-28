using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "NewBarrackData", menuName = "Constructure Data/New Barrack Data")]
public class BarrackSO : StructureSO
{
    public string spawnUnitKey;
    public string unitUseWeaponKey { get; set; }

    public int spawnCount;
    public float spawnRate;

    public void GetBarrackData(int level, out BarrackData data)
    {
        data = new();
        data.spawnUnitKey = spawnUnitKey;
        data.spawnRate = spawnRate;
        data.spawnCount = spawnCount;

        var upgradeSO = DataManager.Instance.GetSOData<BarrackUpgradeSO>(upgradeDataID);

        if(upgradeSO != null)
        {
            data.spawnRate -= (level - 1) * upgradeSO.decreaseSpawnRate;

            // 소환 딜레이 하한선 1초
            data.spawnRate = Mathf.Max(data.spawnRate, 1f);
            data.spawnCount = spawnCount + (int)((level / 20) * upgradeSO.increase20LvSpawnCount);

        }
    }
}
