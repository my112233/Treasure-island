using _02._Script.CameraSystem;
using _02._Script.Player;
using DG.Tweening;
using GGMLib.EventChannelSystem;
using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class MapSystem : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cinamachineCamera;
    [SerializeField] private List<MapWarpPoint> _warpPointList;
    [SerializeField] private CanvasGroup fadeIn;
    [SerializeField] private GameEventChannelSO _mapChannel;
    [SerializeField] private PlayerCameraRig _cameraPos;

    private const float SnapTime = 0.1f;
    private const float BlackHoldTime = 0.15f;

    private MapWarpPoint prevMap;
    private MapWarpPoint currentMap;
    private GameObject _player;
    private CinemachineConfiner2D confiner2D;

    public event Action<Transform> OnMapChanged;

    private bool _isTimeUp = false;
    private void Awake()
    {
        confiner2D = cinamachineCamera.GetComponent<CinemachineConfiner2D>();
    }

    private void Start()
    {
        foreach (var item in _warpPointList)
        {
            item.OnPlayerChecked += WarpStart;
        }
        currentMap = _warpPointList[0];
        StageManager.Instance.OnTimeUp += TimeUp;
    }

    private void OnDestroy()
    {
        foreach (var item in _warpPointList)
        {
            if (item == null) continue;
            item.OnPlayerChecked -= WarpStart;
        }
        if (StageManager.Instance != null)
            StageManager.Instance.OnTimeUp -= TimeUp;
    }

    void WarpStart(MapWarpPoint warpPos, GameObject player)
    {
        prevMap = currentMap;
        currentMap = warpPos;
        _player = player;
        MapChangeStart evt = new MapChangeStart();
        _mapChannel.RaiseEvent(evt);
        Sequence sequence = DOTween.Sequence();
        sequence.Append(fadeIn.DOFade(1f, 0.3f));
        sequence.AppendCallback(Warp);
        sequence.AppendInterval(BlackHoldTime);
        sequence.Append(fadeIn.DOFade(0f, 0.3f));
    }

    void Warp()
    {
        Vector3 warpPosition = currentMap.myTrm.position;

        _player.transform.position = warpPosition;
        if (_player.TryGetComponent(out Rigidbody2D rigid))
            rigid.position = warpPosition;
        GameManager.Instance.PopoTrm.position = warpPosition;

        confiner2D.BoundingShape2D = currentMap.boundingShape;
        confiner2D.InvalidateBoundingShapeCache();

        _cameraPos.SnapToPlayer(SnapTime);

        prevMap.myMapParallax.SetParallaxesScoroll(false);
        currentMap.myMapParallax.SetParallaxesScoroll(true);

        if (_isTimeUp == true)
        {
            prevMap.mapDeleteSystem.DeleteStop();
            currentMap.mapDeleteSystem.DeleteStart();
        }

        OnMapChanged?.Invoke(currentMap.escapeLoot);
        MapChangeEnd evt = new MapChangeEnd();
        _mapChannel.RaiseEvent(evt);
    }

    void TimeUp()
    {
        _isTimeUp = true;
        currentMap.mapDeleteSystem.DeleteStart();
    }
}