using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Objective", menuName = "Halloween2026/Objective")]
public class Objective : ScriptableObject
{
    public enum ScriptedActionType
    {
        
        None,
        SpawnCustomer,
        SpawnVampire,
        TurnOffLights,
        LockDoor,
        UnlockDoor,
        FinishCheckoutSequence,
        UnlockCar,
    }
    public string id;
    public string description;
    public Objective nextObjective;
    public ScriptedActionType actionOnLoad = ScriptedActionType.None;
    public int argOnLoad;
    public ScriptedActionType actionOnComplete = ScriptedActionType.None;
    public int argOnComplete;
}