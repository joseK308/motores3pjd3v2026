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

        // ==========================================
        // PLAYER 1 - WASD
        // ==========================================

        public void OnJogador1(InputValue value)
        {
            if (playerNumber != 1)
                return;

            Vector2 input = value.Get<Vector2>();

            Debug.Log("Player 1 recebeu WASD: " + input);

            MoveInput(input);
        }


        // ==========================================
        // PLAYER 2 - SETAS
        // ==========================================

        public void OnJogador2(InputValue value)
        {
            if (playerNumber != 2)
                return;

            Vector2 input = value.Get<Vector2>();

            Debug.Log("Player 2 recebeu SETAS: " + input);

            MoveInput(input);
        }


        // ==========================================
        // CÂMERA
        // ==========================================

        public void OnLook(InputValue value)
        {
            if (!cursorInputForLook)
                return;

            LookInput(value.Get<Vector2>());
        }


        // ==========================================
        // PULO PLAYER 1 - ESPAÇO
        // ==========================================

        public void OnJump1(InputValue value)
        {
            if (playerNumber != 1)
                return;

            Debug.Log("Player 1 pulou");

            JumpInput(value.isPressed);
        }


        // ==========================================
        // PULO PLAYER 2 - ENTER
        // ==========================================

        public void OnJump2(InputValue value)
        {
            if (playerNumber != 2)
                return;

            Debug.Log("Player 2 pulou");

            JumpInput(value.isPressed);
        }


        // ==========================================
        // SPRINT
        // ==========================================

        public void OnSprint(InputValue value)
        {
            SprintInput(value.isPressed);
        }

#endif

        // ==========================================
        // UNITY
        // ==========================================

        private void Awake()
        {
            SetCursorState(cursorLocked);
            Cursor.visible = false;
        }


        // ==========================================
        // INPUT FUNCTIONS
        // ==========================================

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


        // ==========================================
        // CURSOR
        // ==========================================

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