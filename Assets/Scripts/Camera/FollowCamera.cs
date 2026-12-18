using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    [RequireComponent(typeof(Camera))]
    public class FollowCamera : MonoBehaviour
    {
        [Header("References")]
        [SerializeField, FormerlySerializedAs("_target")] private Transform m_target;
        [SerializeField, FormerlySerializedAs("_flightArea")] private Transform m_flightArea;
        [SerializeField, FormerlySerializedAs("_flightDirectionScriptObj")] private FlightDirection m_flightDirectionScriptObj;
        [SerializeField, FormerlySerializedAs("_playerControllerScript")] private PlayerController m_playerControllerScript;

        [Header("Delay")]
        [SerializeField, FormerlySerializedAs("_followDelay"), Min(0f)] private float m_followDelay = 0.25f;
        [SerializeField, FormerlySerializedAs("_bufferCapacity"), Min(8)] private int m_bufferCapacity = 256;

        [Header("Placement")]
        [SerializeField, FormerlySerializedAs("_distanceBehindTarget"), Range(0f, 50f)] private float m_distanceBehindTarget = 20f;
        [SerializeField, FormerlySerializedAs("_heightAbove"), Range(1f, 5f)] private float m_heightAbove = 1.5f;

        [Header("Orientation")]
        [SerializeField, FormerlySerializedAs("_lookAtPlayer")] private bool m_lookAtPlayer = true;

        [Header("Follow")]
        [SerializeField, FormerlySerializedAs("_lateralFollow"), Range(0f, 1f)] private float m_lateralFollow = 0.6f;    // combien la camera suit le joueur lateralement
        [SerializeField, FormerlySerializedAs("_rotationSharpness"), Range(0f, 10f)] private float m_rotationSharpness = 6f; // vitesse ou la camera tourne pour regarder le joueur

        [Header("Juice")]
        [SerializeField, FormerlySerializedAs("_juice")] private CameraJuiceSettings m_juice = CameraJuiceSettings.Default;

        // Ring buffer
        private Vector3[] m_samplePositions;
        private float[] m_sampleTimes;
        private int m_head;
        private int m_count;

        // Etat
        private Camera m_camera;
        private float m_baseFov;
        private float m_currentFov;
        private float m_fovPunch;
        private float m_currentRoll;
        private Vector2 m_currentSway;
        private float m_trauma;

        // Valeurs calculees a chaque frame
        private float m_speedInput;
        private Vector2 m_stickInput;
        private Vector3 m_shakePosition;
        private Vector3 m_shakeEuler;
        private Vector3 m_smoothedLookPoint;
        private bool m_lookPointReady;

        private void Awake()
        {
            m_camera = GetComponent<Camera>();
            m_baseFov = m_camera.fieldOfView;
            m_currentFov = m_baseFov;

            int size = Mathf.Max(2, m_bufferCapacity);
            m_samplePositions = new Vector3[size];
            m_sampleTimes = new float[size];
            m_head = 0;
            m_count = 0;

            if (m_target == null)
                Debug.LogError("FollowCamera : Target == null", this);

            if (m_flightDirectionScriptObj == null)
                Debug.LogError("FollowCamera : FlightDirection == null", this);

            if (m_playerControllerScript == null)
                Debug.LogWarning("FollowCamera : Player == null (les effets de juice sont désactivés)", this);
        }

        private void Start()
        {

            // Ajoute la position de debut dans le buffer
            if (m_target != null)
                AddSample(Time.time, ToLocal(m_target.position));
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;

            if (m_target == null || m_flightDirectionScriptObj == null || dt <= 0f)
                return;

            ReadPlayerInput();

            Vector3 basePosition = UpdateFollowPosition();
            Vector3 lookPoint = UpdateLookPoint(basePosition, dt);

            UpdateFov(dt);
            UpdateRoll(dt);
            UpdateSway(dt);
            UpdateShake(dt);

            ApplyToTransform(basePosition, lookPoint);
        }

        // Lit les entrees du joueur
        private void ReadPlayerInput()
        {
            m_speedInput = 0f;
            m_stickInput = Vector2.zero;

            if (m_playerControllerScript == null)
                return;

            m_speedInput = m_playerControllerScript.GetAccelerationInput();
            m_stickInput = m_playerControllerScript.GetMoveInput();

            // Appliquer l effet quand on lance une bombe
            if (m_playerControllerScript.WasBombPressed())
            {
                AddShake(m_juice.m_bombShake);
                m_fovPunch = m_juice.m_bombFovPunch;
            }

            // Appliquer l effet quand on tir (secondaire)
            if (m_playerControllerScript.WasFireSecondaryPressed())
                AddShake(m_juice.m_secondaryShake);

            // Appliquer l effet quand on tir (primaire)
            if (m_playerControllerScript.IsFiringPrimary())
                m_trauma = Mathf.Max(m_trauma, m_juice.m_primaryFireShake);
        }

        private Vector3 UpdateFollowPosition()
        {
            AddSample(Time.time, ToLocal(m_target.position));
            Vector3 delayedLocal = GetDelayedLocalPosition(Time.time - m_followDelay);

            Vector3 forwardLocal = m_flightDirectionScriptObj.GetForwardDirection();
            Vector3 upLocal = m_flightDirectionScriptObj.GetUpDirection();

            // Suit seulement une partie des deplacements lateraux (plan Y, Z)
            Vector3 followLocal = new Vector3(delayedLocal.x, delayedLocal.y * m_lateralFollow, delayedLocal.z * m_lateralFollow);
            Vector3 baseLocal = followLocal - forwardLocal * m_distanceBehindTarget + upLocal * m_heightAbove;

            return ToWorld(baseLocal);
        }

        // Renvoie le point regarde par la camera
        private Vector3 UpdateLookPoint(Vector3 basePosition, float dt)
        {
            Vector3 desiredLookPoint;

            if (m_lookAtPlayer)
                desiredLookPoint = m_target.position;
            else
                desiredLookPoint = basePosition + GetWorldForward();

            if (!m_lookPointReady || m_rotationSharpness <= 0f)
                m_smoothedLookPoint = desiredLookPoint;
            else
                m_smoothedLookPoint = Vector3.Lerp(m_smoothedLookPoint, desiredLookPoint, Smooth(m_rotationSharpness, dt));

            m_lookPointReady = true;

            if ((m_smoothedLookPoint - basePosition).sqrMagnitude < 0.0001f)
                m_smoothedLookPoint = basePosition + GetWorldForward();

            return m_smoothedLookPoint;
        }

        // FOV
        private void UpdateFov(float dt)
        {
            float targetFov = m_baseFov;

            if (m_speedInput >= 0f)
                targetFov += m_speedInput * m_juice.m_fovBoostOnAccelerate * m_juice.m_intensity;
            else
                targetFov += m_speedInput * m_juice.m_fovReduceOnDecelerate * m_juice.m_intensity;

            m_fovPunch = Mathf.MoveTowards(m_fovPunch, 0f, m_juice.m_fovPunchDecay * dt);
            targetFov += m_fovPunch * m_juice.m_intensity;

            m_currentFov = Mathf.Lerp(m_currentFov, targetFov, Smooth(m_juice.m_fovSharpness, dt));
            m_camera.fieldOfView = m_currentFov;
        }

        // Roll
        private void UpdateRoll(float dt)
        {
            float targetRoll = -m_stickInput.x * m_juice.m_maxRoll * m_juice.m_intensity;
            m_currentRoll = Mathf.Lerp(m_currentRoll, targetRoll, Smooth(m_juice.m_rollSharpness, dt));
        }

        // Sway
        private void UpdateSway(float dt)
        {
            Vector2 targetSway = m_stickInput * m_juice.m_swayDistance * m_juice.m_intensity;
            m_currentSway = Vector2.Lerp(m_currentSway, targetSway, Smooth(m_juice.m_swaySharpness, dt));
        }

        // Shake
        private void UpdateShake(float dt)
        {
            m_trauma = Mathf.Max(0f, m_trauma - m_juice.m_traumaDecay * dt);

            float shake = m_trauma * m_trauma * m_juice.m_intensity;

            m_shakePosition = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f) * (m_juice.m_maxShakeOffset * shake);

            float pitch = Random.Range(-1f, 1f) * m_juice.m_maxShakeAngle * shake;
            float yaw = Random.Range(-1f, 1f) * m_juice.m_maxShakeAngle * shake;
            float roll = Random.Range(-1f, 1f) * m_juice.m_maxShakeAngle * shake;

            m_shakeEuler = new Vector3(pitch, yaw, roll);
        }

        private void ApplyToTransform(Vector3 basePosition, Vector3 lookPoint)
        {
            Vector3 localOffset = new Vector3(m_currentSway.x, m_currentSway.y, 0f) + m_shakePosition;

            transform.position = basePosition;
            transform.LookAt(lookPoint, GetWorldUp());
            transform.Translate(localOffset, Space.Self);
            transform.Rotate(m_shakeEuler.x, m_shakeEuler.y, m_currentRoll + m_shakeEuler.z, Space.Self);
        }

        public void AddShake(float amount)
        {
            m_trauma = Mathf.Clamp01(m_trauma + amount);
        }

        // Ring buffer
        private void AddSample(float time, Vector3 localPosition)
        {
            m_samplePositions[m_head] = localPosition;
            m_sampleTimes[m_head] = time;

            m_head = (m_head + 1) % m_samplePositions.Length;

            if (m_count < m_samplePositions.Length)
                m_count++;
        }

        private int GetSampleIndex(int i)
        {
            int oldest = (m_head - m_count + m_samplePositions.Length) % m_samplePositions.Length;
            return (oldest + i) % m_samplePositions.Length;
        }

        private Vector3 GetDelayedLocalPosition(float time)
        {
            if (m_count == 0)
                return Vector3.zero;

            int oldest = GetSampleIndex(0);
            int newest = GetSampleIndex(m_count - 1);

            if (time <= m_sampleTimes[oldest])
                return m_samplePositions[oldest];

            if (time >= m_sampleTimes[newest])
                return m_samplePositions[newest];

            // On remonte depuis le plus recent
            for (int i = m_count - 1; i > 0; i--)
            {
                int newer = GetSampleIndex(i);
                int older = GetSampleIndex(i - 1);

                if (m_sampleTimes[older] <= time)
                {
                    float span = m_sampleTimes[newer] - m_sampleTimes[older];
                    float blend = 0f;

                    if (span > 0f)
                        blend = (time - m_sampleTimes[older]) / span;

                    return Vector3.Lerp(m_samplePositions[older], m_samplePositions[newer], blend);
                }
            }

            return m_samplePositions[oldest];
        }
        private Vector3 ToLocal(Vector3 worldPosition)
        {
            if (m_flightArea == null)
                return worldPosition;

            return m_flightArea.InverseTransformPoint(worldPosition);
        }

        private Vector3 ToWorld(Vector3 localPosition)
        {
            if (m_flightArea == null)
                return localPosition;

            return m_flightArea.TransformPoint(localPosition);
        }

        private Vector3 ToWorldDirection(Vector3 localDirection)
        {
            if (m_flightArea == null)
                return localDirection;

            return m_flightArea.TransformDirection(localDirection);
        }

        private Vector3 GetWorldForward()
        {
            return ToWorldDirection(m_flightDirectionScriptObj.GetForwardDirection());
        }

        private Vector3 GetWorldUp()
        {
            return ToWorldDirection(m_flightDirectionScriptObj.GetUpDirection());
        }

        private float Smooth(float sharpness, float dt)
        {
            return 1f - Mathf.Exp(-sharpness * dt);
        }

    }
}