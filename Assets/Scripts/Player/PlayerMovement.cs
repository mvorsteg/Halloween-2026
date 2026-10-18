using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public enum MovementMode
    {
        Walking,
        Sprinting,
        Crouching,
    }

    public Vector2 move;
    public Vector2 look;

    public float weaponAnimationSpeed;

    public MovementMode mode;

    public float walkSpeed = 12f;
    public float sprintSpeed = 16f;
    public float crouchSpeed = 5f;
    public float jumpHeight = 3f;
    public float slopeLimit = 45;
    public float slideFriction = 0.3f;
    private CharacterController cc;
    public CameraController cameraController;
    public Animator weaponAnimator;
    private AudioSource audioSource;

    private Vector3 velocity;
    private Vector3 impact;
    private Vector3 hitNormal;
    private Vector3 slidingDirection;
    private float prevVelocityY;

    public Transform groundCheck;
    private bool isGrounded;
    private bool isSliding = false;
    public float gravity = -9.81f;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    public bool canMove = true;

    public float MaxSpeed { get => IsSprinting ?  sprintSpeed : IsCrouching? crouchSpeed : walkSpeed; }
    public bool IsSprinting { get => mode == MovementMode.Sprinting; }
    public bool IsCrouching { get => mode == MovementMode.Crouching; } 
    public bool IsGrounded { get => isGrounded; }
    public Vector3 Velocity { get => cc.velocity; }
    public Vector3 LocalVelocity { get => transform.InverseTransformDirection(cc.velocity); }

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        // add potential impact
        if (impact.magnitude > 0.2)
        {
            cc.Move(impact * Time.deltaTime);
        }
        // consumes the impact energy each cycle:
        impact = Vector3.Lerp(impact, Vector3.zero, 5 * Time.deltaTime);

        prevVelocityY = velocity.y;
        cameraController.Rotate(look.x, look.y);
        //weaponHolder.Rotate(look.x, look.y);
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);// && (Vector3.Angle (Vector3.up, hitNormal) <= slopeLimit);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
            // if (prevVelocityY < FallDamage.minVelocity)
            // {
            //     GetComponent<Player>().TakeDamage(info);
            //     Debug.Log("Player fell from " + info.distance + " and took " + info.damage + " damage");
            //     //player
            // }
        }

        Vector3 inputMovement = transform.right * move.x + transform.forward * move.y;    
        velocity.y += gravity * Time.deltaTime;

        if (canMove)
        {
            if (isSliding)
            {
                cc.Move(((slidingDirection * MaxSpeed) + velocity) * Time.deltaTime);
            }
            else
            {
                cc.Move(((inputMovement * MaxSpeed) + velocity) * Time.deltaTime);
            }

            // check if we need to stop sprinting
            if (IsSprinting && LocalVelocity.z <= 0)
            {
                Sprint(false);
            }
        }

        // do animation
        if (weaponAnimator != null)
        {
            weaponAnimationSpeed = cc.velocity.magnitude / MaxSpeed;
            weaponAnimator.SetFloat("weaponSpeed", weaponAnimationSpeed);
            weaponAnimator.SetBool("isGrounded", isGrounded);
        }
    }    

    /// <summary>
    /// OnControllerColliderHit is called when the controller hits a
    /// collider while performing a Move.
    /// </summary>
    /// <param name="hit">The ControllerColliderHit data associated with this collision.</param>
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        hitNormal = hit.normal;
    }

    public void MoveToPosition(Vector3 position)
    {
        cc.enabled = false;
        transform.position = position;
        cc.enabled = true;
    }

    public void AddImpact(Vector3 dir, float force)
    {
        dir.Normalize();
        if (dir.y < 0) 
        {
            dir.y = -dir.y; // reflect down force on the ground
        }
        impact += dir.normalized * force;
    }

    public void Sprint(bool val)
    {
        if (val)
        {
            if (isGrounded)
            {
                if (LocalVelocity.z > 0)
                {
                    if (mode == MovementMode.Crouching)
                    {
                        cameraController.Crouch(false);
                    }
                    mode = MovementMode.Sprinting;
                    if (weaponAnimator != null)
                    {
                        weaponAnimator.SetBool("isSprinting", true);
                    }
                }
            }
        }
        else
        {
            mode = MovementMode.Walking;
            if (weaponAnimator != null)
            {
                weaponAnimator.SetBool("isSprinting", false);
            }
        }
    }

    public void Crouch()
    {
        if (isGrounded)
        {
            if (mode == MovementMode.Walking)
            {
                if (cameraController.Crouch(true))
                {
                    mode = MovementMode.Crouching;
                }
            }
            else if (mode == MovementMode.Crouching)
            {
                if (cameraController.Crouch(false))
                {
                    mode = MovementMode.Walking;
                }
            }
        }
    }

    private void OnPlayerDeath()
    {

    }

    public void OnEnterVehicle(Transform playerMountPos)
    {
        canMove = false;
        cc.detectCollisions = false;
        transform.parent = playerMountPos;
        transform.localPosition = Vector3.zero;
        transform.localEulerAngles = Vector3.zero;
    }
    public void OnExitVehicle()
    {
        canMove = true;
        cc.detectCollisions = true;
        transform.parent = null;
    }
}