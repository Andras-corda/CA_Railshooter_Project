using UnityEngine;

namespace RailShooter
{
    public class Rock : Obstacle
    {
        public override void TakeDamage(int amount)
        {
        }

        protected override void OnHitPlayer()
        {
            Debug.Log("Rock : touche le joueur, dégâts => " + m_damageToPlayer, this);
        }
    }
}
