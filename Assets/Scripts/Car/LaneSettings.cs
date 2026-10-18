using UnityEngine;

public class LaneSettings : MonoBehaviour
{
    [System.Serializable]
    public class RoadAndDirection
    {
        public GameObject road;
        public bool reverseDirection;
    } 

    [Header("Road Setup")]
    public string targetRoadName = "Road 1";
    public RoadAndDirection[] targetRoadOrder;
    [Header("Car Setup")]
    public float speed;
    public float rotationSpeed;
    public float reachDistance;
}
