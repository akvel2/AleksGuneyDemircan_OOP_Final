// INTERFACE: a promise. Every class that signs it MUST have a TakeDamage method.
// PlayerController and Enemy both sign it, although they are not in the same family.

public interface IDamageable
{
    void TakeDamage(int amount);
}
