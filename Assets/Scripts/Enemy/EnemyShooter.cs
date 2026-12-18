using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    /// <summary>
    /// Tir normal d'un ennemi : tire à intervalle aléatoire vers le joueur.
    /// </summary>
    public class EnemyShooter : MonoBehaviour, IPrimaryShooter
    {
        [Header("Fire")]
        [SerializeField, FormerlySerializedAs("_primaryPrefab")] private EnemyProjectile m_primaryPrefab;
        [SerializeField, FormerlySerializedAs("_muzzle")] private Transform m_muzzle;                          // optionnel
        [SerializeField, FormerlySerializedAs("_minInterval"), Min(0.1f)] private float m_minInterval = 1.5f;       // secondes entre deux tirs
        [SerializeField, FormerlySerializedAs("_maxInterval"), Min(0.1f)] private float m_maxInterval = 3f;

        private Transform m_target;       // le joueur, trouvé par son tag
        private float m_nextFireTime;

        private void Start()
        {
            FindTarget();
            ScheduleNextFire();
        }

        // Cherche le joueur une seule fois, au début (pas à chaque frame)
        private void FindTarget()
        {
            GameObject playerObject = GameObject.FindWithTag(GameTags.PLAYER);

            if (playerObject != null)
                m_target = playerObject.transform;
        }

        private void Update()
        {
            if (CanFirePrimary())
            {
                FirePrimary();
                ScheduleNextFire();
            }
        }

        public bool CanFirePrimary()
        {
            if (m_primaryPrefab == null)
                return false;

            return Time.time >= m_nextFireTime;
        }

        public void FirePrimary()
        {
            Transform muzzle = m_muzzle;

            if (muzzle == null)
                muzzle = transform;

            // Vise le joueur s'il est connu, sinon tire droit devant
            Vector3 direction = muzzle.forward;

            if (m_target != null)
                direction = m_target.position - muzzle.position;

            EnemyProjectile projectile = Instantiate(m_primaryPrefab, muzzle.position, muzzle.rotation);
            projectile.Launch(direction);
        }

        private void ScheduleNextFire()
        {
            float max = Mathf.Max(m_minInterval, m_maxInterval);
            m_nextFireTime = Time.time + Random.Range(m_minInterval, max);
        }
    }
}