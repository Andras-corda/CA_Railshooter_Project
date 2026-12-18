using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    public enum EPlaneAxis
    {
        Y,
        Z
    }

    [CreateAssetMenu(fileName = "FlightDirection", menuName = "RailShooter/Flight Direction")]
    public class FlightDirection : ScriptableObject
    {
        [Header("Plan de déplacement (Y, Z)")]
        [SerializeField, FormerlySerializedAs("_verticalAxis")] private EPlaneAxis m_verticalAxis = EPlaneAxis.Y;
        [SerializeField, FormerlySerializedAs("_invertHorizontal")] private bool m_invertHorizontal = false;
        [SerializeField, FormerlySerializedAs("_invertVertical")] private bool m_invertVertical = false;

        public EPlaneAxis VerticalAxis
        {
            get { return m_verticalAxis; }
        }

        /// <summary>
        /// Direction du rail (vers l'avant), en espace local de FlightArea.
        /// </summary>
        public Vector3 GetForwardDirection()
        {
            return Vector3.right;
        }

        /// <summary>
        /// Direction du "haut", en espace local de FlightArea.
        /// </summary>
        public Vector3 GetUpDirection()
        {
            if (m_verticalAxis == EPlaneAxis.Y)
                return Vector3.up;

            return Vector3.forward;
        }

        /// <summary>
        /// Direction de la "droite" pour quelqu'un qui regarde vers l'avant (+X),
        /// en espace local de FlightArea.
        /// </summary>
        public Vector3 GetRightDirection()
        {
            if (m_verticalAxis == EPlaneAxis.Y)
                return Vector3.back;   // haut = Y, avant = X  =>  droite = -Z

            return Vector3.up;         // haut = Z, avant = X  =>  droite = +Y
        }

        /// <summary>
        /// Convertit le stick (x = droite/gauche, y = haut/bas) en déplacement (Y, Z).
        /// </summary>
        public Vector2 ToPlaneDelta(Vector2 input)
        {
            float horizontal = input.x;
            float vertical = input.y;

            if (m_invertHorizontal)
                horizontal = -horizontal;

            if (m_invertVertical)
                vertical = -vertical;

            if (m_verticalAxis == EPlaneAxis.Y)
                return new Vector2(vertical, -horizontal);   // (Y, Z)

            return new Vector2(horizontal, vertical);        // (Y, Z)
        }
    }
}
