using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Laconiq.Input;
using Unity.Cinemachine;
using Unity.Pipeline.Commands;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Lives under Editor/ so the game build never depends on the Pipeline package.
public static class VampirePipelineCommands
{
    // The global group keeps the bare name: `unity command vampire_tests`.
    private const string GlobalGroup = "global";
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;

    [CliGroupCommand(GlobalGroup, "Play-mode end-to-end test: reloads MainScene and drives both characters with a virtual keyboard (move, switch character, light switches, void, coffin). Needs Play Mode: run `unity command editor.playmode start` first.", Name = "vampire_tests")]
    internal static async Task<ExitCode> RunTests(CommandContext cmd)
    {
        if (!EditorApplication.isPlaying)
        {
            cmd.Log.Error("Play Mode is off. Run `unity command editor.playmode start`, then this command again.");
            return ExitCode.Failed;
        }

        var run = new TestRun(cmd);
        InputSettings settings = InputSystem.settings;
        var previousEditorBehavior = settings.editorInputBehaviorInPlayMode;
        var previousBackgroundBehavior = settings.backgroundBehavior;
        // The Editor is usually not focused while the CLI runs: let the virtual keyboard reach the game anyway.
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        run.Keyboard = InputSystem.AddDevice<Keyboard>("VampireTestsKeyboard");
        try
        {
            SceneManager.LoadScene("MainScene");
            await run.Wait(0.6f);
            await run.Scenario();
        }
        finally
        {
            InputSystem.RemoveDevice(run.Keyboard);
            settings.editorInputBehaviorInPlayMode = previousEditorBehavior;
            settings.backgroundBehavior = previousBackgroundBehavior;
        }

        cmd.Log.Info($"{run.Passed} passed, {run.Failed} failed.");
        return run.Failed == 0 ? ExitCode.Success : ExitCode.Failed;
    }

    private class TestRun
    {
        private readonly CommandContext _cmd;
        public Keyboard Keyboard;
        public int Passed;
        public int Failed;

        public TestRun(CommandContext cmd) => _cmd = cmd;

        // Waits frame by frame (Task.Delay would not follow the Editor's frames), in real time: the pause stops game time.
        public async Task Wait(float seconds)
        {
            float end = Time.unscaledTime + seconds;
            while (Time.unscaledTime < end)
            {
                await Task.Yield();
                _cmd.CancellationToken.ThrowIfCancellationRequested();
            }
        }

        private async Task Hold(Key key, float seconds)
        {
            InputSystem.QueueStateEvent(Keyboard, new KeyboardState(key));
            await Wait(seconds);
            InputSystem.QueueStateEvent(Keyboard, new KeyboardState());
            await Wait(0.15f);
        }

        private Task Tap(Key key) => Hold(key, 0.08f);

        private void Check(string name, bool ok, object detail = null)
        {
            if (ok) Passed++; else Failed++;
            _cmd.Result.WriteRecord(new { result = ok ? "PASS" : "FAIL", check = name, detail = detail?.ToString() ?? "" });
        }

