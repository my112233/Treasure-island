using _02._Script.AgentModule;
using _02._Script.AgentModule.Render;
using _02._Script.Enemy;
using _02._Script.Input;
using UnityEngine;

public class FireTransformation : Agent, ITransformation
{
    [Header("Checkers")]
    [SerializeField] private RunWalllChecker _wallChecker;
    [SerializeField] private AgentGroundChecker _groundChecker;
    [Header("Move")]
    [field: SerializeField] public InputSystem InputSystem { get; private set; }
    [SerializeField] private float _speed;
    [SerializeField] private float _jumpPower;
    [Header("Collision")]
    [SerializeField] private LayerMask _enemyMask;
    [SerializeField] private LayerMask _groundMask;
    [SerializeField] private Vector2 _chekcerSize;
    [Header("Water")]
    [SerializeField] private WaterTilemap _water;
    private Vector2 _velocity;
    private Rigidbody2D _rigid;
    private IRenderer _renderer;
    private FireJumpModule _jumpModule;
    private float _xDirection = 0;
    private bool _isWater;
    private bool _isBombJumping = false;

    protected override void InitializeComponents()
    {
        base.InitializeComponents();
        _rigid = GetComponent<Rigidbody2D>();
        _renderer = GetModule<IRenderer>();
        _jumpModule = GetModule<FireJumpModule>();
        _water = StageManager.Instance.water;
    }

    private void OnEnable()
    {
        _wallChecker.StartCheck();
        _wallChecker.OnChecked += ChangeXDirection;
        InputSystem.OnJumpKeyPressed += Jump;
        _jumpModule.OnLandingGround += Landing;
        _xDirection = transform.rotation.y == 0 ? 1 : -1;
        _isWater = false;
        _wallChecker.InitializeOwner(gameObject);
    }

    private void OnDisable()
    {
        _wallChecker.StopCheck();
        _wallChecker.OnChecked -= ChangeXDirection;
        InputSystem.OnJumpKeyPressed -= Jump;
        _jumpModule.OnLandingGround -= Landing;
    }

    private void FixedUpdate()
    {
        bool nowInWater = _water.IsWater(_rigid.position);
        if (nowInWater == true && _isWater == false)
        {
            _isWater = true;
            StageManager.Instance.EndTransform();
        }
        FlipX();
        Checking();
        SetVelocity();
        CharacterMove();
    }

    void ChangeXDirection()
    {
        _xDirection *= -1;
    }

    void Jump()
    {
        _jumpModule.Jump();
    }

    protected virtual void FlipX()
    {
        if (_xDirection > 0)
            transform.rotation = Quaternion.Euler(0, 0, 0);
        else if (_xDirection < 0)
            transform.rotation = Quaternion.Euler(0, 180, 0);
    }

    void SetVelocity()
    {
        if (_isBombJumping == true) return;
        _velocity.Set(_xDirection * _speed, _rigid.linearVelocityY);
    }

    void CharacterMove()
    {
        if (_isBombJumping == true) return;
        _rigid.linearVelocity = _velocity;
    }

    void Checking()
    {
        Collider2D enemyCol = Physics2D.OverlapBox(transform.position, _chekcerSize, 0f, _enemyMask);
        Collider2D[] blocks = Physics2D.OverlapBoxAll(transform.position, _chekcerSize, 0f, _groundMask);

        if (enemyCol != null && enemyCol.TryGetComponent(out AbstractEnemy enemy) && enemy.IsCatched == false)
        {
            //ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(
            //    hitEffect, enemy.transform.position, enemy.transform.rotation);
            //createChannel.RaiseEvent(evt);
            //source.GenerateImpulse();
            SFXManager.Instance.SFXPlay(SFXTypes.Hit);
            enemy.ChangeDeath(GetHitDirection(enemyCol));
        }
        foreach (Collider2D block in blocks)
        {
            if (block.TryGetComponent(out CanBreakBlock canBreakBlock) && canBreakBlock.BlockTag == BlockTag.Ice)
            {
                canBreakBlock.BlockBreak();
            }
        }
    }

    Vector2 GetHitDirection(Collider2D target)
    {
        float dx = target.bounds.center.x - transform.position.x;

        if (Mathf.Abs(dx) < 0.01f)
            dx = _rigid.linearVelocity.x;

        float sideX = dx >= 0f ? 1f : -1f;
        return new Vector2(sideX, 0.5f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.orange;
        Gizmos.DrawWireCube(transform.position, _chekcerSize);
    }

    public void BombJump(float power)
    {
        _jumpModule.StartBounce();
        _isBombJumping = true;
        _rigid.linearVelocityX = 0;
        float TargetY = transform.position.y + power;
        float h = TargetY - transform.position.y;
        _rigid.gravityScale = 1;
        float g = Mathf.Abs(Physics2D.gravity.y) * _rigid.gravityScale;
        float v = Mathf.Sqrt(2f * g * h);
        _rigid.linearVelocityY = v;
    }

    void Landing()
    {
        _isBombJumping = false;
        _rigid.gravityScale = 2;
    }
}
