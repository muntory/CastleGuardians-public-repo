using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : StructureBase
{
    [SerializeField] private BaseWeapon currentWeapon;
    [SerializeField] private EnemyScanner scanner;

    [SerializeField] private TowerData towerdata;

    public override void CopyStatusData(BaseStatusSO statData)
    {
        TowerSO so = statData as TowerSO;

        towerdata.weaponData = DataManager.Instance.GetSOData<WeaponDataSO>(so.weaponDataID);

        if (towerdata.weaponData != null)
        {
            SetWeaponData(towerdata.weaponData);
        }
    }

    public override void SetDataSO(StructureSO statData)
    {
        // 기존 정보 파괴
        RemoveCurrWeapon();

        // 새로운 정보 설정
        base.SetDataSO(statData);

        if (towerdata.weaponData != null)
        {
            // 타워 레벨에 맞춰 무기 초기화
            InitializeCurrentWeapon();
            // 타워 스캐너 범위 변경
            UpdateScannerRange();
        }

        BuildEffect();
    }

    // WeaponDataSO로 변경 (정진규, 10/27)
    public void SetWeaponData(WeaponDataSO weapon)
    {
        towerdata.weaponData = weapon;

        if (currentWeapon == null)
            currentWeapon = GetComponentInChildren<BaseWeapon>();
        //currentWeapon.SetWeapon(weapon, transform);

        if (scanner == null)
            scanner = GetComponentInChildren<EnemyScanner>();

        InitializeCurrentWeapon();
        UpdateScannerRange();
    }

    // 현재 타워에 적용된 무기를 초기화
    private void InitializeCurrentWeapon()
    {
        if (currentWeapon == null || towerdata.weaponData == null) return;

        // 타워 레벨 가져오기
        int currentLevel = structureData.CurrentLevel;

        // 무기 컴포넌트에 타워 데이터와 레벨을 전달하여 초기화
        currentWeapon.SetWeapon(towerdata.weaponData, transform, currentLevel);
    }

    private void UpdateScannerRange()
    {
        if (scanner == null)
            scanner = GetComponentInChildren<EnemyScanner>(); // 방어 코드 스캐너 다시 찾아보기

        if(scanner != null && towerdata.weaponData != null)
        {
            WeaponDataSO weaponSO = towerdata.weaponData;

            // 반지름 설정
            if (scanner.detectCollider != null)
            {
                scanner.detectCollider.radius = weaponSO.ScanRange;
            }
            scanner.scanRange = weaponSO.ScanRange; // 스캐너 내부 변수

            // 높이 설정
            if (scanner.detectCollider != null)
            {
                if (weaponSO.category == WeaponCategory.Ranged)
                {
                    scanner.detectCollider.height = 40; // (원거리)
                }
                else // Melee
                {
                    scanner.detectCollider.height = scanner.scanRange;
                }
            }
        }
    }

    protected override void BuildEffect()
    {
        base.BuildEffect();

    }

    protected override void DestroyEffect()
    {
        base.DestroyEffect();
    }

    protected override void UpdateEffect()
    {
        base.UpdateEffect();
        {
            if (scanner != null && scanner.nearestTarget != null)
            {
                if (currentWeapon != null)
                {
                    currentWeapon.Attack(scanner.nearestTarget);
                }
            }
        }
    }


    private void RemoveCurrWeapon()
    {
        if (currentWeapon != null)
        {
            Destroy(currentWeapon);
            currentWeapon = null;
        }
    }

    public override void UpgradeApplyConcreteStructure()
    {
        SetLevelStatus(structureData.CurrentLevel);
        currentWeapon.SetWeaponLevelStatus(structureData.CurrentLevel);
    }

    public override void SetLevelStatus(int level)
    {

    }
}


[Serializable]
public struct TowerData
{
    // 바꾼 무기 데이터로 변경 (정진규, 10/27)
    //public WeaponDataSO weaponData;
    public WeaponDataSO weaponData;
}