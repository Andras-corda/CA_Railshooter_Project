using UnityEngine;
using UnityEngine.InputSystem;

namespace RailShooter
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private PlayerStats _currentStats;

        [Header("Direction")]
        [SerializeField] private FlightDirection _flightDirection;

        [Header("Movement")]
        [SerializeField] private CircularArea _circularArea;
        [SerializeField] private FlightArea _flightArea;

        [Header("Auto recenter")]
        [SerializeField, Min(0f)] private float _returnSharpness = 4f;
        [SerializeField, Min(0f)] private float _returnDelay = 0.1f;
        [SerializeField, Min(0f)] private float _inputDeadZone = 0.1f;

        [Header("Input Manager")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _accelerateAction;
        [SerializeField] private InputActionReference _decelerateAction;
        [SerializeField] private InputActionReference _firePrimaryAction;
        [SerializeField] private InputActionReference _fireSecondaryAction;
        [SerializeField] private InputActionReference _bombAction;
        [SerializeField] private InputActionReference _pauseAction;

        private Vector2 _moveInput;
        private float _idleTimeY;
        private float _idleTimeZ;

        void Awake()
        {
            if (_circularArea == null)
                Debug.LogError("PlayerController : CircularArea == null", this);

            if (_currentStats == null)
                Debug.LogError("PlayerController : PlayerStats == null", this);

            if (_flightArea == null)
                Debug.LogError("PlayerController : FlightArea == null", this);

            if (_flightDirection == null)
                Debug.LogError("PlayerController : FlightDirection == null", this);
        }

        //Debug
        public Vector2 GetMoveInput()
        {
            return _moveInput;
        }

        private void OnEnable()
        {
            _moveAction.action.Enable();
            _accelerateAction.action.Enable();
            _decelerateAction.action.Enable();
            _firePrimaryAction.action.Enable();
            _fireSecondaryAction.action.Enable();
            _bombAction.action.Enable();
            _pauseAction.action.Enable();
        }
        private void OnDisable()
        {
            _moveAction.action.Disable();
            _accelerateAction.action.Disable();
            _decelerateAction.action.Disable();
            _firePrimaryAction.action.Disable();
            _fireSecondaryAction.action.Disable();
            _bombAction.action.Disable();
            _pauseAction.action.Disable();
        }
        private void Update()
        {
            _moveInput = _moveAction.action.ReadValue<Vector2>();
            MoveShipInArea();
        }

        // Renvoie une valeur entre -1 et +1
        public float GetAccelerationInput()
        {
            float accelerate = _accelerateAction.action.ReadValue<float>();
            float decelerate = _decelerateAction.action.ReadValue<float>();
            return accelerate - decelerate;
        }
        public bool IsFiringPrimary()
        {
            return _firePrimaryAction.action.IsPressed();
        }
        public bool WasFireSecondaryPressed()
        {
            return _fireSecondaryAction.action.WasPressedThisFrame();
        }
        public bool WasBombPressed()
        {
            return _bombAction.action.WasPressedThisFrame();
        }
        public bool WasPausePressed()
        {
            return _pauseAction.action.WasPressedThisFrame();
        }

        private Vector2 ApplyRecentering(Vector2 pos, Vector2 delta)
        {
            Vector2 center = Vector2.zero;

            if (_circularArea != null)
                center = _circularArea.Center;

            // Chronomètre "sans appui" pour chaque axe du plan
            if (Mathf.Abs(delta.x) > _inputDeadZone)
                _idleTimeY = 0f;
            else
                _idleTimeY += Time.deltaTime;

            if (Mathf.Abs(delta.y) > _inputDeadZone)
                _idleTimeZ = 0f;
            else
                _idleTimeZ += Time.deltaTime;

            // Lissage exponentiel : indépendant du framerate, ralentit en approchant du centre
            float blend = 1f - Mathf.Exp(-_returnSharpness * Time.deltaTime);

            if (_idleTimeY >= _returnDelay)
                pos.x = Mathf.Lerp(pos.x, center.x, blend);

            if (_idleTimeZ >= _returnDelay)
                pos.y = Mathf.Lerp(pos.y, center.y, blend);

            return pos;
        }

        private void MoveShipInArea()
        {
            Vector3 local = transform.localPosition; // X Y Z
            Vector2 pos = new Vector2(local.y, local.z); // Y Z

            // convertit le stick en déplacement sur (Y, Z) selon FlightDirection
            Vector2 delta = _moveInput;

            if (_flightDirection != null)
                delta = _flightDirection.ToPlaneDelta(_moveInput);

            // déplacement voulu par le joueur
            pos += delta * _currentStats.IdealSpeed * Time.deltaTime;

            // retour progressif au centre quand on ne pousse plus
            pos = ApplyRecentering(pos, delta);

            // verrouille dans le cercle
            if (_circularArea != null)
                pos = _circularArea.Clamp(pos);

            // x ne change pas, pos.x => Y, pos.y => Z
            transform.localPosition = new Vector3(local.x, pos.x, pos.y);
        }
    }
}