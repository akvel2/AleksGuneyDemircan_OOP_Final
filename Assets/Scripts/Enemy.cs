using UnityEngine;

// ROLE: DECREASES the protected value
// A white triangle that chases the player. When it touches the player
// it removes health from the player and destroys itself.

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private int maxHitPoints = 2;
    [SerializeField] private int contactDamage = 20;
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private Color hitColor = new Color(0.45f, 0.45f, 0.45f);
    [SerializeField] private float hitFlashTime = 0.08f;

    private int hitPoints;
    private float flashTimer;
    private PlayerController target;
    private GameManager gameManager;
    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;

    public int HitPoints
    {
        get { return hitPoints; }
        private set
        {
            if (value < 0)
            {
                hitPoints = 0;
            }
            else if (value > maxHitPoints)
            {
                hitPoints = maxHitPoints;
            }
            else
            {
                hitPoints = value;
            }
        }
    }

    public bool IsDead
    {
        get { return hitPoints <= 0; }
    }

    // Called by the EnemySpawner right after the enemy is created
    public void Init(PlayerController player, GameManager manager)
    {
        target = player;
        gameManager = manager;
    }

    private void Start()
    {
        HitPoints = maxHitPoints;
        flashTimer = 0f;
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            spriteRenderer.color = hitColor;
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
    }

    private void FixedUpdate()
    {
        if (target == null || !target.IsAlive)
        {
            return;
        }

        Vector2 direction = ((Vector2)target.transform.position - body.position).normalized;
        body.MovePosition(body.position + direction * moveSpeed * Time.fixedDeltaTime);

        // The triangle sprite points to the right, so rotate it to face the player
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        body.MoveRotation(angle);
    }

    // Promised by IDamageable. Called by a Bullet
    public void TakeDamage(int amount)
    {
        if (IsDead)
        {
            return;
        }

        HitPoints = HitPoints - amount;
        flashTimer = hitFlashTime;

        if (IsDead)
        {
            if (gameManager != null)
            {
                gameManager.AddScore(scoreValue);
            }
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null && !IsDead)
        {
            player.TakeDamage(contactDamage);
            Destroy(gameObject);
        }
    }
}
