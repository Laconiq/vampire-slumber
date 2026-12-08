using UnityEngine;

// Endless floating: a sine along a direction, faded in and out over each cycle (coffins, menu title).
public class FloatMotion : MonoBehaviour
{
    [SerializeField] private Vector3 direction = Vector3.up;
    [SerializeField] private float range = 0.2f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float cycleDuration = 2f;
    [SerializeField] private AnimationCurve attenuation = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

    private RectTransform _rectTransform;
    private Vector3 _origin;
    private float _time;

    private void Start()
    {
        _rectTransform = transform as RectTransform;
        _origin = _rectTransform != null ? (Vector3)_rectTransform.anchoredPosition : transform.localPosition;
    }

    private void Update()
    {
        _time = (_time + Time.deltaTime) % cycleDuration;
        Vector3 offset = direction.normalized * (Mathf.Sin(speed * _time) * range * attenuation.Evaluate(_time / cycleDuration));
        if (_rectTransform != null)
            _rectTransform.anchoredPosition = _origin + offset;
        else
            transform.localPosition = _origin + offset;
    }
}
