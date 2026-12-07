using System.Runtime.InteropServices;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private EquippableItem equippedItem;

    public Transform head, hips;
    public Camera playerCamera;
    public Transform heldItemParent;
    public float pickupDistance = 2f;

    private AudioSource audioSource;
    public AudioClip deathSound;
    private bool dead = false;

    private GrabbableItem heldItem;
    private GrabbableItem itemLookingAt = null;

    public static Player instance;
    public static Transform HeldItemParent { get => instance.heldItemParent; }

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }

        audioSource = GetComponent<AudioSource>();
    }
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

    }

    // Update is called once per frame
    private void Update()
    {
        // see if we can pick anything up
        //itemLookingAt = null;
        GrabbableItem itemSeenThisFrame = null;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, pickupDistance))
        {
            hit.transform.TryGetComponent(out itemSeenThisFrame);
        }
        if (itemLookingAt != null && itemLookingAt != itemSeenThisFrame)
        {
            itemLookingAt.OnLookedAt(false);
        }
        itemLookingAt = itemSeenThisFrame;
        if (itemSeenThisFrame != null)
        {
            itemSeenThisFrame.OnLookedAt(true);
        }
    }

    public void OnShoot()
    {
        if (equippedItem != null)
        {
            equippedItem.Shoot();
        }
    }

    public void OnUse()
    {
        // if (itemLookingAt != null)
        // {
        //     heldItem = itemLookingAt;
        //     //itemLookingAt.PickUp();
        // }
        // else if (InteractionHUD)
        
    }

    public void Die()
    {
        dead = true;
        audioSource.PlayOneShot(deathSound);
        DeathMenu.ShowScreen();
        // quick disable input
        FindAnyObjectByType<PlayerInput>().enabled = false;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.tag == "Vampire" && !dead)
        {
            Die();
        }
    }
}
