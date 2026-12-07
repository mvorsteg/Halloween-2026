using UnityEngine;
using UnityEngine.AI;

public class Customer : MonoBehaviour
{
    public enum NpcAiState
    {
        EnterStore,
        Shopping,
        GoToCheckout,
        WaitForScan,
        Exit,    
    }

    public Objective myObjective;

    public Transform[] shoppingWaypoints;
    public Transform checkoutWaypoint;
    public Transform exitWaypoint;
    public float waypointDistThreshold = 0.2f;

    private NpcAiState currAiState;

    private Animator anim;
    private NavMeshAgent agent;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        //currAiState = NpcAiState.GoToCheckout; 
        StateTransition(NpcAiState.GoToCheckout);
    }

    private void Update()
    {
        Debug.DrawLine(transform.position, agent.destination, Color.pink);
        bool reachedDest = (!agent.pathPending) && (agent.remainingDistance <= waypointDistThreshold);
        if (reachedDest)
        {
            if (currAiState == NpcAiState.GoToCheckout)
            {
                StateTransition(NpcAiState.WaitForScan);
            }
            else if (currAiState == NpcAiState.Exit)
            {
                Destroy(this.gameObject);
            }
        }
        anim.SetFloat("speed", agent.velocity.magnitude);
    }

    public void NotifyGroceriesScanned()
    {
        StateTransition(NpcAiState.Exit);
    }

    private void StateTransition(NpcAiState newState)
    {
        switch (newState)
        {
            case NpcAiState.GoToCheckout:
                {
                    agent.SetDestination(checkoutWaypoint.position);
                }
                break;
            case NpcAiState.WaitForScan:
                {
                    //agent.SetDestination(checkoutWaypoint.position);
                    GrocerySpawner.SpawnGroceryItems(this, Random.Range(2, 5));
                    ObjectiveManager.AddNewObjective(myObjective);
                }
                break;
            case NpcAiState.Exit:
                {
                    agent.SetDestination(exitWaypoint.position);
                }
                break;
        }
        currAiState = newState;
    }

}