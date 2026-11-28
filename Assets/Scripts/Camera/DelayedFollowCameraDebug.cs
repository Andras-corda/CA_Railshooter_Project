using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Debug de la caméra retardée : détecte les anomalies, écrit des logs
    /// et dessine la trajectoire enregistrée dans la Scene view.
    /// </summary>
    [DefaultExecutionOrder(100)] // s'exécute après DelayedFollowCamera
    [RequireComponent(typeof(FollowCamera))]
    public class DelayedFollowCameraDebug : MonoBehaviour
    {
        private const int WarnFrameSpike = 0;
        private const int WarnInvalid = 1;
        private const int WarnCameraSpeed = 2;
        private const int WarnCameraTurn = 3;
        private const int WarnTargetJump = 4;
        private const int WarnTooClose = 5;
        private const int WarnLookAlignedWithUp = 6;
        private const int WarnBufferTooSmall = 7;
        private const int WarnRoll = 8;
        private const int WarnCount = 9;

        [Header("Logs")]
        [SerializeField] private bool _logStatus = true;
        [SerializeField, Min(0.1f)] private float _statusInterval = 1f;
        [SerializeField, Min(0.1f)] private float _warningCooldown = 1f;
        [SerializeField] private bool _showOnScreen = true;

        [Header("Seuils d'anomalie")]
        [SerializeField, Min(0.001f)] private float _maxFrameTime = 0.1f;
        [SerializeField, Min(0.1f)] private float _maxCameraSpeed = 60f;
        [SerializeField, Min(1f)] private float _maxCameraTurnSpeed = 240f;
        [SerializeField, Min(0.1f)] private float _maxTargetSpeed = 60f;
        [SerializeField, Min(0.1f)] private float _minDistanceToTarget = 1f;
        [SerializeField, Range(1f, 30f)] private float _minLookAngleFromUp = 8f;
        [SerializeField, Range(1f, 45f)] private float _maxRoll = 5f;

        [Header("Gizmos")]
        [SerializeField] private bool _drawTrail = true;

        private FollowCamera _camera;
        private float[] _nextWarningTime;
        private float _nextStatusTime;
        private float _startTime;
        private bool _hasLast;
        private Vector3 _lastCameraPosition;
        private Quaternion _lastCameraRotation;
        private Vector3 _lastTargetPosition;
        private string _hudText = "";

        private void Awake()
        {
            _camera = GetComponent<FollowCamera>();
            _nextWarningTime = new float[WarnCount];
        }

        private void Start()
        {
            _startTime = Time.time;
            LogSetup();
        }

        private void LogSetup()
        {
            Transform target = _camera.Target;
            RingBufferPosition buffer = _camera.Buffer;

            if (target == null || buffer == null)
            {
                Debug.LogWarning("[CamDebug] Target ou buffer manquant : rien à surveiller.", this);
                return;
            }

            Debug.Log("[CamDebug] Cible = '" + target.name + "' | délai = " + _camera.Delay.ToString("F2")
                + " s | tampon = " + buffer.Capacity + " entrées (minimum conseillé à 144 fps : "
                + Mathf.CeilToInt(_camera.Delay * 144f) + ")", this);

            if (transform.IsChildOf(target))
                Debug.LogWarning("[CamDebug] La caméra est ENFANT du joueur : elle ne devrait pas l'être.", this);

            // Liste des composants de la caméra
            Component[] components = GetComponents<Component>();
            string list = "";

            for (int i = 0; i < components.Length; i++)
            {
                if (components[i] == null)
                    continue;

                list += components[i].GetType().Name;

                if (i < components.Length - 1)
                    list += ", ";
            }

            Debug.Log("[CamDebug] Composants sur la caméra : " + list, this);
        }

        private void LateUpdate()
        {
            Transform target = _camera.Target;
            RingBufferPosition buffer = _camera.Buffer;

            if (target == null || buffer == null)
                return;

            Vector3 cameraPosition = transform.position;
            Quaternion cameraRotation = transform.rotation;
            Vector3 targetPosition = target.position;

            float dt = Time.deltaTime;
            float frameTime = Time.unscaledDeltaTime;

            if (IsInvalid(cameraPosition) || IsInvalid(targetPosition))
            {
                Warn(WarnInvalid, "Position invalide (NaN / Infinity) : caméra = " + cameraPosition
                    + ", joueur = " + targetPosition);
            }

            if (frameTime > _maxFrameTime)
            {
                Warn(WarnFrameSpike, "Pic de frame : " + (frameTime * 1000f).ToString("F0")
                    + " ms. Le buffer reçoit moins d'échantillons, la caméra peut saccader.");
            }

            float cameraSpeed = 0f;
            float targetSpeed = 0f;

            if (_hasLast && dt > 0f)
            {
                cameraSpeed = Vector3.Distance(cameraPosition, _lastCameraPosition) / dt;
                targetSpeed = Vector3.Distance(targetPosition, _lastTargetPosition) / dt;
                float turnSpeed = Quaternion.Angle(cameraRotation, _lastCameraRotation) / dt;

                if (cameraSpeed > _maxCameraSpeed)
                {
                    Warn(WarnCameraSpeed, "Caméra trop rapide : " + cameraSpeed.ToString("F0")
                        + " u/s (position " + cameraPosition.ToString("F2") + ", joueur "
                        + targetPosition.ToString("F2") + ", tampon " + buffer.Count + "/" + buffer.Capacity + ")");
                }

                if (turnSpeed > _maxCameraTurnSpeed)
                {
                    Warn(WarnCameraTurn, "Caméra pivote trop vite : " + turnSpeed.ToString("F0")
                        + " °/s (distance au joueur = " + Vector3.Distance(cameraPosition, targetPosition).ToString("F2") + ")");
                }

                if (targetSpeed > _maxTargetSpeed)
                {
                    Warn(WarnTargetJump, "Le joueur a bougé de " + (targetSpeed * dt).ToString("F2")
                        + " en une frame (" + targetSpeed.ToString("F0") + " u/s) : téléportation ou saut de position ?");
                }
            }

            Vector3 toTarget = targetPosition - cameraPosition;
            float distance = toTarget.magnitude;
            Vector3 worldUp = _camera.GetWorldUp();

            if (distance < _minDistanceToTarget)
            {
                Warn(WarnTooClose, "Caméra trop proche du joueur : " + distance.ToString("F2")
                    + " u. La rotation LookAt devient instable.");
            }
            else
            {
                float lookAngle = Vector3.Angle(toTarget, worldUp);

                if (lookAngle < _minLookAngleFromUp || lookAngle > 180f - _minLookAngleFromUp)
                {
                    Warn(WarnLookAlignedWithUp, "La caméra regarde presque parallèlement à l'axe haut (angle "
                        + lookAngle.ToString("F1") + "°) : elle peut basculer ou tourner brusquement.");
                }
            }

            float rollSin = Mathf.Clamp(Vector3.Dot(transform.right, worldUp), -1f, 1f);
            float roll = Mathf.Asin(rollSin) * Mathf.Rad2Deg;

            if (Mathf.Abs(roll) > _maxRoll)
            {
                Warn(WarnRoll, "Inclinaison de l'horizon : " + roll.ToString("F1")
                    + "°. Un autre script ou un parent modifie-t-il la caméra ?");
            }

            bool warmedUp = Time.time - _startTime > _camera.Delay + 0.1f;

            if (warmedUp && (Time.time - _camera.Delay) < buffer.OldestTime)
            {
                Warn(WarnBufferTooSmall, "Tampon trop petit : il couvre " + (buffer.NewestTime - buffer.OldestTime).ToString("F2")
                    + " s pour un délai de " + _camera.Delay.ToString("F2")
                    + " s. Le délai réel est plus court que prévu : augmente Buffer Capacity.");
            }

            if (Time.unscaledTime >= _nextStatusTime)
            {
                _nextStatusTime = Time.unscaledTime + _statusInterval;

                float coverage = buffer.NewestTime - buffer.OldestTime;
                float lag = Vector3.Distance(targetPosition, _camera.GetDelayedWorldPosition());

                _hudText = "[CamDebug] fps " + (1f / Mathf.Max(frameTime, 0.0001f)).ToString("F0")
                    + " | tampon " + buffer.Count + "/" + buffer.Capacity
                    + " (couvre " + coverage.ToString("F2") + " s, délai " + _camera.Delay.ToString("F2") + " s)"
                    + "\ndistance caméra-joueur " + distance.ToString("F2")
                    + " | décalage joueur/position retardée " + lag.ToString("F2")
                    + "\nvitesse caméra " + cameraSpeed.ToString("F1") + " u/s | vitesse joueur " + targetSpeed.ToString("F1") + " u/s";

                if (_logStatus)
                    Debug.Log(_hudText.Replace("\n", " | "), this);
            }

            _lastCameraPosition = cameraPosition;
            _lastCameraRotation = cameraRotation;
            _lastTargetPosition = targetPosition;
            _hasLast = true;
        }

        private void Warn(int kind, string message)
        {
            if (Time.unscaledTime < _nextWarningTime[kind])
                return;

            _nextWarningTime[kind] = Time.unscaledTime + _warningCooldown;
            Debug.LogWarning("[CamDebug] " + message, this);
        }

        private bool IsInvalid(Vector3 v)
        {
            return float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z)
                || float.IsInfinity(v.x) || float.IsInfinity(v.y) || float.IsInfinity(v.z);
        }

        private void OnGUI()
        {
            if (!_showOnScreen || _hudText == "")
                return;

            GUI.Label(new Rect(10f, 10f, 900f, 90f), _hudText);
        }

        private Vector3 ToWorld(Vector3 local)
        {
            Transform reference = _camera.Reference;

            if (reference == null)
                return local;

            return reference.TransformPoint(local);
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying || _camera == null || _camera.Buffer == null || _camera.Target == null)
                return;

            RingBufferPosition buffer = _camera.Buffer;

            // Trajectoire jaune
            if (_drawTrail && buffer.Count > 1)
            {
                Gizmos.color = Color.yellow;

                for (int i = 0; i < buffer.Count - 1; i++)
                    Gizmos.DrawLine(ToWorld(buffer.GetPosition(i)), ToWorld(buffer.GetPosition(i + 1)));
            }

            // Position actuelle vert
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_camera.Target.position, 0.4f);

            // Position retardée cyan
            Vector3 delayed = _camera.GetDelayedWorldPosition();
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(delayed, 0.4f);
            Gizmos.DrawLine(delayed, transform.position);

            Gizmos.color = Color.white;
            Gizmos.DrawLine(transform.position, _camera.Target.position);
        }
    }
}