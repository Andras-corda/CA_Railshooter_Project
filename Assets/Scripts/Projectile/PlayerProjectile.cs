using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Projectile du joueur : blesse les obstacles et les ennemis, ignore tout le reste.
    /// </summary>
    public class PlayerProjectile : Projectile
    {
        protected override bool TryHit(Collider other)
        {
            if (!other.CompareTag(GameTags.OBSTACLE) && !other.CompareTag(GameTags.ENEMY))
                return false;

            IDamageable target = other.GetComponentInParent<IDamageable>();

            if (target != null)
                target.TakeDamage(m_damage);

            // Une Rock ignore les dégâts, mais arrête quand même la balle
            return true;
        }
    }
}
