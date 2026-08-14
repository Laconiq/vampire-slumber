using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class BatController : MonoBehaviour
{
    [HideInInspector] public Controls controls;
    private Rigidbody2D _rigidbody2D;
    private SpriteRenderer _spriteRenderer;
    public float speed;
    [HideInInspector] public float currentSpeed;
    [SerializeField] private MMF_Player moveMmfPlayer;
    private Vector2 _moveInput;
    private bool _isMoving;

    public void Awake()
    {
        currentSpeed = speed;
        controls = new Controls();
        controls.Bat.Move.performed += OnMovePerformed;
        controls.Bat.Move.canceled += OnMoveCanceled;
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        controls.Bat.Disable();
    }

    private void OnEnable()
    {
        controls.Enable();
    }
    private void OnDisable()
    {
        controls.Disable();
        _moveInput = Vector2.zero;
        _isMoving = false;
    }
    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
        if (!_isMoving)
        {
            _isMoving = true;
            moveMmfPlayer.PlayFeedbacks();
        }
        if (_moveInput.x > 0)
            _spriteRenderer.flipX = false;
        else if (_moveInput.x < 0)
            _spriteRenderer.flipX = true;
    }
    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        _moveInput = Vector2.zero;
        _isMoving = false;
        moveMmfPlayer.StopFeedbacks();
    }
    private void FixedUpdate()
    {
        _rigidbody2D.linearVelocity = _moveInput * currentSpeed;
    }
}