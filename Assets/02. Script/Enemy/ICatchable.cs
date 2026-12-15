using UnityEngine;

namespace _02._Script.Enemy
{
    public interface ICatchable
    {
        public bool IsCatched { get; }
        public bool IsThrowing { get; }
        public bool IsThrowAction { get; }
        public ThrowActionSO ThrowActionSO { get; }
        public void ChangeCatchState(Transform catchedEnemyTrm);
        public void ChangeThrowState();
        public void Catch();
        public void Throw();
    }
}