using System.Collections.Generic;
using UnityEngine;
using EasyRoads3Dv3; // Requires EasyRoads3D Pro

[RequireComponent(typeof(Rigidbody))]
public class Car : MonoBehaviour
{
    public AudioClip[] impactSounds;
    public AudioClip[] horn;
    private LaneSettings laneSettings;
    private float speed;
    private float rotationSpeed;
    private float reachDistance;

    private List<Vector3> centerPoints;
    private List<Vector3> leftPoints;
    private List<Vector3> rightPoints;

    // -1.0 (Left edge) | 0.0 (Center) | +1.0 (Right edge)
    private float normalizedLaneOffset = 0f; 

    private int currentIndex = 0;
    private int stepDirection = 1; // +1 = forward along spline, -1 = reverse
    private bool isInitialized = false;

    private Rigidbody rb;
    private AudioSource audioSource;

    private bool isDriving = false;
    [SerializeField]
    private Transform playerMountPos;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        
        // Ensure interpolation is enabled for smooth visual movement at low physics tick rates
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        laneSettings = GetComponentInParent<LaneSettings>();
        if (laneSettings != null)
        {
            //targetRoadName = laneSettings.targetRoadName;
            speed = laneSettings.speed;
            rotationSpeed = laneSettings.rotationSpeed;
            reachDistance = laneSettings.reachDistance;
        } else
        {
            Debug.LogError("Parent of " + gameObject.name + " must contain LaneSettings.");
        }
        InitializeRoadPath();
    }

    void InitializeRoadPath()
    {
        ERRoadNetwork roadNetwork = new ERRoadNetwork();

        centerPoints = new List<Vector3>();
        leftPoints = new List<Vector3>();
        rightPoints = new List<Vector3>();

        // 1. Fetch pre-sampled splines
        foreach (LaneSettings.RoadAndDirection roadAndDir in laneSettings.targetRoadOrder)
        {
            ERRoad road = roadNetwork.GetRoadByGameObject(roadAndDir.road);
            if (road == null)
            {
                Debug.LogError($"Road '{roadAndDir.road}' not found!");
                return;
            }

            Vector3[] roadCenterPoints = road.GetSplinePointsCenter();
            Vector3[] roadLeftPoints = road.GetSplinePointsLeftSide();
            Vector3[] roadRightPoints = road.GetSplinePointsRightSide();
            for (int i = 0 ; i < roadCenterPoints.Length; i++)
            {
                int idx;
                if (roadAndDir.reverseDirection)
                {
                    idx = roadCenterPoints.Length - 1 - i;
                }
                else
                {
                    idx = i;
                }
                centerPoints.Add(roadCenterPoints[idx]);
                leftPoints.Add(roadLeftPoints[idx]);
                rightPoints.Add(roadRightPoints[idx]);
            }
        }

        if (centerPoints == null || centerPoints.Count < 2) return;

        // 2. Find nearest waypoint to starting position
        currentIndex = GetClosestWaypointIndex(centerPoints);

        // 3. Determine travel direction relative to node array
        int nextIndex = (currentIndex + 1) % centerPoints.Count;
        Vector3 forwardDir = (centerPoints[nextIndex] - centerPoints[currentIndex]).normalized;

        bool isFacingForward = Vector3.Dot(transform.forward, forwardDir) >= 0;
        stepDirection = isFacingForward ? 1 : -1;

        // 4. Calculate initial lane offset ratio (-1.0 to +1.0) relative to dynamic road width
        Vector3 nodeLeft = leftPoints[currentIndex];
        Vector3 nodeRight = rightPoints[currentIndex];
        
        float currentDynamicWidth = Vector3.Distance(nodeLeft, nodeRight);
        Vector3 roadRight = (nodeRight - nodeLeft).normalized;

        Vector3 carToCenter = transform.position - centerPoints[currentIndex];
        float distanceOffset = Vector3.Dot(carToCenter, roadRight);

        float halfWidth = currentDynamicWidth * 0.5f;
        normalizedLaneOffset = Mathf.Clamp(distanceOffset / halfWidth, -1.0f, 1.0f);

        isInitialized = true;
    }

    int GetClosestWaypointIndex(IList<Vector3> points)
    {
        int closestIndex = 0;
        float minDistance = float.MaxValue;

        for (int i = 0; i < points.Count; i++)
        {
            float dist = Vector3.Distance(transform.position, points[i]);
            if (dist < minDistance)
            {
                minDistance = dist;
                closestIndex = i;
            }
        }
        return closestIndex;
    }

    void FixedUpdate()
    {
        if (!isInitialized || centerPoints == null || centerPoints.Count == 0 || !isDriving)
            return;

        // Fetch full 3D target position for elevation support
        Vector3 moveTarget = GetLaneTargetPoint(currentIndex);

        Vector3 vectorToTarget = moveTarget - rb.position;
        float distanceToTarget = vectorToTarget.magnitude;

        // 1. DYNAMIC TURN SPEED
        float effectiveTurnSpeed = Mathf.Max(rotationSpeed, (speed / 3f));

        // 2. PHYSICS ROTATION
        Vector3 direction = vectorToTarget.normalized;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            Quaternion newRotation = Quaternion.Slerp(rb.rotation, targetRotation, effectiveTurnSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(newRotation);
        }

        // 3. PHYSICS MOVEMENT
        Vector3 nextPosition = rb.position + (transform.forward * speed * Time.fixedDeltaTime);
        rb.MovePosition(nextPosition);

        // 4. ADVANCE CONDITIONS
        bool reached = distanceToTarget <= reachDistance;

        // 3D Plane pass-by check to prevent orbiting
        int nextIdx = GetNextIndex(currentIndex);
        Vector3 segmentForward = (GetLaneTargetPoint(nextIdx) - moveTarget).normalized;
        bool passedNodePlane = Vector3.Dot(rb.position - moveTarget, segmentForward) > 0f;

        if (reached || passedNodePlane)
        {
            AdvanceToNextNode();
        }
    }

    Vector3 GetLaneTargetPoint(int index)
    {
        if (normalizedLaneOffset >= 0f)
        {
            return Vector3.Lerp(centerPoints[index], rightPoints[index], normalizedLaneOffset);
        }
        else
        {
            return Vector3.Lerp(centerPoints[index], leftPoints[index], Mathf.Abs(normalizedLaneOffset));
        }
    }

    void AdvanceToNextNode()
    {
        currentIndex = GetNextIndex(currentIndex);
    }

    int GetNextIndex(int index)
    {
        int next = index + stepDirection;
        if (next >= centerPoints.Count) return 0;
        if (next < 0) return centerPoints.Count - 1;
        return next;
    }

    void OnDrawGizmos()
    {
        if (!isInitialized || centerPoints == null || centerPoints.Count == 0) return;

        Gizmos.color = Color.magenta;
        Gizmos.DrawSphere(GetLaneTargetPoint(currentIndex), 0.5f);
    }

    public void OnGetInCar()
    {
        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        pm.OnEnterVehicle(playerMountPos);
        isDriving = true;
        audioSource.Play();
    }

public GameObject interactionObj;
    public void EnableInteraction()
    {
        interactionObj.SetActive(true);
    }
}