using System;
using UnityEngine;

public class TriggerHandler : MonoBehaviour
{
    public bool isAK, isPistol;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if(isAK)
            {
                EventsManager.Instance.AKportal();
                
            }

            if (isPistol) { EventsManager.Instance.PistolPortal(); }

        }
    }
}
