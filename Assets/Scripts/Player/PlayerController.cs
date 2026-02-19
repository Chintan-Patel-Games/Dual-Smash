using DualSmash.Player.CameraSystem;
using DualSmash.Player.Input;
using UnityEngine;

namespace DualSmash.Player
{
    public class PlayerController : MonoBehaviour
    {
        private PlayerInputHandler inputHandler;
        private PlayerInputController inputController;
        private CameraLookController cameraLookController;

        private void Awake()
        {
            inputHandler = GetComponent<PlayerInputHandler>();
            inputController = GetComponent<PlayerInputController>();
            cameraLookController = GetComponentInChildren<CameraLookController>();
        }

        private void Update()
        {
            cameraLookController.Rotate(inputHandler.LookInput);
            inputController.Move(inputHandler.MoveInput, cameraLookController.GetCameraForward(), cameraLookController.GetCameraRight());

            RotatePlayerTowardsCamera();
        }

        private void RotatePlayerTowardsCamera()
        {
            Vector3 forward = cameraLookController.GetCameraForward();
            forward.y = 0f;

            if (forward.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(forward);
        }

        public Vector3 GetPosition() => inputController.GetPosition();
    }
}