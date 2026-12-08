using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Opens objectToEnable while at least one light ray touches the sensor.
public class LightSensor : MonoBehaviour
{
    private static readonly int IsEnableHash = Animator.StringToHash("isEnable");

    [SerializeField] private GameObject objectToEnable;
    [SerializeField] private Light2D _light2D;
    [SerializeField] private float minIntensity;
    [SerializeField] private float maxIntensity;

    private int _raycastLayer;
    private int _activeLightCount;
    private MMF_Player _mmfPlayer;
    private BoxCollider2D _boxCollider2D;
    private Animator _animator;
    private Animator _animatorShadow;

    private void Awake()
    {
        _raycastLayer = LayerMask.NameToLayer("Raycast");
        _mmfPlayer = GetComponent<MMF_Player>();
        _boxCollider2D = objectToEnable.GetComponent<BoxCollider2D>();
        _animator = objectToEnable.GetComponent<Animator>();
        _animatorShadow = objectToEnable.transform.GetChild(0).GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer != _raycastLayer) return;
        _activeLightCount++;
        if (_activeLightCount == 1)
            SetEnabled(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer != _raycastLayer) return;
        _activeLightCount--;
        if (_activeLightCount == 0)
            SetEnabled(false);
    }

    private void SetEnabled(bool isEnabled)
    {
        _boxCollider2D.enabled = !isEnabled;
        _animator.SetBool(IsEnableHash, isEnabled);
        _animatorShadow.SetBool(IsEnableHash, isEnabled);
        _light2D.intensity = isEnabled ? maxIntensity : minIntensity;
        if (isEnabled)
            _mmfPlayer.PlayFeedbacks();
    }
}
