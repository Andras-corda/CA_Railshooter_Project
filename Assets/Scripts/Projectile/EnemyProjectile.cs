using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Projectile ennemi : blesse le joueur, ignore le reste.
    /// </summary>
    public class EnemyProjectile : Projectile
    {
        protected override bool TryHit(Collider other)
        {
            if (!other.CompareTag(GameTags.PLAYER))
                return false;

            IDamageable player = other.GetComponentInParent<IDamageable>();

            if (player != null)
                player.TakeDamage(m_damage);

            return true;
        }
    }
}
