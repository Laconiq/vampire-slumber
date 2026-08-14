using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private CinemachineCamera _cinemachineVirtualCamera;
    [SerializeField] private int zoomIn;
    [SerializeField] private int zoomOut;

    private void Awake()
    {
        _cinemachineVirtualCamera = GetComponent<CinemachineCamera>();
    }

    public void ZoomIn(GameObject go)
    {
        _cinemachineVirtualCamera.Lens.OrthographicSize = zoomIn;
        Follow(go);
    }

    public void ZoomOut(GameObject go)
    {
        _cinemachineVirtualCamera.Lens.OrthographicSize = zoomOut;
        Follow(go);
    }

    public void Follow(GameObject go)
    {
        if (go.GetComponent<LightController>().playerState == LightController.PlayerState.Interacting)
        {
            _cinemachineVirtualCamera.Follow = go.GetComponent<LightController>().lightSwitch._associatedLight.transform;
        }
        else
        {
            _cinemachineVirtualCamera.Follow = go.transform;
        }
    }
}