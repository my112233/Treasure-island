using _02._Script.AgentModule;
using _02._Script.AgentModule.Render;
using _02._Script.Input;
using UnityEngine;

public class GhostTransform : Agent, ITransformation
{
    [field:SerializeField] public InputSystem InputSystem { get; private set; }
    [SerializeField] private float _ySpeed;
    [SerializeField] private float _xSpeed;
    private IRenderer _renderer;
    private AgentTrigger _trigger;
    private Rigidbody2D _rigid;
    private float _xDirection;
    private Vector2 _velocity;
    private GhostCeilingChekcer cheker;

    private bool _isMoving = false;
    private bool _isEnd = false;

    protected override void InitializeComponents()
    {
        base.InitializeComponents();
        _rigid = GetComponent<Rigidbody2D>();
        _renderer = GetModule<IRenderer>();
        _trigger = GetModule<AgentTrigger>();
        cheker = GetComponentInChildren<GhostCeilingChekcer>();
        cheker.InitializeOwner(gameObject);
    }

    private void OnEnable()
    {
        _isEnd = false;
        SFXManager.Instance.SFXPlay(SFXTypes.Electric);
        _trigger.OnAction += StartAction;
        InputSystem.OnMovementChange += SetXDirection;
        cheker.OnCollisionCeiling += CollisionCeiling;
        cheker.StartCheck();
        _xDirection = 0;
    }

    private void FixedUpdate()
    {
        if (_isMoving == false) return;

        SetVelocity();
        CharacterMove();
    }

    private void OnDisable()
    {
        cheker.StopCheck();
        _trigger.OnAction -= StartAction;
        InputSystem.OnMovementChange -= SetXDirection;
        cheker.OnCollisionCeiling -= CollisionCeiling;
    }

    void StartAction()
    {
        _isMoving = true;
    }

    void SetXDirection(Vector2 dir)
    {
        _xDirection = dir.x;
    }

    void SetVelocity()
    {
        _velocity.Set(_xDirection * _xSpeed, _ySpeed);
    }

    void CharacterMove()
    {
        _rigid.linearVelocity = _velocity;
    }

    void CollisionCeiling()
    {
        if (_isEnd == true) return;
        _isEnd = true;
        _isMoving = false;
        _rigid.linearVelocity = Vector2.zero;
        _renderer.PlayClipToString("ColUp", 0, 0.1f);
        _trigger.OnAnimationEnd += EndAnim;
    }

    void EndAnim()
    {
        _trigger.OnAnimationEnd -= EndAnim;
        StageManager.Instance.EndTransform();
    }
}
