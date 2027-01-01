using Outpost;
using UnityEngine;

namespace OutPost
{
    public class PlayerActionsCntrl : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 100.0f;
        [SerializeField] private float inputDeadZone = 0.1f;

        [Header("Gravity Settings")]
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float groundedForce = -2f;

        [Header("Animation Settings")]
        [SerializeField] private float animationDampTime = 0.1f;

        // Associated Controllers
        //-----------------------
        private CharacterController charCntrl;
        private InputReaderCntrl inputReader;
        private Animator animator;

        private Vector2 movementInput;
        private Vector3 movementDirection;

        private Transform cameraTransform;

        private InputActionButton inputActionButton;

        private float verticalVelocity;

        private readonly int SpeedHash = Animator.StringToHash("Speed");

        private WeaponsCntrl weapons;

        private void Awake()
        {
            charCntrl   = GetComponent<CharacterController>();
            inputReader = GetComponent<InputReaderCntrl>();
            animator    = GetComponent<Animator>();
            weapons     = GetComponent<WeaponsCntrl>();

            animator.applyRootMotion = false;

            cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            ReadPlayerInput();
            HandlePlayerMovement();
            //HandlePlayerButtons();
            UpdateAnimator();
        }

        private void ReadPlayerInput()
        {
            movementInput = inputReader.movePosition;

            if (movementInput.magnitude < inputDeadZone)
            {
                movementInput = Vector2.zero;
            }

            //movementInput = Vector2.ClampMagnitude(
              //  movementInput, 1.0f
            //);

            inputActionButton = inputReader.inputActionButton;
        }

        /*private void HandlePlayerButtons()
        {
            switch(inputActionButton)
            {
                case InputActionButton.ATTACK_LITE_DOWN:
                    Debug.Log("Attack Lite Down ...");
                    break;
                case InputActionButton.ATTACK_LITE_UP:
                    Debug.Log("Attack Lite Up ...");
                    break;
            }
        }*/

        private void HandlePlayerMovement()
        {
            CalculateMovementDirection();
            RotatePlayer();
            MovePlayer();
        }

        private void CalculateMovementDirection()
        {
            if (cameraTransform == null)
            {
                movementDirection = Vector3.zero;
                return;
            }

            // Get camera-relative forward and right directions.
            Vector3 cameraForward = cameraTransform.forward;
            Vector3 cameraRight = cameraTransform.right;

            // Remove vertical components.
            cameraForward.y = 0f;
            cameraRight.y = 0f;

            // Handle a directly overhead camera.
            if (cameraForward.sqrMagnitude < 0.0001f)
            {
                cameraForward = cameraTransform.up;
                cameraForward.y = 0f;
            }

            cameraForward.Normalize();

            // Keep the right vector perpendicular to forward.
            cameraRight = Vector3.Cross(
                Vector3.up,
                cameraForward
            ).normalized;

            movementDirection =
                cameraForward * movementInput.y +
                cameraRight * movementInput.x;

            movementDirection = Vector3.ClampMagnitude(
                movementDirection, 1f
            );
        }

        private void RotatePlayer()
        {
            if (movementDirection.sqrMagnitude < 0.0001f)
                return;

            Quaternion targetRotation =
                Quaternion.LookRotation(
                    movementDirection,
                    Vector3.up
                );

            transform.rotation = targetRotation;

            /*transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );*/
        }

        private void MovePlayer()
        {
            // Maintain a small downward force while grounded.
            if (charCntrl.isGrounded &&
                verticalVelocity < 0f)
            {
                verticalVelocity = groundedForce;
            }

            // Apply gravity.
            verticalVelocity += gravity * Time.deltaTime;

            // Calculate horizontal movement.
            Vector3 horizontalMovement =
                movementDirection * moveSpeed;

            // Combine horizontal and vertical movement.
            Vector3 velocity =
                horizontalMovement +
                Vector3.up * verticalVelocity;

            // CharacterController.Move expects displacement.
            charCntrl.Move(
                velocity * 2.0f * Time.deltaTime
            );
        }

        private void UpdateAnimator()
        {
            float speed = movementInput.magnitude;
            
            animator.SetFloat(
                SpeedHash,
                speed,
                animationDampTime,
                Time.deltaTime
            );

            animator.SetFloat(
                "SpeedX",
                movementInput.x,
                animationDampTime,
                Time.deltaTime
            );

            animator.SetFloat(
                "SpeedY",
                movementInput.y,
                animationDampTime,
                Time.deltaTime
            );

            switch (inputActionButton)
            {
                case InputActionButton.ATTACK_LITE_DOWN:
                    weapons.SetIsAiming();
                    break;
                case InputActionButton.ATTACK_LITE_UP:
                    weapons.StopWeaponsAttackLite();
                    break;
            }
        }
    }
}