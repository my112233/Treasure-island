using _02._Script.AgentModule.ModuleSystem;
using UnityEngine;
using System;
using _02._Script.Player;
using _02._Script.AgentModule.Render;
using System.Collections;

public class PlayerSwimModule : MonoBehaviour, ISwimModule, IModule
{
    [Header("Swim")]
    [SerializeField] private float swimSpeed = 4f;
    [SerializeField] private float waterDrag = 6f;        // 입력 없을 때 감속
    [Header("Surface")]
    [SerializeField] private float surfaceOffset = 0.3f;  // 수면 아래 몸 위치
    [SerializeField] private float buoyancy = 25f;        // 스프링 세기
    [SerializeField] private float buoyancyDamping = 6f;  // 출렁임 감쇠
    [SerializeField] private float surfaceSnapRange = 0.4f;
    [SerializeField] private float maxRiseSpeed = 4f;       // 떠오를 때 최대 속도
    [SerializeField] private float maxEnterSinkSpeed = 5f;  // 입수 시 가라앉는 최대 속도
    private bool _surfaceMode;
    [field: SerializeField] public WaterTilemap Water { get; private set; }

    private float _surfaceY;
    private float _originGravity;
    public Vector2 MoveDirection { get; private set; } =  Vector2.zero;
    private Vector2 _velocity;
    private float _runMoveDirX;
    private float _runSpeed;
    private ModuleOwner _owner;
    private PlayerController _player;
    private Rigidbody2D _rigid;
    private bool prevIsInSurface = false;
    private bool _isRunning = false;
    public bool IsInWater { get; private set; }
    public bool IsOnSurface { get; private set; }
    public event Action OnEnterWater;
    public event Action OnExitWater;
    public event Action OnEnterSurface;
    public event Action OnExitSurface;

    public void Initialize(ModuleOwner owner)
    {
        _owner = owner;
        _player = _owner as PlayerController;
        _rigid = _player.Rigid;

        if (Water == null)
            Debug.LogWarning($"[{nameof(PlayerSwimModule)}] Water가 할당되지 않아 수영 기능이 동작하지 않습니다.", this);
    }

    private void FixedUpdate()
    {
        if (Water == null) return;

        Vector2 myPos = _rigid.position;
        bool nowInWater = Water.IsWater(myPos);

        if (nowInWater && !IsInWater)
        {
            OnEnterWater?.Invoke();
        }

        SetVelocity();
        CharacterMove();
        FlipX();
    }

    public void EnterWater(float surfaceY, float enterSpeedX)
    {
        if (Water == null) return;

        float targetY = _surfaceY - surfaceOffset;
        float y = _rigid.position.y;

        bool nearSurface = y >= targetY - surfaceSnapRange;

        if (MoveDirection.y < 0f) _surfaceMode = false;
        else if (nearSurface) _surfaceMode = true;

        IsOnSurface = _surfaceMode && nearSurface;
        IsInWater = true;
        _isRunning = false;
        _originGravity = _rigid.gravityScale;
        _rigid.gravityScale = 0f;
        _surfaceY = surfaceY;
        _surfaceMode = true;
        float enterY = Mathf.Max(_rigid.linearVelocityY * 0.3f, -maxEnterSinkSpeed);
        _rigid.linearVelocity = new Vector2(enterSpeedX * 0.5f, enterY);
    }

    public void ExitWater()
    {
        IsInWater = false;
        _rigid.gravityScale = _originGravity;
        _isRunning = false;
        _runMoveDirX = 0;
        OnExitWater?.Invoke();
    }

    public void ExitSurface()
    {
        IsOnSurface = false;
    }

    void FlipX()
    {
        if ((_isRunning == true && IsOnSurface == true) || !IsInWater) return;
        if (MoveDirection.x > 0)
            _owner.transform.rotation = Quaternion.Euler(0, 0, 0);
        else if (MoveDirection.x < 0)
            _owner.transform.rotation = Quaternion.Euler(0, 180, 0);
    }

    public void SetMoveDirection(Vector2 moveDirection)
    {
        MoveDirection = moveDirection;
    }

    private void SetVelocity()
    {
        if (!IsInWater) return;

        float targetY = _surfaceY - surfaceOffset;
        float y = _rigid.position.y;

        bool nearSurface = y >= targetY - surfaceSnapRange;

        if (MoveDirection.y < 0f) _surfaceMode = false;
        else if (nearSurface) _surfaceMode = true;

        IsOnSurface = _surfaceMode && nearSurface;
        if (IsOnSurface == true && prevIsInSurface == false)
        {
            StopAllCoroutines();
            OnEnterSurface?.Invoke();
        }
        if (IsOnSurface == false && prevIsInSurface == true)
            StartCoroutine(StartExitSurface());
        prevIsInSurface = IsOnSurface;

        Vector2 v = _rigid.linearVelocity;
        Vector2 target = MoveDirection * swimSpeed;
        if (_isRunning == true && IsOnSurface == true)
        {
            target.x = _runMoveDirX * _runSpeed;
        }

        v.x = Mathf.MoveTowards(v.x, target.x, waterDrag * Time.fixedDeltaTime);

        if (_surfaceMode)
        {
            float force = (targetY - y) * buoyancy - v.y * buoyancyDamping;
            v.y += force * Time.fixedDeltaTime;
            v.y = Mathf.Min(v.y, maxRiseSpeed);
        }
        else
        {
            v.y = Mathf.MoveTowards(v.y, target.y, waterDrag * Time.fixedDeltaTime);
        }

        _velocity = v;
    }

    protected void CharacterMove()
    {
        if (!IsInWater) return;
        _rigid.linearVelocity = _velocity;
    }

    IEnumerator StartExitSurface()
    {
        yield return new WaitForSeconds(0.4f);
        OnExitSurface?.Invoke();
    }

    public void EnterRunWater(float moveDir, float runSpeed)
    {
        Debug.Log("EnterRunWater");
        _isRunning = true;
        _runMoveDirX = moveDir;
        if (_runMoveDirX == 0)
        {
            if (_owner.transform.rotation.y == 0)
                _runMoveDirX = 1;
            else
                _runMoveDirX = -1;
        }
        _runSpeed = runSpeed;
    }
}