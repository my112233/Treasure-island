using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
public class WaterTilemap : MonoBehaviour
{
    [SerializeField] private float surfaceOffset = 0f;
    [SerializeField] private Tilemap groundTilemap;
    private static readonly Vector3Int[] Dirs =
    { Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right };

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

    public bool TryGetSurfaceY(Vector2 worldPos, out float surfaceY)
    {
        surfaceY = 0f;
        Vector3Int cell = _tilemap.WorldToCell(worldPos);

        if (!_tilemap.HasTile(cell))
        {
            cell += Vector3Int.down;
            if (!_tilemap.HasTile(cell)) return false;
        }

        int top = _tilemap.cellBounds.yMax;
        while (cell.y < top && _tilemap.HasTile(cell + Vector3Int.up))
            cell += Vector3Int.up;

        if (groundTilemap != null)
        {
            Vector3 above = _tilemap.GetCellCenterWorld(cell + Vector3Int.up);
            if (groundTilemap.HasTile(groundTilemap.WorldToCell(above)))
                return false;
        }

        surfaceY = _tilemap.GetCellCenterWorld(cell).y + _halfCell - surfaceOffset;
        return true;
    }

    public bool TryGetWaterCellInBounds(Bounds bounds, out Vector3Int cell)
    {
        Vector3Int min = _tilemap.WorldToCell(bounds.min);
        Vector3Int max = _tilemap.WorldToCell(bounds.max);

        for (int x = min.x; x <= max.x; x++)
            for (int y = min.y; y <= max.y; y++)
            {
                cell = new Vector3Int(x, y, 0);
                if (_tilemap.HasTile(cell)) return true;
            }

        cell = default;
        return false;
    }

    public int RemoveConnectedWater(Vector3Int start, int maxCount = 10000)
    {
        if (!_tilemap.HasTile(start)) return 0;

        var visited = new HashSet<Vector3Int> { start };
        var queue = new Queue<Vector3Int>();
        var cells = new List<Vector3Int>();
        queue.Enqueue(start);

        while (queue.Count > 0 && cells.Count < maxCount)
        {
            Vector3Int c = queue.Dequeue();
            cells.Add(c);

            foreach (var d in Dirs)
            {
                Vector3Int next = c + d;
                if (visited.Add(next) && _tilemap.HasTile(next))
                    queue.Enqueue(next);
            }
        }

        _tilemap.SetTiles(cells.ToArray(), new TileBase[cells.Count]);
        return cells.Count;
    }
}