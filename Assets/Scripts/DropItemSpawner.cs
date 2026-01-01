using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DropItemSpawner : MonoBehaviour
{
    public Tilemap tilemap;
    public Transform pacman;
    readonly List<Vector3Int> occupiedCells = new();

    public List<GameObject> items = new List<GameObject>();

    const float FIRST_WAIT_TIME = 10;
    const float ROUTINE_WAIT_TIME = 20;
    bool    isRunSpawner = false;
    bool    isFirstWaiting = true;
    float   curFirstWaitTime = FIRST_WAIT_TIME;
    float   curRoutimeWaitTime = ROUTINE_WAIT_TIME;

    private void Awake()
    {
        RebuildCache();
    }
    public void RunSpawner()
    {
        isRunSpawner=true;
    }
    public void StopSpawner()
    {
        isRunSpawner=false;
    }

    public void ResetSpawner()
    {
        DroppedUseItem[] droppedUseItems = FindObjectsOfType<DroppedUseItem>();
        for (int i = droppedUseItems.Length - 1; i >= droppedUseItems.Length; i--)
            Destroy(droppedUseItems[i].gameObject);
        isRunSpawner = false;
        isFirstWaiting = true;
        curFirstWaitTime = FIRST_WAIT_TIME;
        curRoutimeWaitTime = ROUTINE_WAIT_TIME;
    }
    private void Update()
    {
        if (isRunSpawner == false) return;
        if (isFirstWaiting == true)
        {
            curFirstWaitTime -= Time.deltaTime;
            if(curFirstWaitTime < 0)
            {
                isFirstWaiting = false;
                SpawnItem();
                return;
            }
        }
        curRoutimeWaitTime -= Time.deltaTime;
        if (curRoutimeWaitTime < 0)
        {
            curRoutimeWaitTime = ROUTINE_WAIT_TIME;
            SpawnItem();
        }
    }
    public void SpawnItem()
    {
        if (items.Count == 0) return;
        Vector3 spawnPos = GetSpawnPos();
        Instantiate(items[Random.Range(0, items.Count)], spawnPos, Quaternion.identity);
    }

    private Vector3 GetSpawnPos()
    {
        Vector3Int cellPos;

        bool success = false;
        
        for(int i = 0; i < 10; i++)
        {
            success = TryGetRandomOccupiedCell(out cellPos);
            if (success)
            {
                Vector3 spawnWorldPos = tilemap.CellToWorld(cellPos);
                if ((pacman.position - spawnWorldPos).magnitude < 5f)
                {
                    continue;
                }
                else
                    return spawnWorldPos;
            }
        }
        
        return Vector3.zero;
    }

    [ContextMenu("Rebuild Cache")]
    public void RebuildCache()
    {
        occupiedCells.Clear();

        tilemap.CompressBounds();
        var b = tilemap.cellBounds;

        for (int y = b.yMin; y < b.yMax; y++)
            for (int x = b.xMin; x < b.xMax; x++)
            {
                var c = new Vector3Int(x, y, 0);
                if (tilemap.GetTile(c) != null)
                    occupiedCells.Add(c);
            }
    }

    public bool TryGetRandomOccupiedCell(out Vector3Int cell)
    {
        if (occupiedCells.Count == 0)
        {
            cell = default;
            return false;
        }

        cell = occupiedCells[Random.Range(0, occupiedCells.Count)];
        return true;
    }
    public TileBase GetTileAt(Vector3Int cell) => tilemap.GetTile(cell);
}
