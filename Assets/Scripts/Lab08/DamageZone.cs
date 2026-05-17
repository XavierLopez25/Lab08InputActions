using UnityEngine;

namespace Lab08
{
    [DisallowMultipleComponent]
    public class LabDamageZone : MonoBehaviour
    {
        [SerializeField] private Transform respawnPoint;

        private void OnTriggerEnter(Collider other)
        {
            TryApplyDamage(other.transform);
        }

        private void OnCollisionEnter(Collision collision)
        {
            TryApplyDamage(collision.transform);
        }

        private void TryApplyDamage(Transform hitTransform)
        {
            var playerRoot = hitTransform.root;
            if (!playerRoot.CompareTag("Player"))
            {
                return;
            }

            var spawnPosition = respawnPoint != null ? respawnPoint.position : Vector3.zero;

            var characterController = playerRoot.GetComponent<CharacterController>();
            if (characterController != null)
            {
                characterController.enabled = false;
                characterController.transform.position = spawnPosition;
                characterController.enabled = true;
            }
            else
            {
                playerRoot.position = spawnPosition;
            }

            var haptics = playerRoot.GetComponent<LabInputHaptics>();
            if (haptics != null)
            {
                haptics.TriggerDamageHaptics();
            }
        }
    }
}
