using UnityEngine;

namespace RailShooter
{
    public class Rock : Obstacle
    {
        public override void TakeDamage(int amount)
        {
        }

        protected override void OnHitPlayer(PlayerController player)
        {
            Debug.Log("Rock : touche le joueur, dégâts => " + _damageToPlayer, this);
        }
    }
}
