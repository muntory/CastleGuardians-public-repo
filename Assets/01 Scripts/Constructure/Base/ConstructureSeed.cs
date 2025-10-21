using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ConstructureSeed : MonoBehaviour
{
    private enum ConstructureType
    {
        GoldMining, Tower, Wall, Barrack
    }

    [SerializeField] private ConstructureType type;

    [SerializeField] InteractionZone interactionZone;
    [SerializeField] public int indexNumber;

    private void Awake()
    {
        if (interactionZone != null)
        {
            interactionZone.OnInteract += CheckBuild;
        }
    }

    private void CheckBuild()
    {
        if (StageManager.Instance.ConsumeGold(2))
        {
            BuildStructure();
        }
    }

    public StructureBase BuildStructure()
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
            var structure = obj.GetComponent<StructureBase>();
            if (structure != null)
            {
                obj.GetComponent<StructureBase>().IndexNumber = indexNumber;
                obj.GetComponent<StructureBase>().SetDataSO(so);
                Destroy(gameObject);
                return structure;
            }
            //ObjectPoolManager.Instance.ResivePool("", gameObject);
        }

        return null;
    }
}