        public async Task Scenario()
        {
            var characters = Object.FindAnyObjectByType<CharacterManager>();
            var levels = Object.FindAnyObjectByType<LevelsManager>();
            var camera = Object.FindAnyObjectByType<CinemachineCamera>();
            PlayerController vampire = characters.Vampire;
            BatController bat = characters.Bat;
            var vampireBody = vampire.GetComponent<Rigidbody2D>();
            var batBody = bat.GetComponent<Rigidbody2D>();
            var vampireLight = vampire.GetComponent<LightController>();
            var batLight = bat.GetComponent<LightController>();
            var hud = Object.FindAnyObjectByType<GameHud>();
            var levelList = (List<Level>)typeof(LevelsManager).GetField("levels", Private).GetValue(levels);
            string level1 = $"Level 1/{levelList.Count}";

            // Start
            Check("start: vampire active", characters.IsVampireActive);
            Check("start: vampire free, bat frozen", vampireBody.constraints == RigidbodyConstraints2D.FreezeRotation && batBody.constraints == RigidbodyConstraints2D.FreezeAll, $"{vampireBody.constraints}/{batBody.constraints}");
            Check("start: level text", hud.LevelText == level1, hud.LevelText);
            Check("start: camera on vampire", camera.Follow == vampire.transform);

            // Vampire moves, bat does not
            float vampireX = vampire.transform.position.x;
            Vector3 batPosition = bat.transform.position;
            await Hold(Key.D, 0.6f);
            Check("D moves the vampire right", vampire.transform.position.x > vampireX + 0.5f, (vampire.transform.position.x - vampireX).ToString("F2"));
            Check("the bat stays put", Vector3.Distance(bat.transform.position, batPosition) < 0.05f);

            // Switch to the bat
            await Tap(Key.Q);
            Check("Q: bat active", !characters.IsVampireActive);
            Check("Q: vampire frozen, bat free", vampireBody.constraints == RigidbodyConstraints2D.FreezeAll && batBody.constraints == RigidbodyConstraints2D.FreezeRotation, $"{vampireBody.constraints}/{batBody.constraints}");
            Check("Q: camera on bat", camera.Follow == bat.transform);
            vampireX = vampire.transform.position.x;
            float batY = bat.transform.position.y;
            await Hold(Key.W, 0.4f);
            Check("W moves the bat up", bat.transform.position.y > batY + 0.3f, (bat.transform.position.y - batY).ToString("F2"));
            await Hold(Key.D, 0.4f);
            Check("D leaves the vampire alone while the bat is active", Mathf.Abs(vampire.transform.position.x - vampireX) < 0.05f);
            await Tap(Key.Q);
            Check("Q again: vampire active", characters.IsVampireActive && vampireBody.constraints == RigidbodyConstraints2D.FreezeRotation && batBody.constraints == RigidbodyConstraints2D.FreezeAll);

            // The vampire uses a light switch
            LightSwitch lightSwitch = Object.FindObjectsByType<LightSwitch>()
                .OrderBy(s => Vector3.Distance(s.transform.position, vampire.transform.position)).First();
            vampire.transform.position = lightSwitch.transform.position;
            vampireBody.linearVelocity = Vector2.zero;
            await Wait(0.4f);
            await Tap(Key.E);
            Check("E: vampire uses the switch", vampireLight.IsInteracting && vampireLight.ActiveSwitch == lightSwitch);
            Check("E: camera on the light", camera.Follow == lightSwitch.associatedLight.transform, camera.Lens.OrthographicSize);
            Transform light = lightSwitch.associatedLight.transform.GetChild(0);
            float angleBefore = light.localEulerAngles.z;
            vampireX = vampire.transform.position.x;
            await Hold(Key.A, 0.5f);
            float angleAfter = light.localEulerAngles.z;
            Check("A rotates the light", Mathf.Abs(Mathf.DeltaAngle(angleBefore, angleAfter)) > 3f, $"{angleBefore:F1} -> {angleAfter:F1}");
            Check("the vampire cannot walk while using the switch", Mathf.Abs(vampire.transform.position.x - vampireX) < 0.05f);
            Check("releasing the key stops the wheel", lightSwitch.lightRotation == 0f && !lightSwitch.objectIsRotating);
            await Tap(Key.E);
            Check("E again: vampire leaves the switch", !vampireLight.IsInteracting && camera.Follow == vampire.transform);

            // The bat uses the switch: the vampire must be able to fall
            await Tap(Key.Q);
            bat.transform.position = lightSwitch.transform.position;
            await Wait(0.4f);
            await Tap(Key.E);
            Check("bat on a switch unfreezes the vampire", batLight.IsInteracting && vampireBody.constraints == RigidbodyConstraints2D.FreezeRotation, vampireBody.constraints);
            await Tap(Key.Q);
            Check("switching character ends the bat's interaction", !batLight.IsInteracting && characters.IsVampireActive && lightSwitch.GetComponent<SpriteRenderer>().color.a == 1f);

            // Pause: the Options key stops the game and the characters, and gives them back
            Vector3 pausedAt = vampire.transform.position;
            await Tap(Key.Escape);
            Check("Escape pauses the game", hud.IsPaused && Time.timeScale == 0f, Time.timeScale);
            await Hold(Key.D, 0.3f);
            Check("the vampire stays put during the pause", Vector3.Distance(vampire.transform.position, pausedAt) < 0.05f);
            await Tap(Key.Escape);
            Check("Escape again resumes", !hud.IsPaused && Time.timeScale == 1f, Time.timeScale);

            // Rebind: a key chosen in the controls screen reaches the characters' own copy of the actions
            string savedKeys = InputBindings.OverridesJson;
            try
            {
                InputAction jump = InputBindings.FindAction("Player/Jump");
                jump.ApplyBindingOverride(InputBindings.FindBinding(jump, InputBindings.KeyboardScheme), "<Keyboard>/j");
                InputBindings.Save();
                float groundY = vampire.transform.position.y;
                await Tap(Key.J);
                await Wait(0.15f);
                Check("a rebound key (J for Jump) makes the vampire jump", vampire.transform.position.y > groundY + 0.2f, (vampire.transform.position.y - groundY).ToString("F2"));
                Check("key names follow the rebind", GameControls.Key("Player/Jump") == "J", GameControls.Key("Player/Jump"));
            }
            finally
            {
                InputBindings.Apply(InputBindings.Reference, savedKeys);
                InputBindings.Save();
            }
            await Wait(1f);

            // Void and coffin
            LevelTrigger[] triggers = Object.FindObjectsByType<LevelTrigger>();
            FieldInfo restartField = typeof(LevelTrigger).GetField("restartLevel", Private);
            LevelTrigger voidTrigger = triggers.First(t => (bool)restartField.GetValue(t));
            Vector3 spawn = levelList[0].vampireSpawn.transform.position;
            vampire.transform.position = voidTrigger.GetComponent<Collider2D>().bounds.center;
            await Wait(0.3f);
            Check("the void puts the vampire back at the spawn", Vector3.Distance(vampire.transform.position, spawn) < 1.5f && hud.LevelText == level1, hud.LevelText);
            LevelTrigger coffin = triggers.Where(t => t != voidTrigger)
                .OrderBy(t => Vector3.Distance(t.transform.position, spawn)).First();
            vampire.transform.position = coffin.GetComponent<Collider2D>().bounds.center;
            await Wait(0.3f);
            Check("the coffin leads to level 2", hud.LevelText == $"Level 2/{levelList.Count}", hud.LevelText);
        }
    }
}
