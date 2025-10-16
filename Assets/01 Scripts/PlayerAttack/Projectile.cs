using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 발사체 이동 로직
/// </summary>
/// 
public class Projectile : MonoBehaviour
{
    // 상태 변수
    [SerializeField] private Transform targetTransform;      // 현재 타겟의 위치
    private Vector3 startPosition;          // 발사체 시작 위치(플레이어 or 무기)
    private Vector3 lastKnownPosition;      // 타겟이 죽었을 때 예외 처리용 위치
    private bool isBeingReturned = false; // 현재 오브젝트 풀에 회수 대기중인지

    // 데이터 변수
    private string poolKey; // 풀링 키
    private float speed; 
    private float arcHeight;
    private float damage;
    public Transform Instigator;
    //private Transform weaponTransform;

    // 궤적 계산용 변수
    private float flightDuration;            // 전체 이동해야 할 거리
    private float timeElapsed;
    private Vector3 lastPosition;


    public void Initialize(Transform start, Transform target, RangedWeaponSO weaponData, Transform instigator, string key)
    {
        // 상태 변수 초기화
        this.transform.position = start.position;
        this.startPosition = start.position;
        this.targetTransform = target;

        // 데이터 변수 초기화
        this.poolKey = key;
        isBeingReturned = false;
        this.speed = weaponData.ProjectileSpeed;
        this.damage = weaponData.Damage;
        this.Instigator = instigator;

        // 궤적 계산용 변수 초기화
        this.lastPosition = transform.position;

        if (instigator.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            gameObject.layer = LayerMask.NameToLayer("EnemyAttack");
        }
        else
        {
            gameObject.layer = LayerMask.NameToLayer("PlayerAttack");
        }
        //this.weaponTransform = weaponTransform; // 활 위치는 몰라도 됨

        //if (Instigator.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        //{
        //    gameObject.layer = LayerMask.NameToLayer("EnemyAttack");
        //}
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
        if (isBeingReturned) return;

        timeElapsed += Time.fixedDeltaTime;
        if (timeElapsed >= flightDuration)
        {
            // 시간이 다 되면, 목표가 있든 없든 무조건 회수됩니다.
            ReturnToPool();
            return; // 이후 로직을 실행하지 않고 종료
        }

        UpdateTargetPosition();
        MovementToTarget();
        RotationToTarget();
    }

    // 타겟이 죽었는지 확인, 살아있다면 마지막 위치를 갱신
    private void UpdateTargetPosition()
    {
        // 조건 1: 타겟의 참조가 존재
        // 조건 2: 그 타겟이 현재 씬에서 활성 상태인가
        if (targetTransform != null && targetTransform.gameObject.activeInHierarchy)
        {
            if (targetTransform.TryGetComponent<CharacterStats>(out var status) && status.data.currentHealth > 0)
            {
                // 세 조건이 모두 참일 때만, 타겟을 '살아있다'고 판단하고 계속 추적합니다.
                lastKnownPosition = targetTransform.position;
            }
            else
            {
                targetTransform = null; // 체력이 0 이하면 '죽었다'고 판단하고 추적을 포기합니다.
            }
        }
        else
        {
            targetTransform = null;
        }
    }

    // 발사체의 이동 로직 메서드
    private void MovementToTarget()
    {
        // 시간 기반으로 전체 여정의 진행도(0.0 ~ 1.0)를 계산합니다.
        float journeyFraction = timeElapsed / flightDuration;

        // Lerp를 사용해 시작점과 목표점을 잇는 직선상의 현재 위치를 계산합니다.
        Vector3 basePosition = Vector3.Lerp(startPosition, lastKnownPosition, journeyFraction);

        // Sin 함수를 이용해 포물선의 높이(Y축 오프셋)를 계산합니다.
        float yOffset = Mathf.Sin(Mathf.Clamp01(journeyFraction) * Mathf.PI) * arcHeight;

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
    // 아 화난다 시간, 거리 로직 그냥 뺍니다.
    private void CheckForArrival()
    {
        if (targetTransform != null) return; // 타겟이 살아있다면 OnCollisionEnter가 동작

        float horizontalDistance = Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(lastKnownPosition.x, 0, lastKnownPosition.z)
            );
        //Debug.Log("거리 or 시간 변수 측정중");

        // 0929: 거리로 확인 로직 + 시간이 지나면 삭제되도록 변경
        if (horizontalDistance < 0.5f || timeElapsed >= flightDuration)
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
        ObjectPoolManager.Instance.ResivePool(this.poolKey, gameObject, null);
    }


    // 살아있는 타겟 공격시 발동
    private void OnTriggerEnter(Collider collision)
    {
        // '플레이 중' 상태가 아니면, 아무것도 하지 않고 즉시 종료
        if (isBeingReturned || StageManager.Instance.state == StageState.InPlay)
        {
            // 부딪힌 상대가 지정한 타겟이 맞는지 확인
            if ((targetTransform != null && collision.transform == targetTransform))
            {
                // 타겟이 맞다면 데미지를 준다.
                if (collision.gameObject.TryGetComponent<CharacterStats>(out var status))
                {
                    status.TakeDamage(Instigator, damage);
                    ReturnToPool();
                }
            }
        }
    }
}
