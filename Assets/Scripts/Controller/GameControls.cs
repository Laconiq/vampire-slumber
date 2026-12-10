using System.Collections.Generic;
using Laconiq.Input;
using UnityEngine;

// The shared copy of the actions (com.laconiq.input): the rebind screen and the key names read it, the saved keys
// are loaded into it. CharacterManager plays with its own copy, which follows it (InputBindings.Track).
public static class GameControls
{
    private static Controls _shared;
    private static RebindLayout _layout;

    // BeforeSceneLoad, not SubsystemRegistration: that is when the package forgets the asset of the last Play session
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        _shared?.Dispose();
        _shared = new Controls();
        GameInput.Use(_shared.asset);
        KeyNames.LabelProvider = new EnglishKeyNames();
    }

    // The lines of the rebind screen, in order
    public static RebindLayout Layout
    {
        get
        {
            if (_layout != null) return _layout;
            _layout = ScriptableObject.CreateInstance<RebindLayout>();
            _layout.hideFlags = HideFlags.HideAndDontSave;
            _layout.rows = new List<RebindLayout.Row>
            {
                Row("Move left", "Player/Move", "left"),
                Row("Move right", "Player/Move", "right"),
                Row("Jump", "Player/Jump"),
                Row("Interact", "Player/Interaction"),
                // The A key turns the light up (the "right" part, a positive angle), D turns it down
                Row("Raise light", "Light/RotateLight", "right"),
                Row("Lower light", "Light/RotateLight", "left"),
                Row("Fly up", "Bat/Move", "up"),
                Row("Fly down", "Bat/Move", "down"),
                Row("Fly left", "Bat/Move", "left"),
                Row("Fly right", "Bat/Move", "right"),
                Row("Switch character", "Game/SwitchCharacter"),
                new() { label = "Pause", fixedText = "Escape, P", devices = RebindLayout.Devices.KeyboardMouse },
                new() { label = "Pause", fixedText = "Start", devices = RebindLayout.Devices.Gamepad },
            };
            // The Game map (switch, pause) works alongside the others; it is off while a key is awaited
            _layout.alwaysActiveMaps = new List<string> { "Game" };
            _layout.suspendedMaps = new List<string> { "Game" };
            return _layout;
        }
    }

    // The name of an action's key on the device in use, as the player reads it ("A" on an AZERTY keyboard)
    public static string Key(string action) => KeyNames.ForAction(action);

    // The keys that print no character are named by the system in its own language ("Espace", "Gauche"): named in
    // English here, like the rest of the game. Letters and symbols keep the key cap of the player's layout.
    private sealed class EnglishKeyNames : IKeyLabelProvider
    {
        private static readonly Dictionary<string, string> Names = new()
        {
            { "space", "Space" }, { "enter", "Enter" }, { "numpadEnter", "Num Enter" }, { "escape", "Esc" },
            { "tab", "Tab" }, { "backspace", "Backspace" }, { "delete", "Delete" }, { "insert", "Insert" },
            { "home", "Home" }, { "end", "End" }, { "pageUp", "Page Up" }, { "pageDown", "Page Down" },
            { "leftArrow", "←" }, { "rightArrow", "→" }, { "upArrow", "↑" }, { "downArrow", "↓" },
            { "leftShift", "Left Shift" }, { "rightShift", "Right Shift" }, { "leftCtrl", "Left Ctrl" },
            { "rightCtrl", "Right Ctrl" }, { "leftAlt", "Left Alt" }, { "rightAlt", "Right Alt" },
            { "leftMeta", "Left Win" }, { "rightMeta", "Right Win" }, { "contextMenu", "Menu" },
            { "capsLock", "Caps Lock" }, { "numLock", "Num Lock" }, { "scrollLock", "Scroll Lock" },
            { "printScreen", "Print Screen" }, { "pause", "Pause" },
            { "numpadPlus", "Num +" }, { "numpadMinus", "Num -" }, { "numpadMultiply", "Num *" },
            { "numpadDivide", "Num /" }, { "numpadPeriod", "Num ." }, { "numpadEquals", "Num =" },
        };

        public bool TryGetLabel(string key, out string label)
        {
            label = null;
            if (!key.StartsWith("key.")) return false;
            string control = key.Substring(4);
            if (Names.TryGetValue(control, out label)) return true;
            // f1..f12, numpad0..numpad9
            if (control.Length >= 2 && control[0] == 'f' && char.IsDigit(control[1])) label = "F" + control.Substring(1);
            else if (control.StartsWith("numpad") && control.Length == 7 && char.IsDigit(control[6])) label = "Num " + control[6];
            return label != null;
        }
    }

    private static RebindLayout.Row Row(string label, string action, string part = null) =>
        new() { label = label, action = action, part = part };
}
