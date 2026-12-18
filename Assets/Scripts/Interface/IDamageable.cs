namespace RailShooter
{
    /// <summary>
    /// Tout ce qui peut recevoir des dégâts (joueur, ennemis, obstacles).
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(int amount);
    }
}
