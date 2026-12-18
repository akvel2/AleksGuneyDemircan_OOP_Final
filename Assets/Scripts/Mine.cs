// CHILD CLASS of Pickup: the red circle.
// ROLE: DECREASES the protected value (Health)

public class Mine : Pickup
{
    protected override void Apply(PlayerController player)
    {
        player.TakeDamage(amount);
        base.Apply(player);      // then the parent's part: flash in red
    }
}
