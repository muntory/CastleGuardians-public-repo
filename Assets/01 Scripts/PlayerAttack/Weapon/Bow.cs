using UnityEngine;

public class Bow : BaseWeapon
{
    private RangedWeaponSO RangedData => weaponData as RangedWeaponSO;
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
            projectile.Initialize(transform, target, RangedData, InstigatorTrans, RangedData.ProjectilID);
            projectile.transform.SetParent(null);
        }
    }

    public override void OnPoolingDisable()
    {
        base.OnPoolingDisable();
        //ObjectPoolManager.Instance.ClearPool(RangedData.ProjectilID, transform);
    }
}
