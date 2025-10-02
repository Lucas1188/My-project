using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
public class MainCharacter : MonoBehaviour, IControllable, IDamageable, IHealthAttributes
{
    private Rigidbody2D rb2D;
    private MarioActions marioActions;
    private HealthAttribute BasicHealth;
   
    private SSFloatingHealthBar healthbar;

    //Controls Section for controllable character
    private bool isInControl;
    private bool camerasettings_changed = false;
    [Header("Jump config")]
    public int maxJumps = 2;                 // total jumps available before needing to touch ground
    public float jumpForce = 7f;             // impulse applied when jumping
    public float minJumpInterval = 0.15f;    // minimum seconds between successive jumps
    public float maxJumpInterval = 0.30f;    // minimum seconds between successive jumps
    public bool holdToRepeat = true;         // if true, holding the jump button will repeatedly jump at minJumpInterval

    [Header("Ground detection")]
    public LayerMask groundLayers;           // set which layers count as "ground"
    [Range(0.0f, 1.0f)]
    public float groundNormalThreshold = 0.65f; // required contact normal.y to be considered ground (useful for slopes)

    [Header("Movement config")]
    public float maxMoveSpeed;
    public float acceleration;
    public bool useCancelMech = true;
    public float velCancelAmt = 0.9f;
    public float initialImpulse = 5.0f;
    public float lowspeedThreshold = 1.0f;
    public float walledAccel = -1000f;
    public float walledSlideSpeed = -10f;

    [Header("Dash")]
    public float dashForce = 12f;           // impulse applied for dash
    public float dashCooldown = 1f;         // minimum seconds between dashes
    public float dashUpAmount = 0.1f;
    public bool useDashCancelMech = true;
    public float dashCancelYAmt = 0.5f;
    public bool allowDashResetOnGround = true;
    [Header("Forgiveness Timings")]
    [Range(0,0.3f)]
    public float coyoteTime;
    private float _lastGroundedTime;
    [Range(0, 0.3f)]
    public float jumpBuffer;

    [Header("Camera Params")]
    [SerializeField]
    private float cameraLerpAggression = 1.0f;
    [SerializeField]
    private Vector2 targetCharacterPosition = new(0.3f, 0.2f);
    [SerializeField]
    private float targetLookAheadRatio = 0.5f;
    [SerializeField]
    private float lookdirectionDistance = 1f;
    [Header("Animation overrides")]
    public float YVelocityThreshold = 2f;
    private Vector2 moveInput;
    private bool jumpHeld = false;
    private int jumpsRemaining;
    private float lastJumpTime = -999f;
    private float lastDashTime = -999f;
    private bool dashAvailable = true;
    private bool grounded = false;
    private bool walled = false;
    private bool spritesFacingRight = true;
    private Animator animator;

    [Header("UI Settings")]
    [SerializeField]
    private float defaultUpPosition = 5.0f;
     private EffectController _effectsController = new();
    [Header("External Effects")]
    [SerializeField]
    private float knockBackAmount;
    [SerializeField]
    private float expectedLockout = 0.5f;
    void Awake()
    {
        GameManager.Instance.RegisterControllable(this);
        marioActions = new MarioActions();
        marioActions.MarioMovement.Move.started += OnMovement;
        marioActions.MarioMovement.Move.canceled += OnMovement;
        marioActions.MarioMovement.Jump.started += OnJumpStarted;
        marioActions.MarioMovement.Jump.canceled += OnJumpCanceled;
        marioActions.MarioMovement.DashLeft.performed += OnDashLeft;
        marioActions.MarioMovement.DashLeft.canceled += OnDashLeft;
        marioActions.MarioMovement.DashRight.performed += OnDashRight;
        marioActions.MarioMovement.DashRight.canceled += OnDashRight;
        marioActions.MarioMovement.DashLeftMod.performed += OnDashLeftMod;
        marioActions.MarioMovement.DashRightMod.performed += OnDashRightMod;
        animator = this.gameObject.GetComponent<Animator>();

    }
    void Start()
    {
        foreach (var ha in _BasicHealth)
        {
            var h = Instantiate(ha);
            HealthAttributes.Add(h.type, h);
        }
        BasicHealth = HealthAttribute.GetBasicHealth(HealthAttributes.Values.ToList());
        this.rb2D = this.gameObject.GetComponent<Rigidbody2D>();
        ResetJumpsImmediate();
        Debug.Log($"{gameObject.name} spawn health bar");
        healthbar = SSHealthBarPool.Instance.SpawnHealthBar(this.gameObject, Vector3.up * defaultUpPosition, BasicHealth);

        _effectsController.AddEffect(
            nameof(KnockBackEffect2D),
            new KnockBackEffect2D(knockBackAmount,
            expectedLockout,
            (t) =>
                {
                    moveInput = Vector2.zero;
                    marioActions?.MarioMovement.Disable();
                    expectedLockout = t;
                },
            () =>
                {
                    marioActions?.MarioMovement.Enable();
                },
            this.rb2D
            )
        );
    }
    private void OnEnable()
    {
        marioActions?.MarioMovement.Enable();
    }

