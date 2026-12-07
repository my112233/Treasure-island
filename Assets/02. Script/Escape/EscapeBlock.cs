using UnityEngine;
using UnityEngine.Tilemaps;

public class EscapeBlock : MonoBehaviour
{
    [Header("Lock")]
    [SerializeField] private bool isLock;
    [Header("Sprite")]
    [SerializeField] private TileBase lockTile;
    [SerializeField] private TileBase unLockTile;

    private Tilemap _tileMap;

    private void Awake()
    {
        _tileMap = GetComponent<Tilemap>();
    }

    private void Start()
    {
        StageManager.Instance.OnEscapeStart += OnOff;
        SetLock();
    }

    private void OnDisable()
    {
        StageManager.Instance.OnEscapeStart -= OnOff;
    }

    void OnOff()
    {
        isLock = !isLock;
        SetLock();
    }

    void SetLock()
    {
        if (isLock == true)
        {
            _tileMap.SwapTile(unLockTile, lockTile);
        }
        else
        {
            _tileMap.SwapTile(lockTile, unLockTile);
        }
    }
}
