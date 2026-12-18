namespace RailShooter
{
    /// <summary>
    /// Contrat de tout ce qui peut faire un tir normal (joueur, ennemis...).
    /// </summary>
    public interface IPrimaryShooter
    {
        // Vrai si le tir est possible maintenant (cadence respectée, projectile défini...)
        bool CanFirePrimary();

        // Tire un projectile
        void FirePrimary();
    }
}