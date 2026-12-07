using UnityEngine;

namespace _02._Script.AgentModule.FSM.State
{
    [CreateAssetMenu(fileName = "StateListSO", menuName = "StateSO/StateList", order = 0)]
    public class StateListSO : ScriptableObject
    {
        public StateSO[] states;
    }
}