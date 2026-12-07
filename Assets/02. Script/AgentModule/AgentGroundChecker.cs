using System;
using _02._Script.AgentModule.ModuleSystem;
using Unity.VisualScripting;
using UnityEngine;

namespace _02._Script.AgentModule
{
    public interface IGroundChecker
    {
        public void StopCheck();
        bool IsGrounded { get; }
    }

    public class AgentGroundChecker : MonoBehaviour, IModule, IGroundChecker
    {
        [SerializeField] private float _groundCheckerRadius;
        [SerializeField] private Vector2 _groundChekcerSize;
        [SerializeField] private GroundCheckerShape shape = GroundCheckerShape.Circle;
        [SerializeField] private LayerMask _groundLayer;
        public bool IsGrounded { get; private set; }
        private bool isActive = true;
        private ModuleOwner _owner;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;            
        }

        private void FixedUpdate()
        {
            if (isActive == false) return;
            IsGrounded = GroundCheck();
        }

        private bool GroundCheck()
        {
            Collider2D collider;
            if (shape == GroundCheckerShape.Circle)
                collider = Physics2D.OverlapCircle(transform.position, _groundCheckerRadius, _groundLayer);
            else
                collider = Physics2D.OverlapBox(transform.position, _groundChekcerSize, 0, _groundLayer);
            return collider;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            if (shape == GroundCheckerShape.Circle)
                Gizmos.DrawWireSphere(transform.position, _groundCheckerRadius);
            else
                Gizmos.DrawWireCube(transform.position, _groundChekcerSize);
        }

        public void StopCheck()
        {
            isActive = false;
        }
    }

    enum GroundCheckerShape
    {
        Circle,
        Box
    }
}