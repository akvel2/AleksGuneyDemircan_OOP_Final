// CHILD CLASS of Pickup: the green circle.
// ROLE: INCREASES the protected value (Health)

public class HealthPack : Pickup
{
    protected override void Apply(PlayerController player)
    {
        player.Heal(amount);     // amount is a protected field from Pickup
        base.Apply(player);      // then the parent's part: flash in green
    }
}
