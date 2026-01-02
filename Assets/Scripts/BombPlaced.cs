using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BombPlaced : MonoBehaviour
{
    bool isSwitchOn = false;
    float bombTime = 3f;
    float remainTime = 3f;

    Vector2Int bombRange = new Vector2Int(5, 5);

    SpriteRenderer spriteRenderer;
    Tilemap targetTilemap;
    Tilemap replaceTilemap;
    [SerializeField] RuleTile replaceNode;
    [SerializeField] GameObject bombParticle;
    internal void Init(UnityEngine.Tilemaps.Tilemap wallTilemap, Tilemap nodesTilemap)
    {
        remainTime = bombTime;
        targetTilemap = wallTilemap;
        replaceTilemap = nodesTilemap;
    }

    internal void SwitchOn()
    {
        isSwitchOn = true;
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

    }

    private void Update()
    {
        if (isSwitchOn == false) return;

        Rendering();
        CountDown();
    }

    private void CountDown()
    {
        remainTime -= Time.deltaTime;
        if (remainTime < 0) Bomb();
    }

    private void Bomb()
    {
        Vector3Int bombcellPos = targetTilemap.WorldToCell(transform.position);
        int xRad = bombRange.x / 2;
        int yRad = bombRange.y / 2;
        Vector2Int xRange;

        // Calc Bomb Area
        if(bombRange.x % 2 == 1)
            xRange = new Vector2Int(bombcellPos.x - xRad, bombcellPos.x + xRad);
        else
            xRange = new Vector2Int(bombcellPos.x - xRad -1, bombcellPos.x + xRad);
        Vector2Int yRange;
        if (bombRange.y % 2 == 1)
            yRange = new Vector2Int(bombcellPos.y - yRad, bombcellPos.y + yRad);
        else
            yRange = new Vector2Int(bombcellPos.y - yRad - 1, bombcellPos.y + yRad);


        // Destroy Tiles
        for(int x = xRange.x; x <= xRange.y; x++)
        {
            for(int y = yRange.x; y <= yRange.y; y++)
            {
                targetTilemap.SetTile(new Vector3Int(x, y), null);
                replaceTilemap.SetTile(new Vector3Int(x, y), replaceNode);
            }
        }

        // Damage Entities
        Vector3 minW = targetTilemap.CellToWorld(new Vector3Int( xRange.x, yRange.x));
        Vector3 maxW = targetTilemap.CellToWorld(new Vector3Int( xRange.y, yRange.y));
        Vector3 center = (minW + maxW) / 2f;
        Vector2 size = new Vector2(Mathf.Abs(maxW.x - minW.x), Mathf.Abs(maxW.y - minW.y)) + (Vector2)targetTilemap.cellSize;
        Collider2D[] hits = new Collider2D[64];
        int count = Physics2D.OverlapBoxNonAlloc(center, size, 0, hits);
        for(int i = 0; i < count; i++)
        {
            Collider2D hit = hits[i];
            if(hit.gameObject.layer == LayerMask.NameToLayer("Ghost"))
            {
                Ghost ghost = hit.GetComponent<Ghost>();
                ghost.frightened.Enable(1);
                ghost.frightened.Eaten();
                GameManager.Instance.GhostEaten(ghost);
            }
            else if (hit.gameObject.layer == LayerMask.NameToLayer("Pacman"))
            {
                Pacman pacman = hit.GetComponent<Pacman>();
                pacman.BombDamaged();
            }
        }
        // Destroy Self
        Instantiate(bombParticle, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void Rendering()
    {
        spriteRenderer.color = new Color(1f - remainTime / bombTime, 0, 0);
    }
}
