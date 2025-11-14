using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class WaterPlayerController : MonoBehaviour
{
    [Header("Virtual Controls")]
    [SerializeField] public VirtualJoystick joystick;
    [SerializeField] public JumpArea jumpButton;

    [Header("Layers")]
    [SerializeField] LayerMask waterMask;

    [Header("Non-Water (Fly)")]
    [SerializeField] float landGravityScale = 5f;

    [Header("Water (Swim)")]
    [SerializeField] float maxSwimSpeed = 15f;
    [SerializeField] float swimAccel = 50f;

    [Header("Jump Settings")]
    [SerializeField] float jumpForce = 200;
    [SerializeField] float jumpCoolDown = 1f;
    [SerializeField] float jumpForwardBoost = 5f;
    float nextJumpTime = 0f;

    [Header("Rotation Settings")]
    [SerializeField] float rotationSpeed = 5f;

    Rigidbody2D rb;
    public Vector2 input;
    float inputThreshold = 0.3f;
    public bool inWater;
    bool facingRight = true;

    Animator anim;
    
    // Tutorial tracking
    private bool hasNotifiedFirstHide = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (joystick == null) joystick = FindFirstObjectByType<VirtualJoystick>();
        if (jumpButton == null) jumpButton = FindFirstObjectByType<JumpArea>();

        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Input
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (joystick != null)
            input = joystick.GetInputDirection();
        if (input.magnitude < inputThreshold) input = new Vector2(0f, 0f);

        // Removed tutorial movement tracking - no longer needed

        // Jump input
        bool jumpPressed = Input.GetKeyDown(KeyCode.Space);
        if (jumpButton)
            jumpPressed = jumpPressed || jumpButton.GetJumpPressed();

        if (jumpPressed && Time.time >= nextJumpTime)
        {
            rb.linearVelocity += (Vector2)transform.right * jumpForwardBoost;
            rb.AddForce((Vector2)transform.right * jumpForce, ForceMode2D.Impulse);
            nextJumpTime = Time.time + jumpCoolDown;
        }

        float currentSpeed = rb.linearVelocity.magnitude;
        float normalizedSpeed = currentSpeed / maxSwimSpeed;
        anim.SetFloat("xVelocity", normalizedSpeed);
    }

    void FixedUpdate()
    {
        if (inWater)
        {
            rb.gravityScale = 0;
            SwimForces();
            RotateTowardsInput();
        }
        else
        {
            rb.gravityScale = landGravityScale;
            AirForces();
            RotateTowardsInput();
        }
    }

    void SwimForces()
    {
        Vector2 targetVel = input.normalized * maxSwimSpeed;
        Vector2 velError = targetVel - rb.linearVelocity;
        float accelMult = Mathf.Lerp(0.5f, 1f, input.magnitude);
        Vector2 desiredA = Vector2.ClampMagnitude(velError / Time.fixedDeltaTime, swimAccel * accelMult);
        rb.AddForce(desiredA * rb.mass, ForceMode2D.Force);

        if (rb.linearVelocity.magnitude > maxSwimSpeed)
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, rb.linearVelocity.normalized * maxSwimSpeed, 0.2f);
    }

    void AirForces()
    {
        Vector2 targetVel = input.normalized * maxSwimSpeed * 2;
        Vector2 velError = targetVel - rb.linearVelocity;
        float accelMult = Mathf.Lerp(0.5f, 1f, input.magnitude);
        Vector2 desiredA = Vector2.ClampMagnitude(velError / Time.fixedDeltaTime, swimAccel * accelMult);
        rb.AddForce(desiredA * rb.mass, ForceMode2D.Force);
    }

    void RotateTowardsInput()
    {
        Quaternion targetRotation;

        if (input.magnitude < inputThreshold) targetRotation = Quaternion.Euler(0, facingRight ? 0 : 180, 0);
        else
        {
            if (input.x > 0.15f) facingRight = true;
            else facingRight = false;
            
            Vector2 rotationInput = new Vector2(Mathf.Abs(input.x), input.y);
            float targetTiltAngle = Mathf.Atan2(rotationInput.y, rotationInput.x) * Mathf.Rad2Deg;
            targetRotation = Quaternion.Euler(0, facingRight ? 0 : 180, targetTiltAngle);
        }

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Enter water layer
        if (((1 << other.gameObject.layer) & waterMask) != 0)
        {
            inWater = true;
            rb.linearDamping = 0.1f;
            nextJumpTime -= jumpCoolDown;
        }

        // 🔹 Detect hiding in coral
        if (other.CompareTag("HidingSpot"))
        {
            if (!hasNotifiedFirstHide)
            {
                hasNotifiedFirstHide = true;

                // Find TutorialManager and call OnPlayerHidden()
                TutorialManager tutorial = FindFirstObjectByType<TutorialManager>();
                if (tutorial != null)
                {
                    tutorial.OnPlayerHidden(other.gameObject); // 👈 pass the coral the player is hiding in
                }
            }
        }

        if (other.CompareTag("Net") || other.CompareTag("Smoke"))
        {
            RespawnManager.Instance.Death();
        }
        
        if (other.CompareTag("BoatSurface"))
        {
            RespawnManager.Instance.Death();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Exit water layer
        if (((1 << other.gameObject.layer) & waterMask) != 0)
        {
            inWater = false;
        }
    }
}