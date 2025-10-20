using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeedController : MonoBehaviour
{
    private int startIndex = 1;

    private void Awake()
    {
        foreach(Transform obj in transform)
        {
            if(transform != obj)
            {
                obj.GetComponent<ConstructureSeed>().indexNumber = startIndex++;
            }
        }
    }
}
