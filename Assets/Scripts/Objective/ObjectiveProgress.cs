[System.Serializable]
public class ObjectiveProgress
{
    public Objective objective;

    public int currentProgress;
    public float elapsedTime;

    public bool isCompleted;

    public float maxAmount
    {
        get
        {            
            if (objective is ScanObjective scan)
                return scan.itemsToScan.Count;

            if (objective is CleanupObjective cleanup)
                return cleanup.itemsToClean.Count;

            if (objective is TimeBasedObjective survive)
                return survive.timeToWait;

            return 1;
        }
    }

    public float ProgressPercentage
    {
        get
        {
            if (objective is ScanObjective scan)
                return (float)currentProgress / scan.itemsToScan.Count;

            if (objective is CleanupObjective cleanup)
                return (float)currentProgress / cleanup.itemsToClean.Count;

            if (objective is TimeBasedObjective survive)
                return elapsedTime / survive.timeToWait;

            return isCompleted ? 1f : 0f;
        }
    }
}