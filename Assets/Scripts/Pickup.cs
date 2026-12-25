using UnityEngine;

// ABSTRACT BASE CLASS for everything the player can touch on the ground.
// The touch code (OnTriggerEnter2D, GetComponent, Destroy) is written ONCE, here.
// The child classes (HealthPack, Mine, ScoreOrb) only say what happens in Apply().
// abstract: a plain "Pickup" can never exist in the game, only its children can.

public abstract class Pickup : MonoBehaviour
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
            player.Flash(color);    // shared by all: flash in this pickup's color
            Destroy(gameObject);
        }
    }

    // ABSTRACT: what happens to the player. It has no body here,
    // so every child MUST override it (virtual = may, abstract = must).
    protected abstract void Apply(PlayerController player);
}
