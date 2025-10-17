using UnityEngine;

public class Bow : BaseWeapon
{
    private RangedWeaponSO RangedData => weaponData as RangedWeaponSO;
    private BowData bowData;

    protected void Awake()
    {
        //if (RangedData.ProjectilID != null)
        //{
        //    ObjectPoolManager.Instance.CreatePool(RangedData.ProjectilID, transform, 10 );
        //}
    }

    protected override void PerformAttack(Transform target)
    {
        if (!ObjectPoolManager.Instance.ContainsPool(RangedData.ProjectilID))
        {
            // 풀이 없다면, 1개짜리 풀을 새로 생성합니다.
            ObjectPoolManager.Instance.CreatePool(RangedData.ProjectilID, null, 1);
        }

        GameObject projectileObj = ObjectPoolManager.Instance.GetPool(RangedData.ProjectilID);

        Projectile projectile = projectileObj.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.Initialize(transform, target, bowData.spd, Data.Damage, Data.ScanRange, bowData.arcHeight,
                InstigatorTrans, RangedData.ProjectilID);
            projectile.transform.SetParent(null);
        }
    }

    public override void OnPoolingDisable()
    {
        base.OnPoolingDisable();
        //ObjectPoolManager.Instance.ClearPool(RangedData.ProjectilID, transform);
    }

    public override void SetWeaponLevelStatus(int level)
    {
        base.SetWeaponLevelStatus(level);
        bowData.spd = RangedData.ProjectileSpeed;
        bowData.arcHeight = RangedData.ProjectileArcHeight;
    }
}

public struct BowData
{
    public float spd;
    public float arcHeight;
}