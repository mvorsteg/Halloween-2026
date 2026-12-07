using UnityEngine;

public class CleanupTrigger : MonoBehaviour
{
    public int actionId;

    public void OnAction()
    {
        ObjectiveManager.ItemCleaned(actionId);
    }
}