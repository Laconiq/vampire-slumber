# CLAUDE.md

Vampire Slumber : jeu de puzzle 2D (Spooky 2D Jam '23), Unity 6.6 (`6000.6.10f1`), URP 17.6.
On joue deux personnages à tour de rôle : le vampire (marche, saute) et la chauve-souris (vole).
Chacun peut tourner des lumières avec les leviers ; les ombres font apparaître ou disparaître des
plateformes. Le vampire doit atteindre le cercueil de chaque niveau (7 niveaux).

## Code (`Assets/Scripts/`)

- `CharacterManager` possède **la seule** instance de `Controls` (Input System, `Controller/Controls.inputactions`)
  et transmet les touches au personnage actif. Les personnages n'écoutent aucune touche eux-mêmes :
  `PlayerController.SetMoveInput/TryJump`, `BatController.SetMoveInput`.
- Gel du vampire : une seule règle, `CharacterManager.RefreshVampireConstraints` (gelé quand la
  chauve-souris est active, sauf pendant qu'elle bouge une lumière).
- Leviers : `LightController` (sur chaque personnage) distingue le levier à portée de celui en cours
  d'utilisation ; `LightSwitch.Toggle` prend ou rend la main ; `CameraController.Focus` suit le
  personnage ou la lumière qu'il bouge.
- Niveaux : `LevelsManager` (liste de `Level`, spawns), `LevelTrigger` (cercueil : niveau suivant ;
  `restartLevel` pour le vide : retour au spawn), `LightSensor` (ouvre une porte tant qu'un rayon le touche).
- Effets (`Scripts/Feedback/`, Feel a été retiré) : `SoundPlayer` (un son au hasard sur son `AudioSource`),
  `ScaleBounce` (compression du saut, pulsation de la chauve-souris), `FloatMotion` (flottement des cercueils et du titre).
- Tout le code est dans `Assembly-CSharp` (pas d'asmdef) ; le code d'éditeur dans `Assets/Scripts/Editor/`.

## Piloter l'Éditeur : CLI `unity`

Le package `com.unity.pipeline` permet au CLI `unity` de parler à l'Éditeur ouvert (pas de MCP).
Compilation : `unity command script recompile` puis `unity --json command console status`
(`groundTruth.compilationFailed` fait foi).

**Test de bout en bout**, à lancer après tout changement de gameplay :

```bash
unity command editor.playmode start
unity command vampire_tests        # 22 vérifications, code de sortie 0 si tout passe
unity command editor.playmode stop
```

`vampire_tests` (`Assets/Scripts/Editor/VampirePipelineCommands.cs`) recharge `MainScene` et joue
au clavier virtuel : déplacements, changement de personnage (Q), leviers (E, rotation A/D), vide,
cercueil. Il ne démarre pas le Play Mode lui-même : l'entrée en Play Mode recharge le domaine et
couperait la commande.

## Pièges

- **Ne pas enregistrer `MainScene` sans nécessité** : sous Unity 6.6, une sauvegarde y écrit
  ~42 000 lignes de maillages `ShadowCaster2D` en overrides des prefabs de niveaux. Pour un petit
  changement de scène (retirer un objet, changer un script), éditer le YAML, après avoir ouvert une
  scène vide dans l'Éditeur, puis `AssetDatabase.Refresh` et rouvrir la scène.
- Renommer un champ sérialisé : renommer aussi la clé dans les prefabs et scènes (y compris les
  `propertyPath` des overrides), sinon la référence est perdue.
- La police `Assets/Fonts/Pixel Musketeer SDF.asset` est dynamique : TMP la remplit à l'affichage.
  `Editor/DynamicFontSaveGuard.cs` la vide avant chaque sauvegarde pour que le fichier ne change pas ;
  si elle apparaît quand même modifiée, `git restore` la remet.

## Git

Fusion en fast-forward uniquement (pas de commit de merge, pas de « Rebase and merge » GitHub) :
une branche par changement, une PR, puis `git push origin <sha>:main`.
