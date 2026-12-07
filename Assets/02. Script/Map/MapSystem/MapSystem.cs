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
            if (item == null) return;
            item.OnPlayerChecked -= WarpStart;
        }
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
        sequence.Append(fadeIn.DOFade(0f, 0.3f));
    }

    void Warp()
    {
        confiner2D.BoundingShape2D = currentMap.boundingShape;
        _player.gameObject.transform.position = currentMap.myTrm.position;
        GameManager.Instance.PopoTrm.position = currentMap.myTrm.position;

        prevMap.myMapParallax.SetParallaxesScoroll(false);
        currentMap.myMapParallax.SetParallaxesScoroll(true);

        if (_isTimeUp == true)
        {
            prevMap.mapDeleteSystem.DeleteStop();
            currentMap.mapDeleteSystem.DeleteStart();
        }

        confiner2D.InvalidateBoundingShapeCache();
        cinamachineCamera.PreviousStateIsValid = false;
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
