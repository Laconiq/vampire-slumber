using Laconiq.Settings;
using Laconiq.UITK;
using UnityEngine.UIElements;

// The options screen, the same in the main menu and in the pause: one tab per page.
public static class GameOptions
{
    public static OptionsScreen Build(VisualElement panel)
    {
        SettingsPages.Text = (id, english) => id == "volume." + GameSettings.Sfx ? "Effects" : english;
        OptionsPage graphics = SettingsPages.Graphics();
        int reset = graphics.Rows.Count - 1;
        graphics.Rows.Insert(reset, Options.Toggle("Bloom", GameSettings.BloomEffect));
        graphics.Rows.Insert(reset + 1, Options.Toggle("Film effects", GameSettings.FilmEffects));

        OptionsPage accessibility = SettingsPages.Comfort();
        // What the game has: no shake, flash, hit, particle or typewriter text
        accessibility.Rows.RemoveAll(row => row.Id is "comfort.screen-shake" or "comfort.flashes" or "comfort.reduced-impact"
            or "comfort.reduced-particles" or "comfort.text-speed");

        return new OptionsScreen(panel,
            new OptionsPage("game", "Game",
                Options.Toggle("Level counter", GameSettings.LevelCounter),
                Options.Toggle("Key prompts", GameSettings.KeyPrompts),
                Options.Slider("Light speed", GameSettings.LightSpeed, value => $"x{value:0.0}"),
                Options.Reset("Reset", GameSettings.Group, "Reset?")),
            SettingsPages.Display(),
            graphics,
            SettingsPages.Audio(GameSettings.Music, GameSettings.Sfx),
            accessibility);
    }
}
