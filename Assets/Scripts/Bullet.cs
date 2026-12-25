using UnityEngine;

// The small white circle the player shoots.
// It flies in a straight line and damages the first IDamageable it touches
// (anything that can take damage), except the one who shot it.

public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifetime = 2f;

    private int damage;
    private IDamageable owner;
    private bool hasHit;
    private Rigidbody2D body;

    public int Damage
    {
        get { return damage; }
    }

    // Called by the player right after the bullet is created
    public void Launch(Vector2 direction, float speed, int bulletDamage, IDamageable shooter)
    {
        damage = bulletDamage;
        owner = shooter;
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

        // The bullet doesn't care WHAT it hit, only that it can take damage
        IDamageable target = other.GetComponent<IDamageable>();
        if (target != null && target != owner)
        {
            hasHit = true;
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
