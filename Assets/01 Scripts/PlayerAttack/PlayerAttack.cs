using UnityEngine;

/// <summary>
/// 임시 공격 호출 스크립트
/// </summary>
public class PlayerAttack : MonoBehaviour
{
    // 인스펙터 창에서 현재 장착 중인 무기를 연결해줄 변수
    [SerializeField] public BaseWeapon currentWeapon;
    [SerializeField] private EnemyScanner scanner;
    [SerializeField] private Transform modelTrans;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] AnimInstanceGround animInstance;

    [SerializeField] private PlayerController controller;

    public bool isAttacking { get; private set; }
    private void Start()
    {
        // 게임 시작 시, 현재 무기의 데이터에 맞춰 스캐너 범위 설정
        ApplyWeaponScanRange();

        if(controller == null)
        {
            controller = GetComponent<PlayerController>();
        }

        if (animInstance == null)
        {
            animInstance = GetComponent<AnimInstanceGround>();
        }
    }

    private void FixedUpdate()
    {
        if (controller.isDeath)
        {
            return;
        }
        if (isAttacking && scanner.nearestTarget != null)
        {
            Vector3 dir = scanner.nearestTarget.position - transform.position;

            float targetAngle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;

            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);

            modelTrans.rotation = Quaternion.Lerp(modelTrans.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        }
    }

    private void Update()
    {
        if (controller.isDeath)
        {
            return;
        }
        // 무기가 연결되어 있는지 확인하고, 연결되어 있다면 공격 명령
        if (scanner != null && scanner.nearestTarget != null)
        {
            if (currentWeapon != null)
            {
                animInstance.PlayAttackAnimation();
                isAttacking = true;
                currentWeapon.Attack(scanner.nearestTarget);
            }
        }
        else
        {
            isAttacking = false;
        }
    }

    // 무기별 탐지 범위 가져오기
    private void ApplyWeaponScanRange()
    {
        if (currentWeapon != null && scanner != null)
        {
            // 1. 무기로부터 WeaponSO 데이터를 가져옵니다.
            BaseWeaponSO data = currentWeapon.GetWeaponData();
            // 2. 스캐너의 탐지 범위를 SO에 있는 값으로 설정합니다.
            scanner.scanRange = data.ScanRange;
            scanner.detectCollider.radius = scanner.scanRange;
            if (data.Type == WeaponType.Ranged)
            {
                scanner.detectCollider.height = 40;
            }
            else
            {
                scanner.detectCollider.height = scanner.scanRange;
            }
        }
    }

    // 무기 교체시 현재 무기의 스캔 범위 변경 메서드
    public void EquipNewWeapon(BaseWeapon newWeapon)
    {
        currentWeapon = newWeapon;
        currentWeapon.InstigatorTrans = transform;
        ApplyWeaponScanRange();
    }
}
