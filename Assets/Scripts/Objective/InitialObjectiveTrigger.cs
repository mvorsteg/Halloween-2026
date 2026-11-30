using UnityEngine;

public class InitialObjectiveTrigger : MonoBehaviour
{
    public Objective objectiveToAdd;
    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    private void Start()
    {
        if (objectiveToAdd != null)
        {
            ObjectiveManager.AddNewObjective(objectiveToAdd);
        }
    }
}