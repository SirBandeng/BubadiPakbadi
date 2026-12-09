using UnityEngine;
using UnityEngine.InputSystem;
using HorrorSchool.Core;
using HorrorSchool.Events;
using HorrorSchool.Interaction;
using HorrorSchool.UI;

namespace HorrorSchool.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour, IHazardReceiver
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;

        [Header("Visual & Animation")]
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer spriteRenderer;

        private Rigidbody2D rb;
        private Vector2 moveInput;
        private bool canMove = true;
        private bool isAlive = true;
        private IInteractable currentInteractable;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        public bool IsAlive => isAlive;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (animator == null) animator = GetComponent<Animator>();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void FixedUpdate()
        {
            if (!canMove || !isAlive)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                UpdateAnimation(0f);
                return;
            }

            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
            UpdateAnimation(moveInput.x);
        }

        private void UpdateAnimation(float horizontalInput)
        {
            float absSpeed = Mathf.Abs(horizontalInput);

            if (animator != null)
            {
                animator.SetFloat(SpeedHash, absSpeed);
            }

            if (spriteRenderer != null && absSpeed > 0.01f)
            {
                spriteRenderer.flipX = horizontalInput < 0f;
            }
        }

        public void OnMove(InputValue value)
        {
            if (!canMove || !isAlive)
            {
                moveInput = Vector2.zero;
                return;
            }

            moveInput = value.Get<Vector2>();
        }

        public void OnInteract(InputValue value)
        {
            if (!value.isPressed || !isAlive) return;
            TryInteract();
        }

        public void OnMovePerformed(InputAction.CallbackContext context)
        {
            if (!canMove || !isAlive)
            {
                moveInput = Vector2.zero;
                return;
            }

            moveInput = context.ReadValue<Vector2>();
        }

        public void OnInteractPerformed(InputAction.CallbackContext context)
        {
            if (!context.performed || !isAlive) return;
            TryInteract();
        }

        private void TryInteract()
        {
            if (DialogueManager.Instance != null &&
                (DialogueManager.Instance.IsDialogueActive || DialogueManager.Instance.WasClosedThisFrame))
            {
                return;
            }

            if (InventoryUI.Instance != null && InventoryUI.Instance.IsOpen)
            {
                return;
            }

            if (currentInteractable != null && currentInteractable.CanInteract)
            {
                currentInteractable.Interact(this);
            }
        }

        public void SetMovementEnabled(bool enabled)
        {
            canMove = enabled;
            if (!enabled)
            {
                moveInput = Vector2.zero;
                if (rb != null) rb.linearVelocity = Vector2.zero;
                UpdateAnimation(0f);
            }
        }

        public bool HasItem(string itemID)
        {
            return GameStateManager.Instance != null && GameStateManager.Instance.HasItem(itemID);
        }

        public void OnCaughtByGhost(string ghostName)
        {
            if (!isAlive) return;
            isAlive = false;

            ArchiveClimaxTrigger.SetChaseActive(false);
            SetMovementEnabled(false);

            GameOverUI ui = GameOverUI.Instance != null
                ? GameOverUI.Instance
                : FindFirstObjectByType<GameOverUI>(FindObjectsInactive.Include);

            if (ui != null)
            {
                ui.gameObject.SetActive(true);
                ui.ShowGameOver($"Kamu tertangkap oleh {ghostName}!");
            }
            else
            {
                Debug.LogWarning("GameOverUI belum dipasang di scene ini!");
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<IInteractable>(out var interactable))
            {
                currentInteractable = interactable;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent<IInteractable>(out var interactable) && currentInteractable == interactable)
            {
                currentInteractable = null;
            }
        }
    }
}