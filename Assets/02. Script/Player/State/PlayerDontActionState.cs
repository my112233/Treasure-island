using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using _02._Script.Enemy;
using UnityEngine;

namespace _02._Script.Player.State
{
    public class PlayerDontActionState : AbstractPlayerAgentState
    {
        private bool _isStop = false;

        public PlayerDontActionState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _isStop = false;
            _runModule.MoveLock(true);
            switch (dontActionType)
            {
                case DontActionType.HIT:
                        HitEnter(); break;
                case DontActionType.TRANSFORMATIONS:
                        TransformationsEnter(); break;
                case DontActionType.DEAD:
                        DeadEnter(); break;
                case DontActionType.COLLISIONWALL:
                        CollisionWallEnter(); break;
                case DontActionType.CLEAR:
                        ClearEnter(); break;
                case DontActionType.STOP:
                        StopEnter(); break;
                case DontActionType.THROW:
                        ThrowEnter(); break;

            }
        }

        public override void Exit()
        {
            _playerJump.OnLandingGround -= HandleLandingGround;
            StageManager.Instance.OnEndTransform -= HandleEndTransform;
            _playerJump.OnLandingGround -= HandleLandingGroundToIdle;
            _playerJump.OnLandingGround -= HandleLandingThrow;
            if (_isStop == true)
                _runModule.MoveLock(false);
            base.Exit();
        }

        void HitEnter()
        {
            _playerJump.SetAirGravityScale();
            _playerJump.UseDefaultGravity();
            _runModule.BackJump("Hit", true);
            if (_grabModule.IsCatched == true)
                KillGrabEnemy();
            _playerJump.OnLandingGround += HandleLandingGround;
        }

        void TransformationsEnter()
        {
            _runModule.NowEndRun();
            _playerJump.UseDefaultGravity();
            if (_grabModule.IsCatched == true)
                KillGrabEnemy();
            StageManager.Instance.OnEndTransform += HandleEndTransform;
        }

        void DeadEnter()
        {
            GameObject parent = _player.transform.parent.gameObject;
            _player.transform.SetParent(null);
            parent.SetActive(false);
            _playerJump.SetAirGravityScale();
            _playerJump.UseDefaultGravity();
            _runModule.BackJump("Dead", true, 5f, 5f);
        }

        void CollisionWallEnter()
        {
            _runModule.BackJump("Hit", true);
            _playerJump.UseDefaultGravity();
            if (_grabModule.IsCatched == true)
                KillGrabEnemy();
            _playerJump.OnLandingGround += HandleLandingGroundToIdle;
        }

        void ThrowEnter()
        {
            _playerJump.SetAirGravityScale();
            _launchModule.OnLaunchEnd += HandleLandingThrow;
            _isStop = true;
        }

        void ClearEnter()
        {
            _runModule.MoveLock(true);
            _runModule.NowEndRun();
        }

        void StopEnter()
        {
            _isStop = true;
            _runModule.MoveLock(true);
        }

        void HandleLandingGround()
        {
            ChangeMove();
        }

        void HandleLandingGroundToIdle()
        {
            if (_groundChecker.IsGrounded == true)
                _player.ChangeState(PlayerStates.IDLE, 0.1f);
            else
            {
                _player.ChangeState(PlayerStates.FALL, 0.1f);
            }
        }

        void HandleLandingThrow()
        {
            ChangeMove();
        }

        void HandleEndTransform()
        {
            _player.transform.localPosition = Vector2.zero;
            _player.transform.SetParent(null);
            _player.ChangeState(PlayerStates.IDLE, 0.1f);
            _runModule.MoveLock(false);
        }

        void KillGrabEnemy()
        {
            IKillable enemy = _grabModule.CatchedEnemy as IKillable;
            _grabModule.EndGrabing();
            enemy.ChangeDeath(new Vector2(-_player.transform.right.x, 0.5f));
        }
    }

    public enum DontActionType
    {
        COLLISIONWALL,
        HIT,
        DEAD,
        TRANSFORMATIONS,
        CLEAR,
        STOP,
        THROW
    }
}
