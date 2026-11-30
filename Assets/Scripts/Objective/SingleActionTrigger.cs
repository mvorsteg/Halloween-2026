using UnityEngine;

public class SingleActionTrigger : MonoBehaviour
{
    public int actionId;

    public void OnAction()
    {
        ObjectiveManager.ActionCompleted(actionId);
    }
}