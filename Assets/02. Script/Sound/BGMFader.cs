using _02._Script.Player;
using GGMLib.EventChannelSystem;
using UnityEngine;

public class BGMFader : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO bgmChannel;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<PlayerController>(out PlayerController player))
        {
            BGMFadeout evt = new BGMFadeout();
            bgmChannel.RaiseEvent(evt);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<PlayerController>(out PlayerController player))
        {
            BGMFadeIn evt = new BGMFadeIn();
            bgmChannel.RaiseEvent(evt);
        }
    }
}
