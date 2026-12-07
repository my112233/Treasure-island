using _02._Script.Player;
using UnityEngine;

public class JumpMushroom : MonoBehaviour
{
    [SerializeField] private float addJumpPower;
    [SerializeField] private bool _isPowerMushroom = false;
    private JumpMushroomChecker checker;

    private void Start()
    {
        checker = GetComponentInChildren<JumpMushroomChecker>();
        checker.OnCheckPlayer += CheckingPlayer;
        checker.StartCheck();
    }

    private void OnDisable()
    {
        checker.OnCheckPlayer -= CheckingPlayer;
        checker.StopCheck();
    }

    void CheckingPlayer(PlayerController player)
    {
        PlayerJumpModule jump = player.PlayerJump;
        jump.StartBounce();
        jump.ResetFall();
        IRunModule run = player.PlayerRunModule;
        if (_isPowerMushroom == false)
            run.NowEndRun();
        else
        {
            if (run.GetCurrentSpeed() < 10)
                run.SetCurrentSpeed(10);
        }
        PlayerInAirAction airAction = player.GetModule<PlayerInAirAction>();
        float TargetY = airAction.DownAttackStartYPos + addJumpPower;
        float h = TargetY - airAction.ReturnOwnerTransform().position.y;
        airAction.ChangeGravityScale(1);
        float g = Mathf.Abs(Physics2D.gravity.y) * airAction.Rigid.gravityScale;
        float v = Mathf.Sqrt(2f * g * h);
        airAction.Rigid.linearVelocityY = v;
        airAction.EndDownAttack();
        airAction.UpAir(_isPowerMushroom);
    }
}
