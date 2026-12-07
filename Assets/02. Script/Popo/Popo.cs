using _02._Script.AgentModule;
using _02._Script.AgentModule.ModuleSystem;
using _02._Script.AgentModule.Render;
using UnityEngine;

public class Popo : ModuleOwner
{
    [SerializeField] private Transform arrow;
    [SerializeField] private MapSystem mapSystem;
    private IRenderer _renderer;
    private AgentTrigger _trigger;
    private float angle;
    private Transform target;

    private bool _isEscape = false;

    protected override void InitializeComponents()
    {
        base.InitializeComponents();
        _renderer = GetModule<IRenderer>();
        _trigger = GetModule<AgentTrigger>();
        _trigger.OnAction += SetArrow;
    }

    private void Start()
    {
        arrow.gameObject.SetActive(false);
        mapSystem.OnMapChanged += ChangedMap;
        StageManager.Instance.OnEscapeStart += EscapeAnim;
    }

    private void Update()
    {
        if (_isEscape == false) return;

        Vector2 direction = target.position - arrow.position;
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        arrow.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnDisable()
    {
        StageManager.Instance.OnEscapeStart -= EscapeAnim;
        _trigger.OnAction -= SetArrow;
        mapSystem.OnMapChanged -= ChangedMap;
    }

    void EscapeAnim()
    {
        _isEscape = true;
        _renderer.PlayClipToString("Escape", 0.01f, 0);
    }

    void SetArrow()
    {
        arrow.gameObject.SetActive(true);
    }

    void ChangedMap(Transform escapeLoot)
    {
        target = escapeLoot;
    }
}
