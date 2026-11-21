using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

namespace RailShooter
{
    /// <summary>
    /// Ce script sert à l'interprétation des commandes pour le joueur (déplacement)
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Stats")]
        private PlayerStats _currentStats;

        [Header("Movement")]
        [SerializeField] private CircularArea _circularArea; // Deplacement permis uniquement dans une zonne circulaire
        private CharacterController _controller; // Reference direct au component du gameobjet

        private Vector2 moveInput;

        void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if(_circularArea = null)
                throw new ArgumentException("No Circular Area");

        }

        void Start()
        {
        
        }

        public void OnMove(InputValue value)
        {
            moveInput = value.Get<Vector2>();
        }

        void Update()
        {
            MoveShipInCircle();
        }

        private void MoveShipInCircle()
        {
            // position actuelle plan Y/Z
            Vector2 currentPos = new Vector2(transform.localPosition.y, transform.localPosition.z);

            // 2. Applique le mouvement souhaité
            currentPos += moveInput * _currentStats.IdealSpeed * Time.deltaTime;

            // Verrouille la position à l'intérieur du rayon du cercle
            if (_circularArea != null)
            {
                currentPos = Vector2.ClampMagnitude(currentPos, _circularArea.Radius);
            }

            // position finale 
            transform.localPosition = new Vector3(transform.localPosition.x, currentPos.x, currentPos.y); // Vector 2 => x == y & y == z
        }

    }
}