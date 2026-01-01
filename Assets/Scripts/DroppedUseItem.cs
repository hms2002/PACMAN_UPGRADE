using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroppedUseItem : MonoBehaviour
{
    public ItemType type;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            collision.GetComponent<Pacman>().PickUpItem(type);
            Destroy(gameObject);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ghost"))
        {
            Destroy(gameObject);
        }
    }
}
