using UnityEngine;

public interface IAttackable
{
    public GameObject Target { get; }
    public bool IsAttacking { get; }
    public void ChangeAttackState();
    public void Attack();
    public void EndAttack();
}
