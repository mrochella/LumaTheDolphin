using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI; 

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class WaterPlayerWithAnimationDeadController : MonoBehaviour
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

    [Header("UI Feedback")]
    [SerializeField] private Image damageOverlayImage; 
    [Header("Heartbeat Effect")]
    [SerializeField] private float heartbeatSpeed = 2.5f;
    [SerializeField] private float minAlpha = 0.3f;
    [SerializeField] private float maxAlpha = 1f;

    [Header("Immunity Settings")]
    [SerializeField] private float immunityDuration = 3f;
    [SerializeField] private float blinkSpeed = 5f;

    [Header("SFX")]
    [SerializeField] private AudioClip collisionSFX;
    [SerializeField] private AudioClip heartCollisionSFX;
    [SerializeField] private AudioClip respawnSFX;
    [SerializeField] private AudioClip jumpStartSFX;
    [SerializeField] private AudioClip jumpEndSFX;

    public GameObject splashParticle;

    private SpriteRenderer playerSprite;
    private Color originalOverlayColor;

    Rigidbody2D rb;
    Collider2D col;
    public Vector2 input;
    float inputThreshold = 0.3f;
    public bool inWater;
    bool facingRight = true;

    Animator anim;
    private bool hasNotifiedFirstHide = false;

    private bool isDead = false;
    private bool isImmune = false;
    private bool isFromAir = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        playerSprite = GetComponent<SpriteRenderer>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (joystick == null) joystick = FindFirstObjectByType<VirtualJoystick>();
        if (jumpButton == null) jumpButton = FindFirstObjectByType<JumpArea>();

        anim = GetComponent<Animator>();

        if (damageOverlayImage != null)
        {
            originalOverlayColor = damageOverlayImage.color;
            damageOverlayImage.color = new Color(originalOverlayColor.r, originalOverlayColor.g, originalOverlayColor.b, maxAlpha);
            
            damageOverlayImage.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (isDead) return;
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (joystick != null)
            input = joystick.GetInputDirection();
        if (input.magnitude < inputThreshold) input = new Vector2(0f, 0f);

        bool jumpPressed = Input.GetKeyDown(KeyCode.Space);
        if (jumpButton)
            jumpPressed = jumpPressed || jumpButton.GetJumpPressed();
        if (jumpPressed && Time.time >= nextJumpTime)
        {
            anim.SetTrigger("isJumping");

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
        if (isDead) return;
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
        if (isDead) return;
        if (((1 << other.gameObject.layer) & waterMask) != 0)
        {
            if(isFromAir) {
                AudioManager.instance.Play(jumpEndSFX, 0.6f);
                StartCoroutine(SpawnSplashAndDestroy(3f)); 
            }
            inWater = true;
            rb.linearDamping = 0.1f;
            nextJumpTime -= jumpCoolDown;
        }
        if (other.CompareTag("HidingSpot"))
        {
            if (!hasNotifiedFirstHide)
            {
                hasNotifiedFirstHide = true;
                TutorialManager tutorial = FindFirstObjectByType<TutorialManager>();
                if (tutorial != null)
                {
                    tutorial.OnPlayerHidden(other.gameObject);
                }
            }
        }
        if (other.CompareTag("Net"))
        {
            StartDeathSequence("Net");
        }
        else if (other.CompareTag("Smoke"))
        {
            StartDeathSequence("Smoke");
        }
        else if (other.CompareTag("BoatSurface"))
        {
            StartDeathSequence("Boat");
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & waterMask) != 0)
        {
            inWater = false;
            AudioManager.instance.Play(jumpStartSFX, 0.6f);
            isFromAir = true;
        }
    }

    public void StartDeathSequence(string deathType)
    {
        if (isDead || isImmune) return;

        // HapticManager.HeavyImpact(); 
        HapticManager.Error();

        isDead = true;
        AudioManager.instance.Play(collisionSFX, 0.9f);
        // AudioManager.instance.Play(heartCollisionSFX, 3f);

        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
        col.enabled = false;

        if (damageOverlayImage != null)
        {
            damageOverlayImage.gameObject.SetActive(true);
            StartCoroutine(HeartbeatEffectCoroutine());
        }

        Debug.Log("Playing animation: Die_" + deathType);
        anim.SetTrigger("Die_" + deathType);

        StartCoroutine(DeathRespawnCoroutine());
    }
    
    public bool IsDead()
    {
        return isDead;
    }

    IEnumerator DeathRespawnCoroutine()
    {
        yield return null;
        yield return new WaitForSeconds(2f); 
        AudioManager.instance.Play(respawnSFX, 0.4f);

        if (damageOverlayImage != null)
        {
            StopCoroutine(HeartbeatEffectCoroutine());
            damageOverlayImage.color = originalOverlayColor; 
            damageOverlayImage.gameObject.SetActive(false);
        }

        RespawnNewManager.Instance.RespawnPlayer(transform);

        // --- HAPTIC FEEDBACK (RESPAWN) ---
        // A "Success" haptic is a quick double-tap. 
        // It subconsciously tells the player "System Ready / You are back".
        HapticManager.Success();
        // --------------------------------------

        rb.isKinematic = false;
        col.enabled = true;
        anim.SetTrigger("Respawn");
        isDead = false;
        StartCoroutine(ImmunityCoroutine());
    }

    IEnumerator HeartbeatEffectCoroutine()
    {
        while (true)
        {
            float pingPong = Mathf.PingPong(Time.time * heartbeatSpeed, 1);
            
            float targetAlpha = Mathf.Lerp(minAlpha, maxAlpha, pingPong);
            
            damageOverlayImage.color = new Color(originalOverlayColor.r, originalOverlayColor.g, originalOverlayColor.b, targetAlpha);
            
            yield return null; 
        }
    }

    IEnumerator ImmunityCoroutine()
    {
        isImmune = true;

        float timer = 0f;

        while (timer < immunityDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.PingPong(Time.time * blinkSpeed, 1f);
            alpha = Mathf.Lerp(0.15f, 0.9f, alpha);

            if (playerSprite != null)
            {
                Color c = playerSprite.color;
                c.a = alpha;
                playerSprite.color = c;
            }

            yield return null;
        }

        // Restore opacity
        if (playerSprite != null)
        {
            Color c = playerSprite.color;
            c.a = 1f;
            playerSprite.color = c;
        }

        isImmune = false;
    }

    IEnumerator SpawnSplashAndDestroy(float lifetime)
    {
        GameObject splash = Instantiate(splashParticle, 
                                        new Vector3(transform.position.x, 3f, transform.position.z), 
                                        splashParticle.transform.rotation);

        yield return new WaitForSeconds(lifetime);

        if (splash != null)
            Destroy(splash);
    }
}