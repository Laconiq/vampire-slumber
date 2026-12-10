using Laconiq.UITK;
using UnityEngine;
using UnityEngine.UIElements;

// Title screen: the floating title, the start button (mouse, keyboard or gamepad) and the credits line.
[RequireComponent(typeof(UIDocument))]
public class MainMenu : MonoBehaviour
{
    [SerializeField] private FloatMotion.Wave titleFloat = new() { direction = new Vector3(0f, -50f, 0f), range = 20f };

    private VisualElement _title;
    private MenuFocus _focus;
    private float _time;

    private void Awake() => GameUI.Use(GetComponent<UIDocument>());

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        MenuBehaviours.Setup(root);
        _focus = new MenuFocus(root);
        _title = root.Q("title");
        root.Q<Button>("start").clicked += StartGame;
    }

    private void Update()
    {
        _focus.Update();
        _time = (_time + Time.deltaTime) % titleFloat.cycleDuration;
        Vector3 offset = titleFloat.Evaluate(_time);
        _title.style.translate = new Translate(offset.x, offset.y);
    }

    private static void StartGame()
    {
        if (!ScreenTransition.IsPlaying)
            ScreenTransition.LoadScene(GameUI.GameScene);
    }
}
