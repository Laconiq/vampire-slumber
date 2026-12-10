using Laconiq.UITK;
using UnityEngine.UIElements;

// What every UI Toolkit screen of the game shares: the panel the scene transitions draw on, and the scenes.
public static class GameUI
{
    public const int MenuScene = 0;
    public const int GameScene = 1;

    public static void Use(UIDocument document)
    {
        ScreenTransition.PanelSettings = document.panelSettings;
        ScreenTransition.Effect = () => new FadeWipe();
    }
}
