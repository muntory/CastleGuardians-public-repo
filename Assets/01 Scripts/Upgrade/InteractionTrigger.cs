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
        if (parentSeedScript != null)
        {
            parentSeedScript.PlayerEnteredZone(other);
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
