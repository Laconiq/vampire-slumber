using Laconiq.UITK;
using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    private static readonly int StateHash = Animator.StringToHash("State");
    private const float LightRotationSpeed = 40f;
    private const float MaxUpRotation = 90f;
    private const float MaxDownRotation = 0f;
    private const int PromptSortingOrder = 100;

    public GameObject associatedLight;
    [SerializeField] private GameObject _text;
    [SerializeField] private SoundPlayer onSound;
    [SerializeField] private SoundPlayer offSound;
    [HideInInspector] public float lightRotation;
    [HideInInspector] public bool objectIsRotating;

    private LightController _user;
    private Animator _wheelAnimator;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _text.SetActive(false);
        _wheelAnimator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Starts using the switch if it is free, or releases it if this character is the one using it.
    public void Toggle(LightController character)
    {
        if (_user == null)
            SetUser(character);
        else if (_user == character)
            SetUser(null);
    }

    private void SetUser(LightController user)
    {
        LightController character = user != null ? user : _user;
        bool used = user != null;
        _user = user;
        (used ? onSound : offSound).Play();
        if (!used)
        {
            lightRotation = 0f;
            objectIsRotating = false;
        }
        _spriteRenderer.color = new Color(1f, 1f, 1f, used ? 0.3f : 1f);
        character.SetActiveSwitch(used ? this : null);
    }

    public void DisplayText(bool visible)
    {
        _text.SetActive(visible && GameSettings.KeyPrompts.Value);
        if (!_text.activeSelf) return;
        _text.GetComponent<WorldLabel>().Text = GameControls.Key("Player/Interaction");
        // WorldLabel draws on a quad it creates when enabled, in the Default sorting layer at order 0:
        // put it above the level's sprites.
        foreach (MeshRenderer quad in _text.GetComponentsInChildren<MeshRenderer>())
        {
            quad.sortingLayerID = _spriteRenderer.sortingLayerID;
            quad.sortingOrder = PromptSortingOrder;
        }
    }

    private void Update()
    {
        _wheelAnimator.SetInteger(StateHash, lightRotation < 0f ? 1 : lightRotation > 0f ? 2 : 0);
        if (!objectIsRotating) return;
        Transform currentLight = associatedLight.transform.GetChild(0);
        Vector3 angles = currentLight.localEulerAngles;
        float z = Mathf.Clamp(angles.z + lightRotation * LightRotationSpeed * GameSettings.LightSpeed.Value * Time.deltaTime, MaxDownRotation, MaxUpRotation);
        currentLight.localEulerAngles = new Vector3(angles.x, angles.y, z);
    }
}
