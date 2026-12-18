using UnityEngine;

namespace RailShooter
{
    public class RingBufferPosition : MonoBehaviour
    {
        private readonly Vector3[] m_positions;
        private readonly float[] m_times;

        private int m_head;
        private int m_count;

        public int Count
        {
            get { return m_count; }
        }
        public int Capacity
        {
            get { return m_positions.Length; }
        }

        public float OldestTime
        {
            get
            {
                if (m_count == 0)
                    return 0f;

                return m_times[GetIndex(0)];
            }
        }

        public float NewestTime
        {
            get
            {
                if (m_count == 0)
                    return 0f;

                return m_times[GetIndex(m_count - 1)];
            }
        }

        // i = 0 : l'entrée la plus ancienne, i = Count - 1 : la plus récente
        public Vector3 GetPosition(int i)
        {
            return m_positions[GetIndex(i)];
        }

        public RingBufferPosition(int capacity)
        {
            int size = Mathf.Max(2, capacity);
            m_positions = new Vector3[size];
            m_times = new float[size];
            m_head = 0;
            m_count = 0;
        }

        public void Clear()
        {
            m_head = 0;
            m_count = 0;
        }

        public void Add(float time, Vector3 position)
        {
            m_positions[m_head] = position;
            m_times[m_head] = time;

            m_head = (m_head + 1) % m_positions.Length;

            if (m_count < m_positions.Length)
                m_count++;
        }
        private int GetIndex(int i)
        {
            // i = 0 : oldest, i = Count - 1 : newest
            int oldest = (m_head - m_count + m_positions.Length) % m_positions.Length;
            return (oldest + i) % m_positions.Length;
        }

        public Vector3 GetAtTime(float time)
        {
            if (m_count == 0)
                return Vector3.zero;

            int oldest = GetIndex(0);
            int newest = GetIndex(m_count - 1);

            if (time <= m_times[oldest])
                return m_positions[oldest];

            if (time >= m_times[newest])
                return m_positions[newest];

            // on part de la plus recente pour lire à l'envers
            for (int i = m_count - 1; i > 0; i--)
            {
                int newer = GetIndex(i);
                int older = GetIndex(i - 1);

                if (m_times[older] <= time)
                {
                    float span = m_times[newer] - m_times[older];
                    float t = 0f;

                    if (span > 0f)
                        t = (time - m_times[older]) / span;

                    return Vector3.Lerp(m_positions[older], m_positions[newer], t);
                }
            }

            return m_positions[oldest];
        }
    }
}
