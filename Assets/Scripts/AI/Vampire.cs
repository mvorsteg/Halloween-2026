using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.UI;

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
        Scan,       // standing still, looking around
        Ping,      // just popping up and then running away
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

    private Animator anim;
    private NavMeshAgent agent;
    private AudioSource audioSource;
    public AudioClip[] footsteps;
    public AudioClip pingSound;
    public AudioClip[] ambientSounds;
    private AISensor aiSensor;
    public float timeToFullyDetectPlayer = 1f;
    private float currTimeDetectedPlayer = 0f;

    public AIState currAiState;
    public AIState debugCommandedAiStatus;
    private float timeInState = 0f;
    private float timeToStayInState = 0f;
    public float minIdleTime, maxIdleTime;
    public float minSearchTime, maxSearchTime;
    public float minScanTime, maxScanTime;
    public float minTimeToSound, maxTimeToSound;
    private float soundCooldown = 0;

    // scan behavior
    public Transform head;
    private Vector3 scanLookPosition;
    public float maxHeadRotation_deg = 60f;
    public float scanHeadRotationSpeed_deg_s = 10f;
    public float scanFullRotationTime_s = 3f;
    public float scanWaitTimeAfterHeadTurn = 0.3f;  // how long until he turns his head the other way
    private Coroutine scanCoroutine;

    private Waypoint currWaypoint;  // waypoint AI is going to rn
    public WaypointSystem waypointSystem;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        aiSensor = GetComponentInChildren<AISensor>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        waypointSystem = FindAnyObjectByType<WaypointSystem>();
        soundCooldown = Random.Range(minTimeToSound, maxTimeToSound);
        StateTransition(AIState.Idle);
    }

    private void Update()
    {
        // debug only
        if (debugCommandedAiStatus != currAiState)
        {
            StateTransition(debugCommandedAiStatus);
        }

        soundCooldown -= Time.deltaTime;
        if (soundCooldown < 0)
        {
            soundCooldown = Random.Range(minTimeToSound, maxTimeToSound);
            PlayAmbientSound();
        }

        detectedPlayerThisFrame = false;
        detectedCarThisFrame = false;
        if (aiSensor.CanSeePlayer(ref trackedPlayerPos, ref dirToPlayer))
        {
            dirToPlayer.y = 0;
            // Debug.Log(Vector3.Angle(detectionSource.forward, dirToPlayer));
            detectedPlayerThisFrame = true;
        }
        if (detectedPlayerThisFrame)
        {
            currTimeDetectedPlayer = Mathf.Clamp(currTimeDetectedPlayer + Time.deltaTime, 0f, timeForFullAttention + Mathf.Epsilon);
        }
        else
        {
            currTimeDetectedPlayer = Mathf.Clamp(currTimeDetectedPlayer - Time.deltaTime, 0f, timeForFullAttention + Mathf.Epsilon);
        }
        if (currTimeDetectedPlayer >= timeForFullAttention && currAiState != AIState.Chase)
        {
            StateTransition(AIState.Chase);
        }

        bool reachedDest = (!agent.pathPending) && (agent.remainingDistance <= waypointDistThreshold);

        timeInState += Time.deltaTime;
        switch (currAiState)
        {
            case AIState.Idle:
                {
                    if (timeInState > timeToStayInState)
                    {
                        StateTransition(GetNextIdleState());
                    }
                }
                break;
            case AIState.Search:
                {
                    if (timeInState > timeToStayInState)
                    {
                        StateTransition(GetNextIdleState());
                    }

                    if (reachedDest)
                    {
                        currWaypoint = waypointSystem.GetNextWaypoint(currWaypoint);
                        agent.SetDestination(currWaypoint.transform.position);
                    }
                }
                break;
            case AIState.Scan:
                {
                    if (timeInState > timeToStayInState)
                    {
                        StateTransition(GetNextIdleState());
                    }
                }
                break;
            case AIState.Ping:
                {
                    if (reachedDest)
                    {
                        StateTransition(GetNextIdleState());
                    }
                }
                break;
            case AIState.Chase:
                {
                    agent.SetDestination(trackedPlayerPos);

                    if (!detectedPlayerThisFrame)
                    {
                        // go to last known spot
                        if (reachedDest)
                        {
                            // if at spot and don't see player, look around
                            StateTransition(AIState.Scan);
                        }
                    }

                }
                break;
        }
        anim.SetFloat("speed", agent.velocity.magnitude);
    }

    private AIState GetNextIdleState()
    {
        List<AIState> possibleStates = new List<AIState>();
        switch (currAiState)
        {
            case AIState.Idle:
                {
                    possibleStates.Add(AIState.Search);
                    possibleStates.Add(AIState.Scan);
                    possibleStates.Add(AIState.Ping);
                }
                break;
            case AIState.Search:
                {;
                    possibleStates.Add(AIState.Idle);
                    possibleStates.Add(AIState.Scan);
                    possibleStates.Add(AIState.Ping);
                }
                break;
            case AIState.Scan:
                {
                    possibleStates.Add(AIState.Idle);
                    possibleStates.Add(AIState.Ping);
                    possibleStates.Add(AIState.Search);
                }
                break;
            case AIState.Ping:
                {
                    possibleStates.Add(AIState.Scan);
                }
                break;
            case AIState.Chase:
                {
                    possibleStates.Add(AIState.Chase);
                }
                break;
        }
        if (possibleStates.Count == 0)
        {
            return AIState.Idle;
        }
        return possibleStates[Random.Range(0, possibleStates.Count - 1)];
    }

    private void StateTransition(AIState nextState)
    {
        timeInState = 0f;

        if (scanCoroutine != null)
        {
            StopCoroutine(scanCoroutine);
            scanCoroutine = null;
        }
        switch (nextState)
        {
            case AIState.Idle:
                {
                    timeToStayInState = Random.Range(minIdleTime, maxIdleTime);
                }
                break;
            case AIState.Search:
                {
                    timeToStayInState = Random.Range(minSearchTime, maxSearchTime);
                }
                break;
            case AIState.Scan:
                {
                    timeToStayInState = Random.Range(minScanTime, maxScanTime);
                    scanCoroutine = StartCoroutine(ScanHeadTurnCoroutine());
                }
                break;
            case AIState.Ping:
                {
                    Player p = FindAnyObjectByType<Player>();
                    agent.SetDestination(p.transform.position);
                }
                break;
            case AIState.Chase:
                {
                    
                }
                break;
        }
        currAiState = nextState;
        debugCommandedAiStatus = currAiState;
    }

    private void OnAnimatorIK(int layerIndex)
    {
        switch (currAiState)
        {
            case AIState.Idle:
            case AIState.Search:
                {
                    lookAtWeight = Mathf.Lerp(lookAtWeight, 0f, Time.deltaTime * headTurnAnimSpeed);
                }
                break;
            case AIState.Scan:
                {
                    anim.SetLookAtPosition(scanLookPosition);
                    lookAtWeight = Mathf.Lerp(lookAtWeight, 1f, Time.deltaTime * headTurnAnimSpeed);
                }
                break;
            case AIState.Ping:
            case AIState.Chase:
                {
                    anim.SetLookAtPosition(trackedPlayerPos);
                    lookAtWeight = Mathf.Lerp(lookAtWeight, 1f, Time.deltaTime * headTurnAnimSpeed);
                }
                break;
        }
        anim.SetLookAtWeight(lookAtWeight);
    }

    private IEnumerator ScanHeadTurnCoroutine()
    {
        float halfScanRotationTime_s = scanFullRotationTime_s / 2;
        // turn left
        float elapsedTime = 0f;
        while (elapsedTime < halfScanRotationTime_s)
        {
            elapsedTime += Time.deltaTime;
            float angle = Mathf.Lerp(0f, maxHeadRotation_deg, elapsedTime / halfScanRotationTime_s);
            Vector3 rotatedDirection = Quaternion.Euler(0f, angle, 0f) * transform.forward;
            scanLookPosition = head.position + rotatedDirection;
            yield return null;
        }
        yield return new WaitForSeconds(scanWaitTimeAfterHeadTurn);

        float startAngle = maxHeadRotation_deg;
        float endAngle = -maxHeadRotation_deg;
        while (true)
        {
            elapsedTime = 0f;
            while (elapsedTime < scanFullRotationTime_s)
            {
                elapsedTime += Time.deltaTime;
                float angle = Mathf.Lerp(startAngle, endAngle, elapsedTime / scanFullRotationTime_s);
                Vector3 rotatedDirection = Quaternion.Euler(0f, angle, 0f) * transform.forward;
                scanLookPosition = head.position + rotatedDirection;
                yield return null;
            }
            yield return new WaitForSeconds(scanWaitTimeAfterHeadTurn);
            float tempAngle = startAngle;
            startAngle = endAngle;
            endAngle = tempAngle;
        }
    }

    void OnDrawGizmos()
    {
        switch (currAiState)
        {
            case AIState.Idle:
            case AIState.Search:
                {
                }
                break;
            case AIState.Scan:
                {
                    Color color = new Color(Color.red.r, Color.red.g, Color.red.b, 0.4f);
                    Gizmos.color = color;
                    Gizmos.DrawSphere(scanLookPosition, 0.5f);
                }
                break;
            case AIState.Ping:
            case AIState.Chase:
                {
                }
                break;
        }
    }

    public void VampireStep()
    {
        AudioClip clip = footsteps[Random.Range(0, footsteps.Length)];
        audioSource.PlayOneShot(clip);
    }
    public void PlayAmbientSound()
    {
        AudioClip clip = ambientSounds[Random.Range(0, ambientSounds.Length)];
        audioSource.PlayOneShot(clip);
    }
    public void PlayPingSound()
    {
        audioSource.PlayOneShot(pingSound);
    }

}