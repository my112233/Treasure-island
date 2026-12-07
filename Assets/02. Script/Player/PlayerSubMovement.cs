using _02._Script.AgentModule.ModuleSystem;
using UnityEngine;

public class PlayerSubMovement : MonoBehaviour, IModule
{
    [SerializeField] protected float speed;
    private ModuleOwner _owner;
    protected Vector2 _moveDirection = Vector2.zero;
    private Rigidbody2D _rigid;
    protected Vector2 _velocity;

    public void Initialize(ModuleOwner owner)
    {
        _owner = owner;
        _rigid = _owner.GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        SetVelocity();
        CharacterMove();
    }

    public void SetMoveDirection(Vector2 moveDirection)
    {
        _moveDirection = moveDirection;
    }

    protected virtual void SetVelocity()
    {
        _velocity.Set(speed * _moveDirection.x, _rigid.linearVelocity.y);
    }

    protected void CharacterMove()
    {
        _rigid.linearVelocity = _velocity;
    }
}
