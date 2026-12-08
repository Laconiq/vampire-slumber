using System.Collections;
using UnityEngine;

// Briefly enlarges a transform along a curve: the vampire's jump squash, the bat's wing pulse.
public class ScaleBounce : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float duration = 0.2f;
    [Tooltip("Scale gained at the top of the curve (0.2 = +20 %).")]
    [SerializeField] private float amount = 0.2f;
    [Tooltip("Stretch Y and squash X/Z by 1/sqrt to keep the volume, instead of a uniform scale.")]
    [SerializeField] private bool squashAndStretch;
    [SerializeField] private bool loop;
    [SerializeField] private float delayBetweenLoops;
    [SerializeField] private AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.3f, 1.5f), new Keyframe(1f, 0f));

    private Vector3 _baseScale;
    private Coroutine _routine;

    private void Awake()
    {
        if (target == null) target = transform;
        _baseScale = target.localScale;
    }

    public void Play()
    {
        if (_routine != null) return;
        _routine = StartCoroutine(Animate());
    }

    public void Stop()
    {
        if (_routine == null) return;
        StopCoroutine(_routine);
        _routine = null;
        target.localScale = _baseScale;
    }

    private IEnumerator Animate()
    {
        do
        {
            for (float time = 0f; time <= duration; time += Time.deltaTime)
            {
                Apply(curve.Evaluate(time / duration));
                yield return null;
            }
            Apply(curve.Evaluate(1f));
            if (loop && delayBetweenLoops > 0f)
                yield return new WaitForSeconds(delayBetweenLoops);
        } while (loop);
        _routine = null;
    }

    private void Apply(float curveValue)
    {
        float scale = Mathf.Abs(1f + amount * curveValue);
        if (!squashAndStretch)
        {
            target.localScale = _baseScale * scale;
            return;
        }
        float inverse = 1f / Mathf.Sqrt(scale);
        target.localScale = new Vector3(_baseScale.x * inverse, _baseScale.y * scale, _baseScale.z * inverse);
    }
}
