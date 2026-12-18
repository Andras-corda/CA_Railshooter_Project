using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    [System.Serializable]
    public struct CameraJuiceSettings
    {
        [Header("Global")]
        [Range(0f, 1f)] [FormerlySerializedAs("Intensity")] public float m_intensity;          // 0 => sans effets, 1 => avec effets

        [Header("FOV")]
        [FormerlySerializedAs("FovBoostOnAccelerate")] public float m_fovBoostOnAccelerate;               // elargissement du fov
        [FormerlySerializedAs("FovReduceOnDecelerate")] public float m_fovReduceOnDecelerate;              // resserement du fov
        [Min(0f)] [FormerlySerializedAs("FovSharpness")] public float m_fovSharpness;             // vitesse de transition
        [FormerlySerializedAs("BombFovPunch")] public float m_bombFovPunch;                       // petit zoom quand on lance une bombe
        [Min(0.1f)] [FormerlySerializedAs("FovPunchDecay")] public float m_fovPunchDecay;          // duree du zoom

        [Header("Roll")]
        [FormerlySerializedAs("MaxRoll")] public float m_maxRoll;                            // angle dinclinaison max
        [Min(0f)] [FormerlySerializedAs("RollSharpness")] public float m_rollSharpness;            // vitesse dinclinaison

        [Header("Sway")]
        [Min(0f)] [FormerlySerializedAs("SwayDistance")] public float m_swayDistance;             // distance de decalage
        [Min(0f)] [FormerlySerializedAs("SwaySharpness")] public float m_swaySharpness;            // vitesse de decalage

        [Header("Shake")]
        [Min(0f)] [FormerlySerializedAs("MaxShakeOffset")] public float m_maxShakeOffset;           // deplacement max de la camera pdt secousse
        [Min(0f)] [FormerlySerializedAs("MaxShakeAngle")] public float m_maxShakeAngle;            // rotation max de la camera pdt secousse
        [Min(0.1f)] [FormerlySerializedAs("ShakeFrequency")] public float m_shakeFrequency;         // vitesse de tremblement pdt la secousse
        [Min(0.1f)] [FormerlySerializedAs("TraumaDecay")] public float m_traumaDecay;            // decrement par seconde de la secousse
        [Range(0f, 1f)] [FormerlySerializedAs("BombShake")] public float m_bombShake;          // secousse quand on bomb
        [Range(0f, 1f)] [FormerlySerializedAs("SecondaryShake")] public float m_secondaryShake;     // secousse quand on tir (secondaire)
        [Range(0f, 1f)] [FormerlySerializedAs("PrimaryFireShake")] public float m_primaryFireShake;   // secousse quand on tir (primaire)
        public static CameraJuiceSettings Default
        {
            get
            {
                CameraJuiceSettings s = new CameraJuiceSettings();

                s.m_intensity = 1f;

                s.m_fovBoostOnAccelerate = 12f;
                s.m_fovReduceOnDecelerate = 6f;
                s.m_fovSharpness = 5f;
                s.m_bombFovPunch = 10f;
                s.m_fovPunchDecay = 40f;

                s.m_maxRoll = 12f;
                s.m_rollSharpness = 6f;

                s.m_swayDistance = 0.4f;
                s.m_swaySharpness = 5f;

                s.m_maxShakeOffset = 0.35f;
                s.m_maxShakeAngle = 3f;
                s.m_shakeFrequency = 25f;
                s.m_traumaDecay = 1.5f;
                s.m_bombShake = 0.7f;
                s.m_secondaryShake = 0.2f;
                s.m_primaryFireShake = 0.25f;

                return s;
            }
        }
    }
}
