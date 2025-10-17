using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasementStructure : StructureBase
{
    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        SetDataSO(originData as StructureSO);
    }

    public override void CopyStatusData(BaseStatusSO statData)
    {

    }

    public override void SetDataSO(StructureSO statData)
    {
        base.SetDataSO(statData);
        // 여기서 무기 장착
        GameManager.Instance.Player.GetComponent<PlayerChangeWeapon>().ChangeWeapon((statData as BasementSO).WeaponID);
        GameManager.Instance.Player.GetComponent<PlayerAttack>().currentWeapon.SetWeaponLevelStatus(structureData.CurrentLevel);
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        StageManager.Instance.Basement = this;
        StageManager.Instance.OnStageFail += OnFail;

        
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        StageManager.Instance.OnStageFail -= OnFail;
    }

    protected override void Update()
    {
        base.Update();

      

    }
    private void OnFail()
    {
        
    }

    public override void ConfirmUpgrade()
    {
        base.ConfirmUpgrade(); // 기본 업그레이드 로직 실행
        PlayerBaseManager.Instance.OnBaseLevelUp(); // 중앙 관리자에게 레벨업 알림
    }

    protected override void OnReturnToPool()
    {
        base.OnReturnToPool();
        // Todo: 베이스 레벨업을 해서 기존 건물을 풀에 넣기 전에 할 것
    }
    public override void UpgradeApplyConcreteStructure()
    {
        SetLevelStatus(structureData.CurrentLevel);
        GameManager.Instance.Player.GetComponent<PlayerAttack>().currentWeapon.SetWeaponLevelStatus(structureData.CurrentLevel);
    }

    public override void SetLevelStatus(int level)
    {
        GameManager.Instance.Player.SetLevelStatus(structureData.CurrentLevel);
    }


    protected override void Death()
    {
        base.Death();
        Debug.Log("베이스먼트 데스 함수");
        StageManager.Instance.FailStage();
        
    }
}


