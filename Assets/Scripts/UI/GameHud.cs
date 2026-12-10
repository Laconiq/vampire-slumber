using Laconiq.Core;
using Laconiq.Settings;
using Laconiq.UITK;
using UnityEngine;
using UnityEngine.UIElements;

// In-game overlay: the level counter, the pause (controls reminder, options, back to the menu) and the end screen.
[RequireComponent(typeof(UIDocument))]
public class GameHud : MonoBehaviour
{
    private const string HiddenClass = "hidden";

    private VisualElement _root;
    private Label _level;
    private VisualElement _pause;
    private VisualElement _end;
    private ScreenStack _screens;
    private OptionsScreen _options;
    private MenuFocus _focus;

    public string LevelText => _level.text;
    public bool IsPaused => GameTime.IsPaused;

    private void Awake() => GameUI.Use(GetComponent<UIDocument>());

    private void OnEnable()
    {
        _root = GetComponent<UIDocument>().rootVisualElement;
        _level = _root.Q<Label>("level");
        _pause = _root.Q("pause");
        _end = _root.Q("end");
        MenuBehaviours.Setup(_pause);
        _focus = new MenuFocus(_pause);
        _screens = new ScreenStack(_pause);
        _options = GameOptions.Build(_root.Q("options-panel"));
        _root.Q<Button>("resume").clicked += () => GameTime.SetPaused(false);
        _root.Q<Button>("open-options").clicked += OpenOptions;
        _root.Q<Button>("options-back").clicked += Back;
        _root.Q<Button>("main-menu").clicked += ReturnToMenu;

        GameTime.PausedChanged += OnPausedChanged;
        GameSettings.LevelCounter.Changed += ApplySettings;
        ComfortSettings.TextSize.Changed += ApplySettings;
        ApplySettings();
        OnPausedChanged(GameTime.IsPaused);
    }

    private void OnDisable()
    {
        GameTime.PausedChanged -= OnPausedChanged;
        GameSettings.LevelCounter.Changed -= ApplySettings;
        ComfortSettings.TextSize.Changed -= ApplySettings;
    }

    private void Update()
    {
        if (GameTime.IsPaused) _focus.Update();
    }

    public void SetLevel(int level, int count) => _level.text = $"Level {level}/{count}";

    public void ShowEnd() => _end.RemoveFromClassList(HiddenClass);

    // The Options key, the only back key in game: closes the options, then the pause; pauses otherwise
    public void Back()
    {
        if (BackStack.TryBack()) return;
        if (_screens.Current == "options")
        {
            SettingsRegistry.Save();
            _screens.Back();
        }
        else if (BackStack.CanPause() && !ScreenTransition.IsPlaying)
        {
            GameTime.TogglePause();
        }
    }

    private void OpenOptions()
    {
        _screens.Show("options");
        _options.Focus();
    }

    private void OnPausedChanged(bool paused)
    {
        _pause.EnableInClassList(HiddenClass, !paused);
        if (paused)
        {
            _screens.ClearHistory();
            _screens.Show("paused", remember: false);
        }
        else
        {
            SettingsRegistry.Save();
            _screens.HideAll();
        }
    }

    private void ApplySettings()
    {
        _level.EnableInClassList(HiddenClass, !GameSettings.LevelCounter.Value);
        ComfortSettings.ApplyTextSize(_root);
    }

    private static void ReturnToMenu()
    {
        if (ScreenTransition.IsPlaying) return;
        SettingsRegistry.Save();
        ScreenTransition.LoadScene(GameUI.MenuScene);
    }
}
