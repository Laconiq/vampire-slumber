using UnityEngine;

// Plays one of its clips, picked at random, on its AudioSource. Without clips it plays the source's own clip.
[RequireComponent(typeof(AudioSource))]
public class SoundPlayer : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    private AudioSource _source;

    private void Awake() => _source = GetComponent<AudioSource>();

    public void Play()
    {
        if (clips.Length > 0)
            _source.clip = clips[Random.Range(0, clips.Length)];
        _source.volume = volume;
        _source.pitch = 1f;
        _source.Play();
    }
}
