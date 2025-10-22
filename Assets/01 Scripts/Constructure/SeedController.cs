using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SeedController : MonoBehaviour
{
    private int startIndex = 1;
    public Dictionary<int, ConstructureSeed> seeds = new();


    private void Awake()
    {
        foreach(Transform obj in transform)
        {
            if(transform != obj)
            {
                var seed = obj.GetComponent<ConstructureSeed>();
                seeds[startIndex] = seed;
                seed.indexNumber = startIndex++;
            }
        }
    }

    public void LoadStructure()
    {
        var structureCardDict = StageManager.data.structureCards;
        var structureLvDict = StageManager.data.structureLevels;

        foreach (var card in structureCardDict.Keys.ToList())
        {
            StructureBase targetStructure = null;

            if(card == 0)
            {
                targetStructure = StageManager.Instance.Basement;
            }
            else if (seeds[card] != null && seeds[card].gameObject.activeSelf)
            {
                targetStructure = seeds[card].BuildStructure();
            }

            if (targetStructure != null)
            {
                targetStructure.SetDataSO(DataManager.Instance.GetSOData<StructureSO>(structureCardDict[card]));
                targetStructure.SetLevelStatus(structureLvDict[card]);
            }
        }
    }
}
