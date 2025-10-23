using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerAttack))]
public class PlayerController : MonoBehaviour
{
    private Vector2 TargetVelocity;
    [SerializeField] private float rotationSpeed = 10f; // 회전 속도 조절
    [SerializeField] private Transform horseTrans;
    [SerializeField] private Transform modelTrans;
    [SerializeField] private float MoveSpeed = 5f;
    [SerializeField] private OrderCollider orderCollider;
    private bool isOrdering = false;

    PlayerAttack playerAttack;

    [SerializeField] private Collider playerCollider;
    public event Action OnOrderEnd;

    public bool isDeath { get; private set; }

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
        playerCollider = GetComponent<Collider>();
    }

    private void Start()
    {
        MoveSpeed = GetComponent<CharacterStats>().data.moveSpeed;
    }

    private void OnEnable()
    {
        StageManager.Instance.OnStageFail += OnRevive;
    }

    private void OnDisable()
    {
        StageManager.Instance.OnStageFail -= OnRevive;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        TargetVelocity = context.ReadValue<Vector2>();
    }


    private void FixedUpdate()
    {
        if (isDeath) return;

        Vector2 movDelta = TargetVelocity;

        movDelta *= Time.fixedDeltaTime * MoveSpeed;

        transform.position += new Vector3(movDelta.x, 0, movDelta.y);
        
        // 이동 중일때만 회전 적용
        if (TargetVelocity != Vector2.zero) 
        {
            float targetAngle = Mathf.Atan2(TargetVelocity.x, TargetVelocity.y) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);

            horseTrans.rotation = Quaternion.Lerp(horseTrans.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            if (!playerAttack.isAttacking)
            {
                modelTrans.rotation = Quaternion.Lerp(modelTrans.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            }
        }
    }
    
    public void OnDeath()
    {
        isDeath = true;
        playerCollider.enabled = false;
        tag = "IsDead";
    }

    private void OnRevive()
    {
        isDeath = false;
        playerCollider.enabled = true;
        tag = "Player";
    }

    public void ToggleOrderButton()
    {
        isOrdering = !isOrdering;
        orderCollider.gameObject.SetActive(isOrdering);
        if (!isOrdering)
        {
            OnOrderEnd?.Invoke();
        }
        else
        {
            orderCollider.StartDiffuse();
        }
    }
}
