using System.Collections.Generic;
using Laconiq.UITK;
using UnityEngine;

public class LevelsManager : MonoBehaviour
{
    [SerializeField] private List<Level> levels;
    public int startLevel;

    private int _currentLevel;
    private CharacterManager _characters;
    private RaycastData[] _raycasts;
    private GameHud _hud;

    // In Start, not Awake: CharacterManager must have found the characters.
    private void Start()
    {
        _characters = FindAnyObjectByType<CharacterManager>();
        _raycasts = FindObjectsByType<RaycastData>();
        _hud = FindAnyObjectByType<GameHud>();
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
        _hud.SetLevel(_currentLevel + 1, levels.Count);
    }

    public void GoToNextLevel()
    {
        if (_currentLevel >= levels.Count - 1)
        {
            _hud.ShowEnd();
            Invoke(nameof(ReturnToMainMenu), 3f);
            return;
        }
        _currentLevel++;
        MoveCharactersToCurrentLevel();
    }

    private void ReturnToMainMenu() => ScreenTransition.LoadScene(GameUI.MenuScene);
}
