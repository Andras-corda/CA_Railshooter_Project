using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Zone à placer à l'arrière du couloir : détruit tout ce qui y entre, sauf le joueur.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class Despawner : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(GameTags.PLAYER))
                return;

            // Détruit l'objet complet, pas seulement l'enfant qui porte le collider
            GameObject target = other.gameObject;

            if (other.attachedRigidbody != null)
                target = other.attachedRigidbody.gameObject;

            Destroy(target);
        }
    }
}
