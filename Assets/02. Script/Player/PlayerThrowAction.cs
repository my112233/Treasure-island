using _02._Script.AgentModule.ModuleSystem;
using _02._Script.AgentModule.Render;
using _02._Script.Enemy;
using _02._Script.Player;
using System;
using System.Collections;
using UnityEngine;

public class PlayerThrowAction : MonoBehaviour, IModule
{
    [SerializeField] private GameObject cathEnemyPos;
    private ModuleOwner _owner;
    private Rigidbody2D _rigid;
    private IRenderer _renderer;
    private IGrabModule _grabModule;
    private SpriteRenderer currentEnemyRenderer;
    public event Action OnActionEnd;

    public void Initialize(ModuleOwner owner)
    {
        _owner = owner;
        _rigid = _owner.GetComponent<Rigidbody2D>();
        _renderer = _owner.GetModule<IRenderer>();
        _grabModule = _owner.GetModule<IGrabModule>();
    }

    public void ThrowAction(string enemyName)
    {
        switch (enemyName)
        {
            case "SpearCoco":
                {
                    SpearCocoThrowAction();
                    break;
                }
            case "Ron":
                {
                    RonThrowAction();
                    break;
                }
        }
    }

    void SpearCocoThrowAction()
    {
        currentEnemyRenderer = cathEnemyPos.GetComponentInChildren<SpriteRenderer>();
        currentEnemyRenderer.enabled = false;
        _renderer.PlayClipToString("SpearCocoThrowAction", 0.01f, 0);
        Vector2 dir = new Vector2(_owner.transform.right.x * 12, 2);
        _rigid.AddForce(dir, ForceMode2D.Impulse);
        StartCoroutine(WaitForSecond(1f));
    }

    void RonThrowAction()
    {
        currentEnemyRenderer = cathEnemyPos.GetComponentInChildren<SpriteRenderer>();
        currentEnemyRenderer.enabled = false;
        _renderer.PlayClipToString("RonThrowAction", 0.01f, 0);
        Vector2 dir = new Vector2(0, 10);
        _rigid.AddForce(dir, ForceMode2D.Impulse);
        StartCoroutine(WaitForSecond(1f));
    }

    IEnumerator WaitForSecond(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        currentEnemyRenderer.enabled = true;
        IKillable enemy = _grabModule.CatchedEnemy as IKillable;
        _grabModule.EndGrabing();
        enemy.ChangeDeath(new Vector2(-_owner.transform.right.x, 0.5f));
        OnActionEnd?.Invoke();
    }
}
