using _02._Script.AgentModule.ModuleSystem;
using GGMLib.EventChannelSystem;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHitModule : MonoBehaviour, IModule
{
    [SerializeField] private GameEventChannelSO uiChannel;
    [SerializeField] private int maxHealth;
    [SerializeField] private GameEventChannelSO redFadeChannel;
    [SerializeField] private float InvincibilityTime;
    private int currentHealth;
    private ModuleOwner _owner;
    private PlayerJumpModule jumpModule;

    private bool isHitting;
    private bool isInvincibility;

    public event Action _onHit;
    public event Action _onDead;
    public bool IsHitting => isHitting;
    public bool IsInvincibility => isInvincibility;
    public bool IsTransform { get; set; }

    public void Initialize(ModuleOwner owner)
    {
        _owner = owner;
        jumpModule = _owner.GetModule<PlayerJumpModule>();
        currentHealth = maxHealth;
    }

    public void Hit()
    {
        currentHealth--;
        SFXManager.Instance.SFXPlay(SFXTypes.Hit);
        if (currentHealth <= 0)
        {
            Dead();
            return;
        }
        _onHit?.Invoke();
        RedFadeOn evt = UIEvent.OnRedFade.InitData(0.2f);
        redFadeChannel.RaiseEvent(evt);
        isHitting = true;
        isInvincibility = true;
        if (IsTransform == false)
            jumpModule.OnLandingGround += EndHIt;
        else
            EndHIt();
    }

    void EndHIt()
    {
        jumpModule.OnLandingGround -= EndHIt;
        isHitting = false;
        StartCoroutine(EnterInvincibilityTime());
    }

    public void Dead()
    {
        _onDead?.Invoke();
        GameOverUIPlay evt = new GameOverUIPlay();
        uiChannel.RaiseEvent(evt);
        isHitting = true;
    }

    IEnumerator EnterInvincibilityTime()
    {
        yield return new WaitForSeconds(InvincibilityTime);
        isInvincibility = false;
    }
}
