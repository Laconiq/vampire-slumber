using System;
using UnityEngine;

// Lets a character use the light switch it stands next to. Input comes from CharacterManager.
public class LightController : MonoBehaviour
{
    public LightSwitch ActiveSwitch { get; private set; }
    public bool IsInteracting => ActiveSwitch != null;
    public event Action<LightController> InteractionChanged;

    private LightSwitch _nearbySwitch;
    private PlayerController _player;
    private BatController _bat;

    private void Awake()
    {
        _player = GetComponent<PlayerController>();
        _bat = GetComponent<BatController>();
    }

    public void ToggleSwitch()
    {
        LightSwitch target = IsInteracting ? ActiveSwitch : _nearbySwitch;
        if (target != null)
            target.Toggle(this);
    }

    public void StopInteracting()
    {
        if (IsInteracting)
            ActiveSwitch.Toggle(this);
    }

    // Called by LightSwitch when this character starts (lightSwitch set) or stops (null) using it.
    public void SetActiveSwitch(LightSwitch lightSwitch)
    {
        ActiveSwitch = lightSwitch;
        if (_player != null) _player.movementLocked = IsInteracting;
        if (_bat != null) _bat.movementLocked = IsInteracting;
        InteractionChanged?.Invoke(this);
    }

    public void RotateLight(float direction)
    {
        if (!IsInteracting) return;
        ActiveSwitch.objectIsRotating = true;
        ActiveSwitch.lightRotation = direction;
    }

    public void StopRotatingLight()
    {
        if (!IsInteracting) return;
        ActiveSwitch.objectIsRotating = false;
        ActiveSwitch.lightRotation = 0f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out LightSwitch lightSwitch)) return;
        _nearbySwitch = lightSwitch;
        lightSwitch.DisplayText(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.TryGetComponent(out LightSwitch lightSwitch)) return;
        lightSwitch.DisplayText(false);
        if (_nearbySwitch == lightSwitch)
            _nearbySwitch = null;
    }
}
