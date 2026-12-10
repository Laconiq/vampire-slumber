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

    private static RebindLayout.Row Row(string label, string action, string part = null) =>
        new() { label = label, action = action, part = part };
}
