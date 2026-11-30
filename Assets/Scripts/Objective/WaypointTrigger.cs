using UnityEngine;

public class WaypointTrigger : MonoBehaviour
{
    public int waypointId;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            ObjectiveManager.WaypointReached(waypointId);
        }
    }
}