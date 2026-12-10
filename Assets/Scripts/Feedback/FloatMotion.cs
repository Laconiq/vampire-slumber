using System;
using Laconiq.Settings;
using UnityEngine;

// Endless floating: a sine along a direction, faded in and out over each cycle (coffins; the menu title uses the Wave).
public class FloatMotion : MonoBehaviour
{
    [Serializable]
    public class Wave
    {
        public Vector3 direction = Vector3.up;
        public float range = 0.2f;
        public float speed = 2f;
        public float cycleDuration = 2f;
        public AnimationCurve attenuation = new(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

        public Vector3 Evaluate(float time)
        {
            time %= cycleDuration;
            return direction.normalized * (Mathf.Sin(speed * time) * range * attenuation.Evaluate(time / cycleDuration));
        }
    }

    [SerializeField] private Vector3 direction = Vector3.up;
    [SerializeField] private float range = 0.2f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float cycleDuration = 2f;
    [SerializeField] private AnimationCurve attenuation = new(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

    private Wave _wave;
    private Vector3 _origin;
    private float _time;

    private void Start()
    {
        _wave = new Wave { direction = direction, range = range, speed = speed, cycleDuration = cycleDuration, attenuation = attenuation };
        _origin = transform.localPosition;
    }

    private void Update()
    {
        _time = (_time + Time.deltaTime) % cycleDuration;
        transform.localPosition = _origin + _wave.Evaluate(_time) * ComfortSettings.MotionScale;
    }
}
