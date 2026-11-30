using UnityEngine;

[CreateAssetMenu(fileName = "Objective", menuName = "Halloween2026/Objective")]
public class Objective : ScriptableObject
{
    public string id;
    public string description;
    public Objective nextObjective;
}