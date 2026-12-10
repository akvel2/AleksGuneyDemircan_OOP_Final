using UnityEngine;

// The small white circle the player shoots.
// It flies in a straight line and damages the first Enemy it touches.

public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifetime = 2f;

    private int damage;
    private bool hasHit;
    private Rigidbody2D body;

    public int Damage
    {
        get { return damage; }
    }

    // Called by the player right after the bullet is created
    public void Launch(Vector2 direction, float speed, int bulletDamage)
    {
        damage = bulletDamage;
        hasHit = false;

        body = GetComponent<Rigidbody2D>();
        body.linearVelocity = direction * speed;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
        {
            return;
        }

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            hasHit = true;
            enemy.TakeHit(damage);
            Destroy(gameObject);
        }
    }
}
