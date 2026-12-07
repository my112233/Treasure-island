using _02._Script.AgentModule.Render;
using _02._Script.Enemy;
using UnityEngine;
using _02._Script.AgentModule.ModuleSystem;
using System;

public class Gwanyeogi : ModuleOwner, IKillable
{
    [SerializeField] private string deadAnimName;
    [SerializeField] private TutorialDoor door;
    private IRenderer _renderer;
    private Rigidbody2D _rigid;
    private Vector2 deadThrowDir;
    private Collider2D _collider;

    public event Action OnDead;

    public bool IsDead { get; private set; }

    public GameObject Target { get; private set; }

    public bool IsAttacking { get; private set; }

    protected override void InitializeComponents()
    {
        base.InitializeComponents();

        _rigid = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _renderer = GetModule<IRenderer>();
    }

    public void ChangeDeath(Vector2 dir)
    {
        _renderer.PlayClipToString(deadAnimName, 0.1f, 0.01f);
        _rigid.bodyType = RigidbodyType2D.Dynamic;
        _rigid.gravityScale = 1f;
        transform.SetParent(null);
        deadThrowDir = dir;
        Death();
    }

    public virtual void Death()
    {
        IsDead = true;
        _collider.enabled = false;
        _rigid.linearVelocity = Vector2.zero;
        _rigid.angularVelocity = 0f;
        _rigid.gravityScale = 1f;
        if (deadThrowDir == Vector2.up)
        {

            _rigid.AddForceY(5, ForceMode2D.Impulse);
        }
        else
        {
            Vector2 dir = deadThrowDir.normalized;
            dir.y = Mathf.Max(dir.y, 0f) + 0.5f;
            dir.Normalize();

            _rigid.AddForce(dir * 10f * _rigid.mass, ForceMode2D.Impulse);
            _rigid.AddTorque(-Mathf.Sign(dir.x) * 5f, ForceMode2D.Impulse);
        }
        door.Open();
    }

    public void Respawn(Transform spawnTrm)
    {

    }
}
