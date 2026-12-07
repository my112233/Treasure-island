using System.Collections;
using _02._Script.AgentModule.ModuleSystem;
using _02._Script.CoreSystem.Events;
using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using UnityEngine;

namespace _02._Script.AgentModule
{
    public interface IAfterimageModule
    {
        void StartAfterimage();
        void StopAfterimage();
    }

    public class AgentAfterimageModule : MonoBehaviour, IModule, IAfterimageModule
    {
        [SerializeField] private GameEventChannelSO createChannel;
        [SerializeField] private PoolItemSO afterimagePrefab;
        [SerializeField] private float afterimageSpawnCooltime;
        private ModuleOwner _owner;
        private SpriteRenderer _ownerVisual;
        private bool _isOn;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _ownerVisual = _owner.GetComponentInChildren<SpriteRenderer>();
        }

        public void StartAfterimage()
        {
            if (_isOn == true) return;
            StartCoroutine(AfterimageCoroutine());
            _isOn = true;
        }

        public void StopAfterimage()
        {
            StopAllCoroutines();
            _isOn = false;
        }

        IEnumerator AfterimageCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(afterimageSpawnCooltime);
                ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(
                    afterimagePrefab, _owner.transform.position, _owner.transform.rotation,
                    _ownerVisual);
                createChannel.RaiseEvent(evt);
            }
        }
    }
}
