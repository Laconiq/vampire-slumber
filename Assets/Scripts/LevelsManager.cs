using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelsManager : MonoBehaviour
{
    [SerializeField] private List<Level> levels;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private GameObject credits;
    public int startLevel;

    private int _currentLevel;
    private CharacterManager _characters;
    private RaycastData[] _raycasts;

    // In Start, not Awake: CharacterManager must have found the characters.
    private void Start()
    {
        _characters = FindAnyObjectByType<CharacterManager>();
        _raycasts = FindObjectsByType<RaycastData>();
        _currentLevel = startLevel - 1;
        MoveCharactersToCurrentLevel();
    }

    public void MoveCharactersToCurrentLevel()
    {
        if (_currentLevel >= levels.Count) return;
        Level level = levels[_currentLevel];
        _characters.StopInteractions();
        _characters.Vampire.transform.position = level.vampireSpawn.transform.position;
        _characters.Bat.transform.position = level.batSpawn.transform.position;
        _characters.RefreshVampireConstraints();
        foreach (RaycastData raycast in _raycasts)
            raycast.ResetRotation();
        levelText.text = $"Level {_currentLevel + 1}/{levels.Count}";
    }

    public void GoToNextLevel()
    {
        if (_currentLevel >= levels.Count - 1)
        {
            credits.SetActive(true);
            StartCoroutine(ReturnToMainMenuAfterDelay());
            return;
        }
        _currentLevel++;
        MoveCharactersToCurrentLevel();
    }

    private IEnumerator ReturnToMainMenuAfterDelay()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(0);
    }
}
