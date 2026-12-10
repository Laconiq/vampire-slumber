using Laconiq.Core;
using Laconiq.Input;
using Laconiq.Settings;
using Laconiq.UITK;
using UnityEngine;
using UnityEngine.UIElements;

// In-game overlay: the level counter, the pause (keys reminder, options, controls, back to the menu) and the end screen.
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
    private ControlsScreen _controls;
    private Label _keyHelp;
    private MenuFocus _focus;

    public string LevelText => _level.text;
    public bool IsPaused => GameTime.IsPaused;
    public string CurrentScreen => _screens.Current;
    public string FocusedName => (_root.focusController?.focusedElement as VisualElement)?.name;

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
        _controls = new ControlsScreen(_root.Q("controls-panel"), _root.Q<Button>("controls-back"));
        _root.Q<Button>("open-controls").clicked += OpenControls;
        _root.Q<Button>("controls-back").clicked += Back;
        _keyHelp = _root.Q<Label>("key-help");
        _root.Q<Button>("main-menu").clicked += ReturnToMenu;

        GameTime.PausedChanged += OnPausedChanged;
        GameSettings.LevelCounter.Changed += ApplySettings;
        ComfortSettings.TextSize.Changed += ApplySettings;
        InputBindings.Changed += ShowKeyHelp;
        InputDevices.Changed += OnDeviceChanged;
        ApplySettings();
        OnPausedChanged(GameTime.IsPaused);
    }

    private void OnDisable()
    {
        GameTime.PausedChanged -= OnPausedChanged;
        GameSettings.LevelCounter.Changed -= ApplySettings;
        ComfortSettings.TextSize.Changed -= ApplySettings;
        InputBindings.Changed -= ShowKeyHelp;
        InputDevices.Changed -= OnDeviceChanged;
        _controls.Close();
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
        else if (_screens.Current == "controls")
        {
            _controls.Close();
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

    private void OpenControls()
    {
        _screens.Show("controls");
        _controls.Open();
    }

    private void OnDeviceChanged(InputScheme scheme, GamepadFamily family) => ShowKeyHelp();

    // The keys as the player has set them, named for the device in use and the keyboard layout
    private void ShowKeyHelp() =>
        _keyHelp.text = $"\"{GameControls.Key("Game/SwitchCharacter")}\" to Switch Character | \"{GameControls.Key("Player/Interaction")}\" to Interact";

    private void OnPausedChanged(bool paused)
    {
        _pause.EnableInClassList(HiddenClass, !paused);
        if (paused)
        {
            ShowKeyHelp();
            _screens.ClearHistory();
            _screens.Show("paused", remember: false);
        }
        else
        {
            SettingsRegistry.Save();
            _controls.Close();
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
