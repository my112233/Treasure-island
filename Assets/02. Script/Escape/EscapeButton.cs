using _02._Script.Player;
using GGMLib.EventChannelSystem;
using UnityEngine;

public class EscapeButton : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO _bgmChannel;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerController player))
        {
            StageManager.Instance.EscapeStart();
            StartEscapeBGM evt = new StartEscapeBGM();
            _bgmChannel.RaiseEvent(evt);
            gameObject.SetActive(false);
        }
    }
}
