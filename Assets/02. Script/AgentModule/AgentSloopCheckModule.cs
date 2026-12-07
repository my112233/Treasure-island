using System;
using _02._Script.AgentModule.ModuleSystem;
using UnityEngine;

namespace _02._Script.AgentModule
{
    public class AgentSloopCheckModule : MonoBehaviour, IModule
    {
        [SerializeField] private float distance;
        [SerializeField] private LayerMask groundLayer;
        private ModuleOwner _owner;
        private Vector2 _colliderSize;
        private Vector2 _sloopNormalPrep;
        private float _sloopDownAngle;
        private float _sloopDownAngleOld;
        public bool IsSlooped { get; private set; }
        private bool _isOldSlooped;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _colliderSize = _owner.GetComponent<CapsuleCollider2D>().size;
        }

        void CheckSloopedHorizontal(Vector2 checkPos)
        {
            
        }
    }
}