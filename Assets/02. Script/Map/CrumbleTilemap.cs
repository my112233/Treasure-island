using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap), typeof(TilemapCollider2D))]
public class CrumbleTilemap : MonoBehaviour
{
    [SerializeField] float crumbleTime = 0.5f;   // 밟은 뒤 사라지기까지
    [SerializeField] float respawnDelay = 2f;    // 사라진 뒤 재생성까지
    [SerializeField] float respawnAnimTime = 0.3f;
    [SerializeField] LayerMask playerLayer;
    [SerializeField] AnimationCurve respawnCurve = new AnimationCurve(
        new Keyframe(0f, 0f), new Keyframe(0.7f, 1.15f), new Keyframe(1f, 1f));

    Tilemap map;
    readonly HashSet<Vector3Int> busy = new HashSet<Vector3Int>();

    void Awake() => map = GetComponent<Tilemap>();

    void OnCollisionStay2D(Collision2D col)
    {
        if (((1 << col.gameObject.layer) & playerLayer) == 0) return;

        for (int i = 0; i < col.contactCount; i++)
        {
            ContactPoint2D contact = col.GetContact(i);

            // 위에서 밟은 경우만 (옆이나 아래에서 부딪힌 건 무시)
            if (contact.normal.y > -0.5f) continue;

            // 접점은 타일 경계선 위라서 살짝 안쪽으로 밀어서 셀을 찾음
            Vector3Int cell = map.WorldToCell(contact.point + contact.normal * 0.05f);

            if (map.HasTile(cell) && busy.Add(cell))
                StartCoroutine(Crumble(cell));
        }
    }

    IEnumerator Crumble(Vector3Int cell)
    {
        Color color = map.GetColor(cell);
        Matrix4x4 matrix = map.GetTransformMatrix(cell);
        Tile.ColliderType colliderType = map.GetColliderType(cell);

        // 이걸 안 하면 색/크기 변경이 무시됨
        map.SetTileFlags(cell, TileFlags.None);

        // 1. 점점 흐려짐
        for (float t = 0; t < crumbleTime; t += Time.deltaTime)
        {
            SetAlpha(cell, color, Mathf.Lerp(1f, 0.3f, t / crumbleTime));
            yield return null;
        }

        // 2. 사라짐
        SetAlpha(cell, color, 0f);
        map.SetColliderType(cell, Tile.ColliderType.None);
        yield return new WaitForSeconds(respawnDelay);

        // 플레이어가 그 자리에 있으면 끼지 않게 대기
        Vector3 center = map.GetCellCenterWorld(cell);
        Vector2 size = (Vector2)map.layoutGrid.cellSize * 0.9f;
        while (Physics2D.OverlapBox(center, size, 0f, playerLayer))
            yield return null;

        // 3. 재생성 애니메이션 (뿅 하고 커짐)
        for (float t = 0; t < respawnAnimTime; t += Time.deltaTime)
        {
            float p = t / respawnAnimTime;
            float s = respawnCurve.Evaluate(p);
            map.SetTransformMatrix(cell, matrix * Matrix4x4.Scale(new Vector3(s, s, 1f)));
            SetAlpha(cell, color, p);
            yield return null;
        }

        map.SetTransformMatrix(cell, matrix);
        map.SetColor(cell, color);

        // 애니메이션 도중 들어왔을 수도 있으니 한 번 더 확인
        while (Physics2D.OverlapBox(center, size, 0f, playerLayer))
            yield return null;

        map.SetColliderType(cell, colliderType);
        busy.Remove(cell);
    }

    void SetAlpha(Vector3Int cell, Color c, float a)
    {
        c.a *= a;
        map.SetColor(cell, c);
    }
}