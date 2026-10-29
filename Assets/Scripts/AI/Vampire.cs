using UnityEngine;
using UnityEngine.AI;

public class Vampire : MonoBehaviour
{

    public enum MovementMode
    {
        Walking,
        Running,
        Crawling
    }

    public enum AIState
    {
        Idle,       // not doing anything
        Search,     // wandering / looking for player
        Scare,      // just popping up and then running away
        Chase,      // actively trying to catch player
    }

    protected bool detectedPlayerThisFrame = false;
    protected bool detectedCarThisFrame = false;
    protected Vector3 trackedPlayerPos;
    protected Vector3 trackedCarPos;
    protected Vector3 dirToPlayer;
    public float timeForFullAttention = 5f;
    protected float currAttentionTime = 0f;

    [Header("Waypoints")]
    public float waypointDistThreshold = 1f;
    public Transform deskWaypoint;
    public Transform[] patrolWaypoints;
    
    [Header("Look animation")]
    protected float lookAtWeight = 0f;
    public float headTurnAnimSpeed = 20f;
    public float bodyTurnDegPerSec = 30f;
    public float facingPlayerToleranceDeg = 15f;
    protected bool rotatingToFacePlayer = false;    
    
    private int waypointIdx = 0;
    private float timeUntilNextState = 0f;
    public float minTimeInState = 10f, maxTimeInState = 30f;


    private NavMeshAgent agent;
    private AISensor aiSensor;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        aiSensor = GetComponentInChildren<AISensor>();
    }

    private void Update()
    {
        detectedPlayerThisFrame = false;
        detectedCarThisFrame = false;
        if (aiSensor.CanSeePlayer(ref trackedPlayerPos, ref dirToPlayer))
        {
            dirToPlayer.y = 0;
            // Debug.Log(Vector3.Angle(detectionSource.forward, dirToPlayer));
            detectedPlayerThisFrame = true;
        }
    }
}