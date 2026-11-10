using UnityEngine;

public enum WaypointType
{
    Standard,
    Aisle,
    Door,
}
public class Waypoint : MonoBehaviour
{
    public WaypointType type;
    public Color gizmoColor = Color.blue;
    public float gizmoRadius = 1f;

    public Waypoint connectingAisleWaypoint;
    public Waypoint nextAisle, prevAisle;

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawSphere(transform.position, gizmoRadius);
    }
}