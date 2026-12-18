using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    public class CircularArea : MonoBehaviour
    {
        [Header("Area Parameter")]
        [SerializeField, FormerlySerializedAs("_center")] private Vector2 m_center = Vector2.zero; // (y, z) local, normalement (0, 0)
        [SerializeField, FormerlySerializedAs("_radius"), Min(0f)] private float m_radius = 10f;
        [SerializeField, FormerlySerializedAs("_color")] private Color m_color = Color.red;
        public Vector2 Center
        {
            get { return m_center; }
        }
        public float Radius
        {
            get { return m_radius; }
            set { m_radius = Mathf.Max(0f, value); }
        }
        public Color Color
        {
            get { return m_color; }
            set { m_color = value; }
        }

        // Return la position Y Z dans le cercle
        public Vector2 Clamp(Vector2 position)
        {
            return m_center + Vector2.ClampMagnitude(position - m_center, m_radius);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = m_color;
            Gizmos.matrix = transform.localToWorldMatrix;

            const int SEGMENTS = 60;
            float angleStep = 2f * Mathf.PI / SEGMENTS;

            for (int i = 0; i < SEGMENTS; i++)
            {
                float a1 = i * angleStep;
                float a2 = (i + 1) * angleStep;

                Vector3 p1 = new Vector3(0f, m_center.x + Mathf.Cos(a1) * m_radius, m_center.y + Mathf.Sin(a1) * m_radius);
                Vector3 p2 = new Vector3(0f, m_center.x + Mathf.Cos(a2) * m_radius, m_center.y + Mathf.Sin(a2) * m_radius);

                Gizmos.DrawLine(p1, p2);
            }
        }
    }
}