using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.InputSystem;

namespace RailShooter
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField, FormerlySerializedAs("_currentStats")] private PlayerStats m_currentStats;

        [Header("Direction")]
        [SerializeField, FormerlySerializedAs("_flightDirection")] private FlightDirection m_flightDirection;

        [Header("Movement")]
        [SerializeField, FormerlySerializedAs("_circularArea")] private CircularArea m_circularArea;
        [SerializeField, FormerlySerializedAs("_flightArea")] private FlightArea m_flightArea;

        [Header("Auto recenter")]
        [SerializeField, FormerlySerializedAs("_returnSharpness"), Min(0f)] private float m_returnSharpness = 4f;
        [SerializeField, FormerlySerializedAs("_returnDelay"), Min(0f)] private float m_returnDelay = 0.1f;
        [SerializeField, FormerlySerializedAs("_inputDeadZone"), Min(0f)] private float m_inputDeadZone = 0.1f;

        [Header("Input Manager")]
        [SerializeField, FormerlySerializedAs("_moveAction")] private InputActionReference m_moveAction;
        [SerializeField, FormerlySerializedAs("_accelerateAction")] private InputActionReference m_accelerateAction;
        [SerializeField, FormerlySerializedAs("_decelerateAction")] private InputActionReference m_decelerateAction;
        [SerializeField, FormerlySerializedAs("_firePrimaryAction")] private InputActionReference m_firePrimaryAction;
        [SerializeField, FormerlySerializedAs("_fireSecondaryAction")] private InputActionReference m_fireSecondaryAction;
        [SerializeField, FormerlySerializedAs("_bombAction")] private InputActionReference m_bombAction;
        [SerializeField, FormerlySerializedAs("_pauseAction")] private InputActionReference m_pauseAction;

        private Vector2 m_moveInput;
        private float m_idleTimeY;
        private float m_idleTimeZ;

        void Awake()
        {
            if (m_circularArea == null)
                Debug.LogError("PlayerController : CircularArea == null", this);

            if (m_currentStats == null)
                Debug.LogError("PlayerController : PlayerStats == null", this);

            if (m_flightArea == null)
                Debug.LogError("PlayerController : FlightArea == null", this);

            if (m_flightDirection == null)
                Debug.LogError("PlayerController : FlightDirection == null", this);
        }

        //Debug
        public Vector2 GetMoveInput()
        {
            return m_moveInput;
        }

        private void OnEnable()
        {
            m_moveAction.action.Enable();
            m_accelerateAction.action.Enable();
            m_decelerateAction.action.Enable();
            m_firePrimaryAction.action.Enable();
            m_fireSecondaryAction.action.Enable();
            m_bombAction.action.Enable();
            m_pauseAction.action.Enable();
        }
        private void OnDisable()
        {
            m_moveAction.action.Disable();
            m_accelerateAction.action.Disable();
            m_decelerateAction.action.Disable();
            m_firePrimaryAction.action.Disable();
            m_fireSecondaryAction.action.Disable();
            m_bombAction.action.Disable();
            m_pauseAction.action.Disable();
        }
        private void Update()
        {
            m_moveInput = m_moveAction.action.ReadValue<Vector2>();
            MoveShipInArea();
        }

        // Renvoie une valeur entre -1 et +1
        public float GetAccelerationInput()
        {
            float accelerate = m_accelerateAction.action.ReadValue<float>();
            float decelerate = m_decelerateAction.action.ReadValue<float>();
            return accelerate - decelerate;
        }
        public bool IsFiringPrimary()
        {
            return m_firePrimaryAction.action.IsPressed();
        }
        public bool WasFireSecondaryPressed()
        {
            return m_fireSecondaryAction.action.WasPressedThisFrame();
        }
        public bool WasBombPressed()
        {
            return m_bombAction.action.WasPressedThisFrame();
        }
        public bool WasPausePressed()
        {
            return m_pauseAction.action.WasPressedThisFrame();
        }

        private Vector2 ApplyRecentering(Vector2 pos, Vector2 delta)
        {
            Vector2 center = Vector2.zero;

            if (m_circularArea != null)
                center = m_circularArea.Center;

            // Chronomètre "sans appui" pour chaque axe du plan
            if (Mathf.Abs(delta.x) > m_inputDeadZone)
                m_idleTimeY = 0f;
            else
                m_idleTimeY += Time.deltaTime;

            if (Mathf.Abs(delta.y) > m_inputDeadZone)
                m_idleTimeZ = 0f;
            else
                m_idleTimeZ += Time.deltaTime;

            // Lissage exponentiel : indépendant du framerate, ralentit en approchant du centre
            float blend = 1f - Mathf.Exp(-m_returnSharpness * Time.deltaTime);

            if (m_idleTimeY >= m_returnDelay)
                pos.x = Mathf.Lerp(pos.x, center.x, blend);

            if (m_idleTimeZ >= m_returnDelay)
                pos.y = Mathf.Lerp(pos.y, center.y, blend);

            return pos;
        }

        private void MoveShipInArea()
        {
            Vector3 local = transform.localPosition; // X Y Z
            Vector2 pos = new Vector2(local.y, local.z); // Y Z

            // convertit le stick en déplacement sur (Y, Z) selon FlightDirection
            Vector2 delta = m_moveInput;

            if (m_flightDirection != null)
                delta = m_flightDirection.ToPlaneDelta(m_moveInput);

            // déplacement voulu par le joueur
            pos += delta * m_currentStats.IdealSpeed * Time.deltaTime;

            // retour progressif au centre quand on ne pousse plus
            pos = ApplyRecentering(pos, delta);

            // verrouille dans le cercle
            if (m_circularArea != null)
                pos = m_circularArea.Clamp(pos);

            // x ne change pas, pos.x => Y, pos.y => Z
            transform.localPosition = new Vector3(local.x, pos.x, pos.y);
        }
    }
}