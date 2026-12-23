using OutPost;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OutPost
{
    public class InputReaderCntrl : MonoBehaviour, InputSystemActions.IPlayerActions
    {
        private InputSystemActions inputActions;

        public InputActionButton inputActionButton;

        public Vector2 movePosition;

        void Awake()
        {
            inputActions = new InputSystemActions();

            inputActions.Enable();

            inputActions.Player.AddCallbacks(this);

            inputActionButton = InputActionButton.NONE;
        }

        void Update()
        {
            movePosition = inputActions.Player.Move.ReadValue<Vector2>();

            if (inputActions.Player.Attack_Lite.WasPressedThisFrame())
            {
                inputActionButton = InputActionButton.ATTACK_LITE_DOWN;
            } else if (inputActions.Player.Attack_Lite.WasReleasedThisFrame())
            {
                inputActionButton = InputActionButton.ATTACK_LITE_UP;
            } else if (inputActions.Player.Crouch.WasPressedThisFrame())
            {
                inputActionButton = InputActionButton.START_CROUCH;
            }
            else if (inputActions.Player.Crouch.WasReleasedThisFrame())
            {
                inputActionButton = InputActionButton.END_CROUCH;
            }
            else
            {
                inputActionButton = InputActionButton.NONE;
            }
        }

        public void OnAttack_Lite(InputAction.CallbackContext context)
        {
             
        }

        public void OnCrouch(InputAction.CallbackContext context)
        {
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
        }

        public void OnJump(InputAction.CallbackContext context)
        {
        }

        public void OnLook(InputAction.CallbackContext context)
        {
        }

        public void OnMove(InputAction.CallbackContext context)
        {
        }

        public void OnNext(InputAction.CallbackContext context)
        {
        }

        public void OnPrevious(InputAction.CallbackContext context)
        {
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
        }

        private void OnDestroy()
        {
            inputActions.Dispose();
        }

        private void OnEnable()
        {
            inputActions.Player.Enable();
        }

        private void OnDisable()
        {
            inputActions.Player.Disable();
        }
    }

    public enum InputActionButton
    {
        NONE,
        ATTACK_LITE_DOWN,
        ATTACK_LITE_UP,
        ATTACK_MEDIUM,
        ATTACK_HEAVY,
        START_CROUCH,
        END_CROUCH
    }
}
