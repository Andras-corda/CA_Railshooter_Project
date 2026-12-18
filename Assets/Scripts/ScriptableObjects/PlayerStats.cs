using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
    public class PlayerStats : ScriptableObject
    {
        [FormerlySerializedAs("pseudo")] public string m_pseudo;
        [FormerlySerializedAs("maxSpeed")] public float m_maxSpeed;
        [FormerlySerializedAs("minSpeed")] public float m_minSpeed;

        public float IdealSpeed 
        {
            get { return m_maxSpeed - m_minSpeed; }
        } // Getter de vitesse idéal (moyenne de la maximum et de la minimum)
    }
}
