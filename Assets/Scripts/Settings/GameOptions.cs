using Laconiq.Settings;
using System.Collections.Generic;
using Laconiq.UITK;
using UnityEngine;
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

        var pages = new List<OptionsPage>
        {
            new("game", "Game",
                Options.Toggle("Level counter", GameSettings.LevelCounter),
                Options.Toggle("Key prompts", GameSettings.KeyPrompts),
                Options.Slider("Light speed", GameSettings.LightSpeed, value => $"x{value:0.0}"),
                Options.Reset("Reset", GameSettings.Group, "Reset?")),
        };
        // In a browser the page owns the window and the frame pacing: no display page
        if (Application.platform != RuntimePlatform.WebGLPlayer)
            pages.Add(SettingsPages.Display());
        pages.Add(graphics);
        pages.Add(SettingsPages.Audio(GameSettings.Music, GameSettings.Sfx));
        pages.Add(accessibility);
        return new OptionsScreen(panel, pages.ToArray());
    }
}
