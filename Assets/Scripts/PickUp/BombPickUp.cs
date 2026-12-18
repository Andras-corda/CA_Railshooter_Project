using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Pick-up qui débloque l'accès à la bombe.
    /// </summary>
    public class BombPickUp : PickUp
    {
        protected override void Apply(Collider player)
        {
            IBombHolder bombHolder = player.GetComponentInParent<IBombHolder>();

            if (bombHolder != null)
                bombHolder.UnlockBomb();
        }
    }
}
