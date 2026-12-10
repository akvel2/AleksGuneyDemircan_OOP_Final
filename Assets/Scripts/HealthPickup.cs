using UnityEngine;

// ROLE: INCREASES the protected value
// A white ring. When the player touches it, the player gets health back.
// It slowly pulses and disappears after a while if nobody picks it up.

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int healAmount = 25;
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float pulseSize = 0.1f;

    private Vector3 startScale;
    private float age;

    public int HealAmount
    {
        get { return healAmount; }
    }

    private void Start()
    {
        startScale = transform.localScale;
        age = 0f;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        age += Time.deltaTime;
        float pulse = 1f + Mathf.Sin(age * pulseSpeed) * pulseSize;
        transform.localScale = startScale * pulse;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null && player.IsAlive)
        {
            player.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}
