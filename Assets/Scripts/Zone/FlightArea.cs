using System.Collections.Generic;
using UnityEngine;

namespace RailShooter
{
    public class FlightArea : MonoBehaviour
    {
        [Header("Area Parameter")]
        [SerializeField] private Vector3 _center = Vector3.zero;
        [SerializeField] private Vector3 _size = new Vector3(100f, 16f, 9f);
        [SerializeField] private Color _color = Color.cyan;

        [Header("Zones")]
        [SerializeField] private Transform _startZone;
        [SerializeField] private Transform _endZone;

        [Header("Scroll Speed")]
        [SerializeField, Min(0f)] private float _baseScrollSpeed = 20f;
        [SerializeField, Min(0f)] private float _minSpeedMultiplier = 0.5f;
        [SerializeField, Min(1f)] private float _maxSpeedMultiplier = 1.5f;

        [Header("Flow force")]
        [SerializeField, Min(0f)] private float _flowStrength = 4f;

        private float _currentScrollSpeed;
        private readonly List<Obstacle> _obstacles = new List<Obstacle>();

        // Getter/Setter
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
        public Transform StartZone
        {
            get { return _startZone; }
        }

        public Transform EndZone
        {
            get { return _endZone; }
        }

        public Vector3 GetFlowDirection()
        {
            return (_endZone.position - _startZone.position).normalized;
        }

        public Vector3 GetStartWorldPosition(float y, float z)
        {
            return _startZone.TransformPoint(new Vector3(0f, y, z));
        }

        public bool IsPastEnd(Vector3 worldPosition)
        {
            return Vector3.Dot(worldPosition - _endZone.position, GetFlowDirection()) > 0f;
        }

        private void Awake()
        {
            _currentScrollSpeed = _baseScrollSpeed;
        }

        private void FixedUpdate()
        {
            // vitesse de déplacement des objets dans le couloir
            Vector3 targetVelocity = GetFlowDirection() * _currentScrollSpeed;

            for (int i = _obstacles.Count - 1; i >= 0; i--)
            {
                Obstacle obstacle = _obstacles[i];

                if (obstacle == null)
                {
                    _obstacles.RemoveAt(i);
                    continue;
                }

                if (IsBehindExit(obstacle.transform.position))
                {
                    _obstacles.RemoveAt(i);
                    Destroy(obstacle.gameObject);
                    continue;
                }

                // deplacement des obstacle vers le joueur
                Vector3 difference = targetVelocity - obstacle.Body.linearVelocity;
                obstacle.Body.AddForce(difference * _flowStrength, ForceMode.Acceleration);
            }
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

        /// <summary>
        /// Enregistre les obstacles dans le list
        /// </summary>
        /// <param name="obstacle"></param>
        public void Register(Obstacle obstacle)
        {
            if (!_obstacles.Contains(obstacle))
                _obstacles.Add(obstacle);
        }

        /// <summary>
        /// Fait l'inverse
        /// </summary>
        /// <param name="obstacle"></param>
        public void Unregister(Obstacle obstacle)
        {
            _obstacles.Remove(obstacle);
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