using UnityEngine;

namespace RailShooter
{
    [System.Serializable]
    public struct CameraJuiceSettings
    {
        [Header("Global")]
        [Range(0f, 1f)] public float Intensity;          // 0 => sans effets, 1 => avec effets

        [Header("FOV")]
        public float FovBoostOnAccelerate;               // elargissement du fov
        public float FovReduceOnDecelerate;              // resserement du fov
        [Min(0f)] public float FovSharpness;             // vitesse de transition
        public float BombFovPunch;                       // petit zoom quand on lance une bombe
        [Min(0.1f)] public float FovPunchDecay;          // duree du zoom

        [Header("Roll")]
        public float MaxRoll;                            // angle dinclinaison max
        [Min(0f)] public float RollSharpness;            // vitesse dinclinaison

        [Header("Sway")]
        [Min(0f)] public float SwayDistance;             // distance de decalage
        [Min(0f)] public float SwaySharpness;            // vitesse de decalage

        [Header("Shake")]
        [Min(0f)] public float MaxShakeOffset;           // deplacement max de la camera pdt secousse
        [Min(0f)] public float MaxShakeAngle;            // rotation max de la camera pdt secousse
        [Min(0.1f)] public float ShakeFrequency;         // vitesse de tremblement pdt la secousse
        [Min(0.1f)] public float TraumaDecay;            // decrement par seconde de la secousse
        [Range(0f, 1f)] public float BombShake;          // secousse quand on bomb
        [Range(0f, 1f)] public float SecondaryShake;     // secousse quand on tir (secondaire)
        [Range(0f, 1f)] public float PrimaryFireShake;   // secousse quand on tir (primaire)
        public static CameraJuiceSettings Default
        {
            get
            {
                CameraJuiceSettings s = new CameraJuiceSettings();

                s.Intensity = 1f;

                s.FovBoostOnAccelerate = 12f;
                s.FovReduceOnDecelerate = 6f;
                s.FovSharpness = 5f;
                s.BombFovPunch = 10f;
                s.FovPunchDecay = 40f;

                s.MaxRoll = 12f;
                s.RollSharpness = 6f;

                s.SwayDistance = 0.4f;
                s.SwaySharpness = 5f;

                s.MaxShakeOffset = 0.35f;
                s.MaxShakeAngle = 3f;
                s.ShakeFrequency = 25f;
                s.TraumaDecay = 1.5f;
                s.BombShake = 0.7f;
                s.SecondaryShake = 0.2f;
                s.PrimaryFireShake = 0.25f;

                return s;
            }
        }
    }
}
