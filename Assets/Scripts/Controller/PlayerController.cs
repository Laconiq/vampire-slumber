using UnityEngine;

// The vampire. Input comes from CharacterManager.
public class PlayerController : MonoBehaviour
{
    private static readonly int JumpFrameHash = Animator.StringToHash("JumpFrame");
    private static readonly int IsJumpingHash = Animator.StringToHash("isJumping");
    private static readonly int IsActiveHash = Animator.StringToHash("isActive");

    [SerializeField] private SpriteRenderer playerShadow;
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce = 5;
    [SerializeField] private SoundPlayer footstepSound;
    [SerializeField] private SoundPlayer jumpSound;
    [SerializeField] private ScaleBounce jumpBounce;
    [SerializeField] private float footstepInterval = 0.35f;
    public Animator shadowAnimator;
    [HideInInspector] public bool movementLocked;

    private float _horizontalInput;
    private float _footstepTimer;
    private bool _isGrounded;
    private int _groundMask;
    private Rigidbody2D _rigidbody2D;
    private Collider2D _collider2D;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _collider2D = GetComponent<Collider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _groundMask = LayerMask.GetMask("Ground");
    }

    public void SetMoveInput(float horizontal) => _horizontalInput = horizontal;

    public void TryJump()
    {
        if (!_isGrounded) return;
        _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, jumpForce);
        jumpSound.Play();
        jumpBounce.Play();
        SetTrigger(IsJumpingHash);
    }

    public void SetActive(bool active)
    {
        _animator.SetBool(IsActiveHash, active);
        shadowAnimator.SetBool(IsActiveHash, active);
    }

    private void Update()
    {
        _isGrounded = Physics2D.IsTouchingLayers(_collider2D, _groundMask);
        float currentSpeed = movementLocked ? 0f : speed;
        _rigidbody2D.linearVelocity = new Vector2(_horizontalInput * currentSpeed, _rigidbody2D.linearVelocity.y);
        if (!Mathf.Approximately(_horizontalInput, 0f))
        {
            bool facingLeft = _horizontalInput < 0f;
            _spriteRenderer.flipX = facingLeft;
            playerShadow.flipX = facingLeft;
        }

        float verticalVelocity = _rigidbody2D.linearVelocity.y;
        if (Mathf.Approximately(verticalVelocity, 0f))
            SetInteger(JumpFrameHash, 2);
        else if (verticalVelocity < 0f)
            SetInteger(JumpFrameHash, 1);

        UpdateFootsteps(currentSpeed);
    }

    private void UpdateFootsteps(float currentSpeed)
    {
        bool isWalking = _isGrounded && currentSpeed > 0f && !Mathf.Approximately(_horizontalInput, 0f);
        if (!isWalking)
        {
            _footstepTimer = 0f;
            return;
        }
        _footstepTimer -= Time.deltaTime;
        if (_footstepTimer > 0f) return;
        footstepSound.Play();
        _footstepTimer = footstepInterval;
    }

    private void SetInteger(int hash, int value)
    {
        _animator.SetInteger(hash, value);
        shadowAnimator.SetInteger(hash, value);
    }

    private void SetTrigger(int hash)
    {
        _animator.SetTrigger(hash);
        shadowAnimator.SetTrigger(hash);
    }
}
