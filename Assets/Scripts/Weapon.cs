// ROLE: DATA CLASS
// A normal C# class (NOT a MonoBehaviour). It only stores the stats of a weapon.
// The player creates one with: new Weapon(name, damage, bulletSpeed, shotsPerSecond)

public class Weapon
{
    private string name;
    private int damage;
    private float bulletSpeed;
    private float shotsPerSecond;

    // Constructor with parameters
    public Weapon(string name, int damage, float bulletSpeed, float shotsPerSecond)
    {
        Name = name;
        Damage = damage;
        BulletSpeed = bulletSpeed;
        ShotsPerSecond = shotsPerSecond;
    }

    public string Name
    {
        get { return name; }
        private set
        {
            if (string.IsNullOrEmpty(value))
            {
                name = "Unnamed Weapon";
            }
            else
            {
                name = value;
            }
        }
    }

    // A weapon always does at least 1 damage
    public int Damage
    {
        get { return damage; }
        private set
        {
            if (value < 1)
            {
                damage = 1;
            }
            else
            {
                damage = value;
            }
        }
    }

    public float BulletSpeed
    {
        get { return bulletSpeed; }
        private set
        {
            if (value < 1f)
            {
                bulletSpeed = 1f;
            }
            else
            {
                bulletSpeed = value;
            }
        }
    }

    public float ShotsPerSecond
    {
        get { return shotsPerSecond; }
        private set
        {
            if (value < 0.1f)
            {
                shotsPerSecond = 0.1f;
            }
            else
            {
                shotsPerSecond = value;
            }
        }
    }

    // Calculated property (get only): seconds to wait between two shots
    public float Cooldown
    {
        get { return 1f / shotsPerSecond; }
    }
}
