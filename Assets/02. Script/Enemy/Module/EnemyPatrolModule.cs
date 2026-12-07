using System;
using _02._Script.AgentModule.ModuleSystem;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace _02._Script.Enemy.Module
{
    public class EnemyPatrolModule : AbstractMoveModule
    {
        [SerializeField] float wallCheckDistance = 0.1f;
        [SerializeField] float cliffCheckDistance = 0.5f;
        private int dir = -1;
        private bool isPatrol = false;

        protected override void FixedUpdate()
        {
            SlopeCheck();
            SetSlopeDownAngle();
            SetVelocity();
            if (isPatrol == true)
                CharacterMove();
            if (IsWallAhead() || IsCliffAhead())
                FlipX();
        }

        public void SetPatrolCondition(bool value)
        {
            isPatrol = value;
            if (isPatrol == false)
                _rigid.linearVelocityX = 0;
        }

        protected override void FlipX()
        {
            if (isPatrol == false) return;
            dir *= -1;
            ApplyRotation();
        }

        private void ApplyRotation()
        {
            _owner.transform.rotation = dir < 0
                ? Quaternion.Euler(0, 0, 0)
                : Quaternion.Euler(0, 180, 0);
        }

        protected override void SetVelocity()
        {
            if (isPatrol == false)
            {
                _velocity.Set(0, 0);
                return;
            }
            if (_groundChecker.IsGrounded && !_isOnSlope)
            {
                _velocity.Set(speed * dir, _rigid.linearVelocity.y);
            }
            else if (_groundChecker.IsGrounded && _isOnSlope)
            {
                if (_rigid.linearVelocity.y > 0.1f)
                {
                    _velocity.Set(speed * dir, _rigid.linearVelocity.y);
                }
                else
                {
                    _velocity.Set(speed * _slopeNormalPerp.x, speed * _slopeNormalPerp.y);
                }
            }
            else if (!_groundChecker.IsGrounded)
            {
                _velocity.Set(speed * dir, _rigid.linearVelocity.y);
            }
        }

        public bool IsWallAhead()
        {
            Bounds b = _myCollider.bounds;
            Vector2 origin = new Vector2(dir > 0 ? b.max.x : b.min.x, b.center.y);
            return Physics2D.Raycast(origin, Vector2.right * dir, wallCheckDistance, groundLayer);
        }
        
        public bool IsCliffAhead()
        {
            Bounds b = _myCollider.bounds;
            float frontX = dir > 0 ? b.max.x + 0.05f : b.min.x - 0.05f;
            Vector2 origin = new Vector2(frontX, b.min.y + 0.05f);
            return !Physics2D.Raycast(origin, Vector2.down, cliffCheckDistance, groundLayer);
        }

        public void SetSelfMoveDirection(float directoin)
        {
            if (dir != directoin)
            {
                dir *= -1;
                ApplyRotation();
            }
        }
    }
}