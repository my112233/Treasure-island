using Unity.Behavior;

namespace _02._Script.Enemy
{
    [BlackboardEnum]
    public enum EnemyState
    {
        Idle   = 0, 
        Move   = 1, 
        Attack = 2, 
        Skill1 = 3, 
        Skill2 = 4, 
        Hit    = 5,
        Stun   = 6,
        Caught = 7, 
        Thrown = 8,
        Death  = 9
    }
}