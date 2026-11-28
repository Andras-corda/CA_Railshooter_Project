using UnityEngine;

namespace RailShooter
{
    public class FollowCamera : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform _target;      
        [SerializeField] private Transform _reference;  // FlightArea

        [Header("Delay")]
        [SerializeField, Min(0f)] private float _delay = 0.25f;     // secondes de retard
        [SerializeField, Min(8)] private int _bufferCapacity = 255;

        [Header("Direction")]
        [SerializeField] private FlightDirection _flightDirection;

        [Header("Placement")]
        [SerializeField, Min(0f)] private float _distanceBehind = 10f;
        [SerializeField] private float _heightAbove = 2f;

        [Header("Orientation")]
        [SerializeField] private bool _lookAtPlayer = true;

        private RingBufferPosition _buffer;

        public RingBufferPosition Buffer
        {
            get { return _buffer; }
        }

        public float Delay
        {
            get { return _delay; }
        }

        public Transform Target
        {
            get { return _target; }
        }

        public Transform Reference
        {
            get { return _reference; }
        }

        public Vector3 GetWorldUp()
        {
            if (_flightDirection == null)
                return Vector3.up;

            return ToWorldDirection(_flightDirection.GetUpDirection());
        }

        // Position (monde) que le buffer donne pour l'instant T
        public Vector3 GetDelayedWorldPosition()
        {
            if (_buffer == null)
                return transform.position;

            return ToWorld(_buffer.GetAtTime(Time.time - _delay));
        }

        private void Awake()
        {
            _buffer = new RingBufferPosition(_bufferCapacity);

            if (_target == null)
                Debug.LogError("DelayedFollowCamera : Target == null", this);

            if (_flightDirection == null)
                Debug.LogError("DelayedFollowCamera : FlightDirection == null", this);
        }

        private void Start()
        {
            //if (_target != null)
            //    _buffer.Add(Time.time, ToLocal(_target.position));
        }

        // on lit la position du joueur après son déplacement dans Update
        private void LateUpdate()
        {
            if (_target == null || _flightDirection == null)
                return;

            _buffer.Add(Time.time, ToLocal(_target.position));

            Vector3 delayedLocal = _buffer.GetAtTime(Time.time - _delay);

            Vector3 forwardLocal = _flightDirection.GetForwardDirection();
            Vector3 upLocal = _flightDirection.GetUpDirection();

            Vector3 cameraLocal = delayedLocal - forwardLocal * _distanceBehind + upLocal * _heightAbove;
            transform.position = ToWorld(cameraLocal);

            Vector3 up = ToWorldDirection(upLocal);

            if (_lookAtPlayer)
            {
                Vector3 toTarget = _target.position - transform.position;

                if (toTarget.sqrMagnitude > 0.0001f)
                    transform.rotation = Quaternion.LookRotation(toTarget, up);
            }
            else
            {
                transform.rotation = Quaternion.LookRotation(ToWorldDirection(forwardLocal), up);
            }
        }

        private Vector3 ToLocal(Vector3 worldPosition)
        {
            if (_reference == null)
                return worldPosition;

            return _reference.InverseTransformPoint(worldPosition);
        }

        private Vector3 ToWorld(Vector3 localPosition)
        {
            if (_reference == null)
                return localPosition;

            return _reference.TransformPoint(localPosition);
        }

        private Vector3 ToWorldDirection(Vector3 localDirection)
        {
            if (_reference == null)
                return localDirection;

            return _reference.TransformDirection(localDirection);
        }
    }
}
