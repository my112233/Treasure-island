using System;
using UnityEngine;

namespace _02._Script.AgentModule.ModuleSystem
{
    public interface IAgentMoveModule
    {
        void SetMoveDirection(Vector2 moveDirection);
    }

    public abstract class AbstractMoveModule : MonoBehaviour, IModule, IAgentMoveModule
    {
        [SerializeField] protected float speed;
        [SerializeField] private float slopeCheckDistance;
        [SerializeField] protected LayerMask groundLayer;
        [SerializeField] private PhysicsMaterial2D fullFriction;
        [SerializeField] private PhysicsMaterial2D noFriction;
        [SerializeField] private float maxSlopeAngle = 60f;
        protected ModuleOwner _owner;
        protected Rigidbody2D _rigid;
        protected AgentGroundChecker _groundChecker;
        private float slopeDownAngle;
        private float slopeSideAngle;
        private float lastSlopeAngle;
        protected BoxCollider2D _boxCollider;
        protected CapsuleCollider2D _capsuleCollider;
        protected Vector2 _moveDirection =  Vector2.zero;
        protected Vector2 _slopeNormalPerp;
        private Vector2 _capsuleColliderSize;
        protected Vector2 _velocity;
        protected Collider2D _myCollider;
        
        protected bool _isOnSlope;
        private bool _wasOnSlope;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _rigid = _owner.GetComponent<Rigidbody2D>();
            _groundChecker = _owner.GetModule<AgentGroundChecker>();
            _boxCollider = _owner.GetComponent<BoxCollider2D>();
            _capsuleCollider = _owner.GetComponent<CapsuleCollider2D>();
            if (_boxCollider != null)
            {
                _capsuleColliderSize = _boxCollider.size;
                _myCollider = _boxCollider;
            }
            else
            {
                _capsuleColliderSize = _capsuleCollider.size;
                _myCollider = _capsuleCollider;
            }
        }

        protected virtual void FixedUpdate()
        {
            SlopeCheck();
            SetSlopeDownAngle();
            SetVelocity();
            CharacterMove();
            FlipX();
        }

        public void SetMoveDirection(Vector2 moveDirection)
        {
            _moveDirection = moveDirection;
        }

        protected virtual void SetVelocity()
        {
            if (_groundChecker.IsGrounded && !_isOnSlope)
            {
                _velocity.Set(speed * _moveDirection.x, _rigid.linearVelocity.y);
            }
            else if (_groundChecker.IsGrounded && _isOnSlope)
            {
                if (_rigid.linearVelocity.y > 0.1f)
                {
                    _velocity.Set(speed * _moveDirection.x, _rigid.linearVelocity.y);
                }
                else
                {
                    _velocity.Set(speed * _slopeNormalPerp.x, speed * _slopeNormalPerp.y);
                }
            }
            else if (!_groundChecker.IsGrounded)
            {
                _velocity.Set(speed * _moveDirection.x, _rigid.linearVelocity.y);
            }
        }

        protected void CharacterMove()
        {
            _rigid.linearVelocity = _velocity;
        }

        protected virtual void FlipX()
        {
            if (_moveDirection.x > 0)
                _owner.transform.rotation = Quaternion.Euler(0, 0, 0);
            else if (_moveDirection.x < 0)
                _owner.transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        
        protected void SlopeCheck()
        {
            Vector2 checkPos = transform.position - (Vector3)(new Vector2(0.0f, _capsuleColliderSize.y / 2));

            SlopeCheckHorizontal(checkPos);
            SlopeCheckVertical(checkPos);
        }

        private void SlopeCheckHorizontal(Vector2 checkPos)
        {
            RaycastHit2D slopeHitFront = Physics2D.Raycast(checkPos, transform.right, slopeCheckDistance, groundLayer);
            RaycastHit2D slopeHitBack = Physics2D.Raycast(checkPos, -transform.right, slopeCheckDistance, groundLayer);

            if (slopeHitFront && IsWalkableSlope(slopeHitFront.normal))
            {
                _isOnSlope = true;
                slopeSideAngle = Vector2.Angle(slopeHitFront.normal, Vector2.up);
            }
            else if (slopeHitBack && IsWalkableSlope(slopeHitBack.normal))
            {
                _isOnSlope = true;
                slopeSideAngle = Vector2.Angle(slopeHitBack.normal, Vector2.up);
            }
            else
            {
                slopeSideAngle = 0.0f;
                _isOnSlope = false;
            }
        }

        private void SlopeCheckVertical(Vector2 checkPos)
        {      
            RaycastHit2D hit = Physics2D.Raycast(checkPos, Vector2.down, slopeCheckDistance, groundLayer);

            if (hit)
            {

                _slopeNormalPerp = Vector2.Perpendicular(hit.normal).normalized;            

                slopeDownAngle = Vector2.Angle(hit.normal, Vector2.up);

                if(slopeDownAngle != lastSlopeAngle)
                {
                    _isOnSlope = true;
                }                       

                lastSlopeAngle = slopeDownAngle;
               
                Debug.DrawRay(hit.point, _slopeNormalPerp, Color.blue);
                Debug.DrawRay(hit.point, hit.normal, Color.green);

            }

            if (_isOnSlope && _moveDirection.x == 0.0f)
            {
                _rigid.sharedMaterial = fullFriction;
            }
            else
            {
                _rigid.sharedMaterial = noFriction;
            }
        }

        private bool IsWalkableSlope(Vector2 normal)
        {
            return Vector2.Angle(normal, Vector2.up) <= maxSlopeAngle;
        }

        protected void SetSlopeDownAngle()
        {
            if (_moveDirection.x > 0 && _slopeNormalPerp.x < 0)
                _slopeNormalPerp *= -1;
            else if (_moveDirection.x < 0 && _slopeNormalPerp.x > 0)
                _slopeNormalPerp *= -1;
        }
    }
}