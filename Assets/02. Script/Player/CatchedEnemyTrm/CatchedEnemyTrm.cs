using UnityEngine;
using _02._Script.AgentModule.ModuleSystem;
using System.Collections.Generic;

namespace CatchedEnemyTransform
{
    public interface ICatchedEnemyTrm
    {
        public void SetPosition(ChangeCatchedEnemyPos pos);
        public void CheckChange();
    }

    public class CatchedEnemyTrm : MonoBehaviour, IModule, ICatchedEnemyTrm
    {

        [SerializeField] private List<ChangeCatchedEnemyPosInformation> ChangePos;

        public void Initialize(ModuleOwner owner)
        {

        }

        public void SetPosition(ChangeCatchedEnemyPos pos)
        {
            transform.localPosition = ChangePos[(int)pos].changePos;
        }

        public void CheckChange()
        {
            if (transform.localPosition != (Vector3)ChangePos[0].changePos)
                transform.localPosition = ChangePos[0].changePos;
        }
    }

    [System.Serializable]
    public class ChangeCatchedEnemyPosInformation
    {
        public string name;
        public Vector2 changePos;
    }

    public enum ChangeCatchedEnemyPos
    {
        DEFAULT = 0,
        MACH2   = 1,
        THROW   = 2,
    }
}
