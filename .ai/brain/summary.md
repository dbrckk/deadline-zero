# Repo Brain

- Index mode: incremental
- Files indexed: 615
- Files reparsed this run: 14
- Symbols: 3540
- Internal import edges: 832
- Impacted files: 81
- Selected tests: 40

## Languages
- java: 422 files
- gdscript: 120 files
- python: 73 files

## Highest-density symbol files
- godot/scripts/Main.gd: 96 symbols
- core/src/main/java/com/deadlinezero/game/progression/Upgrade.java: 75 symbols
- godot/scripts/Player.gd: 73 symbols
- godot/scripts/Enemy.gd: 72 symbols
- tools/audio/generate_deadline_zero_audio.py: 59 symbols
- android/src/androidTest/java/com/deadlinezero/game/android/AndroidGameplayVisualProbeTest.java: 55 symbols
- godot/scripts/Hud.gd: 50 symbols
- core/src/main/java/com/deadlinezero/game/screen/GameScreen.java: 45 symbols
- godot/scripts/Home.gd: 45 symbols
- core/src/main/java/com/deadlinezero/game/visual/EnvironmentRenderer.java: 36 symbols
- core/src/main/java/com/deadlinezero/game/world/ArenaHazardRuntime.java: 36 symbols
- core/src/main/java/com/deadlinezero/game/visual/GameArt.java: 34 symbols
- tools/blender/build_enemy_signatures.py: 32 symbols
- core/src/main/java/com/deadlinezero/game/entities/Enemy.java: 31 symbols
- core/src/main/java/com/deadlinezero/game/visual/DirectionalBootstrapArt.java: 31 symbols
- core/src/main/java/com/deadlinezero/game/meta/RunModifierContext.java: 29 symbols
- core/src/main/java/com/deadlinezero/game/visual/CombatHudRenderer.java: 28 symbols
- core/src/main/java/com/deadlinezero/game/visual/HighResDirectionalBootstrapArt.java: 28 symbols
- godot/scripts/Projectile.gd: 27 symbols
- core/src/main/java/com/deadlinezero/game/progression/LegendaryState.java: 26 symbols

## Agent routing
- Read impact.json first after project/change context.
- Use selected-tests.json before broad validation.
- Search lookup.json for symbol routing; ast-grep enrichment may provide exact ranges.
- Verify source before editing.

## ast-grep enrichment
- ast-grep outline: available
- AST index mode: incremental
- AST files reparsed this run: 1
- outline files retained: 498
- top-level items retained: 3488
- direct members retained: 3472
- symbol shards: 27
- route named symbols via ast-routing.json, then fetch one ast-symbols/<initial>.json shard

