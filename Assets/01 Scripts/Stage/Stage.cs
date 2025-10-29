using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.AI.Navigation;
using UnityEditor.Build.Pipeline;
using UnityEngine;
using UnityEngine.AI;

public class Stage : MonoBehaviour
{
    public Transform StructureTrans;
    public Transform StructureSeedTrans;
    public Transform ObjDropTrans;

    [SerializeField] NavMeshSurface playerSurface;
    [SerializeField] NavMeshSurface enemySurface;

    private Coroutine meshBuildCoroutine;

    private List<Wall> activateWallObjs = new();

    public SeedController seedController;

    private void Awake()
    {
        StageManager.Instance.Stage = this;

        ObjectPoolManager.Instance.CreatePool("GoldMining", StructureTrans);
        ObjectPoolManager.Instance.CreatePool("Tower", StructureTrans);
        ObjectPoolManager.Instance.CreatePool("Wall", StructureTrans);
        ObjectPoolManager.Instance.CreatePool("Barrack", StructureTrans);
    }

    private void Start()
    {
//        StartMeshBuild();
    }

    private void StartMeshBuild()
    {
        playerSurface.BuildNavMesh();
        enemySurface.BuildNavMesh();
    }

    public void WallEnable(Wall wall)
    {
        if (!activateWallObjs.Contains(wall))
        {
            activateWallObjs.Add(wall);
        }
    }

    public void WallDisable(Wall wall)
    {
        if (activateWallObjs.Contains(wall))
        {
            activateWallObjs.Remove(wall);
        }
    }

    public async void BuildingUpdate(GameObject building)
    {
        if (meshBuildCoroutine != null)
        {
            StopCoroutine(meshBuildCoroutine);
        }

        //        meshBuildCoroutine = StartCoroutine(BuildMesh(building));
        await BuildMeshAsync(building);
    }

    // 성능 개선 필요
    private async Task BuildMeshAsync(GameObject building)
    {
        var box = building.GetComponentInChildren<BoxCollider>();
        if (box == null) return;

        // 1️⃣ 건물 주변 Bounds 계산 (약간 여유)
        var bounds = box.bounds;
        bounds.Expand(2f);

        // 2️⃣ NavMesh 빌드 소스 수집
        var sources = new List<NavMeshBuildSource>();
        NavMeshBuilder.CollectSources(
            bounds,
            LayerMask.GetMask("Walkable"),
            NavMeshCollectGeometry.RenderMeshes,
            0,
            new List<NavMeshBuildMarkup>(),
            sources
        );

        // 3️⃣ Player용 NavMeshData 생성 및 비동기 빌드
        var playerData = new NavMeshData();
        var playerOp = NavMeshBuilder.UpdateNavMeshDataAsync(
            playerData,
            playerSurface.GetBuildSettings(),
            sources,
            bounds
        );

        // 4️⃣ Enemy용 NavMeshData 생성 및 비동기 빌드
        var enemyData = new NavMeshData();
        var enemyOp = NavMeshBuilder.UpdateNavMeshDataAsync(
            enemyData,
            enemySurface.GetBuildSettings(),
            sources,
            bounds
        );

        // 5️⃣ 두 NavMesh 빌드가 모두 완료될 때까지 대기
        while (!playerOp.isDone || !enemyOp.isDone)
            await Task.Yield();

        // 6️⃣ 각각 NavMesh에 추가 (병합됨)
        NavMesh.AddNavMeshData(playerData);
        NavMesh.AddNavMeshData(enemyData);

        Debug.Log($"Partial NavMesh added around {building.name} for Player & Enemy.");
    }

    private IEnumerator BuildMesh(GameObject building)
    {
        // 1. BoxCollider 기준 Bounds 계산
        BoxCollider box = building.GetComponentInChildren<BoxCollider>();
        if (box == null)
        {
            Debug.LogWarning("Building has no BoxCollider for NavMesh update.");
            yield break;
        }

        Bounds bounds = box.bounds;
/*
        // 2. NavMeshModifiers 적용 (필요한 경우)
        if (navMeshModifiers != null && navMeshModifiers.Length > 0)
        {
            foreach (var modifier in navMeshModifiers)
            {
                // Modifier가 NavMeshSurface에 반영되도록 강제
                modifier.ForceUpdate();
            }
        }*/

        // 3. 부분 NavMesh 갱신 (비동기)
        var playerOp = playerSurface.UpdateNavMesh(playerSurface.navMeshData);
        var enemyOp = enemySurface.UpdateNavMesh(enemySurface.navMeshData);

        // 4. 두 갱신이 완료될 때까지 대기
        while (!playerOp.isDone || !enemyOp.isDone)
        {
            yield return null;
        }

        Debug.Log($"NavMesh updated for building: {building.name}");
    }

    public List<Wall> GetWalls()
    {
        return activateWallObjs;
    }
}