    private void OnDisable()
    {
        marioActions?.MarioMovement.Disable();
        if (healthbar != null) SSHealthBarPool.Instance.DespawnHealthBar(healthbar);
        healthbar = null;
    }
    public void OnControlRemoved()
    {
        isInControl = false;
        OnDisable();
    }

    public bool OnTakeControl()
    {
        isInControl = true;
        OnEnable();
        return true;
    }

    public bool IsInControl()
    {
        return isInControl;
    }

    public Vector2 TargetCharacterPosition()
    {
        return targetCharacterPosition;
    }
    private Vector2 CharacterLookDirection = Vector2.right;
    public Vector2 TargetLookAhead()
    {
        if (rb2D == null) return Vector2.zero;
        Vector2 bias_dir = Vector2.zero;
        if (rb2D.linearVelocity.magnitude < lowspeedThreshold)
        {
            bias_dir = CharacterLookDirection.normalized;
        }
        return rb2D.linearVelocity * targetLookAheadRatio + (bias_dir * lookdirectionDistance);
    }
    public Vector3 WorldPosition()
    {
        if (rb2D == null) return Vector2.zero;
        return rb2D.position;
    }

    public float Aggression()
    {
        return cameraLerpAggression;
    }

    public bool CameraSettingsChanged()
    {
        if (camerasettings_changed)
        {
            camerasettings_changed = false;
            return true;
        }
        return false;
    }
    private void OnMovement(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        if (!context.canceled)
        {
            CharacterLookDirection = moveInput.x > 0 ? Vector2.right : Vector2.left;
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }

        //Debug.Log($"Moving: {moveInput}");
    }
    private float lastTapTime = 0f;
    private int tapCount = 0;
    [Header("Custom Bindings")]
    public float maxTapInterval = 0.25f; // max time allowed between taps
    private bool wasRightTap;
    private bool CheckDoubleTap(bool right)
    {
        float now = Time.time;
        if (now - lastTapTime <= maxTapInterval && right == spritesFacingRight)
        {
            tapCount++;
        }
        else
        {
            tapCount = 0; // reset if too slow
        }
        wasRightTap = right;
        lastTapTime = now;

        if (tapCount == 2 && wasRightTap == right && right == spritesFacingRight) // double-tap detected
        {
            wasRightTap = right;
            tapCount = 0; // reset
            return true;
        }
        return false;
    }
    private void OnDashLeftMod(InputAction.CallbackContext context)
    {
        // performed = pressed, canceled = released
        if (context.performed)
        {
            TryDash(new Vector2(-1f, dashUpAmount).normalized);
        }
    }
    private void OnDashRightMod(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            TryDash(new Vector2(1f, dashUpAmount).normalized);
        }
    }
    private void OnDashLeft(InputAction.CallbackContext context)
    {
        // performed = pressed, canceled = released
        if (context.performed)
        {
            if (CheckDoubleTap(false) && dashAvailable)
            {
                //Debug.Log($"Dash Left");
                TryDash(new Vector2(-1f, dashUpAmount).normalized);
            }
        }
    }

    // called by your InputAction asset's DashRight binding
    private void OnDashRight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (CheckDoubleTap(true) && dashAvailable)
            {
                //Debug.Log($"Dash Right");
                TryDash(new Vector2(1f, dashUpAmount).normalized);
            }
        }
        else if (context.canceled)
        {
            dashAvailable = true;
        }
    }

    private void TryDash(Vector2 dir)
    {
        // check cooldown and availability
        if (!dashAvailable) return;
        if (Time.time - lastDashTime < dashCooldown) return;
        rb2D.linearVelocityX = 0;
        if (useDashCancelMech)
        {
            rb2D.linearVelocityY = rb2D.linearVelocityY * Mathf.Clamp01(dashCancelYAmt * Time.fixedDeltaTime);
        }

        // add impulse dash
        rb2D.AddForce(dir.normalized * dashForce, ForceMode2D.Impulse); //Maybe we add a little up later especially if we have sloped terrain

        lastDashTime = Time.time;
        dashAvailable = false;
    }
    void Update()
    {
        if ((CharacterLookDirection.x < 0f && spritesFacingRight) || (CharacterLookDirection.x > 0f && !spritesFacingRight))
        {
            var ls = transform.localScale;
            ls.x = -ls.x;
            transform.localScale = ls;
            spritesFacingRight = !spritesFacingRight;
        }
        if (Time.time - lastTapTime > maxTapInterval)
        {
            tapCount = 0;
        }
        if (BasicHealth.value <= 0)
        {
            GameManager.Instance.InvokeGameOver(this, "Character died!");
        }
        if (_effectsController != null)
        {
            _effectsController.OnUpdate();
        }
        //Sprite management here
    }
    private float _wallspeed = 0;
    void FixedUpdate()
    {
        if (walled)
        {
            if (_wallspeed > walledSlideSpeed)
            {
                Debug.Log("Wall Mecg");
                _wallspeed += walledAccel * Time.fixedDeltaTime;
            }
            rb2D.position += new Vector2(0, _wallspeed * Time.fixedDeltaTime);
        }
        if (holdToRepeat && jumpHeld)
        {
            TryJump();
        }

        float currentX = rb2D.linearVelocityX;
        float currentY = rb2D.linearVelocityY;
        if (currentY > YVelocityThreshold)
        {
            animator.SetBool("isJumping", true);
        }
        else
        {
            animator.SetBool("isJumping", false);
        }
        if (Mathf.Abs(currentX) < lowspeedThreshold)
        {
            rb2D.AddForce(new Vector2(moveInput.x * initialImpulse, 0f), ForceMode2D.Impulse);
        }
        // if under max speed, add force in the input direction
        else if (Mathf.Abs(currentX) < maxMoveSpeed)
        {
            rb2D.AddForce(new Vector2(moveInput.x * acceleration, 0f), ForceMode2D.Force);
        }
        if (useCancelMech)
        {
            if ((rb2D.linearVelocityX > 0 && moveInput.x < 0) || (rb2D.linearVelocityX < 0 && moveInput.x > 0)) //Detect if we are pressing the opposite from the current direction
            {
                rb2D.linearVelocityX = Mathf.Clamp01(velCancelAmt * Time.fixedDeltaTime) * rb2D.linearVelocityX;
            }
        }
    }
    private void OnJumpStarted(InputAction.CallbackContext ctx)
    {
        jumpHeld = true;
        TryJump(); // try an immediate jump on press
    }

    // Called when jump input is released
    private void OnJumpCanceled(InputAction.CallbackContext ctx)
    {
        //Debug.Log("Jump Cancelled");
        jumpHeld = false;
    }
    private void TryJump()
    {
        // respect minimum interval between jumps
        if (Time.time - lastJumpTime < minJumpInterval) return;
        if (jumpsRemaining == 0)
        {
            lastJumpTime = Time.time; //For jump buffer
            return;
        }
        //Cancel 
            rb2D.linearVelocityY *= 0.5f;
        // Execute jump
        rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        lastJumpTime = Time.time;
        jumpsRemaining--;
    }
    private void ResetJumpsImmediate()
    {
        jumpsRemaining = maxJumps;
        // allow immediate jump after landing
        lastJumpTime = Time.time - minJumpInterval * 2;
    }
    private void ResetDashImmediate()
    {
        dashAvailable = true;
        lastDashTime = Time.time - dashCooldown * 2;
        tapCount = 0;
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        //collision.gameObject.tag use this on a dictionary of actions later
        if (((1 << collision.gameObject.layer) & LayerMask.GetMask("Ground", "Obstacle")) > 0)
        {
            Debug.Log("Un Grounded/Walled");
            grounded = false;
            walled = false;
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        ContactPoint2D[] contacts = new ContactPoint2D[collision.contactCount];
        collision.GetContacts(contacts);

        if (((1<<collision.gameObject.layer) & LayerMask.GetMask("Ground", "Obstacle")) > 0)
        {
            int i = contacts.Length;
            for (; i > 0; i--)
            {
                var dp = Vector2.Dot(contacts[i-1].normal, Vector2.up);
                if (dp < 0.2)
                {
                    Debug.Log("Walled");
                    walled = true;
                }
                else
                {
                    Debug.Log("Ground");
                    grounded = true;
                }
            }
            if (grounded)
            {
                //Debug.Log("Grounded");
                ResetJumpsImmediate();
                if (Time.time - lastJumpTime <= jumpBuffer) //Check jumpbuffer
                {
                    TryJump();
                }
                if (allowDashResetOnGround)
                {
                    ResetDashImmediate();
                }
                grounded = true;
            }
        }
    }
    private Dictionary<string, HealthAttribute> HealthAttributes = new();
    [SerializeField]
    private List<HealthAttribute> _BasicHealth;
    Rigidbody2D IDamageable.TakeDamage(Damage[] damages)
    {
        foreach (var d in damages)
        {
            switch (d.type)
            {
                case DamageType.Basic:
                    HealthAttributes[HealthAttribute.HealthKey].value -= d.value;
                    if (_effectsController != null)
                    {
                        var eff = _effectsController.GetEffect(nameof(KnockBackEffect2D));
                        eff.Start(new Vector3[] { (this.transform.position - d.position_radius).normalized });
                        Debug.LogWarning($"Contact: {(this.transform.position - d.position_radius).x}");
                    }
                    break;
            }
        }
        return null;
    }

    public HealthAttribute[] ReportHealth()
    {
        throw new NotImplementedException();
    }

    public void TakeHealth(HealthAttribute[] healthAndAttributes)
    {
        throw new NotImplementedException();
    }

    HealthAttribute[] IHealthAttributes.ReportHealthAttributes()
    {
        throw new NotImplementedException();
    }

    void IHealthAttributes.TakeHealth(HealthAttribute[] healthAndAttributes)
    {
        foreach (var ha in healthAndAttributes)
        {
            if (HealthAttributes.ContainsKey(ha.type))
            {
                HealthAttributes[ha.type] += ha;
            }
            else
            {
                HealthAttributes.Add(ha.type, ha);
            }
        }
    }
   

}