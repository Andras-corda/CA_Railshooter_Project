using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    public class PlayerOrientationDebug : MonoBehaviour
    {
        [Header("References")]
        [SerializeField, FormerlySerializedAs("_flightDirection")] private FlightDirection m_flightDirection;
        [SerializeField, FormerlySerializedAs("_flightArea")] private FlightArea m_flightArea;
        [SerializeField, FormerlySerializedAs("_viewCamera")] private Camera m_viewCamera; // si vide, Camera.main

        [Header("Debug")]
        [SerializeField, FormerlySerializedAs("_logInterval"), Min(0.05f)] private float m_logInterval = 0.5f;
        [SerializeField, FormerlySerializedAs("_logWhenIdle")] private bool m_logWhenIdle = false;
        [SerializeField, FormerlySerializedAs("_rayLength"), Min(0.1f)] private float m_rayLength = 5f;

        private PlayerController m_player;
        private Vector3 m_lastWorldPosition;
        private Vector3 m_lastLocalPosition;
        private float m_nextLogTime;

        private void Awake()
        {
            m_player = GetComponent<PlayerController>();

            if (m_viewCamera == null)
                m_viewCamera = Camera.main;

            if (m_flightDirection == null)
                Debug.LogError("PlayerOrientationDebug : FlightDirection == null", this);

            if (m_flightArea == null)
                Debug.LogError("PlayerOrientationDebug : FlightArea == null", this);
        }

        private void Start()
        {
            m_lastWorldPosition = transform.position;
            m_lastLocalPosition = transform.localPosition;

            LogConventions();
        }

        private void LogConventions()
        {
            if (m_flightDirection == null || m_flightArea == null)
                return;

            Debug.Log("[Orientation] Axe vertical (local) = " + m_flightDirection.VerticalAxis, this);
            Debug.Log("[Orientation] Avant du rail (monde) = " + GetForwardWorld().ToString("F2"), this);
            Debug.Log("[Orientation] Haut (monde) = " + GetUpWorld().ToString("F2"), this);
            Debug.Log("[Orientation] Droite (monde) = " + GetRightWorld().ToString("F2"), this);
            Debug.Log("[Orientation] Avant du vaisseau (monde) = " + transform.forward.ToString("F2"), this);

            if (m_viewCamera != null)
                Debug.Log("[Orientation] Caméra regarde vers (monde) = " + m_viewCamera.transform.forward.ToString("F2"), this);
        }

        private void Update()
        {
            if (m_flightDirection == null || m_flightArea == null)
                return;

            DrawAxes();

            // Déplacement depuis la frame précédente
            Vector3 worldMove = transform.position - m_lastWorldPosition;
            Vector3 localMove = transform.localPosition - m_lastLocalPosition;

            m_lastWorldPosition = transform.position;
            m_lastLocalPosition = transform.localPosition;

            if (Time.time < m_nextLogTime)
                return;

            Vector2 input = m_player.GetMoveInput();
            bool idle = input.sqrMagnitude < 0.0001f;

            if (idle && !m_logWhenIdle)
                return;

            m_nextLogTime = Time.time + m_logInterval;

            Debug.Log("[Orientation] Stick = " + input.ToString("F2")
                + " | Déplacement local (Y, Z) = (" + localMove.y.ToString("F3") + ", " + localMove.z.ToString("F3") + ")"
                + " | Selon FlightDirection : " + DescribeAgainst(worldMove, GetUpWorld(), GetRightWorld())
                + " | À l'écran : " + DescribeOnScreen(worldMove), this);
        }

        private void DrawAxes()
        {
            Vector3 origin = transform.position;

            Debug.DrawRay(origin, GetForwardWorld() * m_rayLength, Color.blue);
            Debug.DrawRay(origin, GetUpWorld() * m_rayLength, Color.green);
            Debug.DrawRay(origin, GetRightWorld() * m_rayLength, Color.red);
            Debug.DrawRay(origin, transform.forward * m_rayLength, Color.yellow);
        }

        private string DescribeOnScreen(Vector3 worldMove)
        {
            if (m_viewCamera == null)
                return "(pas de caméra)";

            return DescribeAgainst(worldMove, m_viewCamera.transform.up, m_viewCamera.transform.right);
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
            return m_flightArea.transform.TransformDirection(m_flightDirection.GetForwardDirection());
        }

        private Vector3 GetUpWorld()
        {
            return m_flightArea.transform.TransformDirection(m_flightDirection.GetUpDirection());
        }

        private Vector3 GetRightWorld()
        {
            return m_flightArea.transform.TransformDirection(m_flightDirection.GetRightDirection());
        }
    }
}