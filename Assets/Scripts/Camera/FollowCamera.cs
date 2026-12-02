using UnityEngine;

namespace RailShooter
{
    [RequireComponent(typeof(Camera))]
    public class FollowCamera : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _target;
        [SerializeField] private Transform _flightArea;
        [SerializeField] private FlightDirection _flightDirectionScriptObj;
        [SerializeField] private PlayerController _playerControllerScript;

        [Header("Delay")]
        [SerializeField, Min(0f)] private float _followDelay = 0.25f;
        [SerializeField, Min(8)] private int _bufferCapacity = 256;

        [Header("Placement")]
        [SerializeField, Range(0f, 50f)] private float _distanceBehindTarget = 20f;
        [SerializeField, Range(1f, 5f)] private float _heightAbove = 1.5f;

        [Header("Orientation")]
        [SerializeField] private bool _lookAtPlayer = true;

        [Header("Follow")]
        [SerializeField, Range(0f, 1f)] private float _lateralFollow = 0.6f;    // combien la camera suit le joueur lateralement
        [SerializeField, Range(0f, 10f)] private float _rotationSharpness = 6f; // vitesse ou la camera tourne pour regarder le joueur

        [Header("Juice")]
        [SerializeField] private CameraJuiceSettings _juice = CameraJuiceSettings.Default;

        [Header("Debug")]
        [SerializeField] private bool _debugLogs = false;
        [SerializeField, Min(0.1f)] private float _statusInterval = 1f;
        [SerializeField] private bool _drawTrail = true;

        // Ring buffer
        private Vector3[] _samplePositions;
        private float[] _sampleTimes;
        private int _head;
        private int _count;

        // Etat
        private Camera _camera;
        private float _baseFov;
        private float _currentFov;
        private float _fovPunch;
        private float _currentRoll;
        private Vector2 _currentSway;
        private float _trauma;

        // Valeurs calculees a chaque frame
        private float _speedInput;
        private Vector2 _stickInput;
        private Vector3 _shakePosition;
        private Vector3 _shakeEuler;
        private Vector3 _smoothedLookPoint;
        private bool _lookPointReady;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _baseFov = _camera.fieldOfView;
            _currentFov = _baseFov;

            int size = Mathf.Max(2, _bufferCapacity);
            _samplePositions = new Vector3[size];
            _sampleTimes = new float[size];
            _head = 0;
            _count = 0;

            if (_target == null)
                Debug.LogError("FollowCamera : Target == null", this);

            if (_flightDirectionScriptObj == null)
                Debug.LogError("FollowCamera : FlightDirection == null", this);

