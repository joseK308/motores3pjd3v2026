using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
    public class StarterAssetsInputs : MonoBehaviour
    {
        [Header("Player")]
        [Tooltip("1 = Player 1 | 2 = Player 2")]
        public int playerNumber = 1;

        [Header("Character Input Values")]
        public Vector2 move;
        public Vector2 look;
        public bool jump;
        public bool sprint;

        [Header("Movement Settings")]
        public bool analogMovement;

        [Header("Mouse Cursor Settings")]
        public bool cursorLocked = true;
        public bool cursorInputForLook = true;

#if ENABLE_INPUT_SYSTEM

        // Movimento genérico do Starter Assets
  //      public void OnMove(InputValue value)
       // {
      //      MoveInput(value.Get<Vector2>());
      //  }

        // Movimento do Player 1 - WASD
        public void OnJogador1(InputValue value)
        {
            if (playerNumber != 1)
                return;

            MoveInput(value.Get<Vector2>());
        }

        // Movimento do Player 2 - Setas
        public void OnJogador2(InputValue value)
        {
            if (playerNumber != 2)
                return;

            MoveInput(value.Get<Vector2>());
        }

        // Câmera
        public void OnLook(InputValue value)
        {
            if (cursorInputForLook)
            {
                LookInput(value.Get<Vector2>());
            }
        }

        // Pulo genérico
        public void OnJump(InputValue value)
        {
            JumpInput(value.isPressed);
        }

        // Pulo do Player 1 - Space
        public void OnJump1(InputValue value)
        {
            if (playerNumber != 1)
                return;

            JumpInput(value.isPressed);
        }

        // Pulo do Player 2 - Enter
        public void OnJump2(InputValue value)
        {
            if (playerNumber != 2)
                return;

            JumpInput(value.isPressed);
        }

        // Sprint
        public void OnSprint(InputValue value)
        {
            SprintInput(value.isPressed);
        }

#endif

        private void Awake()
        {
            SetCursorState(cursorLocked);
            Cursor.visible = false;
        }

        public void MoveInput(Vector2 newMoveDirection)
        {
            move = newMoveDirection;
        }

        public void LookInput(Vector2 newLookDirection)
        {
            look = newLookDirection;
        }

        public void JumpInput(bool newJumpState)
        {
            jump = newJumpState;
        }

        public void SprintInput(bool newSprintState)
        {
            sprint = newSprintState;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            SetCursorState(cursorLocked);
        }

        private void SetCursorState(bool newState)
        {
            Cursor.lockState = newState
                ? CursorLockMode.Locked
                : CursorLockMode.None;

            Cursor.visible = !newState;
        }
    }
}