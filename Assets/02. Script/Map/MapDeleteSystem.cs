using _02._Script.Player;
using UnityEngine;

public class MapDeleteSystem : MonoBehaviour
{
    [SerializeField] private MapDeleteSystemDirection _direction;
    [SerializeField] private float speed;
    [SerializeField] private SpriteRenderer _renderer;
    private Vector2 defaultPos;
    private Vector2 defaultScale;
    private MaterialPropertyBlock _mpb;

    private bool _isActive = false;

    private void Awake()
    {
        _mpb = new MaterialPropertyBlock();
    }

    private void Start()
    {
        defaultPos = transform.position;
        defaultScale = transform.localScale;
    }

    private void Update()
    {
        if (_isActive == false) return;
        float grow = speed * Time.deltaTime;

        Vector3 moveDir;
        Vector3 scaleAxis;

        switch (_direction)
        {
            case MapDeleteSystemDirection.RIGHT:
                {
                    moveDir = Vector2.right;
                    scaleAxis = Vector2.right;
                    break;
                }
            case MapDeleteSystemDirection.LEFT:
                {
                    moveDir = Vector2.left;
                    scaleAxis = Vector2.right;
                    break;
                }
            case MapDeleteSystemDirection.UP:
                {
                    moveDir = Vector2.up;
                    scaleAxis = Vector2.up;
                    break;
                }
            case MapDeleteSystemDirection.DOWN:
                {
                    moveDir = Vector2.down;
                    scaleAxis = Vector2.up;
                    break;
                }
            default:
                return;
        }

        transform.localScale += scaleAxis * grow;
        transform.position += moveDir * (grow * 0.5f);
    }

    private void LateUpdate()
    {
        Vector2 dir = _direction switch
        {
            MapDeleteSystemDirection.RIGHT => Vector2.right,
            MapDeleteSystemDirection.LEFT => Vector2.left,
            MapDeleteSystemDirection.UP => Vector2.up,
            _ => Vector2.down,
        };
        bool horizontal = _direction == MapDeleteSystemDirection.RIGHT || _direction == MapDeleteSystemDirection.LEFT;
        float length = horizontal ? _renderer.bounds.size.x : _renderer.bounds.size.y;

        _renderer.GetPropertyBlock(_mpb);
        _mpb.SetVector("_EdgeDir", dir);
        _mpb.SetFloat("_Length", length);
        _renderer.SetPropertyBlock(_mpb);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isActive == false) return;
        if (collision.gameObject.TryGetComponent<PlayerController>(out PlayerController player))
        {
            PlayerHitModule hitModule = player.GetModule<PlayerHitModule>();
            hitModule.Dead();
        }
    }

    public void DeleteStart()
    {
        transform.position = defaultPos;
        transform.localScale = defaultScale;
        _isActive = true;
    }

    public void DeleteStop()
    {
        _isActive = false;
        transform.position = defaultPos;
        transform.localScale = defaultScale;
    }
}

public enum MapDeleteSystemDirection
{
    RIGHT,
    LEFT,
    UP,
    DOWN
}