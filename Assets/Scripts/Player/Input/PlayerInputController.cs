using UnityEngine;

namespace DualSmash.Player
{
    public class PlayerInputController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;

        [Header("Movement Constraints")]
        [SerializeField] private float minX = -24f;
        [SerializeField] private float maxX = 24f;
        [SerializeField] private float minZ = -24f;
        [SerializeField] private float maxZ = 24f;

        public void Move(Vector2 moveInput, Vector3 camForward, Vector3 camRight)
        {
            camForward.y = 0f;
            camRight.y = 0f;

            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDirection = camForward * moveInput.y + camRight * moveInput.x;

            transform.position += moveDirection * moveSpeed * Time.deltaTime;

            Vector3 clampedPosition = transform.position;

            clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
            clampedPosition.z = Mathf.Clamp(clampedPosition.z, minZ, maxZ);

            transform.position = clampedPosition;
        }

        public Vector3 GetPosition() => transform.position;
    }
}