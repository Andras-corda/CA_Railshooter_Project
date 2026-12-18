using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Vie du joueur. Blessé par les obstacles, ennemis et projectiles ennemis,
    /// soigné par le pick-up de vie.
    /// </summary>
    public class PlayerHealth : MonoBehaviour, IDamageable, IHealable
    {
        [Header("Health")]
        [SerializeField, Min(1)] private int m_maxHealth = 5;

        private int m_currentHealth;

        public int CurrentHealth
        {
            get { return m_currentHealth; }
        }

        public int MaxHealth
        {
            get { return m_maxHealth; }
        }

        private void Awake()
        {
            m_currentHealth = m_maxHealth;
        }

        public void TakeDamage(int amount)
        {
            if (m_currentHealth <= 0)
                return;

            m_currentHealth = Mathf.Max(0, m_currentHealth - amount);
            Debug.Log("PlayerHealth : vie => " + m_currentHealth + "/" + m_maxHealth, this);

            if (m_currentHealth == 0)
                Die();
        }

        public void Heal(int amount)
        {
            if (m_currentHealth <= 0)
                return;

            m_currentHealth = Mathf.Min(m_maxHealth, m_currentHealth + amount);
            Debug.Log("PlayerHealth : soin, vie => " + m_currentHealth + "/" + m_maxHealth, this);
        }

        private void Die()
        {
            Debug.Log("PlayerHealth : game over", this);
        }
    }
}
