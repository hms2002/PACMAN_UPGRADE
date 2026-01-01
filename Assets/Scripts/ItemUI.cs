using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour
{
    public Pacman pacman;
    public Sprite None;
    public Sprite Bomb;
    public Sprite SpeedPotion;
    Image spriteRenderer;
    private void Awake()
    {
        if (pacman == null) return;
        pacman.OnItemTypeChange = OnItemTypeChange;
        spriteRenderer = GetComponent<Image>();
    }

    public void OnItemTypeChange(ItemType type)
    {
        switch (type)
        {
            case ItemType.None:
                spriteRenderer.sprite = null;
                spriteRenderer.color = Color.black;
                break;
            case ItemType.Bomb:
                spriteRenderer.sprite = Bomb;
                spriteRenderer.color = Color.white;
                break;
            case ItemType.SpeedPotion:
                spriteRenderer.sprite = SpeedPotion;
                spriteRenderer.color = Color.white;
                break;
        }
    }
}