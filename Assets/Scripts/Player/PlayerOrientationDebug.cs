using UnityEngine;

namespace RailShooter
{
    public class PlayerOrientationDebug : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FlightDirection _flightDirection;
        [SerializeField] private FlightArea _flightArea;
        [SerializeField] private Camera _viewCamera; // si vide, Camera.main

        [Header("Debug")]
        [SerializeField, Min(0.05f)] private float _logInterval = 0.5f;
        [SerializeField] private bool _logWhenIdle = false;
        [SerializeField, Min(0.1f)] private float _rayLength = 5f;

        private PlayerController _player;
        private Vector3 _lastWorldPosition;
        private Vector3 _lastLocalPosition;
        private float _nextLogTime;

        private void Awake()
        {
            _player = GetComponent<PlayerController>();

            if (_viewCamera == null)
                _viewCamera = Camera.main;

            if (_flightDirection == null)
                Debug.LogError("PlayerOrientationDebug : FlightDirection == null", this);

            if (_flightArea == null)
                Debug.LogError("PlayerOrientationDebug : FlightArea == null", this);
        }

        private void Start()
        {
            _lastWorldPosition = transform.position;
            _lastLocalPosition = transform.localPosition;

            LogConventions();
        }

        private void LogConventions()
        {
            if (_flightDirection == null || _flightArea == null)
                return;

            Debug.Log("[Orientation] Axe vertical (local) = " + _flightDirection.VerticalAxis, this);
            Debug.Log("[Orientation] Avant du rail (monde) = " + GetForwardWorld().ToString("F2"), this);
            Debug.Log("[Orientation] Haut (monde) = " + GetUpWorld().ToString("F2"), this);
            Debug.Log("[Orientation] Droite (monde) = " + GetRightWorld().ToString("F2"), this);
            Debug.Log("[Orientation] Avant du vaisseau (monde) = " + transform.forward.ToString("F2"), this);

            if (_viewCamera != null)
                Debug.Log("[Orientation] Caméra regarde vers (monde) = " + _viewCamera.transform.forward.ToString("F2"), this);
        }

        private void Update()
        {
            if (_flightDirection == null || _flightArea == null)
                return;

            DrawAxes();

            // Déplacement depuis la frame précédente
            Vector3 worldMove = transform.position - _lastWorldPosition;
            Vector3 localMove = transform.localPosition - _lastLocalPosition;

            _lastWorldPosition = transform.position;
            _lastLocalPosition = transform.localPosition;

            if (Time.time < _nextLogTime)
                return;

            Vector2 input = _player.GetMoveInput();
            bool idle = input.sqrMagnitude < 0.0001f;

            if (idle && !_logWhenIdle)
                return;

            _nextLogTime = Time.time + _logInterval;

            Debug.Log("[Orientation] Stick = " + input.ToString("F2")
                + " | Déplacement local (Y, Z) = (" + localMove.y.ToString("F3") + ", " + localMove.z.ToString("F3") + ")"
                + " | Selon FlightDirection : " + DescribeAgainst(worldMove, GetUpWorld(), GetRightWorld())
                + " | À l'écran : " + DescribeOnScreen(worldMove), this);
        }

        private void DrawAxes()
        {
            Vector3 origin = transform.position;

            Debug.DrawRay(origin, GetForwardWorld() * _rayLength, Color.blue);
            Debug.DrawRay(origin, GetUpWorld() * _rayLength, Color.green);
            Debug.DrawRay(origin, GetRightWorld() * _rayLength, Color.red);
            Debug.DrawRay(origin, transform.forward * _rayLength, Color.yellow);
        }

        private string DescribeOnScreen(Vector3 worldMove)
        {
            if (_viewCamera == null)
                return "(pas de caméra)";

            return DescribeAgainst(worldMove, _viewCamera.transform.up, _viewCamera.transform.right);
        }

        private string DescribeAgainst(Vector3 worldMove, Vector3 up, Vector3 right)
        {
            if (worldMove.sqrMagnitude < 0.0000001f)
                return "immobile";

            float upAmount = Vector3.Dot(worldMove, up);
            float rightAmount = Vector3.Dot(worldMove, right);
            float threshold = 0.0001f;

            string result = "";

            if (upAmount > threshold)
                result += "HAUT ";
            else if (upAmount < -threshold)
                result += "BAS ";

            if (rightAmount > threshold)
                result += "DROITE";
            else if (rightAmount < -threshold)
                result += "GAUCHE";

            if (result == "")
                return "autre direction";

            return result;
        }

        private Vector3 GetForwardWorld()
        {
            return _flightArea.transform.TransformDirection(_flightDirection.GetForwardDirection());
        }

        private Vector3 GetUpWorld()
        {
            return _flightArea.transform.TransformDirection(_flightDirection.GetUpDirection());
        }

        private Vector3 GetRightWorld()
        {
            return _flightArea.transform.TransformDirection(_flightDirection.GetRightDirection());
        }
    }
}