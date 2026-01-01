using UnityEngine;

public class GhostChase : GhostBehavior
{
    private void OnDisable()
    {
        ghost.scatter.Enable();
    }

    float collisionTime = 0;
    bool needRecheck = false;
    CircleCollider2D collider2D;
   
    private void Update()
    {
        if(needRecheck && collisionTime + 0.1f < Time.time)
        {
            if(collider2D == null)
                collider2D = GetComponent<CircleCollider2D>();
            collider2D.enabled = false;
            collider2D.enabled = true;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collisionTime + 0.1f > Time.time)
        { 
            needRecheck = true;
            return; 
        }
        collisionTime = Time.time;
        Node node = other.GetComponent<Node>();
        if (node?.availableDirections.Count == 0)
            return;

        // Do nothing while the ghost is frightened
        if (node != null && enabled && !ghost.frightened.enabled)
        {
            Vector2 direction = Vector2.zero;
            float minDistance = float.MaxValue;

            // Find the available direction that moves closet to pacman
            foreach (Vector2 availableDirection in node.availableDirections)
            {
                // If the distance in this direction is less than the current
                // min distance then this direction becomes the new closest
                Vector3 newPosition = transform.position + new Vector3(availableDirection.x, availableDirection.y);
                float distance = (ghost.target.position - newPosition).sqrMagnitude;

                if (distance < minDistance)
                {
                    direction = availableDirection;
                    minDistance = distance;
                }
            }
            ghost.movement.SetDirection(direction);
        }
    }

}
