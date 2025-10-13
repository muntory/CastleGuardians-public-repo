using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceProviders;

public class ProjectileManager : Singleton<ProjectileManager>
{
    private List<Projectile> activeProjectiles = new List<Projectile>(); // 활성화된 발사체

    public bool IsClearing { get; private set; }

    private void OnEnable()
    {
        StageManager.Instance.OnStageEnd_Immediate += ClearAllProjectiles;
    }

    private void OnDisable()
    {
        if (StageManager.IsCreatedInstance())
        {
            StageManager.Instance.OnStageEnd_Immediate -= ClearAllProjectiles;
        }
    }

    public void Register(Projectile projectile)
    {
        if (!activeProjectiles.Contains(projectile))
        {
            activeProjectiles.Add(projectile);
        }
    }

    public void UnRegister(Projectile projectile)
    {
        activeProjectiles.Remove(projectile);
    }

    private void ClearAllProjectiles()
    {
        IsClearing = true; // 풀 청소 시작

        // 리스트를 복제한 다음 순회(리스트 개수 변화에 대한 오류 방지)
        List<Projectile> projectilesToClear = new List<Projectile>(activeProjectiles);

        foreach (var projectile in projectilesToClear)
        {
            if (projectile != null && projectile.gameObject.activeInHierarchy)
            {
                projectile.ReturnToPool(); // 각 발사체별로 풀로 돌아가라고 명령
            }
        }
        activeProjectiles.Clear();

        IsClearing = false; // 풀 청소 종료
    }
}
