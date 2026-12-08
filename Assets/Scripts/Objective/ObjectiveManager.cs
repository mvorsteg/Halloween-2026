using System.Collections;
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

        if (objective is TimeBasedObjective tbo)
        {
            instance.StartCoroutine(instance.Wait(tbo.timeToWait, tbo.timeId));
        }
        PerformObjectiveFunction(objective.actionOnLoad, objective.argOnLoad);
    }

    public static void CompleteObjective(ObjectiveProgress objective)
    {
        objective.isCompleted = true;
        PerformObjectiveFunction(objective.objective.actionOnComplete, objective.objective.argOnComplete);
        if (objective.objective.nextObjective != null)
        {
            AddNewObjective(objective.objective.nextObjective);
        }
    }

    private static void PerformObjectiveFunction(Objective.ScriptedActionType action, int arg)
    {
        
        switch (action)
        {
            case Objective.ScriptedActionType.SpawnCustomer:
                {
                    CustomerSpawner.SpawnCustomer(arg);
                }
                break;
            case Objective.ScriptedActionType.SpawnVampire:
                {
                    CustomerSpawner.SpawnVampire();
                }
                break;
            case Objective.ScriptedActionType.TurnOffLights:
                {
                    LightControls.TurnOffLights();
                }
                break;
            case Objective.ScriptedActionType.LockDoor:
                {
                    FindAnyObjectByType<SlidingDoor>().locked = true;
                }
                break;
            case Objective.ScriptedActionType.UnlockDoor:
                {
                    
                    FindAnyObjectByType<SlidingDoor>().locked = false;
                }
                break;
            case Objective.ScriptedActionType.FinishCheckoutSequence:
                {
                    ActionCompleted(4);
                }
                break;
            case Objective.ScriptedActionType.UnlockCar:
                {
                    FindAnyObjectByType<Car>().EnableInteraction();
                }
                break;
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
                    //instance.objectiveHUD.UpdateObjectiveProgress(obj.objective.description + "(" + obj.currentProgress + "/" + obj.maxAmount);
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

    private IEnumerator Wait(float amount, int timeId)
    {
        yield return new WaitForSeconds(amount);
        TimeGoalElapsed(timeId);
    }
}