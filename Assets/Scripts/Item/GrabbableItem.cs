
using UnityEngine;
using UnityEngine.Events;

public class GrabbableItem : Interaction
{
    public string itemName;
    public int itemQuestId;
    private Rigidbody rb;

    private UnityAction pickupAction, dropAction;
    public float moveForce = 150f;
    public float maxVelocity = 10f;
    private Vector3 heldPositionOffset;
    private Quaternion heldRotationOffset;
    private Vector3 debugTargetPos;

    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pickupAction = new UnityAction(PickUp);
        dropAction = new UnityAction(Drop);
        myEvent.AddListener(pickupAction);
        str = "Pick up" + itemName;
    }

    private void FixedUpdate()
    {
        if (IsHeld)
        {
            Vector3 targetPos = Player.HeldItemParent.TransformPoint(heldPositionOffset);
            debugTargetPos = targetPos;
            Vector3 direction = targetPos - rb.position;
            Debug.DrawRay(transform.position, direction, Color.gainsboro);
            rb.AddForce(direction * moveForce);
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxVelocity);
        }
    }

    protected override void OnTriggerEnter(Collider other)
    {
        //intentionally do nothing
    }

    protected override void OnTriggerExit(Collider other)
    {
        //intentionally do nothing
    }

    public void OnLookedAt(bool lookedAt)
    {
        if (lookedAt)
        {
            InteractionHUD.LoadInteraction(this);
        }
        else
        {
            if (!IsHeld)
            {
                InteractionHUD.LoadInteraction(null);
            }
        }
    }

    public void PickUp()
    {
        IsHeld = true;

        // Stop normal physics while held
        // rb.isKinematic = true;
        rb.useGravity = false;

        // Attach item to the invisible hand position
        heldPositionOffset = Player.HeldItemParent.transform.InverseTransformPoint(transform.position);
        heldRotationOffset = Quaternion.Inverse(Player.HeldItemParent.transform.rotation) * transform.rotation;

        myEvent.RemoveListener(pickupAction);
        myEvent.AddListener(dropAction);
        str = "Drop " + itemName;

    }

    public void Drop()
    {
        IsHeld = false;

        // Detach from the player
        transform.SetParent(null);

        // Restore normal physics
        // rb.isKinematic = false;
        rb.useGravity = true;

        
        myEvent.RemoveListener(dropAction);
        myEvent.AddListener(pickupAction);
        str = "Pick up" + itemName;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(debugTargetPos, 0.05f);
    }
}
