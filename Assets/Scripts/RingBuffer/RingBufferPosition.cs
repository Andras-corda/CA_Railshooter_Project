using UnityEngine;

namespace RailShooter
{
    public class RingBufferPosition : MonoBehaviour
    {
        private readonly Vector3[] _positions;
        private readonly float[] _times;

        private int _head;
        private int _count;

        public int Count
        {
            get { return _count; }
        }
        public int Capacity
        {
            get { return _positions.Length; }
        }

        public float OldestTime
        {
            get
            {
                if (_count == 0)
                    return 0f;

                return _times[GetIndex(0)];
            }
        }

        public float NewestTime
        {
            get
            {
                if (_count == 0)
                    return 0f;

                return _times[GetIndex(_count - 1)];
            }
        }

        // i = 0 : l'entrée la plus ancienne, i = Count - 1 : la plus récente
        public Vector3 GetPosition(int i)
        {
            return _positions[GetIndex(i)];
        }

        public RingBufferPosition(int capacity)
        {
            int size = Mathf.Max(2, capacity);
            _positions = new Vector3[size];
            _times = new float[size];
            _head = 0;
            _count = 0;
        }

        public void Clear()
        {
            _head = 0;
            _count = 0;
        }

        public void Add(float time, Vector3 position)
        {
            _positions[_head] = position;
            _times[_head] = time;

            _head = (_head + 1) % _positions.Length;

            if (_count < _positions.Length)
                _count++;
        }
        private int GetIndex(int i)
        {
            // i = 0 : oldest, i = Count - 1 : newest
            int oldest = (_head - _count + _positions.Length) % _positions.Length;
            return (oldest + i) % _positions.Length;
        }

        public Vector3 GetAtTime(float time)
        {
            if (_count == 0)
                return Vector3.zero;

            int oldest = GetIndex(0);
            int newest = GetIndex(_count - 1);

            if (time <= _times[oldest])
                return _positions[oldest];

            if (time >= _times[newest])
                return _positions[newest];

            // on part de la plus recente pour lire à l'envers
            for (int i = _count - 1; i > 0; i--)
            {
                int newer = GetIndex(i);
                int older = GetIndex(i - 1);

                if (_times[older] <= time)
                {
                    float span = _times[newer] - _times[older];
                    float t = 0f;

                    if (span > 0f)
                        t = (time - _times[older]) / span;

                    return Vector3.Lerp(_positions[older], _positions[newer], t);
                }
            }

            return _positions[oldest];
        }
    }
}
