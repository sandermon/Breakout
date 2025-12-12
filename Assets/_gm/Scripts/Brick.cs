using UnityEngine;

public class Brick : MonoBehaviour
{
    // for now
    public int health = 1;

    // Brick hit and Destroy
    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.collider.GetComponent<Ball>())
        {
            EventManager.OnBrickHit?.Invoke(this);
            health--;
            if (health <= 0)
            {
                GetComponent<Collider2D>().enabled = false; // stop further collisions
                EventManager.OnBrickDestroyed?.Invoke(this);
                Destroy(gameObject);
            }

            

        }
    }
}
