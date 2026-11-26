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
        [SerializeField] private PlayerStats _currentStats;

        [Header("Movement")]
        [SerializeField] private CircularArea _circularArea;

        [Header("Input Manager")]
        [SerializeField] private InputActionReference _moveAction;
        private Vector2 _moveInput;

        void Awake()
        {
            if (_circularArea == null)
                Debug.LogError("PlayerController : CircularArea == null", this);

            if (_currentStats == null)
                Debug.LogError("PlayerController : PlayerStats == null", this);
        }

        // Quand le script démarre
        private void OnEnable()
        {
            _moveAction.action.Enable();
        }

        // Quand le script se désactive
        private void OnDisable()
        {
            _moveAction.action.Disable();
        }

        private void Update()
        {
            _moveInput = _moveAction.action.ReadValue<Vector2>();
            MoveShipInCircle();
        }

        private void MoveShipInCircle()
        {
            Vector3 local = transform.localPosition; // X Y Z
            Vector2 pos = new Vector2(local.y, local.z); // Y Z

            // applique le mouvement sur l'axe Y et Z
            pos += _moveInput * _currentStats.IdealSpeed * Time.deltaTime;

            // verrouille dans le cercle
            if (_circularArea != null)
                pos = _circularArea.Clamp(pos);

            // x ne change pas, pos.x => Y, pos.y => Z
            transform.localPosition = new Vector3(local.x, pos.x, pos.y);
        }
    }
}