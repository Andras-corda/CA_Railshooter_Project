using UnityEngine;

namespace RailShooter
{
    public class FlightArea : MonoBehaviour
    {
        [Header("Area Parameter")]
        [SerializeField] private Vector3 _center = Vector3.zero;
        [SerializeField] private Vector3 _size = new Vector3(100f, 16f, 9f);
        [SerializeField] private Color _color = Color.cyan;

        [Header("Scroll Speed")]
        [SerializeField, Min(0f)] private float _baseScrollSpeed = 20f;
        [SerializeField, Min(0f)] private float _minSpeedMultiplier = 0.5f;
        [SerializeField, Min(1f)] private float _maxSpeedMultiplier = 1.5f;

        private float _currentScrollSpeed;

        public Vector3 Center
        {
            get { return _center; }
        }

        public Vector3 Size
        {
            get { return _size; }
        }

        public float CurrentScrollSpeed
        {
            get { return _currentScrollSpeed; }
        }

        private void Awake()
        {
            _currentScrollSpeed = _baseScrollSpeed;
        }
        private void OnValidate()
        {
            _size.x = Mathf.Max(0f, _size.x);
            _size.y = Mathf.Max(0f, _size.y);
            _size.z = Mathf.Max(0f, _size.z);
        }

        public void SetThrottle(float throttle)
        {
            float multiplier = 1f;

            if (throttle >= 0f)
                multiplier = Mathf.Lerp(1f, _maxSpeedMultiplier, throttle);
            else
                multiplier = Mathf.Lerp(1f, _minSpeedMultiplier, -throttle);

            _currentScrollSpeed = _baseScrollSpeed * multiplier;
        }
        public Vector3 GetFlowDirection()
        {
            return -transform.right;
        }
        public Vector3 GetEntryWorldPosition(float y, float z)
        {
            float entryX = _center.x + _size.x * 0.5f;
            return transform.TransformPoint(new Vector3(entryX, y, z));
        }

        /// <summary>
        /// Vérifie que le monde est dans la boite
        /// </summary>
        /// <param name="wP"></param>
        /// <returns></returns>
        public bool Contains(Vector3 wP)
        {
            Vector3 local = transform.InverseTransformPoint(wP) - _center;
            Vector3 half = _size * 0.5f;

            return Mathf.Abs(local.x) <= half.x
                && Mathf.Abs(local.y) <= half.y
                && Mathf.Abs(local.z) <= half.z;
        }
        /// <summary>
        /// Vrai si la position monde est passee derriere la face de sortie
        /// </summary>
        /// <param name="wP"></param>
        /// <returns></returns>
        public bool IsBehindExit(Vector3 wP)
        {
            Vector3 local = transform.InverseTransformPoint(wP);
            float exitX = _center.x - _size.x * 0.5f;
            return local.x < exitX;
        }

        private void OnDrawGizmos()
        {
            Gizmos.matrix = transform.localToWorldMatrix;

            // La boîte
            Gizmos.color = _color;
            Gizmos.DrawWireCube(_center, _size);

            // Face d'entrée en vert, face de sortie en rouge
            Vector3 faceSize = new Vector3(0f, _size.y, _size.z);

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(_center + new Vector3(_size.x * 0.5f, 0f, 0f), faceSize);

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(_center - new Vector3(_size.x * 0.5f, 0f, 0f), faceSize);
        }
    }
}