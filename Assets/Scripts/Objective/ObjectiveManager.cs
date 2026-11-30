using System.Collections.Generic;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    private static ObjectiveManager instance;

    [SerializeField]
    private ObjectiveHUD objectiveHUD;

    [SerializeField]
    private Journal journal;

    private List<ObjectiveProgress> activeObjectives = new List<ObjectiveProgress>();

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
        ObjectiveProgress obj = new ObjectiveProgress();
        obj.objective = objective;
        instance.activeObjectives.Add(obj);
        if (instance.objectiveHUD != null)
        {
            instance.objectiveHUD.AddNewObjective(objective.description);
        }
        if (instance.journal != null)
        {
            instance.journal.AddObjective(objective.description);
        }
    }

    public static void CompleteObjective(ObjectiveProgress objective)
    {
        objective.isCompleted = true;
        if (objective.objective.nextObjective != null)
        {
            AddNewObjective(objective.objective.nextObjective);
        }
    }

    public static void ItemScanned(int itemId)
    {
        foreach (ObjectiveProgress obj in instance.activeObjectives)
        {
            if (obj.isCompleted)
            {
                continue;
            }
            if (obj.objective is ScanObjective scan)
            {
                if (scan.itemsToScan.Contains(itemId))
                {
                    obj.currentProgress++;
                    instance.objectiveHUD.UpdateObjectiveProgress(obj.objective.description + "(" + obj.currentProgress + "/" + obj.maxAmount);
                    if (obj.currentProgress >= scan.itemsToScan.Count)
                    {
                        CompleteObjective(obj);
                        GrocerySpawner.NotifyAllItemsScanned();
                        break;
                    }
                }
            }
        }
    }

    public static void ItemCleaned(int itemId)
    {        
        foreach (ObjectiveProgress obj in instance.activeObjectives)
        {
            if (obj.isCompleted)
            {
                continue;
            }
            if (obj.objective is CleanupObjective cleanup)
            {
                if (cleanup.itemsToClean.Contains(itemId))
                {
                    obj.currentProgress++;
                    if (obj.currentProgress >= cleanup.itemsToClean.Count)
                    {
                        CompleteObjective(obj);
                        break;
                    }
                }
            }
        }
    }

    public static void ActionCompleted(int actionId)
    {        
        foreach (ObjectiveProgress obj in instance.activeObjectives)
        {
            if (obj.isCompleted)
            {
                continue;
            }
            if (obj.objective is SingleActionObjective action)
            {
                if (action.actionId == actionId)
                {
                    CompleteObjective(obj);
                    break;
                }
            }
        }
    }

    public static void WaypointReached(int waypointId)
    {
        foreach (ObjectiveProgress obj in instance.activeObjectives)
        {
            if (obj.isCompleted)
            {
                continue;
            }
            if (obj.objective is WaypointObjective waypointObjective)
            {
                if (waypointObjective.waypointId == waypointId)
                {
                    CompleteObjective(obj);
                    break;
                }
            }
        }
    }

    public static void TimeGoalElapsed(int timeId)
    {        
        foreach (ObjectiveProgress obj in instance.activeObjectives)
        {
            if (obj.isCompleted)
            {
                continue;
            }
            if (obj.objective is TimeBasedObjective timeBasedObjective)
            {
                if (timeBasedObjective.timeId == timeId)
                {
                    CompleteObjective(obj);
                    break;
                }
            }
        }
    }
}