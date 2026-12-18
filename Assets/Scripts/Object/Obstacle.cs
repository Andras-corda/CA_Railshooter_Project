using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    /// <summary>
    /// Classe parent de tous les obstacles.
    /// Déplacés par FlightArea, blessent le joueur au contact (tag Player).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public abstract class Obstacle : MonoBehaviour, IDamageable
    {
        [Header("Attributs")]
        [SerializeField, FormerlySerializedAs("_damageToPlayer"), Min(0)] protected int m_damageToPlayer = 1;
        [SerializeField, FormerlySerializedAs("_maxHealth"), Min(1)] protected int m_maxHealth = 1;
        [SerializeField, Min(0)] protected int m_scoreValue = 10;

        protected int m_currentHealth;
        private FlightArea m_flightArea;
        private Rigidbody m_rb;
        public Rigidbody Body
        {
            get { return m_rb; }
        }

        protected virtual void Awake()
        {
            m_currentHealth = m_maxHealth;
            m_rb = GetComponent<Rigidbody>();
        }

        // Appelé par le Spawner juste après l'instanciation
        public void Initialize(FlightArea flightArea)
        {
            m_flightArea = flightArea;
            m_flightArea.Register(this);
        }

        protected virtual void OnDestroy()
        {
            if (m_flightArea != null)
                m_flightArea.Unregister(this);
        }

        public virtual void TakeDamage(int amount)
        {
            // Déjà mort : évite de compter le score deux fois
            if (m_currentHealth <= 0)
                return;

            m_currentHealth -= amount;

            if (m_currentHealth <= 0)
            {
                ScoreCounter.AddScore(m_scoreValue);
                Die();
            }
        }

        protected virtual void Die()
        {
            Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(GameTags.PLAYER))
                return;

            IDamageable player = other.GetComponentInParent<IDamageable>();

            if (player != null)
                player.TakeDamage(m_damageToPlayer);

            OnHitPlayer();
        }

        // Dans les enfants
        protected abstract void OnHitPlayer();
    }
}
