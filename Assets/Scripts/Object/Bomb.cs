using UnityEngine;

namespace RailShooter
{
    public class Bomb : Obstacle
    {
        [SerializeField, Min(0f)] private float _explosionRadius = 5f;   

        protected override void OnHitPlayer(PlayerController player)
        {
            Debug.Log("Bomb : touche le joueur, dégâts => " + _damageToPlayer, this);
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