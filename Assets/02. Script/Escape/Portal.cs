using _02._Script.Player;
using GGMLib.EventChannelSystem;
using System;
using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO _uiChannel;
    [SerializeField] private ParticleSystem enterParticle;
    private bool isEscape = false;

    public event Action OnStageClear;

    private void Start()
    {
        StageManager.Instance.OnEscapeStart += StartEscape;
    }

    private void OnDisable()
    {
        StageManager.Instance.OnEscapeStart -= StartEscape;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerController player) && isEscape == true)
        {
            player.ChangeDontActionState(_02._Script.Player.State.DontActionType.CLEAR);
            OnStageClear?.Invoke();
            StageClearUIPlay evt = new StageClearUIPlay();
            enterParticle.Play();
            _uiChannel.RaiseEvent(evt);
        }
    }

    void StartEscape()
    {
        isEscape = true;
    }
}
