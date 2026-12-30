using _02._Script.Player;
using UnityEngine;

public class MapThrow : MonoBehaviour
{
    [Header("Option")]
    [SerializeField] private float _angle = 0;
    [SerializeField] private float _throwPower;
    [SerializeField] private float _throwDistance;
    [SerializeField] private bool _isPowerful = false;
    [Header("Getter")]
    [SerializeField] private GameObject _arrowPos;
    [SerializeField] private SpriteRenderer _arrowRenderer;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<PlayerController>(out PlayerController player))
        {
            float rad = _angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            player.ChangeDontActionState(_02._Script.Player.State.DontActionType.THROW);
            player.transform.position = transform.position;
            PlayerLaunchModule launchModule = player.GetModule<PlayerLaunchModule>();
            launchModule.Launch(dir, _throwPower, _throwDistance);
        }
    }

    private void OnValidate()
    {
        _arrowPos.transform.rotation = Quaternion.Euler(0, 0, _angle);
        _arrowRenderer.color = _isPowerful == false ? new Color(0, 255, 255) : new Color(255, 0, 0);
    }
}
