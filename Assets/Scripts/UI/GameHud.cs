using UnityEngine;
using UnityEngine.UIElements;

// In-game overlay: the level counter, the controls screen (Options key) and the end screen.
[RequireComponent(typeof(UIDocument))]
public class GameHud : MonoBehaviour
{
    private const string HiddenClass = "hidden";

    private Label _level;
    private VisualElement _controls;
    private VisualElement _end;

    public string LevelText => _level.text;
    public bool ControlsVisible => !_controls.ClassListContains(HiddenClass);

    private void Awake() => GameUI.Use(GetComponent<UIDocument>());

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        _level = root.Q<Label>("level");
        _controls = root.Q("controls");
        _end = root.Q("end");
    }

    public void SetLevel(int level, int count) => _level.text = $"Level {level}/{count}";

    public void ToggleControls() => _controls.ToggleInClassList(HiddenClass);

    public void ShowEnd() => _end.RemoveFromClassList(HiddenClass);
}
