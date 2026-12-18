namespace RailShooter
{
    /// <summary>
    /// Tout ce qui peut récupérer de la vie (le joueur via un pick-up).
    /// </summary>
    public interface IHealable
    {
        void Heal(int amount);
    }
}
