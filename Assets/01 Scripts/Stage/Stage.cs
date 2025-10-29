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

        meshBuildCoroutine = StartCoroutine(BuildMesh(building));
//        await BuildMeshAsync(building);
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
