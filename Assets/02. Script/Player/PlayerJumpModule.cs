using System;
using System.Collections;
using _02._Script.AgentModule;
using _02._Script.AgentModule.ModuleSystem;
using UnityEngine;

public class PlayerJumpModule : MonoBehaviour, IModule
{
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float airGravityScale = 1f;
    [Header("for Player")]
    [SerializeField] private float coyoteTime = 0.2f;
    [SerializeField] private float jumpBuffering = 0.15f;
    [Header("Jump Feel")]
    [SerializeField] private float fallMultiplier = 3f;
    [SerializeField] private float lowJumpMultiplier = 2.5f;
    [SerializeField] private float apexThreshold = 1.5f;
    [SerializeField] private float apexGravityMultiplier = 0.5f;
    [SerializeField] private float maxFallSpeed = 20f;
    [Header("Speed Fall Reduce")]
    [SerializeField] private float minFallMultiplier = 1.5f;
    [SerializeField] private float speedForMinFall = 8f;

    private ModuleOwner _owner;
    private Rigidbody2D _rigid;
    private IGroundChecker _groundChecker;
    private ISwimModule _swimModule;
    private bool _isJumping = false;
    private bool _isJumpHeld = false;
    private bool _isGround => _groundChecker.IsGrounded;
    private bool _wasGround = true;
    private bool _isFalling = false;
    private bool _isBouncing = false;
    private bool _startJumpBuffering = false;
    private Coroutine _resetFallCoroutine;
    private bool _useJumpFeel = true;

    private float defaultGravityScale;

    public bool IsJumping => _isJumping;
    public float CoyoteCounter { get; private set; }
    public float JumpBufferingCounter { get; private set; }
    public float VelocityY => _rigid.linearVelocityY;

    public event Action OnLandingGround;
    public event Action OnFallingPlayer;

    public void Initialize(ModuleOwner owner)
    {
        _owner = owner;
        _rigid = _owner.GetComponent<Rigidbody2D>();
        defaultGravityScale = _rigid.gravityScale;
        _groundChecker = _owner.GetModule<IGroundChecker>();
        _swimModule = _owner.GetModule<ISwimModule>();
    }

    private void Update()
    {
        if (_isGround) CoyoteCounter = coyoteTime;
        else CoyoteCounter -= Time.deltaTime;

        if (_startJumpBuffering == true)
        {
            JumpBufferingCounter -= Time.deltaTime;
            if (JumpBufferingCounter < 0)
            {
                _startJumpBuffering = false;
            }
        }
    }

    private void FixedUpdate()
    {
        if (!_wasGround && _isGround && _rigid.linearVelocityY <= 0.01f)
        {
            LandingGround();
        }
        _wasGround = _isGround;

        if (_isGround) return;

        if (_isBouncing && _rigid.linearVelocityY <= 0)
            _isBouncing = false;

        if (_useJumpFeel)
            ApplyJumpFeel();
        else
        {
            if (_rigid.linearVelocityY > 0 && !_isJumpHeld && !_isBouncing)
                _rigid.linearVelocityY += Physics2D.gravity.y * (2 - 1) * Time.fixedDeltaTime;
            else if (_rigid.linearVelocityY < 0)
                _rigid.linearVelocityY += Physics2D.gravity.y * (2 - 1) * Time.fixedDeltaTime;
        }

        if (!_isFalling && _rigid.linearVelocityY <= 0)
        {
            _isFalling = true;
            OnFallingPlayer?.Invoke();
        }
    }

    private void ApplyJumpFeel()
    {
        float vy = _rigid.linearVelocityY;
        float baseGravity = Physics2D.gravity.y * _rigid.gravityScale;
        float multiplier = 1f;

        if (vy < 0)
        {
            float t = Mathf.InverseLerp(0f, speedForMinFall, Mathf.Abs(_rigid.linearVelocityX));
            multiplier = Mathf.Lerp(fallMultiplier, minFallMultiplier, t);
        }
        else if (vy > 0 && !_isJumpHeld && !_isBouncing)
            multiplier = lowJumpMultiplier;
        else if (_isJumpHeld && Mathf.Abs(vy) < apexThreshold)
            multiplier = apexGravityMultiplier;

        _rigid.linearVelocityY += baseGravity * (multiplier - 1f) * Time.fixedDeltaTime;

        if (_rigid.linearVelocityY < -maxFallSpeed)
            _rigid.linearVelocityY = -maxFallSpeed;
    }

    public void Jump()
    {
        if (_isGround == false && CoyoteCounter <= 0 && _swimModule.IsOnSurface == false)
        {
            Debug.Log("false!");
            return;
        }
        ResetFall();
        CoyoteCounter = 0;
        _isJumping = true;
        _isJumpHeld = true;
        _rigid.linearVelocityY = jumpForce;
    }

    public void JumpHeldEnd()
    {
        _isJumpHeld = false;
    }

    public void SetAirGravityScale()
    {
        _rigid.gravityScale = airGravityScale;
    }

    public void ResetGravityScale()
    {
        _rigid.gravityScale = defaultGravityScale;
    }

    public void ResetFall()
    {
        StopResetFall();
        _resetFallCoroutine = StartCoroutine(ResetFallCoroutine());
    }

    private void StopResetFall()
    {
        if (_resetFallCoroutine != null)
        {
            StopCoroutine(_resetFallCoroutine);
            _resetFallCoroutine = null;
        }
    }

    IEnumerator ResetFallCoroutine()
    {
        yield return new WaitForSeconds(0.5f);
        _isFalling = false;
        _resetFallCoroutine = null;
    }

    public void StartBounce()
    {
        _isBouncing = true;
        _wasGround = true;
    }

    public void StartJumpBuffering()
    {
        _startJumpBuffering = true;
        JumpBufferingCounter = jumpBuffering;
    }

    void LandingGround()
    {
        StopResetFall();
        _isJumping = false;
        _isJumpHeld = false;
        _isFalling = false;
        _isBouncing = false;
        _useJumpFeel = true;
        OnLandingGround?.Invoke();
    }

    public void UseDefaultGravity()
    {
        _useJumpFeel = false;
    }

    public void RestoreJumpFeel()
    {
        _useJumpFeel = true;
    }
}