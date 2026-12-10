# CLAUDE.md

Vampire Slumber : jeu de puzzle 2D (Spooky 2D Jam '23), Unity 6.7 (`6000.7.0f1`), URP 17.7.
On joue deux personnages à tour de rôle : le vampire (marche, saute) et la chauve-souris (vole).
Chacun peut tourner des lumières avec les leviers ; les ombres font apparaître ou disparaître des
plateformes. Le vampire doit atteindre le cercueil de chaque niveau (7 niveaux).

## Code (`Assets/Scripts/`)

- `CharacterManager` possède l'instance de `Controls` qui joue (Input System, `Controller/Controls.inputactions`)
  et transmet les touches au personnage actif. Les personnages n'écoutent aucune touche eux-mêmes :
  `PlayerController.SetMoveInput/TryJump`, `BatController.SetMoveInput`.
- Touches (`com.laconiq.input`) : `GameControls` donne la copie partagée à `GameInput.Use` et décrit
  les lignes de l'écran de rebind (`Layout`) ; la copie de `CharacterManager` la suit par
  `InputBindings.Track`. Cartes : `Player`, `Light` (rotation, à part pour que A/D ne soient pas en
  conflit avec la marche), `Bat`, `Game` (changement de personnage, pause : toujours active).
  Un nom de touche affiché passe par `GameControls.Key("Player/Interaction")`, jamais en dur.
- Gel du vampire : une seule règle, `CharacterManager.RefreshVampireConstraints` (gelé quand la
  chauve-souris est active, sauf pendant qu'elle bouge une lumière).
- Leviers : `LightController` (sur chaque personnage) distingue le levier à portée de celui en cours
  d'utilisation ; `LightSwitch.Toggle` prend ou rend la main ; `CameraController.Focus` suit le
  personnage ou la lumière qu'il bouge.
- Niveaux : `LevelsManager` (liste de `Level`, spawns), `LevelTrigger` (cercueil : niveau suivant ;
  `restartLevel` pour le vide : retour au spawn), `LightSensor` (ouvre une porte tant qu'un rayon le touche).
- Effets (`Scripts/Feedback/`, Feel a été retiré) : `SoundPlayer` (un son au hasard sur son `AudioSource`),
  `ScaleBounce` (compression du saut, pulsation de la chauve-souris), `FloatMotion` (flottement des cercueils et du titre).
- UI (UI Toolkit, `com.laconiq.uitk`, `Assets/UI/`) : `MainMenu` (titre, options, touches),
  `GameHud` (compteur de niveau, pause par `GameTime` de core, fin), `ControlsScreen` (rebind),
  `GameOptions` (pages d'options). Thème `VampireTheme.tss` = `LaconiqUitk.uss` (styles des
  contrôles du package) + `Vampire.uss`. Plus de uGUI ni de TextMesh Pro.
- Réglages (`com.laconiq.settings`, `Scripts/Settings/`) : `GameSettings` (réglages du jeu, post-effets,
  charge `Resources/GameSettings.prefab` au démarrage : profil de qualité, volumes du `Mixer`
  Master/Music/SFX).
- Tout le code est dans `Assembly-CSharp` (pas d'asmdef) ; le code d'éditeur dans `Assets/Scripts/Editor/`.

## Piloter l'Éditeur : CLI `unity`

Le package `com.unity.pipeline` permet au CLI `unity` de parler à l'Éditeur ouvert (pas de MCP).
Compilation : `unity command script recompile` puis `unity --json command console status`
(`groundTruth.compilationFailed` fait foi).

**Test de bout en bout**, à lancer après tout changement de gameplay :

```bash
unity command editor.playmode start
unity command vampire_tests        # 38 vérifications, code de sortie 0 si tout passe
unity command editor.playmode stop
```

`vampire_tests` (`Assets/Scripts/Editor/VampirePipelineCommands.cs`) recharge `MainScene` et joue
au clavier et à la manette virtuels : déplacements, changement de personnage (Q), leviers (E, rotation
A/D), pause, touche changée (rebind), puis à la manette : pause par Start, menus au D-Pad, rebind
d'un bouton dans l'écran Controls, vide, cercueil. UI Toolkit ignore la navigation quand la Game
view n'a pas le focus : le test la lui donne, et si Unity n'est pas l'application au premier plan,
les 8 vérifications de menus à la manette sortent en `SKIP` (pas en échec). Pour les jouer, mettre
Unity au premier plan avant de lancer la commande. Il ne démarre pas le Play Mode lui-même : l'entrée en Play Mode recharge le domaine et
couperait la commande.

## Pièges

- **Ne pas enregistrer `MainScene` sans nécessité** : sous Unity 6.6, une sauvegarde y écrit
  ~42 000 lignes de maillages `ShadowCaster2D` en overrides des prefabs de niveaux. Pour un petit
  changement de scène (retirer un objet, changer un script), éditer le YAML, après avoir ouvert une
  scène vide dans l'Éditeur, puis `AssetDatabase.Refresh` et rouvrir la scène.
- Renommer un champ sérialisé : renommer aussi la clé dans les prefabs et scènes (y compris les
  `propertyPath` des overrides), sinon la référence est perdue.
- Les packages `com.laconiq.*` ne sont pas signés : Unity 6.7 ouvre la fenêtre « Unofficial Unity
  Source » à chaque résolution de packages, et elle bloque le CLI (`blocked_by_dialog`) tant
  qu'on ne l'a pas fermée à la main.
- `com.laconiq.core` est épinglé à 0.1.4 : settings 0.2.1 déclare 0.1.1 mais a besoin de `Prefs.IsLocalKey`
  (Laconiq/unity-packages#62).

## Git

Fusion en fast-forward uniquement (pas de commit de merge, pas de « Rebase and merge » GitHub) :
une branche par changement, une PR, puis `git push origin <sha>:main`.
