using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    private static ObjectiveManager instance;

    [SerializeField]
    private ObjectiveHUD objectiveHUD;

    [SerializeField]
    private Journal journal;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    public static void AddNewObjective(Objective objective)
    {
        if (instance.objectiveHUD != null)
        {
            instance.objectiveHUD.AddNewObjective(objective.description);
        }
        if (instance.journal != null)
        {
            instance.journal.AddObjective(objective.description);
        }
    }
}