using _02._Script.AgentModule.Render;
using _02._Script.Player;
using _02._Script.Player.State;
using CatchedEnemyTransform;
using UnityEngine;

namespace _02._Script.AgentModule.FSM.State
{
    public abstract class PlayerState
    {
        protected readonly Agent _agent;
        protected readonly IRunModule _runModule;
        protected readonly IGrabModule _grabModule;
        protected readonly IRenderer _renderer;
        protected readonly ICatchedEnemyTrm _catchedEnemyTrm;
        protected readonly ActionAnim[] _actionAnims;
        protected int _stateClipHash;

        private static readonly int MoveCount =
            System.Enum.GetValues(typeof(ActiveEnumMove)).Length;

        private readonly int[,] _clipTable;

        protected static DontActionType dontActionType;

        public PlayerState(Agent agent, ActionAnim[] actionAnims)
        {
            _agent = agent;
            _actionAnims = actionAnims;
            _runModule = _agent.GetModule<IRunModule>();
            _grabModule = _agent.GetModule<IGrabModule>();
            _renderer = agent.GetModule<IRenderer>();
            _catchedEnemyTrm = agent.GetModule<ICatchedEnemyTrm>();

            _clipTable = BuildClipTable(actionAnims);
        }

        public virtual void Enter(float transitionDuration, int layerIndex = 0)
        {
            _stateClipHash = GetClipHash();
            _catchedEnemyTrm.CheckChange();
            _renderer.PlayClip(_stateClipHash, 0f, transitionDuration, layerIndex);
        }

        public virtual void Update() {}
        public virtual void Exit() {}

        private int GetClipHash()
        {
            int grab = (_grabModule != null && _grabModule.IsCatched) ? 1 : 0;
            int move = _runModule != null ? (int)_runModule.CurrentMove : 0;
            return _clipTable[grab, move];
        }

        private static int[,] BuildClipTable(ActionAnim[] anims)
        {
            var table = new int[2, MoveCount];
            int lastResort = anims[0].animParam.ParamHash;

            for (int g = 0; g < 2; g++)
            {
                bool isGrab = g == 1;

                int defaultHash = FindHash(anims, ActiveEnumMove.DEFAULT, isGrab) ?? lastResort;

                for (int m = 0; m < MoveCount; m++)
                {
                    table[g, m] = FindHash(anims, (ActiveEnumMove)m, isGrab) ?? defaultHash;
                }
            }

            return table;
        }

        protected static int? FindHash(ActionAnim[] anims, ActiveEnumMove move, bool isGrab)
        {
            foreach (var anim in anims)
            {
                if (anim.targetAction == move && anim.isGrabAnim == isGrab)
                    return anim.animParam.ParamHash;
            }
            return null;
        }

        public static void ChangeDontActionType(DontActionType type)
        {
            dontActionType = type;
        }
    }
}