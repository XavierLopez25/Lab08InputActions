using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab08
{
    [DisallowMultipleComponent]
    public class LabInputHaptics : MonoBehaviour
    {
        [Header("Rumble Settings")]
        [SerializeField] private float interactLowFrequency = 0.25f;
        [SerializeField] private float interactHighFrequency = 0.7f;
        [SerializeField] private float interactDuration = 0.18f;

        [SerializeField] private float jumpLowFrequency = 0.1f;
        [SerializeField] private float jumpHighFrequency = 0.35f;
        [SerializeField] private float jumpDuration = 0.08f;

        [SerializeField] private float damageLowFrequency = 0.85f;
        [SerializeField] private float damageHighFrequency = 1f;
        [SerializeField] private float damageDuration = 0.25f;

        private Coroutine _rumbleCoroutine;

        public void OnInteract(InputValue value)
        {
            if (!value.isPressed)
            {
                return;
            }

            PlayRumble(interactLowFrequency, interactHighFrequency, interactDuration);
        }

        public void OnJump(InputValue value)
        {
            if (!value.isPressed)
            {
                return;
            }

            PlayRumble(jumpLowFrequency, jumpHighFrequency, jumpDuration);
        }

        public void TriggerDamageHaptics()
        {
            PlayRumble(damageLowFrequency, damageHighFrequency, damageDuration);
        }

        private void PlayRumble(float lowFrequency, float highFrequency, float duration)
        {
            if (Gamepad.current == null)
            {
                return;
            }

            if (_rumbleCoroutine != null)
            {
                StopCoroutine(_rumbleCoroutine);
            }

            _rumbleCoroutine = StartCoroutine(RumblePulse(lowFrequency, highFrequency, duration));
        }

        private IEnumerator RumblePulse(float lowFrequency, float highFrequency, float duration)
        {
            Gamepad.current.SetMotorSpeeds(lowFrequency, highFrequency);
            yield return new WaitForSeconds(duration);

            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }

            _rumbleCoroutine = null;
        }

        private void OnDisable()
        {
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }
    }
}
