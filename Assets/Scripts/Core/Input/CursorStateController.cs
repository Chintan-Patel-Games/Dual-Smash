using UnityEngine;

namespace DualSmash.Core.Input
{
    public class CursorStateController : MonoBehaviour
    {
        private void Start() => LockCursor();

        public void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}