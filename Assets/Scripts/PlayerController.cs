using UnityEngine;
using UnityEngine.InputSystem;

// ROLE: MAIN CHARACTER (the white square)
// WASD / arrow keys to move, mouse to aim, left click or Space to shoot.
// ROLE: PROTECTED VALUE = Health (guarded between 0 and maxHealth)

public class PlayerController : MonoBehaviour, IDamageable
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 100;

    [Header("Weapon (used to create the Weapon data object)")]
    [SerializeField] private string weaponName = "Abstract Repeater";
    [SerializeField] private int weaponDamage = 1;
    [SerializeField] private float bulletSpeed = 14f;
    [SerializeField] private float shotsPerSecond = 6f;
    [SerializeField] private Bullet bulletPrefab;

    [Header("Hit flash")]
    [SerializeField] private Color hitColor = new Color(0.35f, 0.35f, 0.35f);
    [SerializeField] private float hitFlashTime = 0.1f;
    [SerializeField] private float pickupFlashTime = 0.2f;

    private int health;
    private Weapon weapon;
    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Camera mainCamera;
    private Vector2 moveInput;
    private float nextShotTime;
    private float flashTimer;
    private Color flashColor;

    // PROTECTED VALUE: the guard keeps health between 0 and maxHealth
    public int Health
    {
        get { return health; }
        private set
        {
            if (value < 0)
            {
                health = 0;
            }
            else if (value > maxHealth)
            {
                health = maxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    public int MaxHealth
    {
        get { return maxHealth; }
    }

    // Calculated property (get only)
    public bool IsAlive
    {
        get { return health > 0; }
    }

    public string WeaponName
    {
        get
        {
            if (weapon == null)
            {
                return "";
            }
            return weapon.Name;
        }
    }

    // No constructor in a MonoBehaviour: start values are set here
    private void Start()
    {
        Health = maxHealth;
        weapon = new Weapon(weaponName, weaponDamage, bulletSpeed, shotsPerSecond);

        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
        nextShotTime = 0f;
        flashTimer = 0f;
        flashColor = hitColor;
    }

    private void Update()
    {
        if (!IsAlive)
        {
            return;
        }

        ReadMoveInput();

        if (IsShootPressed() && Time.time >= nextShotTime)
        {
            Shoot();
            nextShotTime = Time.time + weapon.Cooldown;
        }

        UpdateHitFlash();
    }

    private void FixedUpdate()
    {
        if (!IsAlive)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }

        body.linearVelocity = moveInput * moveSpeed;
        body.position = ClampToScreen(body.position);
    }

    // Promised by IDamageable. Called by an Enemy or a Mine -> DECREASES health
    public void TakeDamage(int amount)
    {
        if (!IsAlive)
        {
            return;
        }

        Health = Health - amount;
        flashColor = hitColor;
        flashTimer = hitFlashTime;

        if (!IsAlive)
        {
            gameObject.SetActive(false);
        }
    }

    // Called by a HealthPack -> INCREASES health
    public void Heal(int amount)
    {
        if (!IsAlive)
        {
            return;
        }

        Health = Health + amount;
    }

    // Called by every Pickup (in the base class Pickup): flash in the pickup's color
    public void Flash(Color color)
    {
        flashColor = color;
        flashTimer = pickupFlashTime;
    }

    private void ReadMoveInput()
    {
        Keyboard keyboard = Keyboard.current;
        moveInput = Vector2.zero;

        if (keyboard == null)
        {
            return;
        }

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) moveInput.y += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) moveInput.y -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveInput.x += 1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveInput.x -= 1f;

        // So diagonal movement is not faster
        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }
    }

    private bool IsShootPressed()
    {
        bool mouseDown = Mouse.current != null && Mouse.current.leftButton.isPressed;
        bool spaceDown = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
        return mouseDown || spaceDown;
    }

    private void Shoot()
    {
        if (bulletPrefab == null)
        {
            return;
        }

        Vector2 direction = GetAimDirection();
        Vector2 spawnPosition = (Vector2)transform.position + direction * 0.5f;

        Bullet bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
        bullet.Launch(direction, weapon.BulletSpeed, weapon.Damage, this);
    }

    private Vector2 GetAimDirection()
    {
        if (Mouse.current == null || mainCamera == null)
        {
            return Vector2.up;
        }

        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector2 mouseWorld = mainCamera.ScreenToWorldPoint(mouseScreen);
        Vector2 direction = mouseWorld - (Vector2)transform.position;

        if (direction.sqrMagnitude < 0.001f)
        {
            return Vector2.up;
        }
        return direction.normalized;
    }

    // Keeps the square inside the camera view
    private Vector2 ClampToScreen(Vector2 position)
    {
        if (mainCamera == null)
        {
            return position;
        }

        float halfSize = transform.localScale.x * 0.5f;
        float halfHeight = mainCamera.orthographicSize - halfSize;
        float halfWidth = mainCamera.orthographicSize * mainCamera.aspect - halfSize;
        Vector2 center = mainCamera.transform.position;

        position.x = Mathf.Clamp(position.x, center.x - halfWidth, center.x + halfWidth);
        position.y = Mathf.Clamp(position.y, center.y - halfHeight, center.y + halfHeight);
        return position;
    }

    private void UpdateHitFlash()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            spriteRenderer.color = flashColor;
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
    }
}
