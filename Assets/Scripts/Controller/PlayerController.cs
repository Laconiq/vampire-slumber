using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    [HideInInspector] public Controls controls;
    [SerializeField] private SpriteRenderer playerShadow;
    private float _horizontalInput;
    private Rigidbody2D _rigidbody2D;
    public float speed;
    [HideInInspector] public float currentSpeed;
    [SerializeField] private float jumpForce = 5;
    private bool _isGrounded;
    private SpriteRenderer _spriteRenderer;
    [SerializeField] private MMF_Player footstepMmfPlayer;
    [SerializeField] private MMF_Player jumpMmfPlayer;
    [SerializeField] private float footstepInterval = 0.35f;
    private float _footstepTimer;
    private Animator _animator;
    public Animator shadowAnimator;
    public void Awake()
    {
        currentSpeed = speed;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        controls = new Controls();
        controls.Player.Move.performed += OnMovePerformed;
        controls.Player.Move.canceled += OnMoveCanceled;
        controls.Player.Jump.performed += OnJumpPerformed;
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }
    private void OnEnable()
    {
        controls.Player.Enable();
    }
    private void OnDisable()
    {
        controls.Player.Disable();
    }
    private void OnDestroy()
    {
        controls.Player.Move.performed -= OnMovePerformed;
        controls.Player.Move.canceled -= OnMoveCanceled;
        controls.Player.Jump.performed -= OnJumpPerformed;
    }
    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        _horizontalInput = context.ReadValue<Vector2>().x;
    }
    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        _horizontalInput = 0f;
    }
    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (_isGrounded)
            Jump();
    }
    private void Jump()
    {
        _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, jumpForce);
        jumpMmfPlayer.PlayFeedbacks();
        _animator.SetTrigger("isJumping");
        shadowAnimator.SetTrigger("isJumping");
    }
    private void Update()
    {
        _isGrounded = Physics2D.IsTouchingLayers(_rigidbody2D.GetComponent<Collider2D>(), LayerMask.GetMask("Ground"));
        _rigidbody2D.linearVelocity = new Vector2(_horizontalInput * currentSpeed, _rigidbody2D.linearVelocity.y);
        if (_horizontalInput > 0)
        {
            _spriteRenderer.flipX = false;
            playerShadow.flipX = false;
        }
        else if (_horizontalInput < 0)
        {
            _spriteRenderer.flipX = true;
            playerShadow.flipX = true;
        }
        
        float verticalVelocity = _rigidbody2D.linearVelocity.y;
        if (Mathf.Approximately(verticalVelocity, 0f))
        {
            _animator.SetInteger("JumpFrame", 2);
            shadowAnimator.SetInteger("JumpFrame", 2);
        }
        else if (verticalVelocity < 0f)
        {
            _animator.SetInteger("JumpFrame", 1);
            shadowAnimator.SetInteger("JumpFrame", 1);
        }

        UpdateFootsteps();
    }

    private void UpdateFootsteps()
    {
        bool isWalking = _isGrounded && currentSpeed > 0f && !Mathf.Approximately(_horizontalInput, 0f);
        if (!isWalking)
        {
            _footstepTimer = 0f;
            return;
        }
        _footstepTimer -= Time.deltaTime;
        if (_footstepTimer > 0f) return;
        footstepMmfPlayer.PlayFeedbacks();
        _footstepTimer = footstepInterval;
    }
}
