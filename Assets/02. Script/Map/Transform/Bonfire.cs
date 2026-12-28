using _02._Script.Player;
using GGMLib.EventChannelSystem;
using UnityEngine;

public class Bonfire : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO transformChannel;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerController player))
        {
            player.Transformations();
            PlayerTransform evt = TransformEvent.OnTransformation.
                InitData(player.transform.position, TransformType.FIRE);
            transformChannel.RaiseEvent(evt);
        }
    }
}
