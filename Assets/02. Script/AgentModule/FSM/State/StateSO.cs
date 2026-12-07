using _02._Script.AgentModule.Render;
using _02._Script.Player;
using UnityEngine;

namespace _02._Script.AgentModule.FSM.State
{
    [CreateAssetMenu(fileName = "StateSO", menuName = "StateSO/State", order = 0)]
    public class StateSO : ScriptableObject
    {
        public string stateName;
        public string className;
        public int assetIndex;
        public ActionAnim[] actionAnim;
    }

    [System.Serializable]
    public class ActionAnim
    {
        public ActiveEnumMove targetAction;
        public bool isGrabAnim;
        public AnimParamSO animParam;
    }
}