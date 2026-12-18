using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Bombe du joueur : explose au premier obstacle / ennemi touché
    /// et blesse tous les obstacles / ennemis dans le rayon.
    /// </summary>
    public class BombProjectile : Projectile
    {
        [Header("Bomb")]
        [SerializeField, Min(0f)] private float m_explosionRadius = 10f;

        protected override bool TryHit(Collider other)
        {
            if (!IsTarget(other))
                return false;

            Explode();
            return true;
        }

        private void Explode()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, m_explosionRadius, Physics.AllLayers, QueryTriggerInteraction.Collide);

            for (int i = 0; i < hits.Length; i++)
            {
                if (!IsTarget(hits[i]))
                    continue;

                IDamageable target = hits[i].GetComponentInParent<IDamageable>();

                if (target != null)
                    target.TakeDamage(m_damage);
            }
        }

        private bool IsTarget(Collider other)
        {
            return other.CompareTag(GameTags.OBSTACLE) || other.CompareTag(GameTags.ENEMY);
        }
    }
}
