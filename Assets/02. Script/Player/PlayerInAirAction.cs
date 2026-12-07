using _02._Script.AgentModule.ModuleSystem;
using _02._Script.AgentModule.Render;
using _02._Script.Player;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerInAirAction : MonoBehaviour, IModule
{
    [Header("Setting")]
    [SerializeField] private float spinJumpXPower;
    [SerializeField] private float spinJumpYPower;
    [SerializeField] private float airActionYPower;
    [SerializeField] private float airActionXPower;
    [SerializeField] private float airActionSideTime;
    [SerializeField] private float waitForDownAttack;
    [Header("Anim")]
    [SerializeField] private string airActionUpAnimName;
    [SerializeField] private string catchAirActionUpAnimName;
    [SerializeField] private string airActionSideAnimName;
    [SerializeField] private string downAttackAnimName;
    [SerializeField] private string catchDownAttackAnimName;
    [Header("Checker")]
    [SerializeField] private RunMach2Checker downChecker;
    [SerializeField] private RunMach2Checker upChecker;

    private ModuleOwner _owner;
    private Rigidbody2D _rigid;
    private IRenderer agentRender;
    private Vector2 moveDir;
    private PlayerController player;
    private PlayerEffectModule _effectModule;
    private IRunModule runModule;
    private IGrabModule grabModule;

    private bool _isDownAttack = false;
    private bool _isAirUp = false;

    public event Action OnEndSideAirAction;
    public event Action OnDownAttackFall;
    public float DownAttackStartYPos { get; private set; }
    public bool IsAirUp => _isAirUp;
    public bool IsDownAttack
    {
        get => _isDownAttack;
        set => _isDownAttack = value;
    }
    public Rigidbody2D Rigid => _rigid;

    public void Initialize(ModuleOwner owner)
    {
        _owner = owner;
        player = _owner as PlayerController;
        _rigid = player.Rigid;
        agentRender = player.AgentRenderer;
        downChecker.InitializeOwner(_owner.gameObject);
        upChecker.InitializeOwner(_owner.gameObject);
        _effectModule = _owner.GetModule<PlayerEffectModule>();
        runModule = player.PlayerRunModule;
        grabModule = player.GrabModule;
    }

    private void FixedUpdate()
    {
        if (_isAirUp)
            _rigid.linearVelocityX = 2 * moveDir.x;
    }

    public void SpinJump()
    {
        _effectModule.DashEffect(false);
        _rigid.linearVelocity = new Vector2(
        spinJumpXPower * _owner.transform.right.x,
        spinJumpYPower);
    }

    public void AirAction(Vector2 dir, bool isMin = false)
    {
        _rigid.linearVelocity = Vector2.zero;
        if (dir.y > 0.5f)
        {
            _isAirUp = true;
            _rigid.linearVelocity = new Vector2(0, airActionYPower);
            agentRender.PlayClipToString(airActionUpAnimName, 0, 0.01f, 0);
        }
        else if (dir == Vector2.left)
        {
            _isAirUp = false;
            _effectModule.DashEffect(true);
            _rigid.AddForceX(-airActionXPower, ForceMode2D.Impulse);
            if (isMin == false)
            {
                _rigid.AddForceY(6, ForceMode2D.Impulse);
            }
            else
            {
                _rigid.AddForceY(3, ForceMode2D.Impulse);
            }
            agentRender.PlayClipToString(airActionSideAnimName, 0, 0.01f, 0);
        }
        else if (dir == Vector2.right)
        {
            _isAirUp = false;
            _effectModule.DashEffect(true);
            _rigid.AddForceX(airActionXPower, ForceMode2D.Impulse);
            if (isMin == false)
            {
                _rigid.AddForceY(6, ForceMode2D.Impulse);
            }
            else
            {
                _rigid.AddForceY(3, ForceMode2D.Impulse);
            }
            agentRender.PlayClipToString(airActionSideAnimName, 0, 0.01f, 0);
        }
    }

    public void ApplyGround()
    {
        downChecker.StopCheck();
        upChecker.StopCheck();
        if (runModule.IsMach2 == true)
            _effectModule.DashEffect(true);
        else
            _effectModule.DashEffect(false);
        _isDownAttack = false;
        _isAirUp = false;
        EndSideAirAction();
    }

    public void StartDownAttck()
    {
        _effectModule.DashEffect(false);
        _rigid.gravityScale = 0;
        _rigid.linearVelocity = Vector2.zero;
        DownAttackStartYPos = _owner.transform.position.y;
        if (grabModule.IsCatched == true)
            agentRender.PlayClipToString(catchDownAttackAnimName, 0, 0.01f, 0);
        else
            agentRender.PlayClipToString(downAttackAnimName, 0, 0.01f, 0);
        StartCoroutine(DownAttackCoroutine());
    }

    public void ChangeGravityScale(int value)
    {
        _rigid.gravityScale = value;
    }

    void DownAttack()
    {
        _effectModule.DownDashEffect(true);
        downChecker.StartCheck();
        OnDownAttackFall?.Invoke();
        _isDownAttack = true;
        _rigid.gravityScale = 9;
    }

    public Transform ReturnOwnerTransform()
    {
        return _owner.transform;
    }

    public void EndDownAttack()
    {
        _isDownAttack = false;
        _rigid.gravityScale = 1;
    }

    public void UpAir(bool isPowerUp)
    {
        if (isPowerUp == false)
            _effectModule.DashEffect(false);
        else
        {
            _effectModule.UpDashEffect(true);
            upChecker.StartCheck();
        }

        moveDir.x = 0;
        _isAirUp = true;
        if (grabModule.IsCatched == false)
            agentRender.PlayClipToString(airActionUpAnimName, 0, 0.01f, 0);
        else
            agentRender.PlayClipToString(catchAirActionUpAnimName, 0, 0.01f, 0);
        GetDirection(player.InputSystem.MovementInput);
        player.PlayerJump.OnFallingPlayer += OffUpDashEffect;
    }

    public void GetDirection(Vector2 direction)
    {
        moveDir = direction;
    }

    void EndSideAirAction()
    {
        if (runModule.IsMach2 != true)
            _effectModule.DashEffect(false);
        _rigid.gravityScale = 1;
        OnEndSideAirAction?.Invoke();
    }

    void OffUpDashEffect()
    {
        player.PlayerJump.OnFallingPlayer -= OffUpDashEffect;
        _effectModule.UpDashEffect(false);
    }

    IEnumerator DownAttackCoroutine()
    {
        yield return new WaitForSeconds(waitForDownAttack);
        DownAttack();
    }
}
