using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapSnapshot : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;

    private readonly List<Vector3Int> _cells = new();
    private readonly List<TileBase> _tiles = new();

    void Awake()
    {
        if (!tilemap) tilemap = GetComponent<Tilemap>();
        Capture(); // 게임 시작 시점 스냅샷
    }

    [ContextMenu("Capture")]
    public void Capture()
    {
        _cells.Clear();
        _tiles.Clear();

        tilemap.CompressBounds();              // 타일이 있는 범위로 bounds 축소
        var b = tilemap.cellBounds;

        for (int y = b.yMin; y < b.yMax; y++)
            for (int x = b.xMin; x < b.xMax; x++)
            {
                var pos = new Vector3Int(x, y, 0);
                var t = tilemap.GetTile(pos);
                if (t == null) continue;

                _cells.Add(pos);
                _tiles.Add(t);
            }
    }

    [ContextMenu("Restore")]
    public void Restore()
    {
        tilemap.ClearAllTiles();

        for (int i = 0; i < _cells.Count; i++)
            tilemap.SetTile(_cells[i], _tiles[i]);

        tilemap.RefreshAllTiles(); // 콜라이더 업데이트에도 도움
    }
}
