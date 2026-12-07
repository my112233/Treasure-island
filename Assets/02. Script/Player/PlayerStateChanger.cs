using _02._Script.AgentModule.FSM.State;
using _02._Script.Player;
using _02._Script.Player.State;
using UnityEngine;
using GGMLib.EventChannelSystem;

public class PlayerStateChanger : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private GameObject visual;
    [Header("Channel")]
    [SerializeField] private GameEventChannelSO _uiChannel;
    [SerializeField] private GameEventChannelSO _mapChannel;

    private PlayerController _player;

    private bool _isTransformation = false;

    private void Awake()
    {
        _player = GetComponent<PlayerController>();
    }

    private void Start()
    {
        _player.HitModule._onHit += ChangeHit;
        _player.HitModule._onDead += ChangeDead;
        _uiChannel.AddListener<StageStartLogoEnd>(EndStartLogo);

        _mapChannel.AddListener<MapChangeStart>(MapChange);
        //_mapChannel.AddListener<MapChangeEnd>(MapChangeEnd);
    }

    private void OnDestroy()
    {
        _player.HitModule._onDead -= ChangeDead;
        _player.HitModule._onHit -= ChangeHit;
        _uiChannel.RemoveListener<StageStartLogoEnd>(EndStartLogo);

        _mapChannel.AddListener<MapChangeStart>(MapChange);
        //_mapChannel.AddListener<MapChangeEnd>(MapChangeEnd);
    }

    void ChangeDead()
    {
        visual.SetActive(true);
        PlayerState.ChangeDontActionType(DontActionType.DEAD);
        _player.Collider.enabled = false;
        _player.GroundChecker.StopCheck();
        _player.ChangeState(PlayerStates.DONTACTOIN, 0.1f);
    }

    void ChangeHit()
    {
        if (_isTransformation == true) return;
        _player.ChangeDontActionState(DontActionType.HIT);
    }

    void EndStartLogo(StageStartLogoEnd evt)
    {
        _player.ChangeState(PlayerStates.IDLE, 0.1f);
    }

    void MapChange(MapChangeStart evt)
    {
        //if (_isTransformation == true) return;
        //_player.ChangeDontActionState(DontActionType.STOP);
        _player.GrabModule.StopGrabing();
    }

    void MapChangeEnd(MapChangeEnd evt)
    {
        //if (_isTransformation == true) return;
        //_player.ChangeState(PlayerStates.IDLE, 0.1f);
    }

    public void Transformations()
    {
        _isTransformation = true;
        visual.SetActive(false);
        _player.HitModule.IsTransform = true;
        PlayerState.ChangeDontActionType(DontActionType.TRANSFORMATIONS);
        _player.Rigid.linearVelocity = Vector2.zero;
        _player.Rigid.angularVelocity = 0f;
        _player.Rigid.bodyType = RigidbodyType2D.Kinematic;
        _player.Collider.enabled = false;
        _player.ChangeState(PlayerStates.DONTACTOIN, 0.1f);
    }

    public void EndTransform()
    {
        _isTransformation = false;
        visual.SetActive(true);
        _player.HitModule.IsTransform = false;
        _player.Rigid.bodyType = RigidbodyType2D.Dynamic;
        _player.Rigid.linearVelocity = Vector2.zero;
        _player.Collider.enabled = true;
    }
}
