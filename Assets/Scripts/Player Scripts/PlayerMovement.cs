using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    #region AnimCaller Bools
    public bool callAnimJump = false;
    public bool callAnimRunRight = false;
    public bool callAnimRunLeft = false;
    public bool callIsLasering = false;
    public bool callIsIdle = false;

    //public bool animMoveCheckLeft = false; //This is to check if the player is moving or not for walk anim
    //public bool animMoveCheckRight = false; 
    #endregion

    //Reference to other script with the variables & stats
    [SerializeField] private ScriptableStats stats;

    [SerializeField] private InputActionAsset actions;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private CapsuleCollider2D col;

    //Input System varibles for joystick & jump button
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;

    //Velocity variable to control our velocity before applying it to the rigidbody velocity
    private Vector2 playerVelocity;

    private float time;

    //Input Checks
    private bool jumpDown;
    private bool jumpHeld;
    private Vector2 move;

    private bool isGrounded;

    //Time calculation since player left the ground.
    private float frameLeftGrounded = float.MinValue;

    //The distance it detects the player hitting the roof or ground
    private float grounderDistance = 0.05f;

    [Header("Jump Varibles (Buffering & Coyote Time stuff")]
    private bool jumpToConsume;
    private bool bufferedJumpUsable;
    private bool endedJumpEarly;
    private bool coyoteUsable;
    private float timeJumpWasPressed;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;

    private void OnEnable()
    {
        actions.FindActionMap("Player").Enable();
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        CheckInput();
    }

    void CheckInput()
    {
        jumpDown = jumpAction.action.WasPressedThisFrame();
        jumpHeld = jumpAction.action.IsPressed();

        move = moveAction.action.ReadValue<Vector2>();

        if (jumpDown)
        {
            jumpToConsume = true;
            timeJumpWasPressed = time;

            callAnimJump = true; //Added for anim call
        }
    }

    private void FixedUpdate()
    {
        CheckCollisions();


        HandleJump();
        HandleDirection();
        HandleGravity();

        ApplyMovement();
    }

    private void CheckCollisions()
    {
        //The '~' symbol means im inverting the layer or excluding it. 
        //This method projects a shape to check if anything touched that shape from any specified direction
        bool hitGround = Physics2D.CapsuleCast(col.bounds.center,
            col.bounds.size,
            col.direction,
            0,
            Vector2.down,
            grounderDistance,
            ~stats.PlayerLayer);

        bool hitRoof = Physics2D.CapsuleCast(col.bounds.center,
            col.bounds.size,
            col.direction,
            0,
            Vector2.up,
            grounderDistance,
            ~stats.PlayerLayer);

        if (hitRoof)
        {
            playerVelocity.y = Mathf.Min(0, playerVelocity.y);
        }

        if (!isGrounded && hitGround)
        {
            isGrounded = true;
            bufferedJumpUsable = true;
            endedJumpEarly = false;

            callIsIdle = true; //Added for anim call
        }
        else if (isGrounded && !hitGround)
        {
            isGrounded = false;
            frameLeftGrounded = time;
        }
    }

    private bool HasBufferedJump()
    {
        return bufferedJumpUsable && (time < timeJumpWasPressed + stats.jumpBuffer);
    }

    private bool CanUseCoyote()
    {
        return coyoteUsable && !isGrounded && (time < frameLeftGrounded + stats.coyoteTime);
    }

    private void HandleJump()
    {
        //Detects jump ending early when it isnt already true, when the player isnt on the ground, when jump was not held, and when player is moving up
        //This variable is to have shorter jump height when you only press it and dont hold down
        if (!endedJumpEarly && !isGrounded && !jumpHeld && playerVelocity.y > 0)
        {
            endedJumpEarly = true;
        }

        if (!jumpToConsume && !HasBufferedJump())
        {
            return;
        }

        if (isGrounded || CanUseCoyote())
        {
            ApplyJump();
        }

        jumpToConsume = false;
    }

    private void ApplyJump()
    {
        endedJumpEarly = false;
        timeJumpWasPressed = 0;
        bufferedJumpUsable = false;
        coyoteUsable = false;
        playerVelocity.y = stats.jumpPower;
        audioSource.PlayOneShot(jumpSound);
    }

    private void HandleDirection()
    {
        if (move.x == 0)
        {
            float deceleration = 0f;
            if (isGrounded)
            {
                deceleration = stats.groundDeceleration;
            }
            else
            {
                deceleration = stats.airDeceleration;
            }

            playerVelocity.x = Mathf.MoveTowards(playerVelocity.x,
                0f,
                deceleration * Time.deltaTime);

            //callAnimRunLeft = true; //Added for anim call
        }
        else
        {
            playerVelocity.x = Mathf.MoveTowards(playerVelocity.x, //continues running because else is everything else possibly? It continues to run forever needs fixing
                move.x * stats.maxSpeed,
                stats.acceleration * Time.deltaTime);

            //callAnimRunRight = true; //Added for anim call
        }
    }
    private void HandleGravity()
    {
        if (isGrounded && playerVelocity.y <= 0f)
        {
            playerVelocity.y = stats.groundingForce;
        }
        else
        {
            var inAirGravity = stats.fallAcceleration;

            if (endedJumpEarly && playerVelocity.y > 0f)
            {
                inAirGravity *= stats.jumpEndedEarlyGravity;
            }

            playerVelocity.y = Mathf.MoveTowards(
                playerVelocity.y,
                -stats.maxFallSpeed,
                inAirGravity * Time.deltaTime
            );
        }
    }
    private void ApplyMovement()
    {
        rb.linearVelocity = playerVelocity;
    }
}

