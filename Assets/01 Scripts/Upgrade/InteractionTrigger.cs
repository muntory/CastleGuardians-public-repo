using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionTrigger : MonoBehaviour
{
    private ConstructureSeed parentSeedScript;

    private void Awake()
    {
        parentSeedScript = GetComponentInParent<ConstructureSeed>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (StageManager.Instance != null && StageManager.Instance.state != StageState.InPlay)
            {
                // 3. 스테이지 진행 중이 아닐 때만 부모에게 UI를 띄우라고 신호 보냄
                if (parentInteractable != null)
                {
                    parentInteractable.PlayerEnteredZone(other);
                }
            }
            // 스테이지 진행 중일 때 메시지를 보여줄 수 있음
            // else
            // {
            //     Debug.Log("스테이지 진행 중에는 건설할 수 없습니다.");
            // }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (parentSeedScript != null)
        {
            parentSeedScript.PlayerExitedZone(other);
        }
    }
}
