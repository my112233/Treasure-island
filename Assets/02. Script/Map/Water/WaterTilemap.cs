using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
public class WaterTilemap : MonoBehaviour
{
    [SerializeField] private float surfaceOffset = 0f;   // 수면을 타일 윗변보다 살짝 내리고 싶을 때
    [SerializeField] private Tilemap groundTilemap;       // 천장 판별용 (선택)

    private Tilemap _tilemap;
    private float _halfCell;

    private void Awake()
    {
        _tilemap = GetComponent<Tilemap>();
        _tilemap.CompressBounds();
        _halfCell = _tilemap.layoutGrid.cellSize.y * 0.5f;
    }

    public bool IsWater(Vector2 worldPos)
        => _tilemap.HasTile(_tilemap.WorldToCell(worldPos));

    /// <returns>false면 물 밖이거나, 수면 없이 천장까지 물이 차 있는 경우</returns>
    public bool TryGetSurfaceY(Vector2 worldPos, out float surfaceY)
    {
        surfaceY = 0f;
        Vector3Int cell = _tilemap.WorldToCell(worldPos);

        // 수면에 떠 있으면 몸 중심이 물 칸 바로 위에 있을 수 있으니 한 칸 아래까지 확인
        if (!_tilemap.HasTile(cell))
        {
            cell += Vector3Int.down;
            if (!_tilemap.HasTile(cell)) return false;
        }

        int top = _tilemap.cellBounds.yMax;
        while (cell.y < top && _tilemap.HasTile(cell + Vector3Int.up))
            cell += Vector3Int.up;

        // 물 꼭대기 바로 위가 땅이면 수면이 없음 (물에 잠긴 통로)
        if (groundTilemap != null)
        {
            Vector3 above = _tilemap.GetCellCenterWorld(cell + Vector3Int.up);
            if (groundTilemap.HasTile(groundTilemap.WorldToCell(above)))
                return false;
        }

        surfaceY = _tilemap.GetCellCenterWorld(cell).y + _halfCell - surfaceOffset;
        return true;
    }
}