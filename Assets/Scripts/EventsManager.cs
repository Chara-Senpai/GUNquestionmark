using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class EventsManager : MonoBehaviour
{
    private static EventsManager instance;
    public static EventsManager Instance {  get { return instance; } }
    public delegate void PortalEvent();
    public static PortalEvent onAKPortal = delegate { };
    public static PortalEvent onPistolPortal = delegate { };

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
        }
    }

    public void AKportal()
    {
        onAKPortal?.Invoke();
    }
    public void PistolPortal()
    {
        onPistolPortal?.Invoke();
    }
}
