using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private int zoomIn;
    [SerializeField] private int zoomOut;
    private CinemachineCamera _camera;

    private void Awake()
    {
        _camera = GetComponent<CinemachineCamera>();
    }

    // Follows the character, or zooms out on the light it is moving.
    public void Focus(LightController character)
    {
        bool interacting = character.IsInteracting;
        _camera.Lens.OrthographicSize = interacting ? zoomOut : zoomIn;
        _camera.Follow = interacting ? character.ActiveSwitch.associatedLight.transform : character.transform;
    }
}
