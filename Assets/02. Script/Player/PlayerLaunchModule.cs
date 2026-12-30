using _02._Script.AgentModule.ModuleSystem;
using _02._Script.Player;
using System;
using UnityEngine;

public class PlayerLaunchModule : MonoBehaviour, IModule
{
    public event Action OnLaunchEnd;

    private ModuleOwner _owner;
    private Rigidbody2D _rigid;
    private IRunModule _run;
    private PlayerJumpModule _jump;
    private Vector2 _dir;
    private float _speed, _remain;
    private bool _isLaunching;

    public void Initialize(ModuleOwner owner)
    {
        _owner = owner;
        _rigid = owner.GetComponent<Rigidbody2D>();
        _run = owner.GetModule<IRunModule>();
        _jump = owner.GetModule<PlayerJumpModule>();
    }

    public void Launch(Vector2 dir, float speed, float distance)
    {
        _dir = dir;
        _speed = speed;
        _remain = distance;
        _isLaunching = true;
        if (_run.GetCurrentSpeed() < 7)
            _run.SetCurrentSpeed(7);

        if (dir.x * _owner.transform.right.x < -0.01f)
            _run.FlipXToSelf();

        _jump.RestoreJumpFeel();
        _rigid.gravityScale = 0;
        _rigid.linearVelocity = _dir * _speed;
    }

    private void FixedUpdate()
    {
        if (!_isLaunching) return;
        if (_remain <= 0)
        {
            StopLaunch();
            _rigid.linearVelocityY = 0;
            OnLaunchEnd?.Invoke();
            return;
        }
        _rigid.linearVelocity = _dir * _speed;
        _remain -= _speed * Time.fixedDeltaTime;
    }

    public void StopLaunch()
    {
        if (!_isLaunching) return;
        _isLaunching = false;
        _jump.SetAirGravityScale();
    }
}