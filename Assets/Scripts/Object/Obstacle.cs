using UnityEngine;

namespace RailShooter
{
    [RequireComponent(typeof(Rigidbody))]
    public abstract class Obstacle : MonoBehaviour
    {
        [Header("Attributs")]
        [SerializeField, Min(0)] protected int _damageToPlayer = 1;
        [SerializeField, Min(1)] protected int _maxHealth = 1;

        protected int _currentHealth;
        private FlightArea _flightArea;
        private Rigidbody _rb;
        public Rigidbody Body
        {
            get { return _rb; }
        }

        protected virtual void Awake()
        {
            _currentHealth = _maxHealth;
            _rb = GetComponent<Rigidbody>();
        }
        public void Initialize(FlightArea flightArea)
        {
            _flightArea = flightArea;
            _flightArea.Register(this);
        }
        protected virtual void OnDestroy()
        {
            if (_flightArea != null)
                _flightArea.Unregister(this);
        }
        public virtual void TakeDamage(int amount)
        {
            _currentHealth -= amount;

            if (_currentHealth <= 0)
                Die();
        }
        protected virtual void Die()
        {
            Destroy(gameObject);
        }
        private void OnTriggerEnter(Collider other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();

            if (player == null)
                return;

            OnHitPlayer(player);
        }

        // Dans les enfants
        protected abstract void OnHitPlayer(PlayerController player);
    }
}