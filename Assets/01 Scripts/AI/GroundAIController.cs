using UnityEngine;
using UnityEngine.AI;

public class GroundAIController : AIControllerBase
{
    Vector3 randomTargetOffset;
    Vector3 targetPosition;

    NavMeshPath path;
    NavMeshHit navHit;
    protected override void Awake()
    {
        base.Awake();

        randomTargetOffset = Random.insideUnitSphere;

        path = new NavMeshPath();
        
    }
    protected override void OnEnable()
    {
        base.OnEnable();

    }

    protected override void Update()
    {
        base.Update();
        
    }


    protected override void ChaseTarget()
    {
        
        if (shouldStop)
        {
            agent.isStopped = true;
        }
        else
        {
            agent.isStopped = false;
            targetPosition = Target.position + randomTargetOffset;

            bool hasPath = NavMesh.CalculatePath(transform.position, GetNearestNavMeshPosition(targetPosition), NavMesh.AllAreas, path);

            if (hasPath && path.status == NavMeshPathStatus.PathPartial)
            {
                Vector3 position = path.corners[path.corners.Length - 1];
                int count = Physics.OverlapSphereNonAlloc(position, 5f, overlaps, StructureLayerMask);

                if (count < 1)
                {
                    Debug.Log("구조물 제외한 무언가가 막고 있음");
                    return;
                }

                float minDist = 12345;
                int targetIdx = -1;

                for (int i = 0; i < count; ++i)
                {
                    float dist = Vector3.Distance(position, overlaps[i].transform.position);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        targetIdx = i;
                    }
                }

                Target = overlaps[targetIdx].transform;
            }
            targetPosition = Target.position + randomTargetOffset;
            agent.SetPath(path);
            //agent.SetDestination(targetPosition);
            
        }
    }

    Vector3 GetNearestNavMeshPosition(Vector3 position)
    {
        if (NavMesh.SamplePosition(position, out navHit, 3f, NavMesh.AllAreas))
        {
            return navHit.position;
        }

        return Vector3.zero;
    }
    
}
