using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeTable", menuName = "Constructure Data / Upgrade Gold Table")]
public class StructureTableSO : ScriptableObject
{
    public int startGold;
    public int levelIncreaseGold;

    public int GetUpgradeGold(int currLevel)
    {
        return startGold + levelIncreaseGold * (currLevel - 1);
    }
}
