using UnityEngine;

namespace RailShooter
{
    public class CircularArea : MonoBehaviour
    {
        [Header("Area Parameter")]
        [SerializeField] private Vector3 _centerPoint = Vector3.zero; // Center of the Area (should be x=0;y=0;z=0)
        [SerializeField] private float _radius = 10f; // Radius in float (Default 10f)
        [SerializeField] private Color _color = Color.red;
        public Vector3 CenterPoint {  get { return _centerPoint; } set { _centerPoint = value; } }
        public float Radius { get { return _radius; } set { _radius = value; } }
        public Color Color { get { return _color; } set { _color = value; } }

        void LateUpdate()
        {
            Vector3 offset = transform.position - _centerPoint;
            Vector3 offsetXZ = Vector3.ClampMagnitude(new Vector3(0f, offset.y, offset.z), _radius);
            transform.position = new Vector3(transform.position.x, transform.position.y + offsetXZ.y, _centerPoint.z + offsetXZ.z);

        }

        /// <summary>
        /// Dessine les gizmos sur la scene (à faire en sorte que ce soit uniquement en vue dev)
        /// </summary>
        void OnDrawGizmos()
        {
            Gizmos.color = _color;
            int segments = 60;
            float angleStep = 360f / segments;

            for (int i = 0; i < segments; i++)
            {
                float a1 = Mathf.Deg2Rad * (i * angleStep);
                float a2 = Mathf.Deg2Rad * ((i + 1) * angleStep);

                Vector3 p1 = (_centerPoint + new Vector3(0, Mathf.Cos(a1) * _radius, Mathf.Sin(a1) * _radius));
                Vector3 p2 = (_centerPoint + new Vector3(0, Mathf.Cos(a2) * _radius, Mathf.Sin(a2) * _radius));

                Gizmos.DrawLine(p1, p2);
            }
        }
    
        
    }
}