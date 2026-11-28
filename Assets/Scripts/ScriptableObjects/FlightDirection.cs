using UnityEngine;

namespace RailShooter
{
    public enum PlaneAxis
    {
        Y,
        Z
    }

    [CreateAssetMenu(fileName = "FlightDirection", menuName = "RailShooter/Flight Direction")]
    public class FlightDirection : ScriptableObject
    {
        [Header("Plan de déplacement (Y, Z)")]
        [SerializeField] private PlaneAxis _verticalAxis = PlaneAxis.Y;
        [SerializeField] private bool _invertHorizontal = false;
        [SerializeField] private bool _invertVertical = false;

        public PlaneAxis VerticalAxis
        {
            get { return _verticalAxis; }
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
            if (_verticalAxis == PlaneAxis.Y)
                return Vector3.up;

            return Vector3.forward;
        }

        /// <summary>
        /// Direction de la "droite" pour quelqu'un qui regarde vers l'avant (+X),
        /// en espace local de FlightArea.
        /// </summary>
        public Vector3 GetRightDirection()
        {
            if (_verticalAxis == PlaneAxis.Y)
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

            if (_invertHorizontal)
                horizontal = -horizontal;

            if (_invertVertical)
                vertical = -vertical;

            if (_verticalAxis == PlaneAxis.Y)
                return new Vector2(vertical, -horizontal);   // (Y, Z)

            return new Vector2(horizontal, vertical);        // (Y, Z)
        }
    }
}
