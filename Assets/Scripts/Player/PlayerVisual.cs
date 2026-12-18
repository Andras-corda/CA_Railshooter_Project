using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    public class PlayerVisual : MonoBehaviour
    {
        [Header("Inclinaison du vaisseau")]
        [FormerlySerializedAs("rollAngle")] public float m_rollAngle = 35f;
        [FormerlySerializedAs("pitchAngle")] public float m_pitchAngle = 20f;
        [FormerlySerializedAs("tiltSpeed")] public float m_tiltSpeed = 10f;

        // Incliner le vaisseau
    }
}
