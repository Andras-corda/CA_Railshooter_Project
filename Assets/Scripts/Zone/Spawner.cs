using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Instancie obstacles, ennemis et pick-ups sur la face d'entrée du couloir,
    /// à une position au hasard dans la zone circulaire.
    /// </summary>
    public class Spawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FlightArea m_flightArea;
        [SerializeField] private CircularArea m_circularArea;

        [Header("Obstacles")]
        [SerializeField] private Obstacle[] m_obstaclePrefabs;
        [SerializeField, Min(0.1f)] private float m_obstacleInterval = 1.5f;   // secondes entre deux obstacles

        [Header("Enemies")]
        [SerializeField] private Enemy[] m_enemyPrefabs;
        [SerializeField, Min(0.1f)] private float m_enemyInterval = 3f;

        [Header("Pick-ups")]
        [SerializeField] private PickUp[] m_pickUpPrefabs;
        [SerializeField, Min(0.1f)] private float m_pickUpInterval = 10f;

        private float m_nextObstacleTime;
        private float m_nextEnemyTime;
        private float m_nextPickUpTime;

        private void Awake()
        {
            if (m_flightArea == null)
                Debug.LogError("Spawner : FlightArea == null", this);

            if (m_circularArea == null)
                Debug.LogWarning("Spawner : CircularArea == null (tout apparaît au centre)", this);
        }

        private void Start()
        {
            m_nextObstacleTime = Time.time + m_obstacleInterval;
            m_nextEnemyTime = Time.time + m_enemyInterval;
            m_nextPickUpTime = Time.time + m_pickUpInterval;
        }

        private void Update()
        {
            if (m_flightArea == null)
                return;

            if (Time.time >= m_nextObstacleTime)
            {
                m_nextObstacleTime = Time.time + m_obstacleInterval;
                SpawnObstacle();
            }

            if (Time.time >= m_nextEnemyTime)
            {
                m_nextEnemyTime = Time.time + m_enemyInterval;
                SpawnEnemy();
            }

            if (Time.time >= m_nextPickUpTime)
            {
                m_nextPickUpTime = Time.time + m_pickUpInterval;
                SpawnPickUp();
            }
        }

        private void SpawnObstacle()
        {
            Obstacle prefab = PickRandom(m_obstaclePrefabs);

            if (prefab == null)
                return;

            Obstacle obstacle = Instantiate(prefab, GetSpawnPosition(), Quaternion.identity);
            obstacle.Initialize(m_flightArea);
        }

        private void SpawnEnemy()
        {
            Enemy prefab = PickRandom(m_enemyPrefabs);

            if (prefab == null)
                return;

            Enemy enemy = Instantiate(prefab, GetSpawnPosition(), Quaternion.identity);
            enemy.Initialize(m_flightArea);
        }

        private void SpawnPickUp()
        {
            PickUp prefab = PickRandom(m_pickUpPrefabs);

            if (prefab == null)
                return;

            PickUp pickUp = Instantiate(prefab, GetSpawnPosition(), Quaternion.identity);
            pickUp.Initialize(m_flightArea);
        }

        // Renvoie un prefab au hasard dans la liste (null si la liste est vide)
        private T PickRandom<T>(T[] prefabs) where T : Object
        {
            if (prefabs == null || prefabs.Length == 0)
                return null;

            return prefabs[Random.Range(0, prefabs.Length)];
        }

        // Point au hasard dans le cercle (Y, Z), placé sur la face d'entrée du couloir
        private Vector3 GetSpawnPosition()
        {
            Vector2 point = Vector2.zero;

            if (m_circularArea != null)
                point = m_circularArea.Center + Random.insideUnitCircle * m_circularArea.Radius;

            return m_flightArea.GetEntryWorldPosition(point.x, point.y);
        }
    }
}
