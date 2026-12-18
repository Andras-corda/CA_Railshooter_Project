using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Classe parent de tous les pick-ups.
    /// Avance avec le flux du couloir, s'applique quand le joueur le touche (tag Player).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public abstract class PickUp : MonoBehaviour
    {
        private FlightArea m_flightArea;
        private bool m_isCollected;

        protected virtual void Awake()
        {
            // Nécessaire pour que les triggers fonctionnent. On le déplace nous-mêmes.
            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        // Appelé par le Spawner juste après l'instanciation
        public void Initialize(FlightArea flightArea)
        {
            m_flightArea = flightArea;
        }

        private void Update()
        {
            if (m_flightArea == null)
                return;

            Vector3 velocity = m_flightArea.GetFlowDirection() * m_flightArea.CurrentScrollSpeed;
            transform.Translate(velocity * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (m_isCollected || !other.CompareTag(GameTags.PLAYER))
                return;

            m_isCollected = true;
            Apply(other);
            Destroy(gameObject);
        }

        // Chaque enfant décide de son effet sur le joueur
        protected abstract void Apply(Collider player);
    }
}
