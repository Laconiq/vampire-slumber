using UnityEngine;

// The coffin sends the vampire to the next level; the void (restartLevel) puts him back at the level's start.
public class LevelTrigger : MonoBehaviour
{
    [SerializeField] private bool restartLevel;
    [SerializeField] private SoundPlayer sound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerController _)) return;
        LevelsManager levelsManager = FindAnyObjectByType<LevelsManager>();
        if (levelsManager == null) return;
        if (sound != null)
            sound.Play();
        if (restartLevel)
            levelsManager.MoveCharactersToCurrentLevel();
        else
            levelsManager.GoToNextLevel();
    }
}
