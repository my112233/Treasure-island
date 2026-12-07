using System;
using _02._Script.AgentModule.ModuleSystem;
using UnityEngine;

namespace _02._Script.AgentModule
{
    public class AgentTrigger : MonoBehaviour, IModule
    {
        public event Action OnAnimationEnd;
        public event Action OnThrowEnemy;
        public event Action OnAction;
        
        public void Initialize(ModuleOwner owner)
        {
            
        }
        
        private void AnimationEndTrigger() => OnAnimationEnd?.Invoke();
        private void ThrowEnemyTrigger() => OnThrowEnemy?.Invoke();
        private void ActionTrigger() => OnAction?.Invoke();
    }
}