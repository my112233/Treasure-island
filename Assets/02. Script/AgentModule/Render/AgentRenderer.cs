using _02._Script.AgentModule.ModuleSystem;
using UnityEngine;

namespace _02._Script.AgentModule.Render
{
    public interface IRenderer
    {
        Animator Animator { get; }
        void PlayClip(int clipHash, float normalizedTime, float crossFadeDuration, int layerIndex = 0);
        public void ShortPlayClip(int clipHash, float normalizedTime, float crossFadeDuration, int layerIndex = 0);
        public void PlayPrevClip(float normalizedTime, float crossFadeDuration, int layerIndex = 0);
        public void PlayClipToString(string clipName, float normalizedTime, float crossFadeDuration, int layerIndex = 0);
    }

    public class AgentRenderer : MonoBehaviour, IModule, IRenderer
    {
        public Animator Animator { get; private set; }
        protected ModuleOwner _owner;

        private int prevClipHash;
        
        public virtual void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            Animator = GetComponent<Animator>();
        }

        public void PlayClip(int clipHash, float normalizedTime, float crossFadeDuration, int layerIndex = 0)
        {
            prevClipHash = clipHash;
            Animator.CrossFadeInFixedTime(clipHash, crossFadeDuration, layerIndex, normalizedTime);
        }

        public void ShortPlayClip(int clipHash, float normalizedTime, float crossFadeDuration, int layerIndex = 0)
        {
            Animator.CrossFadeInFixedTime(clipHash, crossFadeDuration, layerIndex, normalizedTime);
        }

        public void PlayPrevClip(float normalizedTime, float crossFadeDuration, int layerIndex = 0)
        {
            Animator.CrossFadeInFixedTime(prevClipHash, crossFadeDuration, layerIndex, normalizedTime);
        }

        public void PlayClipToString(string clipName, float normalizedTime, float crossFadeDuration, int layerIndex = 0)
        {
            int clipHash = Animator.StringToHash(clipName);
            Animator.CrossFadeInFixedTime(clipHash, crossFadeDuration, layerIndex, normalizedTime);
        }
    }
}