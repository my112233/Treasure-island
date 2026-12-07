using _02._Script.AgentModule.Render;
using _02._Script.Player;
using CatchedEnemyTransform;
using UnityEngine;

public class PlayerRunListener : MonoBehaviour
{
    [SerializeField] private PlayerController _player;
    [SerializeField] private PlayerRunModule _runModule;
    [SerializeField] private CatchedEnemyTrm catchedEnemyTrm;
    [Header("Animation")]
    [SerializeField] private string applyFrictionAnimClipName;
    [SerializeField] private string catchApplyFrictionAnimClipName;
    [SerializeField] private string turnAnimClipName;
    [SerializeField] private string catchTurnAnimClipName;
    [SerializeField] private string runAnimClipName;
    [SerializeField] private string catchRunAnimClipName;
    private IGrabModule _grabModule;
    private IRenderer _renderer;

    private void Start()
    {
        _grabModule = _player.GrabModule;
        _renderer = _player.AgentRenderer;
        _runModule.OnApplyFriction += ApplyFriction;
        _runModule.OnTurn += Turn;
        _runModule.OnFinishTurn += FinishTurn;
        _runModule.OnEnterMach2 += EnterMach2;

        catchedEnemyTrm.SetPosition(ChangeCatchedEnemyPos.DEFAULT);
    }

    private void OnDestroy()
    {
        _runModule.OnApplyFriction -= ApplyFriction;
        _runModule.OnTurn -= Turn;
        _runModule.OnFinishTurn -= FinishTurn;
        _runModule.OnEnterMach2 -= EnterMach2;
    }

    void Turn()
    {
        if (_grabModule.IsCatched == false)
            _renderer.PlayClipToString(turnAnimClipName, 0, 0.01f, 0);
        else
            _renderer.PlayClipToString(catchTurnAnimClipName, 0, 0.01f, 0);

        catchedEnemyTrm.SetPosition(ChangeCatchedEnemyPos.DEFAULT);
    }

    void ApplyFriction()
    {
        if (_grabModule.IsCatched == false)
            _renderer.PlayClipToString(applyFrictionAnimClipName, 0, 0.01f, 0);
        else
            _renderer.PlayClipToString(catchApplyFrictionAnimClipName, 0, 0.01f, 0);

        catchedEnemyTrm.SetPosition(ChangeCatchedEnemyPos.DEFAULT);
    }

    void FinishTurn()
    {
        if (_grabModule.IsCatched == false)
            _renderer.PlayClipToString(runAnimClipName, 0, 0.01f, 0);
        else
            _renderer.PlayClipToString(catchRunAnimClipName, 0, 0.01f, 0);
    }

    void EnterMach2()
    {
        catchedEnemyTrm.SetPosition(ChangeCatchedEnemyPos.MACH2);
    }
}
