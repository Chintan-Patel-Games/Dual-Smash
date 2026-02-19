using UnityEngine;

namespace DualSmash.Player.CameraSystem
{
    public class CameraLookController : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;

        [Header("Sensitivity")]
        [SerializeField] private float sensitivityX = 0.08f;
        [SerializeField] private float sensitivityY = 0.08f;

        [Header("Clamp")]
        [SerializeField] private float minY = -80f;
        [SerializeField] private float maxY = 80f;

        private float yaw;
        private float pitch;

        public void Rotate(Vector2 lookInput)
        {
            yaw += lookInput.x * sensitivityX;
            pitch -= lookInput.y * sensitivityY;

            pitch = Mathf.Clamp(pitch, minY, maxY);

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        public Vector3 GetCameraForward() => cameraPivot.forward;
        public Vector3 GetCameraRight() => cameraPivot.right;
    }
}