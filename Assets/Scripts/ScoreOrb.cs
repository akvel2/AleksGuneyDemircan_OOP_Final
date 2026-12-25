using UnityEngine;

// CHILD CLASS of Pickup: the psychedelic rainbow orb. Touch it for bonus score.
// It overrides TWO methods: Apply() (abstract, it must) and Animate() (virtual, it wants to).

public class ScoreOrb : Pickup
{
    [SerializeField] private float spinSpeed = 240f;
    [SerializeField] private float colorSpeed = 1.5f;

    private float hue;

    public override void Animate()
    {
        base.Animate();          // keep the parent's pulse...
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);   // ...and spin the rainbow spiral
        hue = (hue + colorSpeed * Time.deltaTime) % 1f;
        color = Color.HSVToRGB(hue, 1f, 1f);   // the flash color keeps changing too
    }

    protected override void Apply(PlayerController player)
    {
        gameManager.AddScore(amount);   // gameManager is a protected field from Pickup
    }
}
