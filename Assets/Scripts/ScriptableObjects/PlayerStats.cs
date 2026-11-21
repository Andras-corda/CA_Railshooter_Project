using UnityEngine;

namespace RailShooter
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
    public class PlayerStats : ScriptableObject
    {
        public string pseudo;
        public float maxSpeed;
        public float minSpeed;

        public float IdealSpeed { get { return maxSpeed - minSpeed; } } // Getter de vitesse idéal (moyenne de la maximum et de la minimum)
    }
}
