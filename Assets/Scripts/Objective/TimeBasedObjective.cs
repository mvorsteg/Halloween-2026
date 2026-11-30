using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Time Based Objective", menuName = "Halloween2026/Time-Based Objective")]
public class TimeBasedObjective : Objective
{
    public int timeId;
    public float timeToWait;
}