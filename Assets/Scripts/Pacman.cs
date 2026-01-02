using System;
using UnityEngine;
using UnityEngine.Tilemaps;
public enum ItemType
{
    None,
    Bomb,
    SpeedPotion
}
[RequireComponent(typeof(Movement))]
public class Pacman : MonoBehaviour
{
    [SerializeField]
    private AnimatedSprite deathSequence;
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;
    private Movement movement;

    private ItemType curItemT;
    public ItemType CurItemT => curItemT;
    public Action<ItemType> OnItemTypeChange;

    // For Place Bomb
    [SerializeField] Tilemap wallTilemap;
    [SerializeField] Tilemap nodesTilemap;
    [SerializeField] GameObject bombObj; // Explosion Bomb Obj

    // pacman life(Bomb)
    int bomblife = 2;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
        movement = GetComponent<Movement>();
    }

    private void Update()
    {
        // Set the new direction based on the current input
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) {
            movement.SetDirection(Vector2.up);
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) {
            movement.SetDirection(Vector2.down);
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) {
            movement.SetDirection(Vector2.left);
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) {
            movement.SetDirection(Vector2.right);
        }

        // Rotate pacman to face the movement direction
        float angle = Mathf.Atan2(movement.direction.y, movement.direction.x);
        transform.rotation = Quaternion.AngleAxis(angle * Mathf.Rad2Deg, Vector3.forward);
        // Star buff Update
        UpdateStarBuff();
        UpdateSpeedPotionBuff();

        if(Input.GetKeyDown(KeyCode.F))
        {
            UseItem();
        }
    }

    public void ResetState()
    {
        enabled = true;
        spriteRenderer.enabled = true;
        circleCollider.enabled = true;
        deathSequence.enabled = false;
        movement.ResetState();
        gameObject.SetActive(true);
        ResetStarBUff();
        ResetSpeedPotionBUff();
        bomblife = 2;
    }

    public void DeathSequence()
    {
        enabled = false;
        spriteRenderer.enabled = false;
        circleCollider.enabled = false;
        movement.enabled = false;
        deathSequence.enabled = true;
        deathSequence.Restart();
    }

    bool isStarBuffOn = false;
    float curStarBuffRatio = 0;
    float curStarBuffRemainTime = 0;
    private void UpdateStarBuff()
    {
        if (isStarBuffOn == false) return;
        curStarBuffRemainTime -= Time.deltaTime;
        if (curStarBuffRemainTime < 0)
        {
            ResetStarBUff();
        }
    }
    public void SpeedUp_Star(float ratio, float duration)
    {
        if (isStarBuffOn)
        {
            movement.baseSpeedMultiplier -= curStarBuffRatio;
        }
        // Buff Override
        isStarBuffOn = true;
        curStarBuffRatio = ratio;
        curStarBuffRemainTime = duration;
        movement.baseSpeedMultiplier += curStarBuffRatio;
        SetPacmanOutlineEnabled(true);
    }
    public void ResetStarBUff()
    {
        if (isStarBuffOn)
        {
            movement.baseSpeedMultiplier -= curStarBuffRatio;
            isStarBuffOn = false;
        }
        curStarBuffRatio = 0;
        curStarBuffRemainTime = 0;
        SetPacmanOutlineEnabled(false);
    }

    static readonly int OutlineEnabledId = Shader.PropertyToID("_OutlineEnabled");

    [SerializeField] private Material pacmanOutlineMat; // 인스펙터에 넣기

    public void SetPacmanOutlineEnabled(bool enabled)
    {
        if (!pacmanOutlineMat) return;
        pacmanOutlineMat.SetFloat(OutlineEnabledId, enabled ? 1f : 0f);
    }

    public void ResetItem()
    {
        curItemT = ItemType.None;
        OnItemTypeChange(curItemT);
    }
    public void PickUpItem(ItemType type)
    {
        curItemT = type;
        OnItemTypeChange(curItemT);
    }
    public void UseItem()
    {
        switch (curItemT)
        {
            case ItemType.Bomb:
                // 폭탄 설치
                PlaceBomb();
                break;
            case ItemType.SpeedPotion:
                // 이동속도 증가
                if (isSpeedPotionBuffOn == true) return;
                SpeedUp_SpeedPotion(0.5f, 5f);// X1.5f
                break;
        }
        curItemT = ItemType.None;
        OnItemTypeChange(curItemT);
    }
    private void PlaceBomb()
    {
        Vector3Int cellPosToPlace = wallTilemap.WorldToCell(transform.position);
        Vector3 targetPos = wallTilemap.CellToWorld(cellPosToPlace);
        GameObject bombPlacedObj = Instantiate(bombObj, targetPos, Quaternion.identity);
        BombPlaced bombPlaced = bombPlacedObj.GetComponent<BombPlaced>();
        bombPlaced.Init(wallTilemap, nodesTilemap);
        bombPlaced.SwitchOn();
    }

    bool isSpeedPotionBuffOn = false;
    float curSpeedPotionBuffRatio = 0;
    float curSpeedPotionBuffRemainTime = 0;
    private void UpdateSpeedPotionBuff()
    {
        if (isSpeedPotionBuffOn == false) return;
        curSpeedPotionBuffRemainTime -= Time.deltaTime;
        if (curSpeedPotionBuffRemainTime < 0)
        {
            ResetSpeedPotionBUff();
        }
    }
    public void SpeedUp_SpeedPotion(float ratio, float duration)
    {
        if (isSpeedPotionBuffOn)
        {
            movement.baseSpeedMultiplier -= curSpeedPotionBuffRatio;
        }
        // Buff Override
        isSpeedPotionBuffOn = true;
        curSpeedPotionBuffRatio = ratio;
        curSpeedPotionBuffRemainTime = duration;
        movement.baseSpeedMultiplier += curSpeedPotionBuffRatio;
        SetPacmanOutlineEnabled(true);
    }
    public void ResetSpeedPotionBUff()
    {
        if (isSpeedPotionBuffOn)
        {
            movement.baseSpeedMultiplier -= curSpeedPotionBuffRatio;
            isSpeedPotionBuffOn = false;
        }
        curSpeedPotionBuffRatio = 0;
        curSpeedPotionBuffRemainTime = 0;
        SetPacmanOutlineEnabled(false);
    }
    public void BombDamaged()
    {
        bomblife--;
        if (bomblife == 0)
        {
            GameManager.Instance.PacmanEaten();
        }
    }
}
