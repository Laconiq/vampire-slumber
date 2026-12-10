using Laconiq.Input;
using Laconiq.Settings;
using Laconiq.UITK;
using UnityEngine;
using UnityEngine.UIElements;

// Title screen: the floating title, start, options, controls and quit (mouse, keyboard or gamepad), and the credits line.
[RequireComponent(typeof(UIDocument))]
public class MainMenu : MonoBehaviour
{
    [SerializeField] private FloatMotion.Wave titleFloat = new() { direction = new Vector3(0f, -50f, 0f), range = 20f };

    private VisualElement _root;
    private VisualElement _title;
    private MenuFocus _focus;
    private ScreenStack _screens;
    private OptionsScreen _options;
    private ControlsScreen _controls;
    private float _time;

    private void Awake() => GameUI.Use(GetComponent<UIDocument>());

    private void OnEnable()
    {
        _root = GetComponent<UIDocument>().rootVisualElement;
        MenuBehaviours.Setup(_root);
        _focus = new MenuFocus(_root);
        _title = _root.Q("title");
        _screens = new ScreenStack(_root.Q("menu"));
        _options = GameOptions.Build(_root.Q("options-panel"));
        _root.Q<Button>("start").clicked += StartGame;
        _root.Q<Button>("open-options").clicked += OpenOptions;
        _root.Q<Button>("options-back").clicked += Back;
        _controls = new ControlsScreen(_root.Q("controls-panel"), _root.Q<Button>("controls-back"));
        _root.Q<Button>("open-controls").clicked += OpenControls;
        _root.Q<Button>("controls-back").clicked += Back;
        Button quit = _root.Q<Button>("quit");
        quit.clicked += Application.Quit;
        quit.style.display = Application.platform == RuntimePlatform.WebGLPlayer ? DisplayStyle.None : DisplayStyle.Flex;
        _root.RegisterCallback<NavigationCancelEvent>(_ => Back());
        _screens.Show("main");
        ComfortSettings.TextSize.Changed += ApplyTextSize;
        ApplyTextSize();
    }

    private void OnDisable()
    {
        ComfortSettings.TextSize.Changed -= ApplyTextSize;
        _controls.Close();
    }

    private void Update()
    {
        _focus.Update();
        _time = (_time + Time.unscaledDeltaTime) % titleFloat.cycleDuration;
        Vector3 offset = titleFloat.Evaluate(_time) * ComfortSettings.MotionScale;
        _title.style.translate = new Translate(offset.x, offset.y);
    }

    private void ApplyTextSize() => ComfortSettings.ApplyTextSize(_root);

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

    private void Back()
    {
        // Escape may have just cancelled a key being rebound
        if (Rebinder.IsRebinding || BackStack.TryBack()) return;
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
    }

    private static void StartGame()
    {
        if (!ScreenTransition.IsPlaying)
            ScreenTransition.LoadScene(GameUI.GameScene);
    }
}
