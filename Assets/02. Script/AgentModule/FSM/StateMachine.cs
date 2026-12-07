using System;
using System.Collections.Generic;
using _02._Script.AgentModule.FSM.State;
using UnityEngine;

namespace _02._Script.AgentModule.FSM
{
    public class StateMachine
    {
        public PlayerState CurrentState { get; private set; }

        private Dictionary<int, PlayerState> _stateDict;

        public StateMachine(Agent agent, StateSO[] stateList)
        {
            _stateDict = new Dictionary<int, PlayerState>();
            foreach (StateSO stateData in stateList)
            {
                Type type = Type.GetType(stateData.className);
                Debug.Assert(type != null, $"타입을 찾는데 실패했습니다. : {stateData.className}");

                ActionAnim[] actionAnims = stateData.actionAnim;
                
                PlayerState agentState = (PlayerState)Activator.CreateInstance(type, agent, actionAnims);
                _stateDict.Add(stateData.assetIndex, agentState);
            }
        }

        public void ChangeState(int newStateIndex, float transitionDuration = 0.1f)
        {
            CurrentState?.Exit();
            PlayerState newState = _stateDict.GetValueOrDefault(newStateIndex);
            Debug.Assert(newState != null, $"찾고자하는 인덱스의 상태가 없습니다. : {newStateIndex}");
            
            CurrentState = newState;
            CurrentState.Enter(transitionDuration);
        }
        
        public void UpdateMachine() => CurrentState?.Update();
    }
}