using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Pick-up qui rend de la vie au joueur.
    /// </summary>
    public class HealthPickUp : PickUp
    {
        [Header("Health")]
        [SerializeField, Min(1)] private int m_healAmount = 1;

        protected override void Apply(Collider player)
        {
            IHealable healable = player.GetComponentInParent<IHealable>();

            if (healable != null)
                healable.Heal(m_healAmount);
        }
    }
}
