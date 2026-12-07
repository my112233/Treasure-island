using System;
using UnityEngine;

namespace _02._Script.Enemy
{
    public interface IKillable
    {
        public bool IsDead { get; }

        public event Action OnDead;

        public void ChangeDeath(Vector2 dir);

        public void Respawn(Transform spawnTrm);

        public void Death();
    }
}