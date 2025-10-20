using System.Collections;
using System.Collections.Generic;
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
}
