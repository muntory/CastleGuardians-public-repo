using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 발사체 이동 로직
/// </summary>
/// 
public class Projectile : MonoBehaviour
{
    public Transform Instigator;
    private Transform weaponTransform;
    private string poolKey; // 풀링 키

    [SerializeField] private Transform targetTransform;      // 현재 타겟의 위치
    private Vector3 startPosition;          // 발사체 시작 위치(플레이어 or 무기)

    private Vector3 lastKnownPosition;      // 타겟이 죽었을 때 예외 처리용 위치

    private float speed;                    // 발사체 속도
    private float arcHeight;
    private float damage;

    private bool isBeingReturned = false; // 현재 오브젝트 풀에 회수 대기중인지

    // 회전 계산 용 변수
    private Vector3 lastPosition;

    // 시간 기반 궤적 계산
    private float flightDuration;            // 전체 이동해야 할 거리
    private float timeElapsed;

    // 웨이브 종료 시 화살 처리 이벤트
    private void OnEnable()
    {
        ProjectileManager.Instance.Register(this);

    }

    private void OnDisable()
    {
        if (ProjectileManager.IsCreatedInstance() && !ProjectileManager.Instance.IsClearing)
        {
            ProjectileManager.Instance.UnRegister(this);
        }
    }

    public void Initialize(Transform start, Transform target, RangedWeaponSO weaponData, Transform instigator, Transform weaponTransform, string key)
    {
        this.transform.position = start.position;
        this.startPosition = start.position;
        this.targetTransform = target;

        this.poolKey = key;
        isBeingReturned = false;

        this.speed = weaponData.ProjectileSpeed;
        this.damage = weaponData.Damage;
        //this.arcHeight = projectileArcHeight; // 동적 높이 계산으로 변경
        this.lastPosition = transform.position;

        this.Instigator = instigator;
        this.weaponTransform = weaponTransform;

        if (Instigator.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            gameObject.layer = LayerMask.NameToLayer("EnemyAttack");
        }
        if (targetTransform != null)
        {
            lastKnownPosition = targetTransform.position;
            float distance = Vector3.Distance(startPosition, lastKnownPosition);

            // 거리에 비례한 포물선 높이 동적 할당
            // ScanRange를 최대 사거리 기준으로 삼아 비율 계산
            float arcRatio = Mathf.Clamp01(distance / weaponData.ScanRange);
            this.arcHeight = weaponData.ProjectileArcHeight * arcRatio; // 최종 높이 결정

            flightDuration = distance / (speed + 0.001f); // 시간 = 거리 / 속력인대 여기서 speed에 0.001f를 더하는 것은
                                                          //만약 speed가 0이 되어도 아주 작은 값을 더해 오류가 발생하는 것을 막음
            timeElapsed = 0f;

            Debug.Log($"[Projectile Init] Speed: {speed}, Distance: {distance}, FlightDuration: {flightDuration}");
        }
    }


    private void FixedUpdate()
    {
        UpdateTargetPosition();
        MovementToTarget();
        RotationToTarget();
        CheckForArrival();
    }

    // 타겟이 죽었는지 확인, 살아있다면 마지막 위치를 갱신
    private void UpdateTargetPosition()
    {
        // 조건 1: 타겟의 참조가 존재
        // 조건 2: 그 타겟이 현재 씬에서 활성 상태인가
        if (targetTransform != null && targetTransform.gameObject.activeInHierarchy)
        {
            // 두 조건이 모두 참일 때만, 타겟을 계속 추적합니다.
            lastKnownPosition = targetTransform.position;
        }
        else
        {
            // 둘 중 하나라도 거짓이라면 (타겟이 죽었거나 비활성화됐다면),
            // "타겟을 잃었다"고 판단하고 참조를 스스로 끊어버립니다.
            targetTransform = null;
        }
    }

