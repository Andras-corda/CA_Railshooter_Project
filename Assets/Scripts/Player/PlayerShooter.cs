using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    /// <summary>
    /// Gère les tirs du joueur : tir principal (maintenu, cadence)
    /// tir secondaire (un appui, temps de recharge)
    /// et bombe (un appui, débloquée par un pick-up).
    /// </summary>
    public class PlayerShooter : MonoBehaviour, IPrimaryShooter, IBombHolder
    {
        [Header("References")]
        [SerializeField, FormerlySerializedAs("_player")] private PlayerController m_player;
        [SerializeField, FormerlySerializedAs("_flightArea")] private FlightArea m_flightArea;
        [SerializeField, FormerlySerializedAs("_camera")] private FollowCamera m_camera;            // optionnel : pour les secousses
        [SerializeField, FormerlySerializedAs("_muzzles")] private Transform[] m_muzzles;            // points de sortie des tirs (ailes...)

        [Header("Primary fire")]
        [SerializeField, FormerlySerializedAs("_primaryPrefab")] private PlayerProjectile m_primaryPrefab;
        [SerializeField, FormerlySerializedAs("_primaryFireRate"), Min(0.1f)] private float m_primaryFireRate = 8f;     // tirs par seconde
        [SerializeField, FormerlySerializedAs("_primaryShake"), Min(0f)] private float m_primaryShake = 0.03f;

        [Header("Secondary fire")]
        [SerializeField, FormerlySerializedAs("_secondaryPrefab")] private PlayerProjectile m_secondaryPrefab;
        [SerializeField, FormerlySerializedAs("_secondaryCooldown"), Min(0.05f)] private float m_secondaryCooldown = 1.2f;   // secondes entre deux tirs
        [SerializeField, FormerlySerializedAs("_secondaryShake"), Min(0f)] private float m_secondaryShake = 0.25f;

        [Header("Bomb")]
        [SerializeField] private BombProjectile m_bombPrefab;
        [SerializeField, Min(0.05f)] private float m_bombCooldown = 3f;         // secondes entre deux bombes
        [SerializeField] private bool m_isBombUnlocked = false;               // débloquée par le BombPickUp

        private float m_nextPrimaryTime;
        private float m_nextSecondaryTime;
        private float m_nextBombTime;
        private int m_nextMuzzleIndex;

        private void Awake()
        {
            if (m_player == null)
                m_player = GetComponent<PlayerController>();

            if (m_player == null)
                Debug.LogError("PlayerShooter : PlayerController == null", this);

            if (m_flightArea == null)
                Debug.LogError("PlayerShooter : FlightArea == null", this);
        }

        private void Update()
        {
            if (m_player == null || m_flightArea == null)
                return;

            UpdatePrimaryFire();
            UpdateSecondaryFire();
            UpdateBombFire();
        }

        // ---------------------------------------------------------------
        // Tir principal (IPrimaryShooter)
        // ---------------------------------------------------------------

        public bool CanFirePrimary()
        {
            if (m_primaryPrefab == null)
                return false;

            return Time.time >= m_nextPrimaryTime;
        }

        public void FirePrimary()
        {
            m_nextPrimaryTime = Time.time + 1f / m_primaryFireRate;

            FireProjectile(m_primaryPrefab);
            AddCameraShake(m_primaryShake);
        }

        // Le joueur tire tant que le bouton est maintenu
        private void UpdatePrimaryFire()
        {
            if (!m_player.IsFiringPrimary())
                return;

            if (CanFirePrimary())
                FirePrimary();
        }

        // ---------------------------------------------------------------
        // Tir secondaire : un appui, temps de recharge
        // ---------------------------------------------------------------

        private void UpdateSecondaryFire()
        {
            if (m_secondaryPrefab == null)
                return;

            if (!m_player.WasFireSecondaryPressed())
                return;

            if (Time.time < m_nextSecondaryTime)
                return;

            m_nextSecondaryTime = Time.time + m_secondaryCooldown;

            FireProjectile(m_secondaryPrefab);
            AddCameraShake(m_secondaryShake);
        }

        // ---------------------------------------------------------------
        // Bombe : un appui, temps de recharge, doit être débloquée
        // ---------------------------------------------------------------

        public void UnlockBomb()
        {
            m_isBombUnlocked = true;
        }

        private void UpdateBombFire()
        {
            if (!m_isBombUnlocked || m_bombPrefab == null)
                return;

            if (!m_player.WasBombPressed())
                return;

            if (Time.time < m_nextBombTime)
                return;

            m_nextBombTime = Time.time + m_bombCooldown;

            FireProjectile(m_bombPrefab);
        }

        // ---------------------------------------------------------------
        // Création du projectile
        // ---------------------------------------------------------------

        private void FireProjectile(Projectile prefab)
        {
            Transform muzzle = GetNextMuzzle();

            // Les obstacles viennent de la zone de départ : on tire dans le sens inverse du flux
            Vector3 direction = -m_flightArea.GetFlowDirection();

            Projectile projectile = Instantiate(prefab, muzzle.position, muzzle.rotation);
            projectile.Launch(direction);
        }

        // Alterne entre les points de sortie (aile gauche, aile droite...)
        private Transform GetNextMuzzle()
        {
            if (m_muzzles == null || m_muzzles.Length == 0)
                return transform;

            Transform muzzle = m_muzzles[m_nextMuzzleIndex];
            m_nextMuzzleIndex = (m_nextMuzzleIndex + 1) % m_muzzles.Length;

            if (muzzle == null)
                return transform;

            return muzzle;
        }

        private void AddCameraShake(float amount)
        {
            if (m_camera == null)
                return;

            m_camera.AddShake(amount);
        }
    }
}