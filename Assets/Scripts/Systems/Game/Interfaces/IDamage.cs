using UnityEngine;
public enum DamageType
{
    Basic,
    Blast,
    Critical,
    DPS,
}
public struct Damage
{
    public float value;
    public DamageType type;
    public Vector3 position_radius; //Z value to hold distance information
}
#nullable enable
public interface IDamageable
{
    /// <summary>
    /// Implement this callsite as a damageable gameobject. Return a rigidbody for caller to implement further physics effects.
    /// </summary>
    /// <param name="damages">See Damage struct.</param>
    public Rigidbody2D TakeDamage(Damage[] damages);
}