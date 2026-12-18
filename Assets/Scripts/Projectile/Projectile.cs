using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace RailShooter
{
    /// <summary>
    /// Je serais ravi d'avoir un retour sur comment j'aurais pû mieux organiser ça si possible 
    /// parce que c'est un peu nouveau pour moi les render dans unity.
    /// </summary>

    //[RequireComponent(typeof(Rigidbody))]
    public abstract class Projectile : MonoBehaviour
    {
        [Header("Attributes")]
        [SerializeField, FormerlySerializedAs("_speed"), Min(1f)] protected float m_speed = 10f;
        [SerializeField, FormerlySerializedAs("_lifeTime"), Min(0.1f)] protected float m_lifeTime = 5f;
        [SerializeField, FormerlySerializedAs("_damage"),Min(1)] protected int m_damage = 10;

        [Header("Visuals")]
        [SerializeField, FormerlySerializedAs("_lr")] protected LineRenderer m_lr; //
        [SerializeField, FormerlySerializedAs("_width"), Min(0.1f)] protected float m_width = 0.1f;
        [SerializeField, FormerlySerializedAs("_height"), Min(0.1f)] protected float m_height = 0.1f;
        [SerializeField, FormerlySerializedAs("_length"), Min(0.1f)] protected float m_length = 0.1f;

        //The rigidbody used to control the projectile's physics.
        private Rigidbody m_rb;
        private Vector3 m_dir;
        private Vector3 m_startPos;

        public Vector3 StartPos
        {
            get { return m_startPos; }
        }
        public Vector3 Dir
        {
            get { return m_dir; }
        }

        protected virtual void Awake()
        {
            // Rigidbody setup
            m_rb = GetComponent<Rigidbody>();
            m_rb.useGravity = false;
            m_rb.isKinematic = true;


            // Vector setup


            // Lr setup
            if (m_lr != null)
            {
                m_lr.useWorldSpace = true;
                m_lr.positionCount = 2;
            }
        }
        public void Launch(Vector3 direction)
        {
            m_dir = direction.normalized;
            m_startPos = transform.position;

            // Oriente l'axe Z du projectile dans le sens du tir
            transform.LookAt(transform.position + m_dir);

            UpdateLine();

            Destroy(gameObject, m_lifeTime);
        }

        private void FixedUpdate()
        {
            m_rb.MovePosition(m_rb.position + m_dir * m_speed * Time.fixedDeltaTime);
        }

        private void LateUpdate()
        {
            UpdateLine();
        }

        protected abstract bool TryHit(Collider other);

        // La traînée va de la queue (derrière) à la tête (position du projectile)
        private void UpdateLine()
        {
            if (m_lr == null)
                return;

            Vector3 head = transform.position;

            // Au départ la ligne grandit depuis le canon au lieu de dépasser derrière
            float travelled = Vector3.Distance(m_startPos, head);
            float length = Mathf.Min(m_length, travelled);

            Vector3 tail = head - m_dir * length;

            m_lr.SetPosition(0, tail);
            m_lr.SetPosition(1, head);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (TryHit(other))
                Destroy(gameObject);
        }
    }
}
