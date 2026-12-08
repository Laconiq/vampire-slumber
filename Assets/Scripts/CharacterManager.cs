using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;

// Owns the only Controls instance and routes input to the active character.
public class CharacterManager : MonoBehaviour
{
    [SerializeField] private GameObject optionsCanvas;

    private Controls _controls;
    private MMF_Player _switchMmfPlayer;
    private CameraController _camera;
    private LightController _vampireLight;
    private LightController _batLight;

    public PlayerController Vampire { get; private set; }
    public BatController Bat { get; private set; }
    public bool IsVampireActive { get; private set; } = true;
    private LightController ActiveLight => IsVampireActive ? _vampireLight : _batLight;

    private void Awake()
    {
        Vampire = FindAnyObjectByType<PlayerController>();
        Bat = FindAnyObjectByType<BatController>();
        _vampireLight = Vampire.GetComponent<LightController>();
        _batLight = Bat.GetComponent<LightController>();
        _camera = FindAnyObjectByType<CameraController>();
        _switchMmfPlayer = GetComponent<MMF_Player>();

        _vampireLight.InteractionChanged += OnInteractionChanged;
        _batLight.InteractionChanged += OnInteractionChanged;

        _controls = new Controls();
        _controls.Game.SwitchCharacter.performed += OnSwitchCharacter;
        _controls.Game.Options.performed += OnOptions;
        _controls.Player.Move.performed += ctx => Vampire.SetMoveInput(ctx.ReadValue<Vector2>().x);
        _controls.Player.Move.canceled += _ => Vampire.SetMoveInput(0f);
        _controls.Player.Jump.performed += _ => Vampire.TryJump();
        _controls.Bat.Move.performed += ctx => Bat.SetMoveInput(ctx.ReadValue<Vector2>());
        _controls.Bat.Move.canceled += _ => Bat.SetMoveInput(Vector2.zero);
        _controls.Player.Interaction.performed += _ => ActiveLight.ToggleSwitch();
        _controls.Player.RotateLight.performed += ctx => ActiveLight.RotateLight(ctx.ReadValue<Vector2>().x);
        _controls.Player.RotateLight.canceled += _ => ActiveLight.StopRotatingLight();
    }

    // In Start, not OnEnable: the characters must have run their own Awake.
    private void Start() => ApplyActiveCharacter();

    private void OnEnable() => _controls.Game.Enable();

    private void OnDisable() => _controls.Disable();

    private void OnDestroy() => _controls.Dispose();

    // Leaves any switch in use, e.g. before the characters are moved to another level.
    public void StopInteractions()
    {
        _vampireLight.StopInteracting();
        _batLight.StopInteracting();
    }

    // The vampire is frozen while the bat flies around, except when the bat moves a light:
    // the shadows change and the vampire must be able to fall.
    public void RefreshVampireConstraints()
    {
        bool frozen = !IsVampireActive && !_batLight.IsInteracting;
        Vampire.GetComponent<Rigidbody2D>().constraints = frozen ? RigidbodyConstraints2D.FreezeAll : RigidbodyConstraints2D.FreezeRotation;
    }

    private void OnOptions(InputAction.CallbackContext context)
    {
        if (optionsCanvas != null)
            optionsCanvas.SetActive(!optionsCanvas.activeSelf);
    }

    private void OnSwitchCharacter(InputAction.CallbackContext context)
    {
        _switchMmfPlayer.PlayFeedbacks();
        ActiveLight.StopInteracting();
        IsVampireActive = !IsVampireActive;
        ApplyActiveCharacter();
        _camera.Focus(ActiveLight);
    }

    private void ApplyActiveCharacter()
    {
        if (IsVampireActive)
        {
            _controls.Bat.Disable();
            _controls.Player.Enable();
        }
        else
        {
            _controls.Player.Move.Disable();
            _controls.Player.Jump.Disable();
            _controls.Player.Interaction.Enable();
            _controls.Player.RotateLight.Enable();
            _controls.Bat.Enable();
        }
        Vampire.SetActive(IsVampireActive);
        Bat.GetComponent<Rigidbody2D>().constraints = IsVampireActive ? RigidbodyConstraints2D.FreezeAll : RigidbodyConstraints2D.FreezeRotation;
        RefreshVampireConstraints();
    }

    private void OnInteractionChanged(LightController light)
    {
        _camera.Focus(light);
        RefreshVampireConstraints();
    }
}
