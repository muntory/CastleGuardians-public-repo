using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ConstructureSeed : MonoBehaviour
{
    private enum ConstructureType
    {
        GoldMining, Tower, Wall, Barrack
    }

    [SerializeField] private ConstructureType type;

    [SerializeField] InteractionZone interactionZone;
    
    [Header("건설 정보")]
    [SerializeField] private float constructionTime = 3f;
    [SerializeField] private Image timerCircle;
    
    private void Awake()
    {
        if (interactionZone != null)
        {
            // interactionZone.OnInteract += Build;
        }
    }
    
    public void PlayerEnteredZone(Collider playerCollider)
    {
        if (playerCollider.CompareTag("Player"))
        {
            InteractionUI.instance.ShowPanel(this);
        }
    }
    
    public void PlayerExitedZone(Collider playerCollider)
    {
        if (playerCollider.CompareTag("Player"))
        {
            InteractionUI.instance.HidePanel();
        }
    }
    
    public void StartConstructionProcess()
    {
        StartCoroutine(ConstructionTimerCoroutine());
    }

    private IEnumerator ConstructionTimerCoroutine()
    {
        // 원형 타이머 UI 활성화 및 초기화
        if (timerCircle != null)
        {
            timerCircle.gameObject.SetActive(true);
            timerCircle.fillAmount = 0;
        }

        // 타이머 시작. constructionTime 만큼 시간이 흐를 때까지 반복
        float elapsedTime = 0f;
        while (elapsedTime < constructionTime)
        {
            elapsedTime += Time.deltaTime; // 흐른 시간 누적
            if (timerCircle != null)
            {
                // 시간에 따라 원형 이미지 채움
                timerCircle.fillAmount = elapsedTime / constructionTime;
            }
            yield return null; // 다음 프레임까지 대기
        }
        
        // 타이머가 완료되면 Build를 실행함
        Build();
    }
    private void Build()
    {
        if (StageManager.Instance.ConsumeGold(2))
        {
            string keyName = "";
            StructureSO so = null;
            switch (type)
            {
                case ConstructureType.GoldMining:
                    keyName = "GoldMining";
                    so = DataManager.Instance.GetSOData<GoldMiningSO>(310000);
                    break;

                case ConstructureType.Tower:
                    keyName = "Tower";
                    so = DataManager.Instance.GetSOData<TowerSO>(320000);
                    break;

                case ConstructureType.Wall:
                    keyName = "Wall";
                    so = DataManager.Instance.GetSOData<WallSO>(340000);
                    break;

                case ConstructureType.Barrack:
                    keyName = "Barrack";
                    so = DataManager.Instance.GetSOData<BarrackSO>(330000);
                    break;
            }

            if (keyName != "" && so != null)
            {
                var obj = ObjectPoolManager.Instance.GetPool(keyName, StageManager.Instance.Stage.StructureTrans);
                obj.transform.position = transform.position;
                obj.transform.rotation = transform.rotation;

                // SO Data로드 후 주입
                obj.GetComponent<StructureBase>().SetDataSO(so);
                //ObjectPoolManager.Instance.ResivePool("", gameObject);
                Destroy(gameObject);
            }
        }
    }
}
