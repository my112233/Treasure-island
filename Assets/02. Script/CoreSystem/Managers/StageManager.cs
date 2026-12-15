using _02._Script.Player;
using GGMLib.EventChannelSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    [SerializeField] public WaterTilemap water;
    [field: SerializeField] public int StageId { get; private set; }
    [SerializeField] private GameEventChannelSO uiChannel;
    [Header("Transform")]
    [SerializeField] private StageTransform[] transformations;
    [SerializeField] private GameEventChannelSO transformEvent;

    [field:SerializeField] public float EscapeTime { get; private set; }

    private Dictionary<TransformType, GameObject> transformDict = 
        new Dictionary<TransformType, GameObject>();
    private Dictionary<TransformType, GameObject> instanceDict =
    new Dictionary<TransformType, GameObject>();
    private GameObject _currentTransform;
    private bool _isEscape = false;
    private bool _isTimeUp = false;

    private Transform _player;
    public static StageManager Instance { get; private set; }

    public event Action OnEscapeStart;
    public event Action OnEndTransform;
    public event Action OnTimeUp;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        transformEvent.AddListener<PlayerTransform>(HandlePlayerTransform);
    }

    private void Start()
    {
        foreach (var item in transformations)
        {
            if (!transformDict.ContainsKey(item.type))
            {
                transformDict.Add(item.type, item.prefab);
            }
        }
        _player = GameManager.Instance.PlayerTrm;
    }

    private void Update()
    {
        if (_isEscape == false || _isTimeUp == true) return;
        EscapeTime -= Time.deltaTime;
        if (EscapeTime <= 0 && _isTimeUp == false)
        {
            _isTimeUp = true;
            OnTimeUp?.Invoke();
        }
    }

    private void OnDisable()
    {
        transformEvent.RemoveListener<PlayerTransform>(HandlePlayerTransform);
    }

    public void EscapeStart()
    {
        _isEscape = true;
        OnEscapeStart?.Invoke();
    }

    void HandlePlayerTransform(PlayerTransform evt)
    {
        if (!transformDict.ContainsKey(evt.TransformationType)) return;

        if (!instanceDict.TryGetValue(evt.TransformationType, out GameObject obj))
        {
            obj = Instantiate(transformDict[evt.TransformationType]);
            instanceDict.Add(evt.TransformationType, obj);
        }
        else
        {
            obj.SetActive(true);
        }

        _player.SetParent(obj.transform);
        _player.localPosition = Vector2.zero;
        obj.transform.position = evt.Position;
        _currentTransform = obj;
    }

    public void EndTransform()
    {
        _player.GetComponent<PlayerController>().EndTransform();
        _currentTransform.SetActive(false);
        _currentTransform = null;
        OnEndTransform?.Invoke();
    }
}

[Serializable]
public class StageTransform
{
    public GameObject prefab;
    public TransformType type;
}

public enum TransformType
{
    GHOST,
    FIRE
}