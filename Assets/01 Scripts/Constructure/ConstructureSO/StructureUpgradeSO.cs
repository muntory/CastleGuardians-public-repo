using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewUpgradeData", menuName = "Constructure Data/New Upgrade Data")]
public class StructureUpgradeSO : ScriptableObject
{
    public float maxHealthIncrease;
    // 일단 한 개로 통일해서 만들었는데 각 건축물마다 다른 스탯 증가가 있다면 나눠야 합니다.


}

public class BarrackUpgradeSO : StructureUpgradeSO
{

}

public class GoldminingUpgradeSO : StructureUpgradeSO
{

}

public class TowerUpgradeSO : StructureUpgradeSO
{

}

public class BaseUpgradeSO : StructureUpgradeSO
{

}

public class WalUpgradeSO : StructureSO
{

}