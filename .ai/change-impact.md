# Change impact

Base: 059bc1e4387a5f443ddae9bf026a63f27f0c45de
Head: 9617bf54c4e107ce7a1a58134a749bc0210fb0c4

## Changed files
- A .github/workflows/unity-android-build.yml
- M .gitignore
- M README.md
- M docs/QUALITY_VOCABULARY.md
- A docs/UNITY_MIGRATION.md
- A tools/unity/convert_assets_to_fbx.py
- A tools/unity/verify_unity_ci.sh
- A unity/.gitignore
- A unity/Assets/Editor/DzAndroidBuild.cs
- A unity/Assets/Editor/DzAssetPostprocessor.cs
- A unity/Assets/Editor/DzMigrationProbes.cs
- A unity/Assets/Editor/DzPostGradeFeatureSetup.cs
- A unity/Assets/Editor/DzProjectSetup.cs
- A unity/Assets/Editor/DzTmpSetup.cs
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_anvil_v2.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_rook_v2.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_survivor_armor_anvil.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_survivor_armor_rook.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_survivor_armor_vesper.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_survivor_armor_wraith.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_anvil.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_anvil_lod1.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_anvil_lod2.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_rook.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_rook_lod1.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_rook_lod2.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_vesper.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_vesper_lod1.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_vesper_lod2.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_wraith.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_wraith_lod1.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_wraith_lod2.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_helmet_anvil.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_helmet_rook.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_helmet_vesper.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_v2_helmet_wraith.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_vesper_v2.fbx
- A unity/Assets/Resources/Art/Converted/generated/actors/dz_wraith_v2.fbx
- A unity/Assets/Resources/Art/Converted/generated/arena/dz_bulkhead_wall.fbx
- A unity/Assets/Resources/Art/Converted/generated/arena/dz_cable_trench.fbx
- A unity/Assets/Resources/Art/Converted/generated/arena/dz_floor_plate_cluster.fbx
- A unity/Assets/Resources/Art/Converted/generated/arena/dz_overhead_gantry.fbx
- A unity/Assets/Resources/Art/Converted/generated/arena/dz_service_pylon.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_boss_frame.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_boss_sigil_cinder.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_boss_sigil_drowned.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_boss_sigil_quarantine.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_boss_sigil_reactor.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_enemy_armor_basic.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_enemy_armor_chubby.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_enemy_brute_shoulders.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_enemy_charger_ram.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_enemy_elite_crown.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_enemy_harrier_wings.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_enemy_regenerator_sacs.fbx
- A unity/Assets/Resources/Art/Converted/generated/enemies/dz_enemy_runner_blades.fbx
- A unity/Assets/Resources/Art/Converted/generated/hazards/dz_sector_vent.fbx
- A unity/Assets/Resources/Art/Converted/generated/heroes/dz_hero_kit_anvil.fbx
- A unity/Assets/Resources/Art/Converted/generated/heroes/dz_hero_kit_rook.fbx
- A unity/Assets/Resources/Art/Converted/generated/heroes/dz_hero_kit_vesper.fbx
- ... 199 more

## Affected areas
- .github
- (root)
- docs
- tools
- unity

## Related test candidates
- No direct filename-based test match detected.

## Agent guidance
- Read this file before broad repository exploration.
- Inspect only the affected areas first.
- Use .ai/commands.json to choose validation commands.
- Expand scope only if the change crosses module boundaries or tests fail.
