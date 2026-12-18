using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    public class Bomb : Obstacle
    {
        [SerializeField, FormerlySerializedAs("_explosionRadius"), Min(0f)] private float m_explosionRadius = 5f;

        protected override void OnHitPlayer()
        {
            Debug.Log("Bomb : touche le joueur, dégâts => " + m_damageToPlayer, this);
            Explode();
        }

        protected override void Die()
        {
            Explode();
        }

        private void Explode()
        {
            Debug.Log("Bomb : explosion", this);
            Destroy(gameObject);
        }
    }
}
