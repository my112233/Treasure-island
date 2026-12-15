using _02._Script.AgentModule;
using _02._Script.AgentModule.ModuleSystem;
using _02._Script.AgentModule.Render;
using _02._Script.CoreSystem.Events;
using _02._Script.Enemy;
using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using System;
using UnityEngine;

public class Stager : ModuleOwner, IKillable, IAttackable
{
    [Header("Visual")]
    [SerializeField] private Transform visual;
    [SerializeField] private Transform firePos;
    [SerializeField] private Transform hole;
    [Header("Rotate")]
    [SerializeField] private float rotateSpeed;
    [Header("Attack")]
    [SerializeField] private float attackCoolTime;
    [SerializeField] private PoolItemSO _elecBall;
    [SerializeField] private GameEventChannelSO createChannel;

    private Transform _playerTrm;
    private PlayerChecker checker;
    private IRenderer _renderer;
    private AgentTrigger _trigger;
    private float angle;
    private float nextAttackTime;

    public event Action OnDead;

    public bool IsDead { get; private set; }

    public GameObject Target { get; private set; }

    public bool IsAttacking { get; private set; }

    protected override void InitializeComponents()
    {
        base.InitializeComponents();

        checker = GetComponentInChildren<PlayerChecker>();
        _renderer = GetModule<IRenderer>();
        _trigger = GetModule<AgentTrigger>();
    }

    private void Start()
    {
        _trigger.OnAnimationEnd += EndAttack;
        _trigger.OnAction += Attack;
    }

    private void Update()
    {
        if (_playerTrm == null) return;

        Vector2 direction = _playerTrm.position - visual.position;
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

        visual.rotation = Quaternion.RotateTowards(
            visual.rotation, targetRotation, rotateSpeed * Time.deltaTime);

        if (IsAttacking == true) return;
        if (Time.time >= nextAttackTime)
        {
            ChangeAttackState();
        }
    }

    private void FixedUpdate()
    {
        _playerTrm = checker.CheckPlayerPos();
    }

    private void OnDisable()
    {
        _trigger.OnAnimationEnd -= EndAttack;
        _trigger.OnAction -= Attack;
    }

    public void ChangeDeath(Vector2 dir)
    {
    }

    public void Death()
    {
    }

    public void ChangeAttackState()
    {
        IsAttacking = true;
        _renderer.PlayClipToString("Attack", 0.01f, 0);
    }

    public void Attack()
    {
        PoolableBullet evt = CreateEvent.PoolableBullet.InitData(_elecBall, firePos.position, angle-90f, false);
        createChannel.RaiseEvent(evt);
    }

    public void EndAttack()
    {
        IsAttacking = false;
        nextAttackTime = Time.time + attackCoolTime;
        _renderer.PlayClipToString("Idle", 0.01f, 0);
    }

    public void Respawn(Transform spawnTrm)
    {

    }
}
