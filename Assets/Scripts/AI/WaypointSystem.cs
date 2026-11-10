using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum WaypointGroup
{
    Aisle,
    Boxes,
    Deli
}

public class WaypointSystem : MonoBehaviour
{
    public GameObject aisleWaypointParent, boxWaypointParent, deliWaypointParent;
    private Dictionary<Waypoint, WaypointGroup> waypointGroupMappings;
    private Dictionary<WaypointGroup, List<Waypoint>> groupLookup;
    public float chanceToStayInGroup = 0.7f;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        waypointGroupMappings = new Dictionary<Waypoint, WaypointGroup>();
        groupLookup = new Dictionary<WaypointGroup, List<Waypoint>>();

        groupLookup[WaypointGroup.Aisle] = new List<Waypoint>();
        groupLookup[WaypointGroup.Boxes] = new List<Waypoint>();
        groupLookup[WaypointGroup.Deli] = new List<Waypoint>();

        foreach (Waypoint waypoint in aisleWaypointParent.GetComponentsInChildren<Waypoint>())
        {
            waypointGroupMappings[waypoint] = WaypointGroup.Aisle;
            groupLookup[WaypointGroup.Aisle].Add(waypoint);
        }
        foreach (Waypoint waypoint in boxWaypointParent.GetComponentsInChildren<Waypoint>())
        {
            waypointGroupMappings[waypoint] = WaypointGroup.Boxes;
            groupLookup[WaypointGroup.Boxes].Add(waypoint);
        }
        foreach (Waypoint waypoint in deliWaypointParent.GetComponentsInChildren<Waypoint>())
        {
            waypointGroupMappings[waypoint] = WaypointGroup.Deli;
            groupLookup[WaypointGroup.Deli].Add(waypoint);
        }
    }

    public Waypoint GetNextWaypoint(Waypoint startingWaypoint)
    {
        if (startingWaypoint == null)
        {
            WaypointGroup nextGroup = SelectGroup(null);
            return SelectWaypointInGroupBesidesOne(null, groupLookup[nextGroup]);
        }
        WaypointGroup group = waypointGroupMappings[startingWaypoint];
        // chance to stay in same group
        if (UnityEngine.Random.Range(0f, 1f) < chanceToStayInGroup)
        {
            return SelectWaypointInGroupBesidesOne(startingWaypoint, groupLookup[group]);
        }
        else
        {
            // move to next group
            WaypointGroup nextGroup = SelectGroup(group);
            List<Waypoint> waypointGroup = groupLookup[nextGroup];
            return SelectWaypointInGroupBesidesOne(null, waypointGroup);
        } 
    }

    private Waypoint SelectWaypointInGroupBesidesOne(Waypoint waypointToExclude, List<Waypoint> waypointGroup)
    {
        int indexToExclude = waypointGroup.IndexOf(waypointToExclude);
        if (indexToExclude >= 0)
        {
            int randIndex = UnityEngine.Random.Range(0, waypointGroup.Count - 1);
            if (randIndex >= indexToExclude)
            {
                randIndex++;
            }
            return waypointGroup[randIndex];
        }
        // if not in group, just pick randomly
        return waypointGroup[UnityEngine.Random.Range(0, waypointGroup.Count)];
    }

    private WaypointGroup SelectGroup(WaypointGroup? groupToExclude)
    {
        int randIndex = UnityEngine.Random.Range(0, Enum.GetNames(typeof(WaypointGroup)).Length - 1);
        if (groupToExclude.HasValue && randIndex >= (int)groupToExclude.Value)
        {
            randIndex++;
        }
        return (WaypointGroup)randIndex;
    }
}