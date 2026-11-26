using UnityEngine;

namespace RailShooter
{
    public class CircularArea : MonoBehaviour
    {
        [Header("Area Parameter")]
        [SerializeField] private Vector2 _center = Vector2.zero; // (y, z) local, normalement (0, 0)
        [SerializeField, Min(0f)] private float _radius = 10f;
        [SerializeField] private Color _color = Color.red;
        public Vector2 Center => _center;
        public float Radius
        {
            get => _radius;
            set => _radius = Mathf.Max(0f, value);
        }
        public Color Color
        {
            get => _color;
            set => _color = value;
        }

        // Return la position Y Z dans le cercle
        public Vector2 Clamp(Vector2 position)
        {
            return _center + Vector2.ClampMagnitude(position - _center, _radius);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = _color;
            Gizmos.matrix = transform.localToWorldMatrix;

            const int segments = 60;
            float angleStep = 2f * Mathf.PI / segments;

            for (int i = 0; i < segments; i++)
            {
                float a1 = i * angleStep;
                float a2 = (i + 1) * angleStep;

                Vector3 p1 = new Vector3(0f, _center.x + Mathf.Cos(a1) * _radius, _center.y + Mathf.Sin(a1) * _radius);
                Vector3 p2 = new Vector3(0f, _center.x + Mathf.Cos(a2) * _radius, _center.y + Mathf.Sin(a2) * _radius);

                Gizmos.DrawLine(p1, p2);
            }
        }
    }
}