using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.AI.Navigation;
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
    private HashSet<GameObject> dirtyBuildings = new HashSet<GameObject>();
    private Coroutine meshUpdateCoroutine;
/*
    public void BuildingUpdate(GameObject building)
    {*//*
        // 변경된 건물 목록에 추가
        dirtyBuildings.Add(building);

        // 이미 갱신 대기 타이머가 돌아가고 있지 않다면, 새로 시작
        if (meshUpdateCoroutine == null)
        {
            meshUpdateCoroutine = StartCoroutine(CoalescedMeshUpdate());
        }*//*
    }

    private IEnumerator CoalescedMeshUpdate()
    {
        // ⭐ 지연 시간: 이 시간 동안 발생한 모든 요청을 합칩니다.
        yield return new WaitForSeconds(0.1f);

        if (dirtyBuildings.Count == 0)
        {
            // 빌드할 것이 없으면 코루틴 종료
            meshUpdateCoroutine = null;
            yield break;
        }

        // 현재는 부분 갱신 오버로드를 사용하지 못하므로, 
        // 변경된 건물 목록을 비우고 전체 NavMesh를 갱신합니다.
        dirtyBuildings.Clear();

        // 1. 모든 변경된 건물의 Bounds를 합칩니다.
        Bounds totalBounds = new Bounds();
        bool first = true;
        foreach (var building in dirtyBuildings)
        {
            BoxCollider box = building.GetComponentInChildren<BoxCollider>();
            if (box != null)
            {
                if (first) { totalBounds = box.bounds; first = false; }
                else { totalBounds.Encapsulate(box.bounds); }
            }
        }
        dirtyBuildings.Clear();

        // 3. 전체 NavMesh 갱신 (비동기) - 느리지만, 한 번만 호출됨
        var playerOp = playerSurface.UpdateNavMesh(playerSurface.navMeshData);
        var enemyOp = enemySurface.UpdateNavMesh(enemySurface.navMeshData);
/*
        NavMeshBuilder.UpdateNavMeshDataAsync(playerSurface.navMeshData, playerSurface.GetBuildSettings(),
           playerSurface.collectObjects , totalBounds);*/

        // 4. 두 갱신이 완료될 때까지 대기
        while (!playerOp.isDone || !enemyOp.isDone)
        {
            yield return null;
        }

        Debug.Log($"NavMesh updated (Coalesced) after 0.1s for multiple buildings.");
        meshUpdateCoroutine = null; // 코루틴 완료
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
*//*
        // 2. NavMeshModifiers 적용 (필요한 경우)
        if (navMeshModifiers != null && navMeshModifiers.Length > 0)
        {
            foreach (var modifier in navMeshModifiers)
            {
                // Modifier가 NavMeshSurface에 반영되도록 강제
                modifier.ForceUpdate();
            }
        }*//*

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
*/
    public List<Wall> GetWalls()
    {
        return activateWallObjs;
    }
}