            if (_playerControllerScript == null)
                Debug.LogWarning("FollowCamera : Player == null (les effets de juice sont désactivés)", this);
        }

        private void Start()
        {

            // Ajoute la position de debut dans le buffer
            if (_target != null)
                AddSample(Time.time, ToLocal(_target.position));
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;

            if (_target == null || _flightDirectionScriptObj == null || dt <= 0f)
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
            _speedInput = 0f;
            _stickInput = Vector2.zero;

            if (_playerControllerScript == null)
                return;

            _speedInput = _playerControllerScript.GetAccelerationInput();
            _stickInput = _playerControllerScript.GetMoveInput();

            // Appliquer l effet quand on lance une bombe
            if (_playerControllerScript.WasBombPressed())
            {
                AddShake(_juice.BombShake);
                _fovPunch = _juice.BombFovPunch;
            }

            // Appliquer l effet quand on tir (secondaire)
            if (_playerControllerScript.WasFireSecondaryPressed())
                AddShake(_juice.SecondaryShake);

            // Appliquer l effet quand on tir (primaire)
            if (_playerControllerScript.IsFiringPrimary())
                _trauma = Mathf.Max(_trauma, _juice.PrimaryFireShake);
        }

        private Vector3 UpdateFollowPosition()
        {
            AddSample(Time.time, ToLocal(_target.position));
            Vector3 delayedLocal = GetDelayedLocalPosition(Time.time - _followDelay);

            Vector3 forwardLocal = _flightDirectionScriptObj.GetForwardDirection();
            Vector3 upLocal = _flightDirectionScriptObj.GetUpDirection();

            // Suit seulement une partie des deplacements lateraux (plan Y, Z)
            Vector3 followLocal = new Vector3(delayedLocal.x, delayedLocal.y * _lateralFollow, delayedLocal.z * _lateralFollow);
            Vector3 baseLocal = followLocal - forwardLocal * _distanceBehindTarget + upLocal * _heightAbove;

            return ToWorld(baseLocal);
        }

        // Renvoie le point regarde par la camera
        private Vector3 UpdateLookPoint(Vector3 basePosition, float dt)
        {
            Vector3 desiredLookPoint;

            if (_lookAtPlayer)
                desiredLookPoint = _target.position;
            else
                desiredLookPoint = basePosition + GetWorldForward();

            if (!_lookPointReady || _rotationSharpness <= 0f)
                _smoothedLookPoint = desiredLookPoint;
            else
                _smoothedLookPoint = Vector3.Lerp(_smoothedLookPoint, desiredLookPoint, Smooth(_rotationSharpness, dt));

            _lookPointReady = true;

            if ((_smoothedLookPoint - basePosition).sqrMagnitude < 0.0001f)
                _smoothedLookPoint = basePosition + GetWorldForward();

            return _smoothedLookPoint;
        }

        // FOV
        private void UpdateFov(float dt)
        {
            float targetFov = _baseFov;

            if (_speedInput >= 0f)
                targetFov += _speedInput * _juice.FovBoostOnAccelerate * _juice.Intensity;
            else
                targetFov += _speedInput * _juice.FovReduceOnDecelerate * _juice.Intensity;

            _fovPunch = Mathf.MoveTowards(_fovPunch, 0f, _juice.FovPunchDecay * dt);
            targetFov += _fovPunch * _juice.Intensity;

            _currentFov = Mathf.Lerp(_currentFov, targetFov, Smooth(_juice.FovSharpness, dt));
            _camera.fieldOfView = _currentFov;
        }

        // Roll
        private void UpdateRoll(float dt)
        {
            float targetRoll = -_stickInput.x * _juice.MaxRoll * _juice.Intensity;
            _currentRoll = Mathf.Lerp(_currentRoll, targetRoll, Smooth(_juice.RollSharpness, dt));
        }

        // Sway
        private void UpdateSway(float dt)
        {
            Vector2 targetSway = _stickInput * _juice.SwayDistance * _juice.Intensity;
            _currentSway = Vector2.Lerp(_currentSway, targetSway, Smooth(_juice.SwaySharpness, dt));
        }

        // Shake
        private void UpdateShake(float dt)
        {
            _trauma = Mathf.Max(0f, _trauma - _juice.TraumaDecay * dt);

            float shake = _trauma * _trauma * _juice.Intensity;

            _shakePosition = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f) * (_juice.MaxShakeOffset * shake);

            float pitch = Random.Range(-1f, 1f) * _juice.MaxShakeAngle * shake;
            float yaw = Random.Range(-1f, 1f) * _juice.MaxShakeAngle * shake;
            float roll = Random.Range(-1f, 1f) * _juice.MaxShakeAngle * shake;

            _shakeEuler = new Vector3(pitch, yaw, roll);
        }

        private void ApplyToTransform(Vector3 basePosition, Vector3 lookPoint)
        {
            Vector3 localOffset = new Vector3(_currentSway.x, _currentSway.y, 0f) + _shakePosition;

            transform.position = basePosition;
            transform.LookAt(lookPoint, GetWorldUp());
            transform.Translate(localOffset, Space.Self);
            transform.Rotate(_shakeEuler.x, _shakeEuler.y, _currentRoll + _shakeEuler.z, Space.Self);
        }

        public void AddShake(float amount)
        {
            _trauma = Mathf.Clamp01(_trauma + amount);
        }

        // Ring buffer
        private void AddSample(float time, Vector3 localPosition)
        {
            _samplePositions[_head] = localPosition;
            _sampleTimes[_head] = time;

            _head = (_head + 1) % _samplePositions.Length;

            if (_count < _samplePositions.Length)
                _count++;
        }

        private int GetSampleIndex(int i)
        {
            int oldest = (_head - _count + _samplePositions.Length) % _samplePositions.Length;
            return (oldest + i) % _samplePositions.Length;
        }

        private Vector3 GetDelayedLocalPosition(float time)
        {
            if (_count == 0)
                return Vector3.zero;

            int oldest = GetSampleIndex(0);
            int newest = GetSampleIndex(_count - 1);

            if (time <= _sampleTimes[oldest])
                return _samplePositions[oldest];

            if (time >= _sampleTimes[newest])
                return _samplePositions[newest];

            // On remonte depuis le plus recent
            for (int i = _count - 1; i > 0; i--)
            {
                int newer = GetSampleIndex(i);
                int older = GetSampleIndex(i - 1);

                if (_sampleTimes[older] <= time)
                {
                    float span = _sampleTimes[newer] - _sampleTimes[older];
                    float blend = 0f;

                    if (span > 0f)
                        blend = (time - _sampleTimes[older]) / span;

                    return Vector3.Lerp(_samplePositions[older], _samplePositions[newer], blend);
                }
            }

            return _samplePositions[oldest];
        }
        private Vector3 ToLocal(Vector3 worldPosition)
        {
            if (_flightArea == null)
                return worldPosition;

            return _flightArea.InverseTransformPoint(worldPosition);
        }

        private Vector3 ToWorld(Vector3 localPosition)
        {
            if (_flightArea == null)
                return localPosition;

            return _flightArea.TransformPoint(localPosition);
        }

        private Vector3 ToWorldDirection(Vector3 localDirection)
        {
            if (_flightArea == null)
                return localDirection;

            return _flightArea.TransformDirection(localDirection);
        }

        private Vector3 GetWorldForward()
        {
            return ToWorldDirection(_flightDirectionScriptObj.GetForwardDirection());
        }

        private Vector3 GetWorldUp()
        {
            return ToWorldDirection(_flightDirectionScriptObj.GetUpDirection());
        }

        private float Smooth(float sharpness, float dt)
        {
            return 1f - Mathf.Exp(-sharpness * dt);
        }

    }
}