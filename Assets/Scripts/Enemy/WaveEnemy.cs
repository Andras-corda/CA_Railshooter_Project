using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Ennemi qui ondule de gauche à droite en avançant.
    /// </summary>
    public class WaveEnemy : Enemy
    {
        [Header("Wave")]
        [SerializeField, Min(0f)] private float m_amplitude = 3f;     // distance max sur le côté
        [SerializeField, Min(0f)] private float m_frequency = 0.5f;   // allers-retours par seconde

        private float m_startTime;
        private float m_previousOffset;

        protected override void Awake()
        {
            base.Awake();
            m_startTime = Time.time;
        }

        protected override void MoveSideways(Vector3 flowDirection)
        {
            float elapsed = Time.time - m_startTime;
            float offset = Mathf.Sin(elapsed * m_frequency * 2f * Mathf.PI) * m_amplitude;

            // On ne déplace que de la différence depuis la frame précédente
            transform.Translate(transform.right * (offset - m_previousOffset), Space.World);
            m_previousOffset = offset;
        }
    }
}
