using UnityEngine;

public class PortalManager : MonoBehaviour
{
    public GameObject ak, pistol;

    private void OnEnable()
    {
        EventsManager.onAKPortal += EventsManager_onAKPortal;
        EventsManager.onPistolPortal += EventsManager_onPistolPortal;
    }

    private void OnDisable()
    {
        EventsManager.onAKPortal -= EventsManager_onAKPortal;
        EventsManager.onPistolPortal -= EventsManager_onPistolPortal;
    }
    private void EventsManager_onAKPortal()
        {
            ak.SetActive(true);
            pistol.SetActive(false);
        }

        private void EventsManager_onPistolPortal()
        {
            ak.SetActive(false);
            pistol.SetActive(true);
        }

}
