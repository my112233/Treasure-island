using UnityEngine;

namespace _02._Script.AgentModule.Render
{
    [CreateAssetMenu(fileName = "AnimParamSO", menuName = "Render", order = 0)]
    public class AnimParamSO : ScriptableObject
    {
        [field: SerializeField] public string ParamName { get; private set; }
        [field: SerializeField] public int ParamHash { get; private set; }

        private void OnValidate()
        {
            ParamHash = Animator.StringToHash(ParamName);
        }
    }
}