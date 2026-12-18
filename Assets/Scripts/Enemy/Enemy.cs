using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    /// <summary>
    /// Classe parent de tous les ennemis.
    /// Gère la vie, les dégâts et l'avance vers le joueur.
    /// Les enfants définissent leur déplacement latéral (MoveSideways).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public abstract class Enemy : MonoBehaviour, IDamageable
    {
        [Header("Enemy")]
        [SerializeField, FormerlySerializedAs("_maxHealth"), Min(1)] protected int m_maxHealth = 3;
        [SerializeField, FormerlySerializedAs("_contactDamage"), Min(0)] protected int m_contactDamage = 1;
        [SerializeField, Min(0)] protected int m_scoreValue = 100;

        [Header("Movement")]
        [SerializeField, FormerlySerializedAs("_speed"), Min(0f)] protected float m_speed = 10f;                   // vitesse propre vers le joueur
        [SerializeField, FormerlySerializedAs("_scrollInfluence"), Range(0f, 1f)] protected float m_scrollInfluence = 0.5f;  // part de la vitesse de défilement ajoutée

        protected int m_currentHealth;
        private FlightArea m_flightArea;

        protected virtual void Awake()
        {
            m_currentHealth = m_maxHealth;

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

            UpdateMovement(m_flightArea.GetFlowDirection(), m_flightArea.CurrentScrollSpeed);
        }

        public void UpdateMovement(Vector3 flowDirection, float scrollSpeed)
        {
            // L'ennemi regarde dans le sens du flux, donc vers le joueur
            transform.LookAt(transform.position + flowDirection);

            // Avance : vitesse propre + une part de la vitesse de défilement
            float forwardSpeed = m_speed + scrollSpeed * m_scrollInfluence;
            transform.Translate(flowDirection * forwardSpeed * Time.deltaTime, Space.World);

            // Chaque enfant ajoute son mouvement latéral
            MoveSideways(flowDirection);
        }

        // Chaque enfant décide comment il bouge sur les côtés
        protected abstract void MoveSideways(Vector3 flowDirection);

        // Appelé par les tirs du joueur. Les enfants peuvent changer ce comportement.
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

        // Quand la vie tombe à 0. Les enfants peuvent changer ce comportement.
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
                player.TakeDamage(m_contactDamage);

            // Collision = l'ennemi est détruit (sans points)
            Die();
        }
    }
}
