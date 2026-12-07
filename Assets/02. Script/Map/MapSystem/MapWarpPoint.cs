using _02._Script.Player;
using System;
using UnityEngine;

public class MapWarpPoint : MonoBehaviour
{
    [SerializeField] private MapWarpPoint warpPos;
    public Collider2D boundingShape;
    public ParallaxOwner myMapParallax;
    public Transform myTrm;
    public Transform escapeLoot;
    public MapDeleteSystem mapDeleteSystem;

    public event Action<MapWarpPoint, GameObject> OnPlayerChecked;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<PlayerController>(out PlayerController player))
        {
            OnPlayerChecked?.Invoke(warpPos, player.gameObject);
        }

        if (collision.TryGetComponent<ITransformation>(out ITransformation transform))
        {
            OnPlayerChecked?.Invoke(warpPos, collision.gameObject);
        }
    }
}

