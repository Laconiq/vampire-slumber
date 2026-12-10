using Laconiq.Settings;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// The game's own settings, and its volumes and graphics details. Display, audio, accessibility and quality are
// com.laconiq.settings': applied by the SettingsLoader of the GameSettings prefab, made at startup in any scene.
public static class GameSettings
{
    public const string Group = "game";
    public const string Music = "music";
    public const string Sfx = "sfx";
    private const string LoaderPrefab = "GameSettings";

    public static readonly BoolSetting LevelCounter = new("game.level-counter", true, Group);
    public static readonly BoolSetting KeyPrompts = new("game.key-prompts", true, Group);
    public static readonly FloatSetting LightSpeed = new("game.light-speed", 1f, 0.5f, 2f, 0.1f, Group);

    // Graphics details, by preset from the lowest: the post-process volume of the game scene
    public static readonly BoolSetting BloomEffect =
        GraphicsQuality.Detail(new BoolSetting("graphics.bloom", true, GraphicsQuality.Group), _ => ApplyPostEffects(), false, true, true);
    public static readonly BoolSetting FilmEffects =
        GraphicsQuality.Detail(new BoolSetting("graphics.film-effects", true, GraphicsQuality.Group), _ => ApplyPostEffects(), false, true, true);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        VolumeSettings.Declare(VolumeSettings.Master);
        VolumeSettings.Declare(Music);
        VolumeSettings.Declare(Sfx);
        // The details above must be declared before the loader gives them their saved values
        _ = BloomEffect;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Object.Instantiate(Resources.Load<GameObject>(LoaderPrefab)).name = LoaderPrefab;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => ApplyPostEffects();

    public static void ApplyPostEffects()
    {
        foreach (Volume volume in Object.FindObjectsByType<Volume>())
        {
            // The game's post-process volume, not the brightness one of the package
            if (volume.sharedProfile == null || !volume.sharedProfile.Has<Bloom>()) continue;
            VolumeProfile profile = volume.profile; // an instance: the asset stays as committed
            SetActive<Bloom>(profile, BloomEffect.Value);
            SetActive<FilmGrain>(profile, FilmEffects.Value);
            SetActive<ChromaticAberration>(profile, FilmEffects.Value);
            SetActive<LensDistortion>(profile, FilmEffects.Value);
            SetActive<Vignette>(profile, FilmEffects.Value);
            SetActive<PaniniProjection>(profile, FilmEffects.Value);
        }
    }

    private static void SetActive<T>(VolumeProfile profile, bool active) where T : VolumeComponent
    {
        if (profile.TryGet(out T component))
            component.active = active;
    }
}
