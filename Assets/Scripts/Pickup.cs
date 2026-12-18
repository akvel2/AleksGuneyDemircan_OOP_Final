using UnityEngine;

// BASE CLASS for everything the player can touch on the ground.
// The touch code (OnTriggerEnter2D, GetComponent, Destroy) is written ONCE, here.
// The child classes (HealthPack, Mine, ScoreOrb) only say what happens in Apply().

public class Pickup : MonoBehaviour
{
    // protected: hidden from other scripts, but the CHILD classes can use them
    [SerializeField] protected int amount = 25;
    [SerializeField] protected Color color = Color.white;

    [SerializeField] private float lifetime = 10f;
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float pulseSize = 0.1f;

    protected GameManager gameManager;

    private Vector3 startScale;
    private float age;

    // Awake runs the moment the pickup is created, before anything else touches it
    private void Awake()
    {
        GetComponent<SpriteRenderer>().color = color;
        startScale = transform.localScale;
        age = 0f;
        Destroy(gameObject, lifetime);
    }

    // Called by the PickupSpawner right after the pickup is created
    public void Init(GameManager manager)
    {
        gameManager = manager;
    }

    // VIRTUAL: every pickup pulses by default. A child may override it.
    // The PickupSpawner calls this every frame through a List<Pickup>.
    public virtual void Animate()
    {
        age += Time.deltaTime;
        float pulse = 1f + Mathf.Sin(age * pulseSpeed) * pulseSize;
        transform.localScale = startScale * pulse;
    }

    // SHARED TOUCH CODE: Unity calls this, and it works for every kind of pickup
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null && player.IsAlive)
        {
            Apply(player);          // runs the CHILD's version of Apply
            Destroy(gameObject);
        }
    }

    // VIRTUAL: what happens to the player. Each child overrides it.
    // The default (shared) part: the player flashes in this pickup's color.
    protected virtual void Apply(PlayerController player)
    {
        player.Flash(color);
    }
}
