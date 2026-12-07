using System;
using _02._Script.AgentModule;
using UnityEngine;

namespace _02._Script.Player
{
    public class PlayerCameraCenter : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private float _speed;
        private AgentGroundChecker _groundChecker;

        private void Start()
        {
            _groundChecker = _player.GetModule<AgentGroundChecker>();
        }

        private void Update()
        {
            FollowPlayer();
        }

        void FollowPlayer()
        {
            float playerX = _player.transform.position.x;
            Vector2 trm = transform.position;
            trm.x = playerX;
            transform.position = trm;
        }
    }
}
