namespace RailShooter
{
    /// <summary>
    /// Tout ce qui peut recevoir l'accès à la bombe (le tireur du joueur via un pick-up).
    /// </summary>
    public interface IBombHolder
    {
        void UnlockBomb();
    }
}