    // 발사체의 이동 로직 메서드
    private void MovementToTarget()
    {
        /*
        // 수평 이동 로직(몬스터 추적)
        Vector3 nextHorizontalPos = Vector3.MoveTowards(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(lastKnownPosition.x, 0, lastKnownPosition.z),
            speed * Time.deltaTime
        );

        timeElapsed += Time.deltaTime;
        float journeyFraction = timeElapsed / flightDuration;

        // 높이 계산 추가 로직
        // 비행 진행도에 따라 발사 높이에서 타겟 높이까지 부드럽게 변하도록 변경
        float baseHeight = Mathf.Lerp(startPosition.y, lastKnownPosition.y, journeyFraction);

        // 동적 journeyFraction 계산으로 수정
        float yOffset = 0;
        if (journeyFraction > 0)
        {
            journeyFraction = Mathf.Clamp01(journeyFraction); // 안전장치
            yOffset = Mathf.Sin(journeyFraction * Mathf.PI) * arcHeight;
        }

        // 최종 위치 적용
        transform.position = new Vector3(nextHorizontalPos.x, baseHeight + yOffset, nextHorizontalPos.z);
        */

        // 시간 기반으로 전체 여정의 진행도(0.0 ~ 1.0)를 계산합니다.
        timeElapsed += Time.fixedDeltaTime;
        float journeyFraction = timeElapsed / flightDuration;
        journeyFraction = Mathf.Clamp01(journeyFraction); // 안전장치

        // Lerp를 사용해 시작점과 목표점을 잇는 직선상의 현재 위치를 계산합니다.
        Vector3 basePosition = Vector3.Lerp(startPosition, lastKnownPosition, journeyFraction);

        // Sin 함수를 이용해 포물선의 높이(Y축 오프셋)를 계산합니다.
        float yOffset = Mathf.Sin(journeyFraction * Mathf.PI) * arcHeight;

        // 직선 위치에 포물선 높이를 더해 최종 위치를 결정합니다.
        transform.position = basePosition + new Vector3(0, yOffset, 0);
    }


    // 회전 처리 로직
    private void RotationToTarget()
    {
        Vector3 direction = transform.position - lastPosition;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        lastPosition = transform.position;
    }

    // 타겟이 죽어서 마지막 위치에 도달했을 때
    // 화살이 연달아 두 발 날라갈 때, 한 발 먼저 맞고 죽으면 그 다음 화살이 그 자리에서 멈추는 버그?
    private void CheckForArrival()
    {
        if (targetTransform != null) return; // 타겟이 살아있다면 OnCollisionEnter가 동작

        float horizontalDistance = Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(lastKnownPosition.x, 0, lastKnownPosition.z)
            );
        //Debug.Log("거리 or 시간 변수 측정중");

        // 0929: 거리로 확인 로직 + 시간이 지나면 삭제되도록 변경
        if (horizontalDistance < 0.2f || timeElapsed >= flightDuration)
        {
            //gameObject.SetActive(false);
            //Debug.Log("거리 or 시간 변수 조건 충족");
            //확인 필요 - SMC
            ReturnToPool();
        }
    }

    // 웨이브 종료 시 화살 처리 메서드
    public void ReturnToPool()
    {
        if (isBeingReturned) return; // 이미 회수 절차를 진행했다면

        isBeingReturned = true;
        ObjectPoolManager.Instance.ResivePool(this.poolKey, gameObject, weaponTransform);
    }


    // 살아있는 타겟 공격시 발동
    private void OnTriggerEnter(Collider collision)
    {
        if (StageManager.Instance.state != StageState.InPlay) return; // '플레이 중' 상태가 아니면, 아무것도 하지 않고 즉시 종료

        Debug.Log("부딪힌 Transform : " + collision.transform);
        // 부딪힌 상대가 지정한 타겟이 맞는지 확인
        if ((targetTransform != null && collision.transform == targetTransform))
        {
            // 타겟이 맞다면 데미지를 준다.
            if (collision.gameObject.TryGetComponent<CharacterStats>(out var status))
            {
                status.TakeDamage(Instigator, damage);

                Debug.Log("발사체 트리거 닿음");
                ReturnToPool();
            }
        }
    }
}
