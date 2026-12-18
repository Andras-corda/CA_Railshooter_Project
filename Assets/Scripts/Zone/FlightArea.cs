using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    public class FlightArea : MonoBehaviour
    {
        [Header("Area Parameter")]
        [SerializeField, FormerlySerializedAs("_center")] private Vector3 m_center = Vector3.zero;
        [SerializeField, FormerlySerializedAs("_size")] private Vector3 m_size = new Vector3(100f, 16f, 9f);
        [SerializeField, FormerlySerializedAs("_color")] private Color m_color = Color.cyan;

        [Header("Zones")]
        [SerializeField, FormerlySerializedAs("_startZone")] private Transform m_startZone;
        [SerializeField, FormerlySerializedAs("_endZone")] private Transform m_endZone;

        [Header("Scroll Speed")]
        [SerializeField, FormerlySerializedAs("_baseScrollSpeed"), Min(0f)] private float m_baseScrollSpeed = 20f;
        [SerializeField, FormerlySerializedAs("_minSpeedMultiplier"), Min(0f)] private float m_minSpeedMultiplier = 0.5f;
        [SerializeField, FormerlySerializedAs("_maxSpeedMultiplier"), Min(1f)] private float m_maxSpeedMultiplier = 1.5f;

        [Header("Flow force")]
        [SerializeField, FormerlySerializedAs("_flowStrength"), Min(0f)] private float m_flowStrength = 4f;

        private float m_currentScrollSpeed;
        private readonly List<Obstacle> m_obstacles = new List<Obstacle>();

        // Getter/Setter
        public Vector3 Center
        {
            get { return m_center; }
        }

        public Vector3 Size
        {
            get { return m_size; }
        }

        public float CurrentScrollSpeed
        {
            get { return m_currentScrollSpeed; }
        }
        public Transform StartZone
        {
            get { return m_startZone; }
        }

        public Transform EndZone
        {
            get { return m_endZone; }
        }

        public Vector3 GetFlowDirection()
        {
            return (m_endZone.position - m_startZone.position).normalized;
        }

        public Vector3 GetStartWorldPosition(float y, float z)
        {
            return m_startZone.TransformPoint(new Vector3(0f, y, z));
        }

        public bool IsPastEnd(Vector3 worldPosition)
        {
            return Vector3.Dot(worldPosition - m_endZone.position, GetFlowDirection()) > 0f;
        }

        private void Awake()
        {
            m_currentScrollSpeed = m_baseScrollSpeed;
        }

        private void FixedUpdate()
        {
            // vitesse de déplacement des objets dans le couloir
            Vector3 targetVelocity = GetFlowDirection() * m_currentScrollSpeed;

            for (int i = m_obstacles.Count - 1; i >= 0; i--)
            {
                Obstacle obstacle = m_obstacles[i];

                if (obstacle == null)
                {
                    m_obstacles.RemoveAt(i);
                    continue;
                }

                if (IsBehindExit(obstacle.transform.position))
                {
                    m_obstacles.RemoveAt(i);
                    Destroy(obstacle.gameObject);
                    continue;
                }

                // deplacement des obstacle vers le joueur
                Vector3 difference = targetVelocity - obstacle.Body.linearVelocity;
                obstacle.Body.AddForce(difference * m_flowStrength, ForceMode.Acceleration);
            }
        }

        private void OnValidate()
        {
            m_size.x = Mathf.Max(0f, m_size.x);
            m_size.y = Mathf.Max(0f, m_size.y);
            m_size.z = Mathf.Max(0f, m_size.z);
        }

        public void SetThrottle(float throttle)
        {
            float multiplier = 1f;

            if (throttle >= 0f)
                multiplier = Mathf.Lerp(1f, m_maxSpeedMultiplier, throttle);
            else
                multiplier = Mathf.Lerp(1f, m_minSpeedMultiplier, -throttle);

            m_currentScrollSpeed = m_baseScrollSpeed * multiplier;
        }
        public Vector3 GetEntryWorldPosition(float y, float z)
        {
            float entryX = m_center.x + m_size.x * 0.5f;
            return transform.TransformPoint(new Vector3(entryX, y, z));
        }

        /// <summary>
        /// Vérifie que le monde est dans la boite
        /// </summary>
        /// <param name="wP"></param>
        /// <returns></returns>
        public bool Contains(Vector3 wP)
        {
            Vector3 local = transform.InverseTransformPoint(wP) - m_center;
            Vector3 half = m_size * 0.5f;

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
            float exitX = m_center.x - m_size.x * 0.5f;
            return local.x < exitX;
        }

        /// <summary>
        /// Enregistre les obstacles dans le list
        /// </summary>
        /// <param name="obstacle"></param>
        public void Register(Obstacle obstacle)
        {
            if (!m_obstacles.Contains(obstacle))
                m_obstacles.Add(obstacle);
        }

        /// <summary>
        /// Fait l'inverse
        /// </summary>
        /// <param name="obstacle"></param>
        public void Unregister(Obstacle obstacle)
        {
            m_obstacles.Remove(obstacle);
        }


        private void OnDrawGizmos()
        {
            Gizmos.matrix = transform.localToWorldMatrix;

            // La boîte
            Gizmos.color = m_color;
            Gizmos.DrawWireCube(m_center, m_size);

            // Face d'entrée en vert, face de sortie en rouge
            Vector3 faceSize = new Vector3(0f, m_size.y, m_size.z);

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(m_center + new Vector3(m_size.x * 0.5f, 0f, 0f), faceSize);

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(m_center - new Vector3(m_size.x * 0.5f, 0f, 0f), faceSize);
        }
    }
}