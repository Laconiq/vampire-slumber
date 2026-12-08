using MoreMountains.Feedbacks;
using UnityEngine;

// The bat. Input comes from CharacterManager.
public class BatController : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private MMF_Player moveMmfPlayer;
    [HideInInspector] public bool movementLocked;

    private Rigidbody2D _rigidbody2D;
    private SpriteRenderer _spriteRenderer;
    private Vector2 _moveInput;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetMoveInput(Vector2 input)
    {
        bool wasMoving = _moveInput != Vector2.zero;
        _moveInput = input;
        if (input == Vector2.zero)
        {
            if (wasMoving) moveMmfPlayer.StopFeedbacks();
            return;
        }
        if (!wasMoving) moveMmfPlayer.PlayFeedbacks();
        if (!Mathf.Approximately(input.x, 0f))
            _spriteRenderer.flipX = input.x < 0f;
    }

    private void FixedUpdate()
    {
        _rigidbody2D.linearVelocity = _moveInput * (movementLocked ? 0f : speed);
    }
}
