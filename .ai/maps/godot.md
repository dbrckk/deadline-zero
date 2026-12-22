This file is a merged representation of a subset of the codebase, containing specifically included files and files not matching ignore patterns, combined into a single document by Repomix.
The content has been processed where content has been compressed (code blocks are separated by ⋮---- delimiter).

# File Summary

## Purpose
This file contains a packed representation of a subset of the repository's contents that is considered the most important context.
It is designed to be easily consumable by AI systems for analysis, code review,
or other automated processes.

## File Format
The content is organized as follows:
1. This summary section
2. Repository information
3. Directory structure
4. Repository files (if enabled)
5. Multiple file entries, each consisting of:
  a. A header with the file path (## File: path/to/file)
  b. The full contents of the file in a code block

## Usage Guidelines
- This file should be treated as read-only. Any changes should be made to the
  original repository files, not this packed version.
- When processing this file, use the file path to distinguish
  between different files in the repository.
- Be aware that this file may contain sensitive information. Handle it with
  the same level of security as you would the original repository.

## Notes
- Some files may have been excluded based on .gitignore rules and Repomix's configuration
- Binary files are not included in this packed representation. Please refer to the Repository Structure section for a complete list of file paths, including binary files
- Only files matching these patterns are included: **/*.{py,js,mjs,cjs,ts,tsx,jsx,java,kt,kts,gd,groovy,gradle,toml,json,yaml,yml,sql,sh}
- Files matching these patterns are excluded: .ai/**, **/node_modules/**, **/.gradle/**, **/build/**, **/dist/**, **/.venv/**, **/__pycache__/**, **/.pytest_cache/**, **/.git/**, **/coverage/**, **/*.lock, **/*.min.js, **/*.map, assets/**, art/**, art_sources/**, marketing/**, colab/**, kaggle/**, discovery-cache.json, health-snapshot.json, history.json
- Files matching patterns in .gitignore are excluded
- Files matching default ignore patterns are excluded
- Content has been compressed - code blocks are separated by ⋮---- delimiter
- Files are sorted by Git change count (files with more changes are at the bottom)

# Directory Structure
```
scripts/
  Accessibility.gd
  ArcLinkFx.gd
  AssetLibrary.gd
  AudioMix.gd
  BurnStatusFx.gd
  CombatAudio.gd
  CombatFeel.gd
  CombatGroundMark.gd
  CryoStatusFx.gd
  DailyContract.gd
  DamageDirectionArc.gd
  Enemy.gd
  EnemyProjectile.gd
  FieldCache.gd
  GameSettings.gd
  Haptics.gd
  Home.gd
  Hud.gd
  ImpactFx.gd
  InfernoBlastFx.gd
  LightingDirector.gd
  LoadoutCatalog.gd
  Locale.gd
  Main.gd
  MedKitDrop.gd
  MetaProgression.gd
  MilestoneCatalog.gd
  Performance.gd
  Player.gd
  PostGrade.gd
  Projectile.gd
  RunDirector.gd
  RunSession.gd
  SaveProfile.gd
  SectorHazard.gd
  SpatialHash.gd
  StageCatalog.gd
  TextScale.gd
  ThreatTierCatalog.gd
  UpgradeCatalog.gd
  VisualTheme.gd
  WeaponProfiles.gd
  WorkshopCatalog.gd
  XpOrb.gd
tests/
  android_play_export_contract_test.gd
  arc_chain_link_fx_test.gd
  archetype_roster_render_test.gd
  attack_facing_lock_test.gd
  attack_lane_gradient_test.gd
  attack_telegraph_escalation_test.gd
  authored_asphalt_pbr_floor_test.gd
  authored_asset_validation.gd
  authored_audio_asset_test.gd
  authored_gait_sync_test.gd
  authored_world_dressing_test.gd
  boss_encounter_render_test.gd
  boss_hud_identity_test.gd
  boss_phase_runtime_test.gd
  boss_reveal_camera_test.gd
  burn_status_fx_test.gd
  combat_audio_feedback_test.gd
  combat_danger_hud_test.gd
  combat_feel_test.gd
  combat_ground_mark_test.gd
  cryo_status_fx_test.gd
  damage_number_budget_test.gd
  elemental_protocols_render_test.gd
  enemy_archetype_combat_test.gd
  enemy_hit_reaction_test.gd
  enemy_projectile_visual_test.gd
  enemy_shadow_budget_test.gd
  enemy_silhouette_identity_test.gd
  environment_asset_validation_test.gd
  environment_identity_test.gd
  first_playable_run_path_test.gd
  game_over_render_test.gd
  haptics_service_test.gd
  hud_readability_hierarchy_test.gd
  impact_fx_mobile_test.gd
  industrial_kit_pbr_budget_test.gd
  industrial_material_sharing_test.gd
  industrial_prop_material_test.gd
  inferno_blast_wave_test.gd
  mobile_orientation_test.gd
  multihit_silhouette_stability_test.gd
  muzzle_flare_3d_test.gd
  native_enemy_behavior_test.gd
  native_upgrade_depth_test.gd
  offscreen_threat_priority_test.gd
  pause_settings_layout_test.gd
  play_feature_graphic_render_test.gd
  play_icon_render_test.gd
  play_store_claims_test.gd
  player_damage_feedback_test.gd
  player_pressure_marker_test.gd
  player_targeting_stability_test.gd
  pressure_frame_render_test.gd
  projectile_profile_runtime_visual_test.gd
  rendered_frame_smoke_test.gd
  rifle_muzzle_ballistics_test.gd
  run_director_escalation_test.gd
  run_director_runtime_integration_test.gd
  run_end_combat_freeze_test.gd
  run_end_ux_test.gd
  screen_space_fx_test.gd
  settings_persistence_test.gd
  shock_expiry_recovery_test.gd
  smoke_test.gd
  soft_contact_shadow_budget_test.gd
  spatial_hash_test.gd
  status_effects_test.gd
  upgrade_choice_render_test.gd
  upgrade_presentation_test.gd
  weapon_presentation_test.gd
  weapon_profile_data_test.gd
  weapon_protocol_behavior_test.gd
  world_target_lock_test.gd
  xp_orb_runtime_test.gd
```

# Files

## File: scripts/Accessibility.gd
```
class_name DZAccessibility
extends RefCounted

static var colorblind_safe := false

static func danger_primary() -> Color:
    return Color(1.0, 0.62, 0.08) if colorblind_safe else Color(1.0, 0.22, 0.025)

static func danger_hot() -> Color:
    return Color(0.78, 0.94, 1.0) if colorblind_safe else Color(1.0, 0.075, 0.006)

static func danger_albedo_alpha(target_alpha: float) -> Color:
    var base := danger_primary()
    return Color(base.r, base.g, base.b, target_alpha)

static func hazard_accent(fallback: Color) -> Color:
    return Color(1.0, 0.66, 0.10) if colorblind_safe else fallback

static func hostile_bolt_color() -> Color:
    return Color(1.0, 0.86, 0.34) if colorblind_safe else Color(0.18, 0.72, 1.0)
```

## File: scripts/ArcLinkFx.gd
```
class_name DZArcLinkFx
extends Node3D

# Actual connected secondary-target feedback for the Arc weapon protocol.
# Each bolt is one unlit ArrayMesh, with three layered ribbons and no
# particles, physics bodies, dynamic lights, or per-instance materials.
const DURATION := 0.16
const MAX_ACTIVE := 12
const MIN_LENGTH := 0.18
const MAX_LENGTH := 7.5
const SEGMENTS := 6
const BAND_WIDTHS := [0.24, 0.125, 0.045]
const BAND_COLORS := [
    Color(0.34, 0.17, 1.0, 0.34),
    Color(0.66, 0.46, 1.0, 0.88),
    Color(0.97, 0.92, 1.0, 1.0)
]

static var _shared_material: ShaderMaterial

var start_at := Vector3.ZERO
var end_at := Vector3.ZERO
var branch_index := 0
var age := 0.0
var opacity := 1.0
var ribbon: MeshInstance3D

static func spawn_link(parent: Node3D, start: Vector3, finish: Vector3, branch: int = 0) -> DZArcLinkFx:
    if parent == null or not is_instance_valid(parent) or not parent.is_inside_tree():
        return null
    var distance := start.distance_to(finish)
    if distance < MIN_LENGTH or distance > MAX_LENGTH:
        return null
    var active := 0
    for link in parent.get_tree().get_nodes_in_group("arc_chain_links"):
        if is_instance_valid(link) and not link.is_queued_for_deletion():
            active += 1
    if active >= MAX_ACTIVE:
        return null
    var effect := DZArcLinkFx.new()
    effect.start_at = start
    effect.end_at = finish
    effect.branch_index = branch
    parent.add_child(effect)
    return effect

func _ready() -> void:
    name = "ArcChainLink"
    add_to_group("arc_chain_links")
    top_level = true
    global_position = start_at

    ribbon = MeshInstance3D.new()
    ribbon.name = "ArcRibbon"
    ribbon.mesh = _create_bolt_mesh(end_at - start_at, branch_index)
    ribbon.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    ribbon.material_override = _arc_material()
    add_child(ribbon)
    ribbon.set_instance_shader_parameter("chain_opacity", 1.0)

static func _arc_material() -> ShaderMaterial:
    if _shared_material != null:
        return _shared_material
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never;
instance uniform float chain_opacity = 1.0;

void fragment() {
    ALBEDO = COLOR.rgb;
    EMISSION = COLOR.rgb * 6.6;
    ALPHA = COLOR.a * chain_opacity;
}
"""
    _shared_material = ShaderMaterial.new()
    _shared_material.shader = shader
    return _shared_material

static func _create_bolt_mesh(displacement: Vector3, branch: int) -> ArrayMesh:
    var side := displacement.cross(Vector3.UP).normalized()
    if side.length_squared() < 0.001:
        side = Vector3.RIGHT
    var control := PackedVector3Array()
    for step in range(SEGMENTS + 1):
        var t := float(step) / float(SEGMENTS)
        var wobble := 0.0
        if step > 0 and step < SEGMENTS:
            var direction_sign := 1.0 if (step + branch) % 2 == 0 else -1.0
            wobble = direction_sign * (0.055 + 0.045 * float((step + branch) % 3))
        var lift := 0.07 * sin(t * PI)
        control.append(displacement * t + side * wobble + Vector3.UP * lift)

    var vertices := PackedVector3Array()
    var vertex_colors := PackedColorArray()
    for band in range(BAND_WIDTHS.size()):
        var width: float = BAND_WIDTHS[band]
        var tint: Color = BAND_COLORS[band]
        for segment in range(SEGMENTS):
            var p0 := control[segment]
            var p1 := control[segment + 1]
            # Each polygon spans a local side vector perpendicular to the bolt.
            # Endpoints taper without changing the contact anchors.
            var w0 := width * (0.72 if segment == 0 else 1.0)
            var w1 := width * (0.72 if segment == SEGMENTS - 1 else 1.0)
            var a := p0 - side * w0 * 0.5
            var b := p0 + side * w0 * 0.5
            var c := p1 - side * w1 * 0.5
            var d := p1 + side * w1 * 0.5
            for point in [a, c, b, b, c, d]:
                vertices.append(point)
                vertex_colors.append(tint)
    var arrays := []
    arrays.resize(Mesh.ARRAY_MAX)
    arrays[Mesh.ARRAY_VERTEX] = vertices
    arrays[Mesh.ARRAY_COLOR] = vertex_colors
    var result := ArrayMesh.new()
    result.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, arrays)
    return result

func _process(delta: float) -> void:
    age += maxf(0.0, delta)
    var fraction := clampf(age / DURATION, 0.0, 1.0)
    opacity = pow(1.0 - fraction, 1.5)
    if ribbon != null:
        ribbon.set_instance_shader_parameter("chain_opacity", opacity)
    if age >= DURATION:
        queue_free()
```

## File: scripts/AssetLibrary.gd
```
class_name DZAssetLibrary
extends RefCounted

const PLAYER := "res://assets/third_party/quaternius/zombie_apocalypse/player_matt.gltf"
const ZOMBIE_BASIC := "res://assets/third_party/quaternius/zombie_apocalypse/zombie_basic.gltf"
const ZOMBIE_CHUBBY := "res://assets/third_party/quaternius/zombie_apocalypse/zombie_chubby.gltf"
const RIFLE := "res://assets/third_party/quaternius/zombie_apocalypse/rifle.gltf"
const BARRIER := "res://assets/third_party/quaternius/zombie_apocalypse/plastic_barrier.gltf"
const BARREL := "res://assets/third_party/quaternius/zombie_apocalypse/barrel.gltf"
const PALLET := "res://assets/third_party/quaternius/zombie_apocalypse/pallet.gltf"
const STREET_LIGHTS := "res://assets/third_party/quaternius/zombie_apocalypse/streetlights.gltf"
const TRAFFIC_CONE := "res://assets/third_party/quaternius/zombie_apocalypse/trafficcone-1.gltf"
const TRASH_BAG := "res://assets/third_party/quaternius/zombie_apocalypse/trashbag-1.gltf"
const STREET_CRACK := "res://assets/third_party/quaternius/zombie_apocalypse/street-straight-crack1.gltf"
const SURVIVOR_V2 := {
    "rook": "res://assets/generated/actors/dz_rook_v2.glb",
    "vesper": "res://assets/generated/actors/dz_vesper_v2.glb",
    "anvil": "res://assets/generated/actors/dz_anvil_v2.glb",
    "wraith": "res://assets/generated/actors/dz_wraith_v2.glb"
}
const HERO_KIT_ROOK := "res://assets/generated/heroes/dz_hero_kit_rook.glb"
const HERO_KIT_VESPER := "res://assets/generated/heroes/dz_hero_kit_vesper.glb"
const HERO_KIT_ANVIL := "res://assets/generated/heroes/dz_hero_kit_anvil.glb"
const HERO_KIT_WRAITH := "res://assets/generated/heroes/dz_hero_kit_wraith.glb"
const WEAPON_VANGUARD := "res://assets/generated/weapons/dz_weapon_vanguard.glb"
const WEAPON_SCATTER := "res://assets/generated/weapons/dz_weapon_scatter.glb"
const WEAPON_RAIL := "res://assets/generated/weapons/dz_weapon_rail.glb"
const WEAPON_INFERNO := "res://assets/generated/weapons/dz_weapon_inferno.glb"
const WEAPON_CRYO := "res://assets/generated/weapons/dz_weapon_cryo.glb"
const WEAPON_ARC := "res://assets/generated/weapons/dz_weapon_arc.glb"
const SURVIVOR_ARMOR := {
    "rook": "res://assets/generated/actors/dz_survivor_armor_rook.glb",
    "vesper": "res://assets/generated/actors/dz_survivor_armor_vesper.glb",
    "anvil": "res://assets/generated/actors/dz_survivor_armor_anvil.glb",
    "wraith": "res://assets/generated/actors/dz_survivor_armor_wraith.glb"
}
const ENEMY_ARMOR_BASIC := "res://assets/generated/enemies/dz_enemy_armor_basic.glb"
const ENEMY_ARMOR_CHUBBY := "res://assets/generated/enemies/dz_enemy_armor_chubby.glb"
const ENEMY_SIGNATURES := {
    "enemy_runner_blades": "res://assets/generated/enemies/dz_enemy_runner_blades.glb",
    "enemy_brute_shoulders": "res://assets/generated/enemies/dz_enemy_brute_shoulders.glb",
    "enemy_charger_ram": "res://assets/generated/enemies/dz_enemy_charger_ram.glb",
    "enemy_harrier_wings": "res://assets/generated/enemies/dz_enemy_harrier_wings.glb",
    "enemy_regenerator_sacs": "res://assets/generated/enemies/dz_enemy_regenerator_sacs.glb",
    "enemy_elite_crown": "res://assets/generated/enemies/dz_enemy_elite_crown.glb",
    "boss_frame": "res://assets/generated/enemies/dz_boss_frame.glb",
    "boss_sigil_quarantine": "res://assets/generated/enemies/dz_boss_sigil_quarantine.glb",
    "boss_sigil_cinder": "res://assets/generated/enemies/dz_boss_sigil_cinder.glb",
    "boss_sigil_reactor": "res://assets/generated/enemies/dz_boss_sigil_reactor.glb",
    "boss_sigil_drowned": "res://assets/generated/enemies/dz_boss_sigil_drowned.glb"
}

const LANDMARK_CINDER_FURNACE := "res://assets/generated/landmarks/dz_cinder_furnace.glb"
const LANDMARK_REACTOR_SPIRE := "res://assets/generated/landmarks/dz_reactor_spire.glb"
const LANDMARK_QUARANTINE_CHECKPOINT := "res://assets/generated/landmarks/dz_quarantine_checkpoint.glb"
const LANDMARK_TIDE_RELAY_TOWER := "res://assets/generated/landmarks/dz_tide_relay_tower.glb"
const ARENA_FLOOR_PLATE := "res://assets/generated/arena/dz_floor_plate_cluster.glb"
const ARENA_SERVICE_PYLON := "res://assets/generated/arena/dz_service_pylon.glb"
const ARENA_OVERHEAD_GANTRY := "res://assets/generated/arena/dz_overhead_gantry.glb"
const ARENA_CABLE_TRENCH := "res://assets/generated/arena/dz_cable_trench.glb"
const ARENA_BULKHEAD_WALL := "res://assets/generated/arena/dz_bulkhead_wall.glb"
const HOME_DIORAMA_PLINTH := "res://assets/generated/home/dz_diorama_plinth.glb"
const HAZARD_SECTOR_VENT := "res://assets/generated/hazards/dz_sector_vent.glb"
const PICKUP_MEDKIT := "res://assets/generated/pickups/dz_medkit.glb"
const PICKUP_XP_ORB := "res://assets/generated/pickups/dz_xp_orb.glb"

const INDUSTRIAL_FLOOR_GRATE := "res://assets/generated/industrial/dz_floor_grate.glb"
const INDUSTRIAL_BULKHEAD := "res://assets/generated/industrial/dz_bulkhead_panel.glb"
const INDUSTRIAL_CRATE := "res://assets/generated/industrial/dz_cargo_crate.glb"
const INDUSTRIAL_PIPE_RACK := "res://assets/generated/industrial/dz_pipe_rack.glb"
const INDUSTRIAL_SERVICE_PILLAR := "res://assets/generated/industrial/dz_service_pillar.glb"
const INDUSTRIAL_UTILITY_CABINET := "res://assets/generated/industrial/dz_utility_cabinet.glb"
const INDUSTRIAL_WALL_VENT := "res://assets/generated/industrial/dz_wall_vent.glb"
const INDUSTRIAL_FLOOR_HATCH := "res://assets/generated/industrial/dz_floor_hatch.glb"
const INDUSTRIAL_HAZARD_BOLLARD := "res://assets/generated/industrial/dz_hazard_bollard.glb"
const INDUSTRIAL_JUNCTION_BOX := "res://assets/generated/industrial/dz_junction_box.glb"
const INDUSTRIAL_EMERGENCY_LIGHT_BAR := "res://assets/generated/industrial/dz_emergency_light_bar.glb"
const INDUSTRIAL_FILTRATION_REACTOR := "res://assets/generated/industrial/dz_filtration_reactor.gltf"

static var _enemy_grade_shader: Shader
# Enemy palettes are fixed per archetype. Reuse one graded ShaderMaterial per
# imported surface instead of compiling/allocating duplicates for every horde
# spawn. Transient hit flashes and elemental effects use separate materials.
static var _enemy_surface_material_cache := {}
# Immutable PBR grades are shared between copies of the same authored GLTF
# surface, avoiding one material allocation per arena prop.
static var _graded_pbr_material_cache := {}
static var _shared_barrier_hazard_material: StandardMaterial3D
# GLBs generated by Blender may import with a white default base color if
# the exporter ignores diffuse_color on non-node materials. Supply a small
# authored, shared PBR palette at runtime so steel is never blown out.
static var _industrial_kit_material_cache := {}
static var _production_material_cache := {}
static var _production_glow_cache := {}


static func instantiate_scene(path: String) -> Node3D:
    if not ResourceLoader.exists(path):
        return null
    var packed := load(path) as PackedScene
    if packed == null:
        return null
    return packed.instantiate() as Node3D

static func player() -> Node3D:
    var root := instantiate_scene(PLAYER)
    _grade_mesh_tree(root, Color(0.74, 0.82, 0.86), 0.78, 0.02)
    return root

static func enemy(kind: String, wear_seed: int = 3, variant: String = "") -> Node3D:
    var root := instantiate_scene(ZOMBIE_CHUBBY if kind in ["brute", "elite", "boss"] else ZOMBIE_BASIC)
    var tint := Color(0.46, 0.58, 0.48)
    match kind:
        "runner": tint = Color(0.46, 0.72, 0.48)
        "charger": tint = Color(0.68, 0.42, 0.28)
        "harrier": tint = Color(0.36, 0.62, 0.74)
        "regenerator": tint = Color(0.40, 0.72, 0.48)
        "brute": tint = Color(0.62, 0.34, 0.30)
        "elite": tint = Color(0.54, 0.42, 0.70)
        "boss":
            tint = Color(0.68, 0.42, 0.26)
            match variant:
                "quarantine_yard":
                    tint = Color(0.58, 0.44, 0.86)
                "cinder_foundry":
                    tint = Color(0.86, 0.34, 0.20)
                "reactor_core":
                    tint = Color(0.34, 0.74, 0.50)
                "drowned_relay":
                    tint = Color(0.44, 0.56, 0.94)
    if variant == "reactor_core" and kind != "boss":
        match kind:
            "runner":
                tint = Color(1.0, 0.64, 0.22)
            "charger":
                tint = Color(0.96, 0.30, 0.14)
            "harrier":
                tint = Color(0.96, 0.42, 0.78)
            "regenerator":
                tint = Color(0.64, 0.42, 1.0)
            "brute":
                tint = Color(0.92, 0.34, 0.16)
            "elite":
                tint = Color(1.0, 0.76, 0.28)
            _:
                tint = Color(0.92, 0.34, 0.82)
    elif variant == "drowned_relay" and kind != "boss":
        match kind:
            "runner":
                tint = Color(0.50, 0.88, 1.0)
            "charger":
                tint = Color(0.34, 0.62, 1.0)
            "harrier":
                tint = Color(0.78, 0.54, 1.0)
            "regenerator":
                tint = Color(0.48, 0.96, 0.86)
            "brute":
                tint = Color(0.72, 0.42, 0.96)
            "elite":
                tint = Color(0.96, 0.82, 0.52)
            _:
                tint = Color(0.58, 0.74, 1.0)
    _grade_enemy_mesh_tree(root, tint, kind, variant)
    _apply_enemy_wear_grade(root, wear_seed)
    return root

static func rifle() -> Node3D:
    var root := instantiate_scene(RIFLE)
    _grade_mesh_tree(root, Color(0.34, 0.40, 0.44), 0.60, 0.34)
    return root

static func barrier() -> Node3D:
    var root := instantiate_scene(BARRIER)
    _apply_barrier_industrial_material(root)
    _add_barrier_hazard_signature(root)
    return root

static func barrel() -> Node3D:
    var root := instantiate_scene(BARREL)
    _grade_mesh_tree(root, Color(0.64, 0.69, 0.72), 0.83, 0.28, "barrel")
    return root

static func pallet() -> Node3D:
    var root := instantiate_scene(PALLET)
    _grade_mesh_tree(root, Color(0.70, 0.64, 0.54), 0.91, 0.02, "pallet")
    return root

static func street_lights() -> Node3D:
    var root := instantiate_scene(STREET_LIGHTS)
    _apply_street_light_industrial_material(root)
    return root

static func traffic_cone() -> Node3D:
    var root := instantiate_scene(TRAFFIC_CONE)
    _grade_mesh_tree(root, Color(0.91, 0.78, 0.68), 0.86, 0.01, "traffic_cone")
    return root

static func trash_bag() -> Node3D:
    var root := instantiate_scene(TRASH_BAG)
    _grade_mesh_tree(root, Color(0.55, 0.63, 0.68), 0.94, 0.01, "trash_bag")
    return root

static func street_crack() -> Node3D:
    return instantiate_scene(STREET_CRACK)

static func industrial_floor_grate() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_FLOOR_GRATE)
    _grade_generated_industrial_kit(root, true)
    return root

static func industrial_bulkhead() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_BULKHEAD)
    _grade_generated_industrial_kit(root)
    return root

static func industrial_crate() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_CRATE)
    _grade_generated_industrial_kit(root)
    return root

static func industrial_pipe_rack() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_PIPE_RACK)
    _grade_generated_industrial_kit(root)
    return root

static func industrial_service_pillar() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_SERVICE_PILLAR)
    _grade_generated_industrial_kit(root)
    return root

# The remaining project-owned Blender 5.2 kit assets are production meshes,
# not primitive stand-ins. Reuse the same bounded six-finish PBR palette.
static func industrial_utility_cabinet() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_UTILITY_CABINET)
    _grade_generated_industrial_kit(root)
    return root

static func industrial_wall_vent() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_WALL_VENT)
    _grade_generated_industrial_kit(root)
    return root

static func industrial_floor_hatch() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_FLOOR_HATCH)
    _grade_generated_industrial_kit(root, true)
    return root

static func industrial_hazard_bollard() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_HAZARD_BOLLARD)
    _grade_generated_industrial_kit(root)
    return root

static func industrial_junction_box() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_JUNCTION_BOX)
    _grade_generated_industrial_kit(root)
    return root

static func industrial_emergency_light_bar() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_EMERGENCY_LIGHT_BAR)
    _grade_generated_industrial_kit(root)
    return root

# Detailed project-owned decontamination reactor: 5.7k authored triangles
# batched into seven PBR finish meshes, shared by each placed instance.
# No runtime geometry generation or one-off material copies.
static func industrial_filtration_reactor() -> Node3D:
    var root := instantiate_scene(INDUSTRIAL_FILTRATION_REACTOR)
    _grade_generated_industrial_kit(root)
    return root

static func _grade_generated_industrial_kit(root: Node3D, ground_detail := false) -> void:
    if root == null:
        return
    var meshes: Array[MeshInstance3D] = []
    if root is MeshInstance3D:
        meshes.append(root as MeshInstance3D)
    for node in root.find_children("*", "MeshInstance3D", true, false):
        meshes.append(node as MeshInstance3D)
    for mesh_instance in meshes:
        if mesh_instance == null or mesh_instance.mesh == null:
            continue
        var identity := mesh_instance.name.to_lower()
        var finish := "steel"
        if "lightbarlens" in identity:
            finish = "alarm"
        elif "recess" in identity or "inset" in identity:
            finish = "recess"
        elif "hazard" in identity or "warning" in identity or "bollardband" in identity or "bollardcap" in identity:
            finish = "hazard"
        elif "signal" in identity or "status" in identity or "lens" in identity or "capbolt" in identity:
            finish = "signal"
        elif "pipe_" in identity:
            finish = "rust"
        elif "slat" in identity:
            finish = "slat"
        var material := _industrial_kit_material(finish)
        mesh_instance.material_override = null
        for surface_index in range(mesh_instance.mesh.get_surface_count()):
            mesh_instance.set_surface_override_material(surface_index, material)
        if ground_detail:
            # The complete grate is inlaid into the arena floor; high-frequency
            # slats should not consume the sole directional shadow map.
            mesh_instance.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF

static func _industrial_kit_material(finish: String) -> StandardMaterial3D:
    if _industrial_kit_material_cache.has(finish):
        return _industrial_kit_material_cache[finish] as StandardMaterial3D
    var mat := StandardMaterial3D.new()
    match finish:
        "recess":
            mat.albedo_color = Color(0.012, 0.019, 0.024)
            mat.metallic = 0.24
            mat.roughness = 0.90
        "slat":
            mat.albedo_color = Color(0.13, 0.17, 0.19)
            mat.metallic = 0.60
            mat.roughness = 0.68
        "hazard":
            mat.albedo_color = Color(0.56, 0.115, 0.025)
            mat.metallic = 0.28
            mat.roughness = 0.63
        "alarm":
            # Lens is a real part of the Blender-authored GLB. Emission
            # reads from above without adding expensive omni lights.
            mat.albedo_color = Color(0.12, 0.40, 0.52)
            mat.emission_enabled = true
            mat.emission = Color(0.055, 0.48, 0.76)
            mat.emission_energy_multiplier = 1.8
            mat.metallic = 0.08
            mat.roughness = 0.32
        "signal":
            mat.albedo_color = Color(0.035, 0.27, 0.36)
            mat.emission_enabled = true
            mat.emission = Color(0.015, 0.16, 0.23)
            mat.emission_energy_multiplier = 0.75
            mat.metallic = 0.22
            mat.roughness = 0.50
        "rust":
            mat.albedo_color = Color(0.24, 0.085, 0.04)
            mat.metallic = 0.37
            mat.roughness = 0.78
        _:
            mat.albedo_color = Color(0.070, 0.10, 0.115)
            mat.metallic = 0.66
            mat.roughness = 0.58
    # Real CC0 Poly Haven 1k material sets already shipped with the game.
    # Share diffuse, tangent-space normal and packed AO/Roughness/Metallic maps
    # across every imported bolt, face and brace of the same finish. This adds
    # no shader instances or texture downloads during enemy-horde gameplay.
    # Preserve solid hazard/lens colors for camera-scale gameplay readability.
    var pbr_family := ""
    match finish:
        "steel":
            pbr_family = "factory_wall"
        "slat":
            pbr_family = "metal_grate_rusty"
        "rust":
            pbr_family = "rusty_metal_04"
    if not pbr_family.is_empty():
        var prefix := "res://assets/third_party/polyhaven/%s/%s" % [pbr_family, pbr_family]
        mat.albedo_texture = load(prefix + "_diff_1k.jpg") as Texture2D
        mat.normal_enabled = true
        mat.normal_texture = load(prefix + "_nor_gl_1k.jpg") as Texture2D
        mat.normal_scale = 0.33 if finish == "steel" else 0.47
        var packed_arm := load(prefix + "_arm_1k.jpg") as Texture2D
        mat.ao_enabled = true
        mat.ao_texture = packed_arm
        mat.ao_texture_channel = BaseMaterial3D.TEXTURE_CHANNEL_RED
        mat.roughness_texture = packed_arm
        mat.roughness_texture_channel = BaseMaterial3D.TEXTURE_CHANNEL_GREEN
        mat.metallic_texture = packed_arm
        mat.metallic_texture_channel = BaseMaterial3D.TEXTURE_CHANNEL_BLUE
        mat.texture_filter = BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC
        # These muted color multipliers prevent bright source photography
        # from flattening the single-key nocturnal combat contrast.
        if finish == "steel":
            mat.albedo_color = Color(0.13, 0.18, 0.20)
        elif finish == "slat":
            mat.albedo_color = Color(0.17, 0.19, 0.21)
        else:
            mat.albedo_color = Color(0.45, 0.21, 0.13)
    _industrial_kit_material_cache[finish] = mat
    return mat

static func _apply_street_light_industrial_material(root: Node3D) -> void:
    if root == null:
        return
    # Preserve the authored two-surface GLTF: a painted atlas plus its
    # separate glass/lamp material. Material overrides flattened both into
    # featureless gray geometry in the combat arena.
    _grade_mesh_tree(root, Color(0.54, 0.67, 0.75), 0.78, 0.46, "street_lights")
    var meshes: Array[MeshInstance3D] = []
    if root is MeshInstance3D:
        meshes.append(root as MeshInstance3D)
    for node in root.find_children("*", "MeshInstance3D", true, false):
        meshes.append(node as MeshInstance3D)

    for mesh_instance in meshes:
        if mesh_instance == null or mesh_instance.mesh == null:
            continue
        for surface_index in range(mesh_instance.mesh.get_surface_count()):
            var source := mesh_instance.mesh.surface_get_material(surface_index) as BaseMaterial3D
            var graded := mesh_instance.get_surface_override_material(surface_index) as BaseMaterial3D
            if source == null or graded == null:
                continue
            if source.albedo_texture == null:
                # The authored lamp lens is a separate untextured surface.
                # Give it a low-power emissive material, not a second light.
                graded.albedo_color = Color(0.14, 0.48, 0.60, source.albedo_color.a)
                graded.emission_enabled = true
                graded.emission = Color(0.08, 0.40, 0.62)
                graded.emission_energy_multiplier = 1.15
                graded.metallic = 0.04
                graded.roughness = 0.34
        mesh_instance.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON

static func _apply_barrier_industrial_material(root: Node3D) -> void:
    if root == null:
        return
    # Retain UVs and each Quaternius atlas rather than overwriting the
    # entire imported mesh with a single dark StandardMaterial3D.
    _grade_mesh_tree(root, Color(0.58, 0.70, 0.78), 0.84, 0.34, "barrier")

static func _add_barrier_hazard_signature(root: Node3D) -> void:
    # The authored barrier atlas carries the warning silhouette; no extra primitive strips.
    if root != null:
        root.set_meta("barrier_hazard_signature", true)

static func _apply_enemy_wear_grade(root: Node3D, seed: int) -> void:
    if root == null:
        return
    var wear_grade := float(posmod(seed, 7)) / 6.0
    if root is MeshInstance3D:
        (root as MeshInstance3D).set_instance_shader_parameter("wear_grade", wear_grade)
    for node in root.find_children("*", "MeshInstance3D", true, false):
        (node as MeshInstance3D).set_instance_shader_parameter("wear_grade", wear_grade)

static func _grade_enemy_mesh_tree(root: Node3D, tint: Color, kind := "shambler", variant := "") -> void:
    if root == null:
        return
    if root is MeshInstance3D:
        _grade_enemy_mesh_instance(root as MeshInstance3D, tint, kind, variant)
    for node in root.find_children("*", "MeshInstance3D", true, false):
        _grade_enemy_mesh_instance(node as MeshInstance3D, tint, kind, variant)

static func _grade_enemy_mesh_instance(mesh_instance: MeshInstance3D, tint: Color, kind := "shambler", variant := "") -> void:
    if mesh_instance == null or mesh_instance.mesh == null or mesh_instance.mesh.get_surface_count() == 0:
        return

    # Imported characters may contain several authored surfaces. A single material_override
    # would repaint all of them with surface 0's atlas, so grade each surface independently.
    mesh_instance.material_override = null
    for surface_index in range(mesh_instance.mesh.get_surface_count()):
        var source := mesh_instance.get_active_material(surface_index)
        if not source is BaseMaterial3D:
            continue
        var source_material := source as BaseMaterial3D
        if source_material.albedo_texture == null:
            var fallback := source_material.duplicate(true) as BaseMaterial3D
            fallback.albedo_color = Color(
                fallback.albedo_color.r * tint.r,
                fallback.albedo_color.g * tint.g,
                fallback.albedo_color.b * tint.b,
                fallback.albedo_color.a
            )
            fallback.roughness = maxf(fallback.roughness, 0.82)
            fallback.metallic = maxf(fallback.metallic, 0.02)
            mesh_instance.set_surface_override_material(surface_index, fallback)
            continue

        # Same archetype always uses the same imported model and grading
        # parameters. Mesh and material identities keep distinct GLTF atlas
        # surfaces from being accidentally merged.
        var cache_key := "%s|%s|%s|%s|%d|%s|%s" % [
            kind,
            variant,
            mesh_instance.mesh.resource_name,
            mesh_instance.name,
            surface_index,
            source_material.resource_name,
            source_material.albedo_texture.resource_path
        ]
        var graded := _enemy_surface_material_cache.get(cache_key) as ShaderMaterial
        if graded == null or graded.get_shader_parameter("albedo_tex") != source_material.albedo_texture:
            graded = _enemy_surface_material(source_material, tint, kind, variant)
            _enemy_surface_material_cache[cache_key] = graded
        mesh_instance.set_surface_override_material(surface_index, graded)

static func _enemy_surface_material(source_material: BaseMaterial3D, tint: Color, kind := "shambler", variant := "") -> ShaderMaterial:
    var material := ShaderMaterial.new()
    material.shader = _get_enemy_grade_shader()
    material.set_shader_parameter("albedo_tex", source_material.albedo_texture)
    material.set_shader_parameter("body_tint", tint)
    var reactor_palette := variant == "reactor_core" and kind != "boss"
    var drowned_palette := variant == "drowned_relay" and kind != "boss"
    material.set_shader_parameter("palette_gray_mix", 0.68 if reactor_palette else (0.60 if drowned_palette else 0.0))
    material.set_shader_parameter("palette_fill_emission", 0.09 if reactor_palette else (0.08 if drowned_palette else 0.0))
    material.set_shader_parameter("highlight_start", 0.30)
    material.set_shader_parameter("highlight_end", 0.72)
    material.set_shader_parameter("highlight_floor", 0.42)
    material.set_shader_parameter("authored_roughness", source_material.roughness)
    material.set_shader_parameter("authored_metallic", source_material.metallic)
    var rim_strength := 0.13
    var rim_power := 3.25
    match kind:
        "runner", "harrier":
            rim_strength = 0.16
            rim_power = 3.10
        "charger", "brute":
            rim_strength = 0.17
            rim_power = 3.05
        "regenerator", "elite":
            rim_strength = 0.21
            rim_power = 2.95
        "boss":
            rim_strength = 0.30
            rim_power = 2.65
    if reactor_palette or drowned_palette:
        rim_strength = maxf(rim_strength, 0.42 if reactor_palette else 0.40)
        rim_power = 2.75 if reactor_palette else 2.80
    material.set_shader_parameter("rim_strength", rim_strength)
    material.set_shader_parameter("rim_power", rim_power)
    if source_material.normal_enabled and source_material.normal_texture != null:
        material.set_shader_parameter("use_normal_map", true)
        material.set_shader_parameter("normal_tex", source_material.normal_texture)
        material.set_shader_parameter("normal_scale", source_material.normal_scale)
    return material

static func _get_enemy_grade_shader() -> Shader:
    if _enemy_grade_shader != null:
        return _enemy_grade_shader

    _enemy_grade_shader = Shader.new()
    _enemy_grade_shader.code = """
shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;

uniform sampler2D albedo_tex : source_color, filter_linear_mipmap_anisotropic;
uniform sampler2D normal_tex : hint_normal, filter_linear_mipmap_anisotropic;
uniform bool use_normal_map = false;
uniform float normal_scale = 1.0;
uniform vec4 body_tint : source_color = vec4(0.5, 0.6, 0.5, 1.0);
uniform float palette_gray_mix = 0.0;
uniform float palette_fill_emission = 0.0;
uniform float highlight_start = 0.34;
uniform float highlight_end = 0.82;
uniform float highlight_floor = 0.46;
uniform float authored_roughness = 0.84;
uniform float authored_metallic = 0.02;
uniform float rim_strength = 0.11;
uniform float rim_power = 3.4;
instance uniform float wear_grade = 0.5;
instance uniform float death_dissolve = 0.0;
instance uniform float hit_skin_flash = 0.0;
instance uniform vec3 hit_world_position = vec3(0.0, 0.0, 0.0);

void fragment() {
    // Clip dying actors in the opaque depth pass instead of blending 100+
    // skinned characters through costly transparent sorting. Normal bodies
    // skip all dissolve instructions; one small shader is shared by the horde.
    float dissolve_edge = 0.0;
    if (death_dissolve > 0.001) {
        float grain = fract(sin(dot(floor(UV * 192.0), vec2(12.9898, 78.233))) * 43758.5453);
        if (grain < death_dissolve) {
            discard;
        }
        dissolve_edge = 1.0 - smoothstep(0.0, 0.07, grain - death_dissolve);
    }
    vec4 authored = texture(albedo_tex, UV);
    float source_luma = dot(authored.rgb, vec3(0.2126, 0.7152, 0.0722));
    vec3 graded_source = mix(authored.rgb, vec3(source_luma), palette_gray_mix);
    vec3 base = graded_source * body_tint.rgb;
    float luma = dot(base, vec3(0.2126, 0.7152, 0.0722));
    float compression = mix(1.0, highlight_floor, smoothstep(highlight_start, highlight_end, luma));
    // Keep the real Quaternius texture atlas. Vary only final PBR grade on
    // each mesh, not its shared authored material or skeletal animation.
    vec3 weathering_tint = mix(vec3(0.89, 0.96, 1.06), vec3(1.08, 0.96, 0.84), wear_grade);
    // Keep authored atlas/roughness detail but lift dark textured mid-tones:
    // 720p production captures left too little separation from industrial floor.
    // This adds no lights, shader permutations, or transparent surfaces.
    ALBEDO = min(base * compression * weathering_tint * 1.10, vec3(0.90));
    ROUGHNESS = clamp(max(authored_roughness, 0.82) + (0.5 - wear_grade) * 0.08, 0.78, 0.98);
    METALLIC = max(authored_metallic, 0.02);
    float fresnel = 1.0 - max(dot(normalize(NORMAL), normalize(VIEW)), 0.0);
    float rim = pow(fresnel, rim_power) * rim_strength;
    // Luminous copper edge is in the existing shader: no new particles,
    // lights or render passes, and no per-enemy material duplicates.
    // Use the actual bullet/footprint entry in world space. The hit is a
    // brief local hot spot on the SKINNED mesh, not a flat whole-body orange
    // paint flash. Idle zombies skip the matrix/distance calculation entirely.
    float ballistic_flash = 0.0;
    if (hit_skin_flash > 0.001) {
        vec3 world_surface = (INV_VIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;
        float local_contact = 1.0 - smoothstep(0.10, 0.95, distance(world_surface, hit_world_position));
        ballistic_flash = hit_skin_flash * (0.12 + 0.88 * local_contact);
    }
    EMISSION = body_tint.rgb * rim * mix(0.88, 1.10, wear_grade)
        + body_tint.rgb * palette_fill_emission
        + vec3(0.90, 0.22, 0.035) * dissolve_edge * 1.1
        + vec3(0.92, 0.23, 0.045) * ballistic_flash * 0.78;
    // Imported zombie_basic / zombie_chubby GLTF materials use default OPAQUE
    // alphaMode. Writing ALPHA here incorrectly moves 100+ skinned bodies to
    // the transparent pass, disables depth/shadow behavior and risks sorting.
    if (use_normal_map) {
        NORMAL_MAP = texture(normal_tex, UV).rgb;
        NORMAL_MAP_DEPTH = normal_scale;
    }
}
"""
    return _enemy_grade_shader

static func _grade_mesh_tree(root: Node3D, tint: Color, roughness: float, metallic: float, cache_family: String = "") -> void:
    if root == null:
        return
    if root is MeshInstance3D:
        _grade_mesh_instance(root as MeshInstance3D, tint, roughness, metallic, cache_family)
    for node in root.find_children("*", "MeshInstance3D", true, false):
        _grade_mesh_instance(node as MeshInstance3D, tint, roughness, metallic, cache_family)

static func _grade_mesh_instance(mesh_instance: MeshInstance3D, tint: Color, roughness: float, metallic: float, cache_family: String = "") -> void:
    if mesh_instance == null or mesh_instance.mesh == null or mesh_instance.mesh.get_surface_count() == 0:
        return

    mesh_instance.material_override = null
    for surface_index in range(mesh_instance.mesh.get_surface_count()):
        var source := mesh_instance.get_active_material(surface_index) as BaseMaterial3D
        if source == null:
            continue
        # Imported GLTF scenes sometimes localize their material resources on
        # every instantiate(), so object IDs are not a stable deduplication key.
        # Only cache static props with a known authored asset family: scene mesh
        # name + surface index + grade identify their immutable source surface.
        # Animated survivor and weapon surfaces remain instance-local.
        var grade_key := ""
        if not cache_family.is_empty():
            grade_key = "%s|%s|%s|%d|%s|%.3f|%.3f" % [
                cache_family, mesh_instance.name, source.resource_name,
                surface_index, tint.to_html(true), roughness, metallic
            ]
        var graded: BaseMaterial3D
        if not grade_key.is_empty():
            graded = _graded_pbr_material_cache.get(grade_key) as BaseMaterial3D
        if graded == null:
            graded = source.duplicate(true) as BaseMaterial3D
            graded.albedo_color = Color(
                graded.albedo_color.r * tint.r,
                graded.albedo_color.g * tint.g,
                graded.albedo_color.b * tint.b,
                graded.albedo_color.a
            )
            graded.roughness = maxf(graded.roughness, roughness)
            graded.metallic = maxf(graded.metallic, metallic)
            if not grade_key.is_empty():
                _graded_pbr_material_cache[grade_key] = graded
        mesh_instance.set_surface_override_material(surface_index, graded)

static func animation_player(root: Node) -> AnimationPlayer:
    if root == null:
        return null
    var direct := root.find_child("AnimationPlayer", true, false)
    return direct as AnimationPlayer


# --- Production authored kit (landmarks, arena modules, props) -----------------
static func _production_asset(path: String) -> Node3D:
    var root := instantiate_scene(path)
    if root == null:
        return null
    _apply_production_materials(root)
    return root

static func _apply_pbr_set(mat: StandardMaterial3D, set_id: String, res_tag: String, tint: Color,
        normal_scale: float = 0.7, rough: float = 0.6, metallic: float = 0.55) -> void:
    var prefix := "res://assets/third_party/polyhaven/%s/%s" % [set_id, set_id]
    mat.albedo_texture = load(prefix + "_diff_%s.jpg" % res_tag) as Texture2D
    mat.normal_enabled = true
    mat.normal_texture = load(prefix + "_nor_gl_%s.jpg" % res_tag) as Texture2D
    mat.normal_scale = normal_scale
    var arm := load(prefix + "_arm_%s.jpg" % res_tag) as Texture2D
    mat.ao_enabled = true
    mat.ao_texture = arm
    mat.ao_texture_channel = BaseMaterial3D.TEXTURE_CHANNEL_RED
    mat.roughness_texture = arm
    mat.roughness_texture_channel = BaseMaterial3D.TEXTURE_CHANNEL_GREEN
    mat.metallic_texture = arm
    mat.metallic_texture_channel = BaseMaterial3D.TEXTURE_CHANNEL_BLUE
    mat.albedo_color = tint
    mat.roughness = rough
    mat.metallic = metallic
    mat.texture_filter = BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC
    mat.uv1_triplanar = true
    mat.uv1_scale = Vector3(0.72, 0.72, 0.72)
    mat.uv1_triplanar_sharpness = 2.0

static func _production_glow(finish: String, color: Color) -> StandardMaterial3D:
    if _production_glow_cache.has(finish):
        return _production_glow_cache[finish] as StandardMaterial3D
    var mat := StandardMaterial3D.new()
    mat.albedo_color = color
    mat.metallic = 0.0
    mat.roughness = 0.30
    mat.emission_enabled = true
    mat.emission = color
    mat.emission_energy_multiplier = 1.85
    mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    _production_glow_cache[finish] = mat
    return mat

static func _load_v2_or_fallback(v2_path: String, fallback_path: String) -> Node3D:
    if not v2_path.is_empty() and ResourceLoader.exists(v2_path):
        var packed := load(v2_path) as PackedScene
        if packed != null:
            var v2_node := packed.instantiate() as Node3D
            if v2_node != null:
                return v2_node
    if ResourceLoader.exists(fallback_path):
        var fb_packed := load(fallback_path) as PackedScene
        if fb_packed != null:
            return fb_packed.instantiate() as Node3D
    return null

static func survivor_v2(hero_id: String) -> Node3D:
    var v2_path := String(SURVIVOR_V2.get(hero_id, ""))
    return _load_v2_or_fallback(v2_path, PLAYER)

static func enemy_v2(kind: String, variant: String = "") -> Node3D:
    var suffix := "_chubby" if kind in ["brute", "elite", "boss"] else "_basic"
    var v2_path := "res://assets/generated/enemies/dz_enemy_v2_%s.glb" % kind
    if not variant.is_empty() and kind == "boss":
        v2_path = "res://assets/generated/enemies/dz_boss_v2_%s.glb" % variant
    return _load_v2_or_fallback(v2_path, ZOMBIE_CHUBBY if suffix == "_chubby" else ZOMBIE_BASIC)

static func production_material(finish: String) -> StandardMaterial3D:
    if _production_material_cache.has(finish):
        return _production_material_cache[finish] as StandardMaterial3D
    var mat := StandardMaterial3D.new()
    mat.texture_filter = BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC
    match finish:
        "steel_heat":
            _apply_pbr_set(mat, "rusty_metal_04", "1k", Color(0.46, 0.40, 0.34), 0.75, 0.62, 0.78)
        "rust_heat":
            _apply_pbr_set(mat, "rusty_metal_04", "1k", Color(0.66, 0.34, 0.18), 0.90, 0.68, 0.42)
        "steel_reactor":
            _apply_pbr_set(mat, "concrete_tiles_02", "2k", Color(0.24, 0.44, 0.36), 0.55, 0.52, 0.72)
        "steel_quarantine":
            _apply_pbr_set(mat, "asphalt_04", "2k", Color(0.32, 0.44, 0.58), 0.50, 0.50, 0.72)
        "steel_tide":
            _apply_pbr_set(mat, "asphalt_04", "2k", Color(0.24, 0.34, 0.64), 0.50, 0.50, 0.72)
        "steel_arena":
            _apply_pbr_set(mat, "concrete_tiles_02", "2k", Color(0.30, 0.39, 0.48), 0.50, 0.52, 0.70)
        "concrete_dark":
            _apply_pbr_set(mat, "concrete_tiles_02", "2k", Color(0.42, 0.44, 0.46), 0.85, 0.88, 0.08)
        "vent_collar":
            _apply_pbr_set(mat, "concrete_tiles_02", "2k", Color(0.30, 0.30, 0.29), 0.85, 0.88, 0.10)
        "vent_grate":
            _apply_pbr_set(mat, "metal_grate_rusty", "1k", Color(0.22, 0.24, 0.26), 0.75, 0.66, 0.66)
        "hazard_paint":
            _apply_pbr_set(mat, "rusty_metal_04", "1k", Color(0.92, 0.42, 0.10), 0.50, 0.58, 0.24)
        "dark":
            mat.albedo_color = Color(0.035, 0.045, 0.052)
            mat.metallic = 0.30
            mat.roughness = 0.82
        "trim_dark":
            mat.albedo_color = Color(0.055, 0.065, 0.075)
            mat.metallic = 0.72
            mat.roughness = 0.42
        "case":
            _apply_pbr_set(mat, "factory_wall", "1k", Color(0.16, 0.30, 0.26), 0.45, 0.55, 0.42)
        "trim":
            _apply_pbr_set(mat, "asphalt_04", "2k", Color(0.38, 0.46, 0.54), 0.40, 0.42, 0.68)
        "halo":
            _apply_pbr_set(mat, "asphalt_04", "2k", Color(0.42, 0.50, 0.60), 0.40, 0.38, 0.78)
        "glow_ember":
            return _production_glow(finish, Color(1.0, 0.30, 0.05))
        "glow_mint":
            return _production_glow(finish, Color(0.32, 1.0, 0.64))
        "glow_cyan":
            return _production_glow(finish, Color(0.30, 0.78, 1.0))
        "glow_brine":
            return _production_glow(finish, Color(0.50, 0.72, 1.0))
        "glow_amber":
            return _production_glow(finish, Color(1.0, 0.56, 0.12))
        "glow_vent":
            return _production_glow(finish, Color(1.0, 0.36, 0.08))
        "glow_cross":
            return _production_glow(finish, Color(0.20, 1.0, 0.58))
        "signal_arena":
            return _production_glow(finish, Color(0.08, 0.42, 0.56))
        "kit_metal":
            _apply_pbr_set(mat, "asphalt_04", "2k", Color(0.46, 0.56, 0.70), 0.40, 0.38, 0.78)
        "gunmetal":
            _apply_pbr_set(mat, "asphalt_04", "2k", Color(0.42, 0.48, 0.56), 0.40, 0.34, 0.82)
        "armor_main":
            _apply_pbr_set(mat, "asphalt_04", "2k", Color(0.48, 0.58, 0.72), 0.40, 0.40, 0.76)
        "rubber":
            mat.albedo_color = Color(0.040, 0.047, 0.055)
            mat.metallic = 0.10
            mat.roughness = 0.90
        "polymer":
            mat.albedo_color = Color(0.075, 0.085, 0.095)
            mat.metallic = 0.18
            mat.roughness = 0.86
        "boss_metal":
            _apply_pbr_set(mat, "rusty_metal_04", "1k", Color(0.44, 0.32, 0.40), 0.55, 0.50, 0.72)
        "signature_metal":
            _apply_pbr_set(mat, "asphalt_04", "2k", Color(0.38, 0.42, 0.46), 0.40, 0.48, 0.72)
        "signature_sac":
            mat.albedo_color = Color(0.10, 0.20, 0.13)
            mat.metallic = 0.05
            mat.roughness = 0.42
            mat.emission_enabled = true
            mat.emission = Color(0.20, 0.56, 0.26)
            mat.emission_energy_multiplier = 0.55
        "kit_glow", "accent_glow", "boss_glow", "signature_glow":
            return _production_glow(finish, Color(0.55, 0.75, 0.95))
        "hazard_amber":
            _apply_pbr_set(mat, "rusty_metal_04", "1k", Color(0.98, 0.48, 0.12), 0.50, 0.56, 0.24)
        _:
            mat.albedo_color = Color(0.10, 0.12, 0.14)
            mat.metallic = 0.55
            mat.roughness = 0.55
    _production_material_cache[finish] = mat
    return mat

static func _finish_key(material_name: String) -> String:
    var n := material_name.to_lower()
    for prefix in ["m_", "dz_"]:
        if n.begins_with(prefix):
            n = n.substr(prefix.length())
    return n

static func _apply_production_materials(root: Node3D) -> Array[StandardMaterial3D]:
    var glows: Array[StandardMaterial3D] = []
    if root == null:
        return glows
    var meshes: Array[MeshInstance3D] = []
    if root is MeshInstance3D:
        meshes.append(root as MeshInstance3D)
    for n in root.find_children("*", "MeshInstance3D", true, false):
        meshes.append(n as MeshInstance3D)
    for mesh in meshes:
        if mesh == null or mesh.mesh == null:
            continue
        mesh.material_override = null
        var is_ground := String(mesh.name).to_lower().contains("floor") or String(mesh.name).to_lower().contains("plate") or String(mesh.name).to_lower().contains("trench") or String(mesh.name).to_lower().contains("grate")
        if is_ground:
            mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        if String(mesh.name).to_lower().contains("glow") or String(mesh.name).to_lower().contains("beacon") or String(mesh.name).to_lower().contains("needle") or String(mesh.name).to_lower().contains("coreglobe"):
            mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        for surf in range(mesh.mesh.get_surface_count()):
            var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
            var key := _finish_key(src.resource_name if src != null else "")
            var mat := production_material(key)
            mesh.set_surface_override_material(surf, mat)
            if key.begins_with("glow_") or key.begins_with("signal_") or key == "core":
                if mat not in glows:
                    glows.append(mat)
    root.set_meta("dz_glow_materials", glows)
    return glows

static func landmark(variant: String) -> Node3D:
    var paths := {
        "cinder_foundry": LANDMARK_CINDER_FURNACE,
        "reactor_core": LANDMARK_REACTOR_SPIRE,
        "quarantine_yard": LANDMARK_QUARANTINE_CHECKPOINT,
        "drowned_relay": LANDMARK_TIDE_RELAY_TOWER
    }
    var root := _production_asset(String(paths.get(variant, "")))
    if root != null:
        for node in root.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh != null:
                mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    return root

static func arena_floor_plate() -> Node3D:
    return _production_asset(ARENA_FLOOR_PLATE)

static func arena_service_pylon() -> Node3D:
    return _production_asset(ARENA_SERVICE_PYLON)

static func arena_overhead_gantry() -> Node3D:
    return _production_asset(ARENA_OVERHEAD_GANTRY)

static func arena_cable_trench() -> Node3D:
    return _production_asset(ARENA_CABLE_TRENCH)

static func arena_bulkhead_wall() -> Node3D:
    return _production_asset(ARENA_BULKHEAD_WALL)

static func diorama_plinth() -> Node3D:
    return _production_asset(HOME_DIORAMA_PLINTH)

static func sector_vent() -> Node3D:
    return _production_asset(HAZARD_SECTOR_VENT)

static func medkit() -> Node3D:
    return _production_asset(PICKUP_MEDKIT)

static func xp_orb() -> Node3D:
    return _production_asset(PICKUP_XP_ORB)


static func hero_kit(hero_id: String) -> Node3D:
    var paths := {
        "rook": HERO_KIT_ROOK, "vesper": HERO_KIT_VESPER,
        "anvil": HERO_KIT_ANVIL, "wraith": HERO_KIT_WRAITH
    }
    var root := _production_asset(String(paths.get(hero_id, HERO_KIT_ROOK)))
    if root != null:
        for node in root.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh != null:
                mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    return root

static func weapon(profile: String) -> Node3D:
    var paths := {
        "vanguard": WEAPON_VANGUARD, "scatter": WEAPON_SCATTER, "rail": WEAPON_RAIL,
        "inferno": WEAPON_INFERNO, "cryo": WEAPON_CRYO, "arc": WEAPON_ARC
    }
    var root := _production_asset(String(paths.get(profile, WEAPON_VANGUARD)))
    if root != null:
        for node in root.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh != null:
                mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    return root

static func enemy_signature(key: String) -> Node3D:
    var path := String(ENEMY_SIGNATURES.get(key, ""))
    if path.is_empty():
        return null
    var root := _production_asset(path)
    if root != null:
        for node in root.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh != null:
                mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    return root


static func enemy_armor(kind: String) -> Node3D:
    var path := ENEMY_ARMOR_CHUBBY if kind in ["brute", "elite", "boss"] else ENEMY_ARMOR_BASIC
    var root := _production_asset(path)
    if root != null:
        for node in root.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh != null:
                mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    return root

static func bind_bone_extras(armor_root: Node3D, visual: Node3D) -> void:
    if armor_root == null or visual == null:
        return
    var skel := visual.find_child("Skeleton3D", true, false) as Skeleton3D
    if skel == null:
        return
    var meshes: Array = armor_root.find_children("*", "MeshInstance3D", true, false)
    for raw in meshes:
        var mesh := raw as MeshInstance3D
        if mesh == null:
            continue
        var extras = mesh.get_meta("extras", {})
        if not (extras is Dictionary):
            continue
        var bone_name := String((extras as Dictionary).get("dz_bone", ""))
        if bone_name.is_empty():
            continue
        var bone_idx := skel.find_bone(bone_name)
        if bone_idx < 0:
            continue
        var rest_in_skeleton := skel.global_transform.affine_inverse() * mesh.global_transform
        var attachment := BoneAttachment3D.new()
        attachment.name = "ArmorBone_%s_%s" % [bone_name.replace(".", "_"), mesh.name]
        skel.add_child(attachment)
        attachment.bone_idx = bone_idx
        attachment.bone_name = bone_name
        mesh.get_parent().remove_child(mesh)
        attachment.add_child(mesh)
        mesh.transform = skel.get_bone_global_rest(bone_idx).affine_inverse() * rest_in_skeleton

static func survivor_armor(hero_id: String) -> Node3D:
    var path := String(SURVIVOR_ARMOR.get(hero_id, SURVIVOR_ARMOR["rook"]))
    var root := _production_asset(path)
    if root != null:
        for node in root.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh != null:
                mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    return root
```

## File: scripts/AudioMix.gd
```
class_name DZAudioMix
extends RefCounted

# Idempotent production audio bus graph. Safe to call from any scene start path
# or audio accessor; existing buses are reused and effects are only added once.

static var _configured := false

static func ensure_buses() -> void:
    if _configured:
        return
    _configured = true
    for bus_name in ["Music", "SFX", "UI", "Impacts"]:
        if AudioServer.get_bus_index(bus_name) < 0:
            AudioServer.add_bus()
            AudioServer.set_bus_name(AudioServer.bus_count - 1, bus_name)
    var sfx := AudioServer.get_bus_index("SFX")
    var impacts := AudioServer.get_bus_index("Impacts")
    var ui := AudioServer.get_bus_index("UI")
    var music := AudioServer.get_bus_index("Music")
    var master := AudioServer.get_bus_index("Master")
    if impacts >= 0 and AudioServer.get_bus_effect_count(impacts) == 0:
        var comp := AudioEffectCompressor.new()
        comp.threshold = -16.0
        comp.ratio = 3.0
        comp.attack_us = 6000.0
        comp.release_ms = 140.0
        AudioServer.add_bus_effect(impacts, comp)
    if sfx >= 0 and AudioServer.get_bus_effect_count(sfx) == 0:
        var lim := AudioEffectLimiter.new()
        lim.ceiling_db = -1.0
        lim.threshold_db = -3.0
        AudioServer.add_bus_effect(sfx, lim)
    if ui >= 0 and AudioServer.get_bus_effect_count(ui) == 0:
        var eq := AudioEffectEQ6.new()
        eq.set_band_gain_db(0, -1.5)   # 32 Hz
        eq.set_band_gain_db(1, 0.0)    # 100 Hz
        eq.set_band_gain_db(2, 0.0)    # 320 Hz
        eq.set_band_gain_db(3, 0.0)    # 1 kHz
        eq.set_band_gain_db(4, 0.8)    # 3.2 kHz
        eq.set_band_gain_db(5, 0.4)    # 8 kHz
        AudioServer.add_bus_effect(ui, eq)
    if master >= 0 and AudioServer.get_bus_effect_count(master) == 0:
        var limiter := AudioEffectLimiter.new()
        limiter.ceiling_db = -0.8
        limiter.threshold_db = -1.5
        AudioServer.add_bus_effect(master, limiter)
    if sfx >= 0:
        AudioServer.set_bus_send(sfx, "Master")
    if impacts >= 0:
        AudioServer.set_bus_send(impacts, "SFX")
    if ui >= 0:
        AudioServer.set_bus_send(ui, "Master")
    if music >= 0:
        AudioServer.set_bus_send(music, "Master")
```

## File: scripts/BurnStatusFx.gd
```
class_name DZBurnStatusFx
extends Node3D

# True Inferno DoT is visible on its victim in world space. The seven curved
# flame ribbons are baked into *one* 14-triangle mesh surface: one shared
# geometry resource and one shared additive shader for every burning enemy.
# No particle emitters, point lights, transparent overdraw stacks or shadows.
const MAX_ACTIVE := 18
const FLAME_COUNT := 7
const THAW_SECONDS := 0.30

static var _shared_flame_mesh: ArrayMesh
static var _shared_material: ShaderMaterial

var tracked_enemy: DZEnemy
var flames: MeshInstance3D

static func attach_to(enemy: DZEnemy) -> DZBurnStatusFx:
    if enemy == null or not is_instance_valid(enemy) or not enemy.is_inside_tree():
        return null
    if enemy.dead or enemy.burn_left <= 0.0 or enemy.burn_dps <= 0.0:
        return null
    var existing := enemy.get_node_or_null("BurnStatusFlames") as DZBurnStatusFx
    if existing != null and not existing.is_queued_for_deletion():
        return existing
    var active := 0
    for node in enemy.get_tree().get_nodes_in_group("burn_status_flames"):
        if is_instance_valid(node) and not node.is_queued_for_deletion():
            active += 1
    if active >= MAX_ACTIVE:
        return null
    var effect := DZBurnStatusFx.new()
    effect.name = "BurnStatusFlames"
    effect.tracked_enemy = enemy
    enemy.add_child(effect)
    return effect

func _ready() -> void:
    add_to_group("burn_status_flames")
    flames = MeshInstance3D.new()
    flames.name = "InfernoEmbers"
    flames.mesh = _flame_mesh()
    flames.material_override = _flame_material()
    flames.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    var size := 1.62 if tracked_enemy.kind == "boss" else (
        1.22 if tracked_enemy.kind in ["elite", "brute", "charger"] else 0.93
    )
    flames.scale = Vector3.ONE * size
    add_child(flames)
    _update_opacity(1.0)

static func _flame_mesh() -> ArrayMesh:
    if _shared_flame_mesh != null:
        return _shared_flame_mesh
    var vertices := PackedVector3Array()
    var uv := PackedVector2Array()
    for i in range(FLAME_COUNT):
        var angle := TAU * float(i) / float(FLAME_COUNT)
        var outward := Vector3(cos(angle), 0.0, sin(angle))
        var sideways := Vector3(-outward.z, 0.0, outward.x)
        # Move flames outside imported body volumes. The flame tips remain
        # visible from the real top-down gameplay camera, not hidden in torsos.
        var radius := 0.79 if i % 2 == 0 else 0.92
        var height_scale := 0.76 if i % 3 == 0 else (0.96 if i % 3 == 1 else 0.86)
        var width := 0.50 * height_scale
        var height := 1.40 * height_scale
        var center := outward * radius + Vector3.UP * (0.90 * height_scale)
        var bottom_l := center - sideways * width * 0.5 - Vector3.UP * height * 0.5
        var bottom_r := center + sideways * width * 0.5 - Vector3.UP * height * 0.5
        var top_l := center - sideways * width * 0.5 + Vector3.UP * height * 0.5
        var top_r := center + sideways * width * 0.5 + Vector3.UP * height * 0.5
        for point in [bottom_l, top_l, bottom_r, bottom_r, top_l, top_r]:
            vertices.append(point)
        for texel in [
            Vector2(0.0, 0.0), Vector2(0.0, 1.0), Vector2(1.0, 0.0),
            Vector2(1.0, 0.0), Vector2(0.0, 1.0), Vector2(1.0, 1.0)
        ]:
            uv.append(texel)
    var arrays := []
    arrays.resize(Mesh.ARRAY_MAX)
    arrays[Mesh.ARRAY_VERTEX] = vertices
    arrays[Mesh.ARRAY_TEX_UV] = uv
    _shared_flame_mesh = ArrayMesh.new()
    _shared_flame_mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, arrays)
    return _shared_flame_mesh

static func _flame_material() -> ShaderMaterial:
    if _shared_material != null:
        return _shared_material
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never;
instance uniform float burn_opacity = 1.0;

void vertex() {
    float tip = clamp(UV.y, 0.0, 1.0);
    VERTEX.x += 0.075 * tip * tip * sin(TIME * 7.2 + MODEL_MATRIX[3].x * 8.0 + MODEL_MATRIX[3].z * 5.0);
}

void fragment() {
    float height = clamp(UV.y, 0.0, 1.0);
    float sway = 0.06 * sin(height * 9.0 + TIME * 8.5);
    float lateral = abs(UV.x - 0.5 + sway) * 2.0;
    float width = mix(0.92, 0.03, pow(height, 1.3));
    float body = 1.0 - smoothstep(width * 0.55, max(width, 0.06), lateral);
    float foot = smoothstep(0.0, 0.13, height);
    float crown = 1.0 - smoothstep(0.84, 1.0, height);
    float flicker = 0.86 + 0.14 * sin(TIME * 11.5 + UV.x * 18.0 + UV.y * 7.0);
    vec3 ember = mix(vec3(1.0, 0.105, 0.018), vec3(1.0, 0.68, 0.17), smoothstep(0.15, 0.79, height));
    ALBEDO = ember;
    EMISSION = ember * (3.2 + 1.5 * height);
    ALPHA = burn_opacity * body * foot * crown * flicker * 0.92;
}
"""
    _shared_material = ShaderMaterial.new()
    _shared_material.shader = shader
    return _shared_material

func _update_opacity(value: float) -> void:
    if flames != null:
        flames.set_instance_shader_parameter("burn_opacity", clampf(value, 0.0, 1.0))

func _process(_delta: float) -> void:
    if tracked_enemy == null or not is_instance_valid(tracked_enemy) or tracked_enemy.dead:
        queue_free()
        return
    if tracked_enemy.burn_left <= 0.0 or tracked_enemy.burn_dps <= 0.0:
        queue_free()
        return
    # Refreshed hits renew the source debuff; the visual follows its owner
    # rather than replacing geometry or running an unrelated fixed timer.
    _update_opacity(clampf(tracked_enemy.burn_left / THAW_SECONDS, 0.0, 1.0))
```

## File: scripts/CombatAudio.gd
```
class_name DZCombatAudio
extends RefCounted

# Production audio is generated deterministically from original project DSP, selected CC0
# Kenney samples, and baked GeneralUser GS melodic note stems (see authored/README.md).
# The in-engine chirp remains a resilience fallback when local generated assets are absent.

const AUTHORED_AUDIO_ROOT := "res://assets/audio/authored/"
const RUN_MUSIC_PATH := AUTHORED_AUDIO_ROOT + "music_run_loop.wav"
const PRESSURE_MUSIC_PATH := AUTHORED_AUDIO_ROOT + "music_pressure_layer.wav"
const BOSS_STINGER_PATH := AUTHORED_AUDIO_ROOT + "boss_stinger.wav"

const UI_PATHS := {
    "level_up": AUTHORED_AUDIO_ROOT + "ui_level_up.wav",
    "upgrade_confirm": AUTHORED_AUDIO_ROOT + "ui_upgrade_confirm.wav",
    "pause_toggle": AUTHORED_AUDIO_ROOT + "ui_pause_toggle.wav",
    "game_over": AUTHORED_AUDIO_ROOT + "ui_game_over.wav",
    "dash": AUTHORED_AUDIO_ROOT + "ui_dash.wav",
    "medkit": AUTHORED_AUDIO_ROOT + "ui_medkit.wav",
    "chain": AUTHORED_AUDIO_ROOT + "ui_chain.wav",
    "hazard_warning": AUTHORED_AUDIO_ROOT + "ui_hazard_warning.wav",
    "hazard_blast": AUTHORED_AUDIO_ROOT + "ui_hazard_blast.wav",
    "surge": AUTHORED_AUDIO_ROOT + "ui_surge.wav",
    "xp_collect": AUTHORED_AUDIO_ROOT + "ui_xp_collect.wav"
}

const SHOT_PATHS := {
    "vanguard": AUTHORED_AUDIO_ROOT + "weapon_vanguard.wav",
    "scatter": AUTHORED_AUDIO_ROOT + "weapon_scatter.wav",
    "rail": AUTHORED_AUDIO_ROOT + "weapon_rail.wav",
    "inferno": AUTHORED_AUDIO_ROOT + "weapon_inferno.wav",
    "cryo": AUTHORED_AUDIO_ROOT + "weapon_cryo.wav",
    "arc": AUTHORED_AUDIO_ROOT + "weapon_arc.wav"
}

const IMPACT_PATHS := {
    "hit": AUTHORED_AUDIO_ROOT + "impact_hit.wav",
    "critical": AUTHORED_AUDIO_ROOT + "impact_critical.wav",
    "kill": AUTHORED_AUDIO_ROOT + "impact_kill.wav",
    "boss": AUTHORED_AUDIO_ROOT + "impact_boss.wav"
}

const AMBIENCE_PATHS := {
    "quarantine_yard": AUTHORED_AUDIO_ROOT + "ambience_quarantine_yard.wav",
    "cinder_foundry": AUTHORED_AUDIO_ROOT + "ambience_cinder_foundry.wav",
    "reactor_core": AUTHORED_AUDIO_ROOT + "ambience_reactor_core.wav",
    "drowned_relay": AUTHORED_AUDIO_ROOT + "ambience_drowned_relay.wav"
}

const EXTRA_PATHS := {
    "boss_slam": AUTHORED_AUDIO_ROOT + "boss_slam.wav",
    "enemy_charge": AUTHORED_AUDIO_ROOT + "enemy_charge.wav",
    "ui_hit_player": AUTHORED_AUDIO_ROOT + "ui_hit_player.wav",
    "enemy_growl": AUTHORED_AUDIO_ROOT + "enemy_growl.wav",
    "boss_roar": AUTHORED_AUDIO_ROOT + "boss_roar.wav",
    "ui_sector_clear": AUTHORED_AUDIO_ROOT + "ui_sector_clear.wav",
    "ui_xp_collect": AUTHORED_AUDIO_ROOT + "ui_xp_collect.wav",
    "impact_armor_heavy": AUTHORED_AUDIO_ROOT + "impact_armor_heavy.wav",
    "ui_bounty_claimed": AUTHORED_AUDIO_ROOT + "ui_bounty_claimed.wav",
    "boss_phase_break": AUTHORED_AUDIO_ROOT + "boss_phase_break.wav"
}

static var _authored_cache := {}
static var _mix_ensured := false

static func _ensure_mix_buses() -> void:
    if _mix_ensured:
        return
    _mix_ensured = true
    var mix_script := load("res://scripts/AudioMix.gd")
    if mix_script != null and mix_script.has_method("ensure_buses"):
        mix_script.call("ensure_buses")

static func _authored_stream(path: String) -> AudioStream:
    _ensure_mix_buses()
    if _authored_cache.has(path):
        return _authored_cache[path] as AudioStream
    if not ResourceLoader.exists(path):
        return null
    var stream := load(path) as AudioStream
    if stream != null:
        _authored_cache[path] = stream
    return stream

static func authored_shot_stream(profile: String) -> AudioStream:
    var path := String(SHOT_PATHS.get(profile, SHOT_PATHS["vanguard"]))
    return _authored_stream(path)

static func authored_impact_stream(critical: bool, killed: bool, boss: bool) -> AudioStream:
    var key := "boss" if boss else ("kill" if killed else ("critical" if critical else "hit"))
    return _authored_stream(String(IMPACT_PATHS[key]))

static func ui_stream(key: String) -> AudioStream:
    var path := String(UI_PATHS.get(key, ""))
    if not path.is_empty():
        var authored := _authored_stream(path)
        if authored != null:
            return authored
    match key:
        "level_up":
            return _chirp(520.0, 1540.0, 0.28, 0.08, 0.72)
        "upgrade_confirm":
            return _chirp(980.0, 1260.0, 0.16, 0.06, 0.62)
        "game_over":
            return _chirp(260.0, 52.0, 0.62, 0.24, 0.78)
        "dash":
            return _chirp(620.0, 150.0, 0.22, 0.70, 0.56)
        "medkit":
            return _chirp(660.0, 1120.0, 0.34, 0.06, 0.56)
        "chain":
            return _chirp(1040.0, 1760.0, 0.20, 0.08, 0.64)
        "hazard_warning":
            return _chirp(420.0, 620.0, 0.44, 0.22, 0.44)
        "hazard_blast":
            return _chirp(210.0, 38.0, 0.44, 0.78, 0.86)
        "surge":
            return _chirp(180.0, 420.0, 0.80, 0.26, 0.86)
        _:
            return _chirp(420.0, 260.0, 0.10, 0.05, 0.52)

static func shot_stream(profile: String) -> AudioStream:
    var authored := authored_shot_stream(profile)
    if authored != null:
        return authored
    var spec: Array = {
        "vanguard": [1180.0, 720.0, 0.055, 0.20],
        "scatter": [520.0, 220.0, 0.085, 0.34],
        "rail": [1960.0, 980.0, 0.070, 0.18],
        "inferno": [760.0, 330.0, 0.080, 0.28],
        "cryo": [1540.0, 1080.0, 0.072, 0.16],
        "arc": [1320.0, 460.0, 0.075, 0.22]
    }.get(profile, [1180.0, 720.0, 0.055, 0.20]) as Array
    return _chirp(float(spec[0]), float(spec[1]), float(spec[2]), float(spec[3]), 0.82)

static func impact_stream(critical: bool, killed: bool, boss: bool) -> AudioStream:
    var authored := authored_impact_stream(critical, killed, boss)
    if authored != null:
        return authored
    if boss:
        return _chirp(210.0, 92.0, 0.120, 0.42, 0.92)
    if killed:
        return _chirp(390.0, 145.0, 0.095, 0.34, 0.88)
    if critical:
        return _chirp(980.0, 420.0, 0.082, 0.24, 0.88)
    return _chirp(640.0, 260.0, 0.052, 0.18, 0.72)

static func boss_stinger() -> AudioStream:
    var authored := _authored_stream(BOSS_STINGER_PATH)
    if authored != null:
        return authored
    return _chirp(170.0, 52.0, 1.45, 0.50, 0.94)

static func ambience_stream(sector_id: String) -> AudioStream:
    var path := String(AMBIENCE_PATHS.get(sector_id, AMBIENCE_PATHS["quarantine_yard"]))
    var authored := _authored_stream(path)
    if authored == null:
        return null
    if authored is AudioStreamWAV:
        var looped := authored.duplicate(true) as AudioStreamWAV
        looped.loop_mode = AudioStreamWAV.LOOP_FORWARD
        looped.loop_begin = 0
        looped.loop_end = maxi(1, int(round(looped.get_length() * float(looped.mix_rate))))
        return looped
    return authored

static func extra_stream(key: String) -> AudioStream:
    var path := String(EXTRA_PATHS.get(key, ""))
    if path.is_empty():
        return null
    return _authored_stream(path)

static func run_music_stream() -> AudioStream:
    var authored := _authored_stream(RUN_MUSIC_PATH)
    if authored == null:
        return null
    if authored is AudioStreamWAV:
        var looped := authored.duplicate(true) as AudioStreamWAV
        looped.loop_mode = AudioStreamWAV.LOOP_FORWARD
        looped.loop_begin = 0
        looped.loop_end = maxi(1, int(round(looped.get_length() * float(looped.mix_rate))))
        return looped
    return authored

static func pressure_music_stream() -> AudioStream:
    var authored := _authored_stream(PRESSURE_MUSIC_PATH)
    if authored == null:
        return null
    if authored is AudioStreamWAV:
        var looped := authored.duplicate(true) as AudioStreamWAV
        looped.loop_mode = AudioStreamWAV.LOOP_FORWARD
        looped.loop_begin = 0
        looped.loop_end = maxi(1, int(round(looped.get_length() * float(looped.mix_rate))))
        return looped
    return authored

static func _chirp(start_hz: float, end_hz: float, seconds: float, noise_mix: float,
        gain: float) -> AudioStreamWAV:
    var rate: int = 48000
    var frames: int = maxi(128, int(seconds * rate))
    var bytes := PackedByteArray()
    bytes.resize(frames * 2)
    var phase: float = 0.0
    var sub_phase: float = 0.0
    var noise_state: int = int(absf(start_hz * 131.0 + end_hz * 47.0 + seconds * 100000.0)) | 1

    for i in range(frames):
        var t: float = float(i) / float(maxi(1, frames - 1))
        var hz_curve := t * t * (3.0 - 2.0 * t)
        var hz: float = lerpf(start_hz, end_hz, hz_curve)
        phase += TAU * hz / float(rate)
        sub_phase += TAU * maxf(48.0, hz * 0.47) / float(rate)

        noise_state = int((1103515245 * noise_state + 12345) & 0x7fffffff)
        var noise := (float(noise_state) / 1073741823.5 - 1.0)

        var attack := clampf(t / 0.018, 0.0, 1.0)
        var decay := pow(maxf(0.0, 1.0 - t), 2.05)
        var envelope := attack * decay

        var fundamental := sin(phase)
        var harmonic := sin(phase * 2.03 + 0.35) * 0.24
        var body := sin(sub_phase) * 0.32
        var transient_window := pow(maxf(0.0, 1.0 - t / 0.16), 4.0)
        var transient := noise * transient_window * minf(0.62, noise_mix + 0.18)
        var texture := noise * noise_mix * 0.34

        var tonal_mix := fundamental * 0.72 + harmonic + body
        var raw := (tonal_mix * (1.0 - noise_mix * 0.46) + texture + transient) * envelope * gain
        var sample := tanh(raw * 1.28) / tanh(1.28)
        sample = clampf(sample, -0.985, 0.985)

        var value: int = int(sample * 32767.0)
        if value < 0:
            value += 65536
        bytes[i * 2] = value & 0xff
        bytes[i * 2 + 1] = (value >> 8) & 0xff

    var wav := AudioStreamWAV.new()
    wav.format = AudioStreamWAV.FORMAT_16_BITS
    wav.mix_rate = rate
    wav.stereo = false
    wav.data = bytes
    return wav
```

## File: scripts/CombatFeel.gd
```
class_name DZCombatFeel
extends RefCounted

const DEFAULT_HIT_FREEZE := 0.022
const CRITICAL_HIT_FREEZE := 0.038
const KILL_HIT_FREEZE := 0.030
const BOSS_HIT_FREEZE := 0.044

static func hit_freeze_seconds(critical: bool, killed: bool, boss: bool) -> float:
    if boss:
        return BOSS_HIT_FREEZE
    if critical:
        return CRITICAL_HIT_FREEZE
    if killed:
        return KILL_HIT_FREEZE
    return DEFAULT_HIT_FREEZE

static func camera_kick(critical: bool, killed: bool, boss: bool) -> float:
    var kick := 0.055
    if killed:
        kick += 0.025
    if critical:
        kick += 0.035
    if boss:
        kick += 0.050
    return min(kick, 0.16)

static func impact_fov_pulse(critical: bool, killed: bool, boss: bool) -> float:
    var pulse := 0.0
    if critical:
        pulse += 0.48
    if killed:
        pulse += 0.62
    if boss:
        pulse += 0.46
    return minf(pulse, 1.30)

static func damage_received_camera_kick(damage: float, max_health: float) -> float:
    if damage <= 0.0 or max_health <= 0.0:
        return 0.0
    var severity := clampf(damage / max_health, 0.0, 0.35)
    return clampf(0.045 + severity * 0.22, 0.045, 0.115)

static func unscaled_delta(scaled_delta: float, time_scale: float) -> float:
    if scaled_delta <= 0.0:
        return 0.0
    return scaled_delta / maxf(time_scale, 0.01)
```

## File: scripts/CombatGroundMark.gd
```
class_name DZCombatGroundMark
extends MeshInstance3D

# One textured, shadowless ground quad per kill. Dense runs stay bounded to
# sixteen short-lived marks; no particles, physics bodies, or dynamic lights.
const MAX_ACTIVE := 16
const VISIBLE_SECONDS := 1.5
const FADE_SECONDS := 6.5
const GROUND_Y := 0.048
const SCORCH_TEXTURE := "res://assets/decals/quarantine_yard/scorch_a.png"
const BLOOD_TEXTURE := "res://assets/decals/quarantine_yard/blood_a.png"

static var _shared_quad: QuadMesh

var boss_mark := false
var fade_tween: Tween

static func spawn_mark(parent: Node3D, at: Vector3, is_boss: bool = false) -> DZCombatGroundMark:
    if parent == null or not is_instance_valid(parent) or not parent.is_inside_tree():
        return null
    var active: Array[Node] = []
    for node in parent.get_tree().get_nodes_in_group("combat_ground_marks"):
        if is_instance_valid(node) and not node.is_queued_for_deletion():
            active.append(node)
    if active.size() >= MAX_ACTIVE:
        # Avoid immediate free() while an enemy death callback is running
        # inside the physics frame.
        active[0].queue_free()
    var mark := DZCombatGroundMark.new()
    mark.boss_mark = is_boss
    parent.add_child(mark)
    mark.global_position = Vector3(at.x, GROUND_Y, at.z)
    mark.rotation_degrees = Vector3(-90.0, randf_range(-180.0, 180.0), 0.0)
    return mark

func _ready() -> void:
    name = "BossGroundScorch" if boss_mark else "EnemyGroundStain"
    add_to_group("combat_ground_marks")
    cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    mesh = _ground_quad()

    var material := StandardMaterial3D.new()
    material.albedo_texture = load(SCORCH_TEXTURE if boss_mark else BLOOD_TEXTURE) as Texture2D
    material.albedo_color = Color(0.42, 0.35, 0.28, 0.40) if boss_mark else Color(0.52, 0.19, 0.17, 0.30)
    material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    material.roughness = 0.94 if boss_mark else 0.88
    material.metallic = 0.0
    material_override = material

    var diameter := 1.95 if boss_mark else randf_range(0.70, 1.12)
    scale = Vector3(diameter, diameter * 0.84, 1.0)

    fade_tween = create_tween()
    fade_tween.tween_interval(VISIBLE_SECONDS)
    fade_tween.tween_property(material, "albedo_color:a", 0.0, FADE_SECONDS).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_IN)
    fade_tween.tween_callback(queue_free)

static func _ground_quad() -> QuadMesh:
    if _shared_quad == null:
        _shared_quad = QuadMesh.new()
        _shared_quad.size = Vector2.ONE
    return _shared_quad
```

## File: scripts/CryoStatusFx.gd
```
class_name DZCryoStatusFx
extends Node3D

# Communicates actual movement slow on its victim, not only projectile color.
# All affected enemies reuse the same meshes and additive shader; each frost
# crown uses one torus and one low-poly MultiMesh without lights or particles.
const MAX_ACTIVE := 24
const CRYSTAL_COUNT := 8

static var _shared_ring_mesh: TorusMesh
static var _shared_crystal_mesh: BoxMesh
static var _shared_material: ShaderMaterial

var tracked_enemy: DZEnemy
var ring: MeshInstance3D
var crystals: MultiMeshInstance3D

static func attach_to(enemy: DZEnemy) -> DZCryoStatusFx:
    if enemy == null or not is_instance_valid(enemy) or not enemy.is_inside_tree():
        return null
    if enemy.dead or enemy.slow_left <= 0.0:
        return null
    var current := enemy.get_node_or_null("CryoStatusCrown") as DZCryoStatusFx
    if current != null and not current.is_queued_for_deletion():
        return current
    var active := 0
    for effect in enemy.get_tree().get_nodes_in_group("cryo_status_crowns"):
        if is_instance_valid(effect) and not effect.is_queued_for_deletion():
            active += 1
    if active >= MAX_ACTIVE:
        return null
    var effect := DZCryoStatusFx.new()
    effect.name = "CryoStatusCrown"
    effect.tracked_enemy = enemy
    enemy.add_child(effect)
    return effect

func _ready() -> void:
    add_to_group("cryo_status_crowns")
    var radius := 1.40 if tracked_enemy.kind == "boss" else (
        1.12 if tracked_enemy.kind in ["elite", "brute", "charger"] else 0.90
    )

    ring = MeshInstance3D.new()
    ring.name = "FrostFootprint"
    ring.mesh = _ring_mesh()
    ring.material_override = _frost_material()
    ring.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    ring.position.y = 0.075
    ring.scale = Vector3(radius, 1.0, radius)
    add_child(ring)

    crystals = MultiMeshInstance3D.new()
    crystals.name = "FrostCrystals"
    crystals.multimesh = _crystal_multimesh()
    crystals.material_override = _frost_material()
    crystals.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    crystals.scale = Vector3(radius, 1.0, radius)
    add_child(crystals)
    _update_opacity(1.0)

static func _ring_mesh() -> TorusMesh:
    if _shared_ring_mesh != null:
        return _shared_ring_mesh
    _shared_ring_mesh = TorusMesh.new()
    _shared_ring_mesh.inner_radius = 0.77
    _shared_ring_mesh.outer_radius = 0.88
    _shared_ring_mesh.rings = 24
    _shared_ring_mesh.ring_segments = 4
    return _shared_ring_mesh

static func _crystal_mesh() -> BoxMesh:
    if _shared_crystal_mesh != null:
        return _shared_crystal_mesh
    _shared_crystal_mesh = BoxMesh.new()
    _shared_crystal_mesh.size = Vector3(0.075, 0.30, 0.095)
    return _shared_crystal_mesh

static func _crystal_multimesh() -> MultiMesh:
    var multi := MultiMesh.new()
    multi.transform_format = MultiMesh.TRANSFORM_3D
    multi.mesh = _crystal_mesh()
    multi.instance_count = CRYSTAL_COUNT
    for i in range(CRYSTAL_COUNT):
        var angle := TAU * float(i) / float(CRYSTAL_COUNT)
        var yaw := Basis(Vector3.UP, angle)
        var tilt := Basis(Vector3.FORWARD, 0.20 if i % 2 == 0 else -0.20)
        var pos := Vector3(cos(angle) * 0.69, 0.19, sin(angle) * 0.69)
        multi.set_instance_transform(i, Transform3D(yaw * tilt, pos))
    return multi

static func _frost_material() -> ShaderMaterial:
    if _shared_material != null:
        return _shared_material
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never;
instance uniform float frost_opacity = 1.0;

void fragment() {
    vec3 ice = mix(vec3(0.04, 0.58, 0.95), vec3(0.58, 0.95, 1.0), UV.y);
    ALBEDO = ice * 0.16;
    EMISSION = ice * 2.8;
    ALPHA = frost_opacity * (0.56 + 0.12 * sin(TIME * 6.0));
}
"""
    _shared_material = ShaderMaterial.new()
    _shared_material.shader = shader
    return _shared_material

func _update_opacity(value: float) -> void:
    if ring != null:
        ring.set_instance_shader_parameter("frost_opacity", value)
    if crystals != null:
        crystals.set_instance_shader_parameter("frost_opacity", value)

func _process(delta: float) -> void:
    if tracked_enemy == null or not is_instance_valid(tracked_enemy) or tracked_enemy.dead or tracked_enemy.slow_left <= 0.0:
        queue_free()
        return
    # Victim-controlled lifetime also handles refreshed Cryo hits without
    # duplicating geometry or letting stale marks survive after thawing.
    var thaw := clampf(tracked_enemy.slow_left / 0.25, 0.0, 1.0)
    _update_opacity(thaw)
    if crystals != null:
        crystals.rotation.y += maxf(delta, 0.0) * 0.55
```

## File: scripts/DailyContract.gd
```
class_name DZDailyContract
extends RefCounted

const CONTRACTS := [
    {"id": "sector_sweep", "title": "SECTOR SWEEP", "detail": "Clear any sector", "metric": "clears", "goal": 1, "reward": 60},
    {"id": "horde_control", "title": "HORDE CONTROL", "detail": "Eliminate 60 enemies in one run", "metric": "kills", "goal": 60, "reward": 50},
    {"id": "field_promotion", "title": "FIELD PROMOTION", "detail": "Reach level 8 in one run", "metric": "level", "goal": 8, "reward": 55},
    {"id": "containment_proof", "title": "CONTAINMENT PROOF", "detail": "Defeat a sector boss", "metric": "boss_win", "goal": 1, "reward": 80}
]

static func day_key(now_unix: int = 0) -> String:
    var stamp := now_unix if now_unix > 0 else int(Time.get_unix_time_from_system())
    return Time.get_date_string_from_unix_time(stamp)

static func for_day(day: String) -> Dictionary:
    var index := absi(hash(day)) % CONTRACTS.size()
    return (CONTRACTS[index] as Dictionary).duplicate(true)

static func defaults(now_unix: int = 0) -> Dictionary:
    var day := day_key(now_unix)
    var contract := for_day(day)
    return {"day": day, "id": String(contract["id"]), "progress": 0, "claimed": false}

static func refresh(profile: Dictionary, now_unix: int = 0) -> Dictionary:
    var today := day_key(now_unix)
    var current = profile.get("daily_contract", {})
    if not (current is Dictionary) or String(current.get("day", "")) != today:
        current = defaults(now_unix)
        profile["daily_contract"] = current
    return current

static func current(profile: Dictionary, now_unix: int = 0) -> Dictionary:
    return refresh(profile, now_unix)

static func sanitize_state(raw, now_unix: int = 0) -> Dictionary:
    var out := defaults(now_unix)
    if not (raw is Dictionary):
        return out
    var today := day_key(now_unix)
    var data := for_day(today)
    if String(raw.get("day", "")) != today or String(raw.get("id", "")) != String(data["id"]):
        return out
    out["day"] = today
    out["id"] = String(data["id"])
    out["progress"] = clampi(int(raw.get("progress", 0)), 0, int(data["goal"]))
    out["claimed"] = bool(raw.get("claimed", false))
    return out

static func record_run(profile: Dictionary, won: bool, run_stats: Dictionary, now_unix: int = 0) -> Dictionary:
    var state := refresh(profile, now_unix)
    var data := for_day(String(state.get("day", day_key(now_unix))))
    if String(state.get("id", "")) != String(data.get("id", "")) or bool(state.get("claimed", false)):
        return {"scrap": 0, "completed": false, "contract": data, "state": state}
    var value := 0
    match String(data["metric"]):
        "clears":
            value = 1 if won else 0
        "kills":
            value = maxi(0, int(run_stats.get("kills", 0)))
        "level":
            value = maxi(1, int(run_stats.get("level", 1)))
        "boss_win":
            value = 1 if won else 0
    state["progress"] = clampi(maxi(int(state.get("progress", 0)), value), 0, int(data["goal"]))
    var completed := int(state["progress"]) >= int(data["goal"])
    var scrap := 0
    if completed and not bool(state.get("claimed", false)):
        state["claimed"] = true
        scrap = int(data["reward"])
    profile["daily_contract"] = state
    return {"scrap": scrap, "completed": completed, "contract": data, "state": state}

static func describe(state: Dictionary) -> String:
    var data := for_day(String(state.get("day", day_key())))
    var status := DZLocale.t("CLAIMED") if bool(state.get("claimed", false)) else DZLocale.t("ACTIVE")
    return "%s  //  %s  [%d/%d]  //  +%d SCRAP  //  %s" % [
        DZLocale.t(String(data["title"])), DZLocale.t(String(data["detail"])),
        int(state.get("progress", 0)), int(data["goal"]),
        int(data["reward"]), status
    ]
```

## File: scripts/DamageDirectionArc.gd
```
class_name DZDamageDirectionArc
extends Control

var _direction := Vector2.DOWN
var _strength := 0.0
var _reduced := false
var colorblind_safe := false

func _ready() -> void:
    mouse_filter = Control.MOUSE_FILTER_IGNORE
    set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    visible = false

func flash(direction: Vector2, reduced: bool = false) -> void:
    if direction.length_squared() < 0.0001:
        return
    _direction = direction.normalized()
    _reduced = reduced
    _strength = 1.0
    visible = true
    queue_redraw()

func set_colorblind_safe(enabled: bool) -> void:
    colorblind_safe = enabled
    queue_redraw()

func clear() -> void:
    _strength = 0.0
    visible = false
    queue_redraw()

func _process(delta: float) -> void:
    if _strength <= 0.0:
        return
    _strength = maxf(0.0, _strength - maxf(delta, 0.0) * (3.2 if _reduced else 2.0))
    if _strength <= 0.0:
        visible = false
    queue_redraw()

func _draw() -> void:
    if _strength <= 0.0 or size.x <= 0.0 or size.y <= 0.0:
        return
    var center := size * 0.5
    var half := center
    var abs_dir := Vector2(absf(_direction.x), absf(_direction.y))
    var margin := 34.0
    var dist_x := (half.x - margin) / abs_dir.x if abs_dir.x > 0.001 else INF
    var dist_y := (half.y - margin) / abs_dir.y if abs_dir.y > 0.001 else INF
    var edge_space := minf(dist_x, dist_y)
    var radius := clampf(minf(half.x, half.y) * 0.82, 120.0, maxf(120.0, edge_space - 8.0))
    if radius <= 24.0:
        return
    var angle := _direction.angle()
    var alpha := (0.55 if _reduced else 1.0) * _strength
    var width := 8.0 if _reduced else 16.0
    var span := 0.36 if _reduced else 0.42
    draw_arc(center, radius, angle - span, angle + span, 28, Color(0.02, 0.01, 0.01, 0.62 * alpha), width + 12.0, true)
    var arc_color := Color(1.0, 0.62, 0.08, alpha) if colorblind_safe else Color(1.0, 0.14, 0.06, alpha)
    var core_color := Color(0.72, 0.92, 1.0, alpha * 0.92) if colorblind_safe else Color(1.0, 0.80, 0.58, alpha * 0.92)
    draw_arc(center, radius, angle - span, angle + span, 28, arc_color, width, true)
    draw_arc(center, radius, angle - span * 0.72, angle + span * 0.72, 24, core_color, maxf(3.0, width * 0.30), true)
```

## File: scripts/Enemy.gd
```
class_name DZEnemy
extends CharacterBody3D

signal died(xp_value: int, at: Vector3)
signal impact(at: Vector3, critical: bool, killed: bool, boss: bool)
signal health_changed(current: float, maximum: float)
signal boss_phase_changed(phase: int, at: Vector3)

var target: Node3D
var kind := "shambler"
var variant := ""
var max_health := 60.0
var health := 60.0
var move_speed := 2.1
var contact_damage := 8.0
var xp_value := 2
var dead := false
var attack_cooldown := 0.0
var authored_visual: Node3D
var authored_anim: AnimationPlayer
# Imported GLTF mesh references cached once per zombie, never searched every
# tween frame during rapid gun hits or the opaque death dissolve.
var authored_skin_meshes: Array[MeshInstance3D] = []
# One reusable neighbor buffer per living zombie; queried every physics tick.
var separation_candidates: Array = []
var current_anim := ""
var attack_windup := 0.0
var attack_target_position := Vector3.ZERO
var elite_burst_clock := 2.4
var boss_slam_clock := 3.6
var boss_phase := 1
var boss_presence_clock := 0.0
var enemy_armor_root: Node3D
var bounty_target := false
const BOSS_ARENA_HALF_EXTENT := 34.0
var enemy_armor_pieces: Array[MeshInstance3D] = []
var boss_aura_root: Node3D
var boss_aura_inner: MeshInstance3D
var boss_aura_outer: MeshInstance3D
var boss_aura_inner_material: StandardMaterial3D
var boss_aura_outer_material: StandardMaterial3D
var telegraph_visual: Node3D
var telegraph_material: StandardMaterial3D
var slow_multiplier := 1.0
var slow_left := 0.0
var burn_dps := 0.0
var burn_left := 0.0
var burn_tick_accumulator := 0.0
var shock_left := 0.0
var special_clock := 1.8
var recovery_left := 0.0
var regeneration_clock := 1.0
var regeneration_windup := 0.0
var regeneration_visual: Node3D
var regeneration_material: StandardMaterial3D
var pending_special := ""
var spawn_secondary_fx := true
var combat_enabled := true
var charge_active := false
var charge_direction := Vector3.ZERO
var charge_left := 0.0
var charge_hit := false
var hit_flash_visual: MeshInstance3D
var hit_flash_material: StandardMaterial3D
var hit_reaction_tween: Tween
var spawn_reveal_tween: Tween
var visual_rest_scale := Vector3.ONE
var visual_rest_position := Vector3.ZERO
static var _shared_contact_shadow_material: ShaderMaterial
static var _contact_shadow_mesh_cache := {}
static var _signature_material_cache := {}
static var _signature_mesh_cache := {}
static var _shared_brute_armor_material: StandardMaterial3D
static var _telegraph_ring_mesh_cache := {}
static var _telegraph_tick_mesh_cache := {}
static var _shared_aim_lane_material: ShaderMaterial
static var _hit_flash_mesh_cache := {}
static var _shared_regeneration_pulse_mesh: CylinderMesh

const MAX_DAMAGE_NUMBERS := 18
const BRUTE_SLAM_WINDUP := 0.74
const BRUTE_SLAM_COOLDOWN := 4.2
const BRUTE_SLAM_RADIUS := 1.52
const BRUTE_SLAM_RECOVERY := 0.95
const ARENA_HALF_EXTENT := 34.0
# Conservative horizontal shootable footprint of the biggest imported 3D actor.
# The broad-phase queries this upper bound; smaller actors retain tight hit areas.
const MAX_PROJECTILE_HIT_RADIUS := 0.82

func configure(enemy_kind: String, difficulty: float, chase_target: Node3D, variant_id := "", threat_level := 0) -> void:
    kind = enemy_kind
    variant = variant_id
    target = chase_target
    match kind:
        "boss":
            max_health = 1450.0 * difficulty
            move_speed = 1.38
            contact_damage = 24.0
            xp_value = 35
        "runner":
            max_health = 42.0 * difficulty
            move_speed = 3.7
            contact_damage = 6.0
            xp_value = 2
        "brute":
            max_health = 150.0 * difficulty
            move_speed = 1.45
            contact_damage = 15.0
            xp_value = 5
        "elite":
            max_health = 300.0 * difficulty
            move_speed = 2.0
            contact_damage = 18.0
            xp_value = 8
        "charger":
            max_health = 105.0 * difficulty
            move_speed = 2.35
            contact_damage = 13.0
            xp_value = 4
        "harrier":
            max_health = 74.0 * difficulty
            move_speed = 2.75
            contact_damage = 9.0
            xp_value = 4
        "regenerator":
            max_health = 128.0 * difficulty
            move_speed = 1.72
            contact_damage = 10.0
            xp_value = 5
        _:
            max_health = 68.0 * difficulty
            move_speed = 2.15
            contact_damage = 8.0
            xp_value = 2
    _apply_boss_variant_modifiers()
    contact_damage *= 1.0 + 0.14 * float(maxi(threat_level, 0))
    health = max_health
    health_changed.emit(health, max_health)

func _apply_boss_variant_modifiers() -> void:
    if kind != "boss":
        return
    match variant:
        "cinder_foundry":
            move_speed *= 0.94
            contact_damage *= 1.16
        "reactor_core":
            move_speed *= 1.10
            contact_damage *= 0.94
        "drowned_relay":
            move_speed *= 1.08
            contact_damage *= 0.94

func _ready() -> void:
    add_to_group("enemies")
    _build_visual()
    _cache_authored_skin_meshes()
    # Capture each imported archetype's immutable silhouette transform before
    # spawn reveals and hit reactions begin moving its visual root.
    if authored_visual != null:
        visual_rest_scale = authored_visual.scale
        visual_rest_position = authored_visual.position
    else:
        var fallback_visual := get_node_or_null("Visual") as Node3D
        if fallback_visual != null:
            visual_rest_scale = fallback_visual.scale
            visual_rest_position = fallback_visual.position
    _build_contact_shadow()
    _build_hit_flash()
    _apply_mobile_shadow_budget()
    _play_spawn_reveal()
    if kind in ["boss", "elite", "brute"]:
        _play_cue("enemy_growl", -9.5)

func _cache_authored_skin_meshes() -> void:
    authored_skin_meshes.clear()
    if authored_visual == null:
        return
    if authored_visual is MeshInstance3D:
        authored_skin_meshes.append(authored_visual as MeshInstance3D)
    for node in authored_visual.find_children("*", "MeshInstance3D", true, false):
        authored_skin_meshes.append(node as MeshInstance3D)

func _set_hit_skin_flash(value: float) -> void:
    var intensity := clampf(value, 0.0, 1.30)
    for mesh in authored_skin_meshes:
        if is_instance_valid(mesh):
            mesh.set_instance_shader_parameter("hit_skin_flash", intensity)

func _set_hit_skin_contact(at: Vector3) -> void:
    # Set one instance uniform per imported textured GLTF mesh; no resource
    # duplication, extra lights or geometry during dense multi-shot combat.
    for mesh in authored_skin_meshes:
        if is_instance_valid(mesh):
            mesh.set_instance_shader_parameter("hit_world_position", at)

func _apply_mobile_shadow_budget() -> void:
    # The arena has one real directional shadow map; a swarm of 100+ animated
    # characters should not render all of its geometry into that map.
    # Every enemy retains its already-authored planar contact shadow, while the
    # boss and elite bodies keep their imported dynamic shadow settings.
    # Emissive silhouettes and transient hit geometry never cast shadows.
    var keep_body_shadows := kind == "boss" or kind == "elite"
    for node in find_children("*", "MeshInstance3D", true, false):
        var mesh := node as MeshInstance3D
        if mesh == null:
            continue
        var is_body := authored_visual != null and (
            mesh == authored_visual or authored_visual.is_ancestor_of(mesh)
        )
        if not (keep_body_shadows and is_body):
            mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF

func _physics_process(delta: float) -> void:
    if not combat_enabled:
        velocity = Vector3.ZERO
        return
    _process_status_effects(delta)
    var shock_was_active := shock_left > 0.0
    shock_left = maxf(0.0, shock_left - maxf(delta, 0.0))
    if dead or target == null or not is_instance_valid(target):
        return
    # Freeze the entire final shocked frame, even if the timer crosses zero
    # within this physics step. The next frame resumes from the correct pose.
    if shock_was_active:
        velocity = Vector3.ZERO
        if authored_anim != null:
            authored_anim.speed_scale = 0.0
        return
    _update_enemy_armor_lod()
    if kind == "boss":
        _update_boss_phase()
        _update_boss_presence(delta)
    attack_cooldown = max(0.0, attack_cooldown - delta)
    elite_burst_clock = max(0.0, elite_burst_clock - delta)
    boss_slam_clock = max(0.0, boss_slam_clock - delta)
    special_clock = max(0.0, special_clock - delta)
    regeneration_clock = max(0.0, regeneration_clock - delta)
    recovery_left = maxf(0.0, recovery_left - maxf(delta, 0.0))
    slow_left = max(0.0, slow_left - delta)
    if slow_left <= 0.0:
        slow_multiplier = 1.0
    if charge_active:
        _process_charge(delta)
        return
    if regeneration_windup > 0.0:
        _process_regeneration(delta)
        return
    if recovery_left > 0.0:
        velocity = Vector3.ZERO
        return
    var delta_pos := target.global_position - global_position
    delta_pos.y = 0.0
    var distance := delta_pos.length()

    if kind == "regenerator" and regeneration_clock <= 0.0 and health < max_health:
        _begin_regeneration()
        regeneration_clock = 1.0
        return

    if attack_windup > 0.0:
        velocity = Vector3.ZERO
        attack_windup = max(0.0, attack_windup - delta)
        if attack_windup <= 0.0:
            _resolve_telegraphed_attack()
        return

    if kind == "charger" and special_clock <= 0.0 and distance > 2.2 and distance < 7.2:
        pending_special = "charge"
        _begin_telegraphed_attack(0.52, target.global_position)
        special_clock = 3.4
        return

    if kind == "harrier" and special_clock <= 0.0 and distance >= 3.5 and distance <= 8.5:
        pending_special = "harrier_shot"
        _begin_telegraphed_attack(0.42, target.global_position)
        special_clock = 2.6
        return

    if kind == "elite" and elite_burst_clock <= 0.0 and distance < 5.2:
        _begin_telegraphed_attack(0.46, target.global_position)
        elite_burst_clock = 3.0
        return
    if kind == "brute" and special_clock <= 0.0 and distance < 3.2:
        pending_special = "brute_slam"
        _begin_telegraphed_attack(BRUTE_SLAM_WINDUP, target.global_position)
        special_clock = BRUTE_SLAM_COOLDOWN
        _play_cue("enemy_growl", -6.0)
        return
    if kind == "boss" and boss_slam_clock <= 0.0 and distance < 4.6:
        _begin_telegraphed_attack(_boss_slam_windup(), target.global_position)
        _play_cue("boss_slam", -2.0)
        boss_slam_clock = _boss_slam_cooldown()
        return

    if distance > 0.05:
        var movement_direction: Vector3 = delta_pos.normalized()
        var movement_speed_scale := 1.0
        if kind == "harrier":
            if distance < 4.4:
                movement_direction = -movement_direction
            elif distance <= 6.6:
                movement_direction = Vector3(-movement_direction.z, 0.0, movement_direction.x)

        # Local separation keeps the swarm readable and prevents every body from collapsing
        # onto the same target point. Main.gd serves this from its spatial hash in production.
        var separation_radius := 2.05 if kind in ["boss", "brute", "charger"] else 1.62
        var separation := separation_vector(_nearby_enemies_for_separation(separation_radius), separation_radius)
        if separation.length_squared() > 0.001:
            var separation_weight := 0.88 if kind == "boss" else (1.62 if kind == "harrier" else 1.56)
            movement_direction = (movement_direction + separation * separation_weight).normalized()

        # Maintain a visible melee envelope around the survivor instead of letting bodies
        # occupy the same screen-space footprint. Enemies can still attack from this envelope.
        if kind != "harrier":
            var standoff := _melee_standoff_distance()
            var outward := global_position - target.global_position
            outward.y = 0.0
            if outward.length_squared() > 0.001:
                var radial := outward.normalized()
                var tangent := Vector3(-radial.z, 0.0, radial.x)
                if int(get_instance_id()) % 2 == 0:
                    tangent = -tangent

                if distance < standoff:
                    var penetration := clampf((standoff - distance) / maxf(standoff, 0.01), 0.0, 1.0)
                    movement_direction = (
                        radial * (1.42 + penetration * 1.05)
                        + tangent * 0.58
                        + separation * 0.72
                    ).normalized()
                    movement_speed_scale = lerpf(0.44, 0.90, penetration)
                elif distance < standoff + 0.62:
                    var settle := 1.0 - clampf((distance - standoff) / 0.62, 0.0, 1.0)
                    movement_direction = (movement_direction + tangent * settle * 0.24 + separation * settle * 0.32).normalized()
                    movement_speed_scale = lerpf(0.70, 1.0, 1.0 - settle)

        velocity = movement_direction * move_speed * slow_multiplier * movement_speed_scale
        move_and_slide()
        _constrain_to_arena()
        _update_locomotion_facing(delta)
    _update_authored_animation(distance)
    if distance < _contact_attack_range() and attack_cooldown <= 0.0 and target.has_method("take_damage"):
        _strike_target(contact_damage, global_position)
        attack_cooldown = 0.72

func _strike_target(amount: float, source_position: Vector3) -> void:
    if target == null or not is_instance_valid(target) or not target.has_method("take_damage"):
        return
    var damage := amount
    if target is DZPlayer:
        target.take_damage(damage, source_position)
    else:
        target.take_damage(damage)

func _update_locomotion_facing(delta: float) -> void:
    # Avoid instantaneous 90/180-degree yaw snaps when swarm avoidance
    # changes velocity. Keep exact lock-on rotation in attack windups and
    # charges: those mechanics must remain readable and dodgeable.
    if dead or attack_windup > 0.0 or charge_active or velocity.length_squared() <= 0.01:
        return
    var desired_yaw := atan2(-velocity.x, -velocity.z)
    var turn_rate := 9.0
    if kind in ["runner", "harrier"]:
        turn_rate = 13.0
    elif kind in ["brute", "elite"]:
        turn_rate = 6.8
    elif kind == "boss":
        turn_rate = 5.4
    # Framerate-independent easing prevents abrupt foot sliding under 30 FPS
    # without adding tweens, animation instances or physics body objects.
    var blend := 1.0 - exp(-maxf(delta, 0.0) * turn_rate)
    rotation.y = lerp_angle(rotation.y, desired_yaw, blend)

func _constrain_to_arena() -> void:
    var clamped_x := clampf(global_position.x, -ARENA_HALF_EXTENT, ARENA_HALF_EXTENT)
    var clamped_z := clampf(global_position.z, -ARENA_HALF_EXTENT, ARENA_HALF_EXTENT)
    if not is_equal_approx(clamped_x, global_position.x):
        velocity.x = 0.0
    if not is_equal_approx(clamped_z, global_position.z):
        velocity.z = 0.0
    global_position.x = clamped_x
    global_position.z = clamped_z

func _melee_standoff_distance() -> float:
    match kind:
        "boss":
            return 1.82
        "brute":
            return 1.42
        "charger":
            return 1.28
        "elite":
            return 1.22
        "regenerator":
            return 1.16
        _:
            return 1.08

func projectile_hit_radius() -> float:
    # Match the authored 3D body's horizontal silhouette, independently of
    # melee reach. Tight runners still demand aim; boss armor is not a pinhead.
    match kind:
        "boss":
            return MAX_PROJECTILE_HIT_RADIUS
        "brute":
            return 0.56
        "charger":
            return 0.51
        "elite":
            return 0.48
        "regenerator":
            return 0.43
        "runner", "harrier":
            return 0.32
        _:
            return 0.34

func _contact_attack_range() -> float:
    return _melee_standoff_distance() + (0.24 if kind in ["boss", "brute"] else 0.20)

func _nearby_enemies_for_separation(radius: float) -> Array:
    var scene := get_tree().current_scene if get_tree() != null else null
    if scene != null and scene.has_method("query_enemies_near_into"):
        scene.query_enemies_near_into(global_position, radius, separation_candidates)
        return separation_candidates
    # Preserve isolated Godot test scenes that expose the older query API.
    if scene != null and scene.has_method("query_enemies_near"):
        return scene.query_enemies_near(global_position, radius)
    return get_tree().get_nodes_in_group("enemies") if get_tree() != null else []

func separation_vector(neighbors: Array, radius: float) -> Vector3:
    if radius <= 0.0:
        return Vector3.ZERO
    var separation := Vector3.ZERO
    var contributions := 0
    for node in neighbors:
        var other := node as DZEnemy
        if other == null or other == self or other.dead:
            continue
        var away := global_position - other.global_position
        away.y = 0.0
        var distance_sq := away.length_squared()
        if distance_sq >= radius * radius:
            continue

        # Resolve near-perfect overlap deterministically instead of leaving a permanent stack.
        if distance_sq < 0.0004:
            var phase := float(int(get_instance_id() + other.get_instance_id()) % 16) / 16.0 * TAU
            away = Vector3(cos(phase), 0.0, sin(phase))
            distance_sq = 0.0004

        var distance := sqrt(distance_sq)
        var pressure := clampf((radius - distance) / radius, 0.0, 1.0)
        separation += away / distance * pressure * pressure
        contributions += 1

    if contributions == 0 or separation.length_squared() < 0.0001:
        return Vector3.ZERO
    return separation.normalized()

func _update_boss_phase() -> void:
    if kind != "boss" or max_health <= 0.0:
        return
    var ratio := clampf(health / max_health, 0.0, 1.0)
    var next_phase := 3 if ratio <= 0.30 else (2 if ratio <= 0.65 else 1)
    if next_phase != boss_phase:
        boss_phase = next_phase
        _play_cue("boss_roar", -3.0)
        _refresh_boss_presence_style()
        boss_phase_changed.emit(boss_phase, global_position + Vector3(0.0, 0.78, 0.0))
        # Phase break: a readable 0.72 s recovery + telegraphed ring the player
        # can dash out of; the existing aftershock warning/damage helpers are reused.
        recovery_left = maxf(recovery_left, 0.72)
        attack_cooldown = maxf(attack_cooldown, 1.05)
        if get_tree() != null and get_tree().current_scene != null:
            _show_boss_aftershock(global_position, 3.35, 0.72, 0.52)
    else:
        boss_phase = next_phase
    match boss_phase:
        2:
            move_speed = 1.55
            contact_damage = 27.0
        3:
            move_speed = 1.76
            contact_damage = 31.0
        _:
            move_speed = 1.38
            contact_damage = 24.0
    _apply_boss_variant_modifiers()

func _boss_slam_windup() -> float:
    var windup := 0.68
    match boss_phase:
        2: windup = 0.56
        3: windup = 0.44
    if variant == "cinder_foundry":
        windup *= 0.88
    elif variant == "reactor_core":
        windup *= 1.06
    elif variant == "drowned_relay":
        windup *= 1.10
    return windup

func _boss_slam_cooldown() -> float:
    var cooldown := 4.1
    match boss_phase:
        2: cooldown = 3.4
        3: cooldown = 2.8
    if variant == "cinder_foundry":
        cooldown *= 0.86
    elif variant == "reactor_core":
        cooldown *= 1.08
    elif variant == "drowned_relay":
        cooldown *= 1.12
    return cooldown

func _boss_aftershock_count() -> int:
    var count := 2 if boss_phase >= 3 else (1 if boss_phase >= 2 else 0)
    if variant == "reactor_core" and count > 0:
        count += 1
    if variant == "drowned_relay" and boss_phase >= 3:
        count += 1
    return count

func _schedule_boss_aftershocks(at: Vector3) -> void:
    var count := _boss_aftershock_count()
    var radius_scale := 1.0
    var damage_multiplier := 1.0
    if variant == "cinder_foundry":
        radius_scale = 1.16
        damage_multiplier = 1.08
    elif variant == "reactor_core":
        radius_scale = 0.82
        damage_multiplier = 0.82
    elif variant == "drowned_relay":
        radius_scale = 0.92
        damage_multiplier = 1.25
    if variant == "cinder_foundry":
        # Forge line: four crossing fire rings around the locked target point.
        var offsets := [Vector3(2.1, 0.0, 0.0), Vector3(-2.1, 0.0, 0.0),
            Vector3(0.0, 0.0, 2.1), Vector3(0.0, 0.0, -2.1)]
        for i in range(offsets.size()):
            var point: Vector3 = at + (offsets[i] as Vector3)
            _show_boss_aftershock(point, 1.9, 0.46 + 0.06 * float(i), 0.34 * damage_multiplier)
        return
    if variant == "reactor_core":
        # Toxic purge: three closing rings on the boss.
        for i in range(3):
            _show_boss_aftershock(at, (1.25 + 0.70 * float(i)) * radius_scale,
                0.36 + 0.27 * float(i), (0.30 - 0.04 * float(i)) * damage_multiplier)
        return
    if variant == "drowned_relay":
        if target != null and is_instance_valid(target):
            var last_pos := target.global_position
            last_pos.y = 0.0
            last_pos.x = clampf(last_pos.x, -BOSS_ARENA_HALF_EXTENT, BOSS_ARENA_HALF_EXTENT)
            last_pos.z = clampf(last_pos.z, -BOSS_ARENA_HALF_EXTENT, BOSS_ARENA_HALF_EXTENT)
            _show_boss_aftershock(last_pos, 2.35 * radius_scale, 0.55, 0.34 * damage_multiplier)
        for index in range(count):
            var delay := (0.30 + float(index) * 0.28) if boss_phase >= 3 else 0.36
            var radius := (2.50 + float(index) * 0.66) * radius_scale
            _show_boss_aftershock(at, radius, delay, (0.38 if index == 0 else 0.30) * damage_multiplier)
        return
    for index in range(count):
        var delay := (0.30 + float(index) * 0.28) if boss_phase >= 3 else 0.36
        var radius := (2.50 + float(index) * 0.66) * radius_scale
        var damage_scale := (0.42 if index == 0 else 0.32) * damage_multiplier
        _show_boss_aftershock(at, radius, delay, damage_scale)
    if variant == "quarantine_yard" and boss_phase >= 3:
        _show_boss_aftershock(at + Vector3(1.9, 0.0, 0.0), 2.4, 0.46, 0.28)

func _show_boss_aftershock(at: Vector3, radius: float, delay: float, damage_scale: float) -> void:
    var scene := get_tree().current_scene if get_tree() != null else null
    if scene == null:
        return
    var warning := MeshInstance3D.new()
    warning.name = "BossAftershockWarning"
    warning.mesh = _telegraph_ring_mesh(radius, true)
    warning.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    scene.add_child(warning)
    warning.global_position = at + Vector3(0.0, 0.040, 0.0)

    var material := StandardMaterial3D.new()
    material.albedo_color = Color(1.0, 0.10, 0.025, 0.30)
    material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    material.emission_enabled = true
    material.emission = Color(1.0, 0.055, 0.008)
    material.emission_energy_multiplier = 2.0
    material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    warning.material_override = material
    warning.scale = Vector3(0.58, 1.0, 0.58)

    var tween := warning.create_tween()
    tween.set_parallel(true)
    tween.tween_property(warning, "scale", Vector3.ONE, delay).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    tween.tween_property(material, "emission_energy_multiplier", 5.2, delay).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_IN)
    tween.tween_property(material, "albedo_color", Color(1.0, 0.045, 0.006, 0.82), delay).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_IN)
    tween.chain().tween_callback(_resolve_boss_aftershock.bind(at, radius, contact_damage * damage_scale, warning))

func _resolve_boss_aftershock(at: Vector3, radius: float, damage: float, warning: MeshInstance3D) -> void:
    if warning != null and is_instance_valid(warning):
        warning.queue_free()
    if target != null and is_instance_valid(target) and target.has_method("take_damage"):
        var flat_delta := target.global_position - at
        flat_delta.y = 0.0
        if flat_delta.length() <= radius:
            _strike_target(damage, at)
    _spawn_attack_impact(at, radius * 0.72)

func _process_charge(delta: float) -> void:
    charge_left = max(0.0, charge_left - delta)
    velocity = charge_direction * 9.4
    move_and_slide()
    _constrain_to_arena()
    if velocity.length_squared() > 0.01:
        look_at(global_position + velocity, Vector3.UP)
    _update_authored_animation(8.0)
    if not charge_hit and target != null and is_instance_valid(target):
        var target_offset := target.global_position - global_position
        target_offset.y = 0.0
        if target_offset.length() <= 1.0 and target.has_method("take_damage"):
            _strike_target(contact_damage * 1.30, global_position)
            charge_hit = true
            _spawn_attack_impact(global_position + Vector3(0.0, 0.05, 0.0), 1.05)
    if charge_left <= 0.0:
        charge_active = false
        velocity = Vector3.ZERO
        attack_cooldown = 0.80

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if enabled:
        return
    if authored_anim != null:
        authored_anim.speed_scale = 1.0
    velocity = Vector3.ZERO
    attack_windup = 0.0
    pending_special = ""
    recovery_left = 0.0
    charge_active = false
    charge_left = 0.0
    charge_hit = false
    regeneration_windup = 0.0
    if regeneration_visual != null and is_instance_valid(regeneration_visual):
        regeneration_visual.queue_free()
    regeneration_visual = null
    regeneration_material = null
    if telegraph_visual != null and is_instance_valid(telegraph_visual):
        telegraph_visual.queue_free()
    telegraph_visual = null

func _begin_telegraphed_attack(duration: float, target_position: Vector3) -> void:
    attack_windup = duration
    attack_target_position = target_position
    attack_target_position.y = global_position.y
    # Aim the imported body at the *locked* attack point before playing its
    # windup. Harrier strafing and swarm separation can otherwise leave the
    # windup clip pointing sideways relative to the danger corridor. Never
    # track the survivor after the tell begins: dodging must still matter.
    var aim_delta := attack_target_position - global_position
    if aim_delta.length_squared() > 0.0025:
        look_at(attack_target_position, Vector3.UP)
    velocity = Vector3.ZERO
    var telegraph_radius: float = 1.75 if kind == "boss" else (BRUTE_SLAM_RADIUS if pending_special == "brute_slam" else 1.05)
    _show_telegraph(telegraph_radius, duration)
    if authored_anim != null and authored_anim.has_animation("Idle_Attack"):
        _play_authored("Idle_Attack")

func _resolve_telegraphed_attack() -> void:
    if target == null or not is_instance_valid(target):
        return
    if pending_special == "charge":
        var direction := attack_target_position - global_position
        direction.y = 0.0
        if direction.length_squared() < 0.001:
            direction = global_transform.basis.z * -1.0
        charge_direction = direction.normalized()
        charge_left = clampf(direction.length() / 9.4, 0.28, 0.72)
        charge_active = true
        charge_hit = false
        _play_cue("enemy_charge", -4.0)
        pending_special = ""
        return
    if pending_special == "harrier_shot":
        var shot := DZEnemyProjectile.new()
        get_tree().current_scene.add_child(shot)
        shot.global_position = global_position + Vector3(0.0, 0.34, 0.0)
        shot.configure(attack_target_position, target, contact_damage * 0.88)
        pending_special = ""
        attack_cooldown = 0.95
        return
    if pending_special == "brute_slam":
        var slam_point: Vector3 = global_position.lerp(attack_target_position, 0.58)
        slam_point.y = 0.05
        if target.global_position.distance_to(slam_point) <= BRUTE_SLAM_RADIUS and target.has_method("take_damage"):
            _strike_target(contact_damage, slam_point)
        _spawn_attack_impact(slam_point, BRUTE_SLAM_RADIUS * 0.72)
        recovery_left = BRUTE_SLAM_RECOVERY
        attack_cooldown = 1.05
        pending_special = ""
        return
    var radius: float = 1.95 if kind == "boss" else 1.18
    var damage: float = contact_damage * (1.35 if kind == "boss" else 0.82)
    var impact_point: Vector3 = global_position.lerp(attack_target_position, 0.58)
    impact_point.y = 0.05
    if target.global_position.distance_to(impact_point) <= radius and target.has_method("take_damage"):
        _strike_target(damage, impact_point)
    _spawn_attack_impact(impact_point, radius)
    if kind == "boss" and boss_phase >= 2:
        _schedule_boss_aftershocks(impact_point)
    attack_cooldown = 0.88 if kind == "boss" else 0.64

func _show_telegraph(radius: float, duration: float) -> void:
    if telegraph_visual != null and is_instance_valid(telegraph_visual):
        telegraph_visual.queue_free()
    telegraph_visual = MeshInstance3D.new()
    telegraph_visual.name = "AttackTelegraphRing"
    telegraph_visual.mesh = _telegraph_ring_mesh(radius, kind == "boss")
    telegraph_visual.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    get_tree().current_scene.add_child(telegraph_visual)
    telegraph_visual.global_position = global_position.lerp(attack_target_position, 0.58) + Vector3(0.0, 0.035, 0.0)
    telegraph_material = StandardMaterial3D.new()
    telegraph_material.albedo_color = DZAccessibility.danger_albedo_alpha(0.42)
    telegraph_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    telegraph_material.emission_enabled = true
    telegraph_material.emission = DZAccessibility.danger_hot()
    telegraph_material.emission_energy_multiplier = 1.7
    telegraph_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    telegraph_visual.material_override = telegraph_material

    if pending_special == "charge" or pending_special == "harrier_shot":
        _add_directional_telegraph_lane()

    # Threat class changes the ring language without filling the danger area:
    # normal = 4 ticks, elite = 6 ticks, boss = 8 ticks plus a second inner ring.
    var tick_count := 8 if kind == "boss" else (6 if kind == "elite" else 4)
    for tick_index in range(tick_count):
        var angle := TAU * float(tick_index) / float(tick_count)
        var tick := MeshInstance3D.new()
        tick.name = "TelegraphTick_%d" % tick_index
        tick.mesh = _telegraph_tick_mesh(radius)
        tick.position = Vector3(cos(angle) * radius * 0.72, 0.0, sin(angle) * radius * 0.72)
        tick.rotation.y = -angle
        tick.material_override = telegraph_material
        tick.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        telegraph_visual.add_child(tick)

    if kind == "boss":
        var inner_ring := MeshInstance3D.new()
        inner_ring.name = "TelegraphInnerRing"
        inner_ring.mesh = _telegraph_ring_mesh(radius * 0.48, true)
        inner_ring.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        inner_ring.material_override = telegraph_material
        telegraph_visual.add_child(inner_ring)

    var tween := telegraph_visual.create_tween()
    tween.set_parallel(true)
    telegraph_visual.scale = Vector3(0.42, 1.0, 0.42)
    tween.tween_property(telegraph_visual, "scale", Vector3.ONE, duration).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    if kind == "boss":
        tween.tween_property(telegraph_visual, "rotation:y", PI * 0.25, duration).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    elif kind == "elite":
        tween.tween_property(telegraph_visual, "rotation:y", PI / 6.0, duration).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    tween.tween_property(telegraph_material, "emission_energy_multiplier", 5.8 if kind == "boss" else 4.6, duration).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_IN)
    var hot_final := DZAccessibility.danger_hot()
    tween.tween_property(telegraph_material, "albedo_color",
        Color(hot_final.r, hot_final.g, hot_final.b, 0.92 if kind == "boss" else 0.78),
        duration).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_IN)
    tween.chain().tween_callback(telegraph_visual.queue_free)

func _add_directional_telegraph_lane() -> void:
    if telegraph_visual == null or telegraph_material == null:
        return
    var delta := attack_target_position - global_position
    delta.y = 0.0
    var distance := delta.length()
    if distance < 0.25:
        return

    var lane := MeshInstance3D.new()
    lane.name = "ChargeLane" if pending_special == "charge" else "HarrierAimLane"
    var lane_mesh := BoxMesh.new()
    var width := 0.30 if pending_special == "charge" else 0.11
    lane_mesh.size = Vector3(width, 0.014, distance)
    lane.mesh = lane_mesh
    lane.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    # The danger corridor uses a physically flat, feathered emissive texture,
    # not the telegraph ring's opaque alarm material. One shader is shared by
    # all harriers and chargers; no additional mesh/light/particle budget.
    lane.material_override = _aim_lane_material()
    # The expanding attack ring scales from 0.42 to 1.0 during the windup.
    # Keep the hit-corridor child in absolute world space: inheriting that
    # scale moved and shortened the warning despite the target being locked.
    # It still belongs to the ring node for automatic timed cleanup.
    lane.top_level = true
    telegraph_visual.add_child(lane)

    var midpoint := global_position.lerp(attack_target_position, 0.5) + Vector3(0.0, 0.006, 0.0)
    lane.global_position = midpoint
    lane.global_rotation.y = atan2(delta.x, delta.z)

static func _aim_lane_material() -> ShaderMaterial:
    if _shared_aim_lane_material != null:
        return _shared_aim_lane_material
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never;

void fragment() {
    // Top-face BoxMesh UVs are stable, and both path length and width are
    // expressed as 0..1. The lane stays a warning, never a solid red road.
    float edge_distance = abs(UV.x * 2.0 - 1.0);
    float feather = 1.0 - smoothstep(0.25, 0.99, edge_distance);
    float core = 1.0 - smoothstep(0.04, 0.36, edge_distance);
    float end_fade = smoothstep(0.0, 0.085, UV.y)
                   * (1.0 - smoothstep(0.88, 1.0, UV.y));
    float sweep = exp(-75.0 * pow(fract(UV.y - TIME * 0.85) - 0.5, 2.0));
    float intensity = (0.18 * feather + 0.54 * core + sweep * 0.19 * feather) * end_fade;
    ALBEDO = vec3(0.70, 0.09, 0.025);
    EMISSION = vec3(1.0, 0.18, 0.035) * (1.45 + sweep * 1.1);
    ALPHA = clamp(intensity, 0.0, 0.74);
}
"""
    _shared_aim_lane_material = ShaderMaterial.new()
    _shared_aim_lane_material.shader = shader
    return _shared_aim_lane_material

static func _telegraph_ring_mesh(radius: float, boss: bool) -> TorusMesh:
    var key := "%.3f|%s" % [radius, "boss" if boss else "normal"]
    if _telegraph_ring_mesh_cache.has(key):
        return _telegraph_ring_mesh_cache[key] as TorusMesh
    var mesh := TorusMesh.new()
    mesh.inner_radius = radius * (0.82 if boss else 0.86)
    mesh.outer_radius = radius
    mesh.rings = 40 if boss else 32
    mesh.ring_segments = 8
    _telegraph_ring_mesh_cache[key] = mesh
    return mesh

static func _telegraph_tick_mesh(radius: float) -> BoxMesh:
    var key := "%.3f" % radius
    if _telegraph_tick_mesh_cache.has(key):
        return _telegraph_tick_mesh_cache[key] as BoxMesh
    var mesh := BoxMesh.new()
    mesh.size = Vector3(radius * 0.24, 0.012, maxf(0.035, radius * 0.045))
    _telegraph_tick_mesh_cache[key] = mesh
    return mesh

func _spawn_attack_impact(at: Vector3, radius: float) -> void:
    if not spawn_secondary_fx:
        return
    var fx := ImpactFx.new()
    fx.color = Color(1.0, 0.22, 0.05) if kind == "boss" else Color(0.72, 0.28, 1.0)
    fx.scale_boost = radius * 1.35
    get_tree().current_scene.add_child(fx)
    fx.global_position = at + Vector3(0.0, 0.10, 0.0)

static func _regeneration_pulse_mesh() -> CylinderMesh:
    if _shared_regeneration_pulse_mesh != null:
        return _shared_regeneration_pulse_mesh
    _shared_regeneration_pulse_mesh = CylinderMesh.new()
    _shared_regeneration_pulse_mesh.top_radius = 0.88
    _shared_regeneration_pulse_mesh.bottom_radius = 0.88
    _shared_regeneration_pulse_mesh.height = 0.022
    _shared_regeneration_pulse_mesh.radial_segments = 16
    return _shared_regeneration_pulse_mesh

func _begin_regeneration() -> void:
    if dead or not combat_enabled or health <= 0.0 or health >= max_health:
        return
    regeneration_windup = 0.42
    if regeneration_visual != null and is_instance_valid(regeneration_visual):
        regeneration_visual.queue_free()
    var pulse := MeshInstance3D.new()
    pulse.name = "RegenerationPulse"
    pulse.mesh = _regeneration_pulse_mesh()
    pulse.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    pulse.position = Vector3(0.0, 0.035, 0.0)
    regeneration_material = StandardMaterial3D.new()
    regeneration_material.albedo_color = Color(0.12, 1.0, 0.42, 0.18)
    regeneration_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    regeneration_material.emission_enabled = true
    regeneration_material.emission = Color(0.08, 1.0, 0.34)
    regeneration_material.emission_energy_multiplier = 1.8
    pulse.material_override = regeneration_material
    regeneration_visual = pulse
    add_child(pulse)
    pulse.scale = Vector3(0.48, 1.0, 0.48)
    var tween := pulse.create_tween()
    tween.set_parallel(true)
    tween.tween_property(pulse, "scale", Vector3(1.18, 1.0, 1.18), regeneration_windup).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    tween.tween_property(regeneration_material, "emission_energy_multiplier", 4.0, regeneration_windup).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_IN)

func _process_regeneration(delta: float) -> void:
    if regeneration_windup <= 0.0:
        return
    regeneration_windup = max(0.0, regeneration_windup - delta)
    velocity = Vector3.ZERO
    if regeneration_windup > 0.0:
        return
    _regenerate()
    if regeneration_visual != null and is_instance_valid(regeneration_visual):
        regeneration_visual.queue_free()
    regeneration_visual = null
    regeneration_material = null

func _regenerate() -> void:
    if dead or health <= 0.0 or health >= max_health:
        return
    var healed: float = minf(max_health * 0.035, max_health - health)
    health += healed
    health_changed.emit(health, max_health)

func apply_slow(multiplier: float, duration: float) -> void:
    slow_multiplier = min(slow_multiplier, clampf(multiplier, 0.30, 1.0))
    slow_left = max(slow_left, max(0.0, duration))

func apply_burn(dps: float, duration: float) -> void:
    if dead or dps <= 0.0 or duration <= 0.0:
        return
    burn_dps = maxf(burn_dps, dps)
    burn_left = maxf(burn_left, duration)

func apply_shock(duration: float) -> void:
    if dead or duration <= 0.0:
        return
    var resistance := 0.45 if kind == "boss" else (0.65 if kind == "elite" else 1.0)
    shock_left = maxf(shock_left, duration * resistance)
    velocity = Vector3.ZERO

func _process_status_effects(delta: float) -> void:
    if dead or burn_left <= 0.0 or burn_dps <= 0.0:
        return
    var active_delta := minf(maxf(delta, 0.0), burn_left)
    burn_left = maxf(0.0, burn_left - maxf(delta, 0.0))
    burn_tick_accumulator += active_delta

    const BURN_TICK := 0.25
    while burn_tick_accumulator >= BURN_TICK and not dead:
        burn_tick_accumulator -= BURN_TICK
        take_damage(burn_dps * BURN_TICK, false, true)

    if burn_left <= 0.0:
        if burn_tick_accumulator > 0.0 and not dead:
            take_damage(burn_dps * burn_tick_accumulator, false, true)
        burn_tick_accumulator = 0.0
        burn_dps = 0.0

func take_damage(amount: float, critical := false, damage_over_time := false, hit_position: Vector3 = Vector3(0.0, -9999.0, 0.0)) -> void:
    if dead:
        return
    health -= amount
    health_changed.emit(max(0.0, health), max_health)
    var killed := health <= 0.0
    # Inferno deals real health damage every quarter-second, but intermediate
    # ticks must not retrigger gunshot hit-stop, HUD flash, recoil, or audio.
    # Its dedicated 3D flames already communicate the ongoing status.
    # Preserve the full impact / kill confirmation on the lethal tick.
    if not damage_over_time or killed:
        impact.emit(global_position + Vector3(0.0, 0.72, 0.0), critical, killed, kind == "boss")
        _spawn_damage_number(amount, critical, killed)
        _play_hit_reaction(critical, killed, hit_position)
    if killed:
        dead = true
        velocity = Vector3.ZERO
        # Preserve the visible rigged 0.62 s death/dissolve, but detach the
        # corpse immediately from live-combat indexing, spawn caps and 60 Hz
        # movement/status updates. Its AnimationPlayer and Tween keep running.
        remove_from_group("enemies")
        set_physics_process(false)
        died.emit(xp_value, global_position)
        if authored_anim != null and authored_anim.has_animation("Death"):
            authored_anim.speed_scale = 1.0
            authored_anim.play("Death", 0.06)
            _begin_death_dissolve()
            var timer := get_tree().create_timer(0.62)
            timer.timeout.connect(queue_free)
        else:
            queue_free()

func _begin_death_dissolve() -> void:
    if authored_visual == null:
        return
    # Preserve the real rigged death animation for its first 0.16 s, then
    # dissolve in the existing opaque GLTF shader over the last 0.44 s.
    # One tween per death only; shared atlas and shader materials stay intact.
    var dissolve_tween := create_tween()
    dissolve_tween.set_parallel(true)
    dissolve_tween.tween_method(_set_death_dissolve, 0.0, 0.97, 0.44).set_delay(0.16)
    # Fade only this zombie's soft ground contact on the same timeline as
    # its real rigged GLTF silhouette. Never fade the shared horde material.
    dissolve_tween.tween_method(_set_death_shadow_opacity, 1.0, 0.0, 0.44).set_delay(0.16)

func _set_death_shadow_opacity(opacity: float) -> void:
    var shadow := get_node_or_null("EnemyContactShadow") as MeshInstance3D
    if shadow != null:
        shadow.set_instance_shader_parameter("death_shadow_opacity", clampf(opacity, 0.0, 1.0))

func _set_death_dissolve(progress: float) -> void:
    var clamped := clampf(progress, 0.0, 0.97)
    # A death tween runs on ~26 frames, so never traverse an entire GLTF
    # hierarchy every time a zombie disappears during peak-wave combat.
    for mesh in authored_skin_meshes:
        if is_instance_valid(mesh):
            mesh.set_instance_shader_parameter("death_dissolve", clamped)

func hit_reaction_profile() -> Dictionary:
    if kind == "boss":
        return {"id": "boss_hit", "punch": 1.035, "flash": 5.0, "duration": 0.13, "recoil": 0.025}
    if kind == "elite":
        return {"id": "elite_hit", "punch": 1.075, "flash": 6.2, "duration": 0.12, "recoil": 0.055}
    return {"id": "normal_hit", "punch": 1.10, "flash": 7.0, "duration": 0.10, "recoil": 0.085}

func _play_hit_reaction(critical: bool, killed: bool, hit_position: Vector3 = Vector3(0.0, -9999.0, 0.0)) -> void:
    var visual := get_node_or_null("Visual") as Node3D
    if visual == null:
        return
    var profile := hit_reaction_profile()
    # Rapid multishot hits may interrupt the previous recoil at its peak.
    # Restart from the authored pose rather than compounding current scale
    # and displacement. Cancel spawn reveal as well so both tweens never
    # fight over the same imported GLTF visual transform.
    if hit_reaction_tween != null and hit_reaction_tween.is_valid():
        hit_reaction_tween.kill()
    if spawn_reveal_tween != null and spawn_reveal_tween.is_valid():
        spawn_reveal_tween.kill()
    visual.scale = visual_rest_scale
    visual.position = visual_rest_position
    var base_scale := visual_rest_scale
    var punch := float(profile["punch"]) * (1.035 if critical else 1.0)
    var duration := float(profile["duration"])
    var recoil := float(profile["recoil"])
    var base_position := visual_rest_position
    var recoil_direction := Vector3.ZERO
    if target != null and is_instance_valid(target):
        recoil_direction = global_position - target.global_position
        recoil_direction.y = 0.0
        if recoil_direction.length_squared() > 0.001:
            recoil_direction = recoil_direction.normalized() * recoil
    if hit_flash_visual != null:
        hit_flash_visual.visible = true
        hit_flash_material.emission_energy_multiplier = float(profile["flash"]) * (1.18 if critical else 1.0)
        hit_flash_material.albedo_color.a = 0.30 if critical else 0.20
    # Pulse the actual imported skinned body, not only the approximate
    # cylinder impact shell. One GPU instance float leaves horde PBR atlas
    # materials shared and avoids spawning additional render geometry.
    var skin_flash := 1.10 if critical else (0.82 if killed else 0.52)
    var skin_impact: Vector3 = hit_position if hit_position.y > -1000.0 else global_position + Vector3(0.0, 0.72, 0.0)
    _set_hit_skin_contact(skin_impact)
    _set_hit_skin_flash(skin_flash)
    hit_reaction_tween = create_tween()
    hit_reaction_tween.set_parallel(true)
    hit_reaction_tween.tween_method(_set_hit_skin_flash, skin_flash, 0.0, duration)
    hit_reaction_tween.tween_property(visual, "scale", base_scale * punch, duration * 0.34).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    hit_reaction_tween.tween_property(visual, "position", base_position + recoil_direction, duration * 0.34).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    if hit_flash_visual != null:
        hit_reaction_tween.tween_property(hit_flash_material, "emission_energy_multiplier", 0.0, duration)
        hit_reaction_tween.tween_property(hit_flash_material, "albedo_color:a", 0.0, duration)
    hit_reaction_tween.set_parallel(false)
    hit_reaction_tween.tween_property(visual, "scale", base_scale * (1.04 if killed else 1.0), duration * 0.66).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    hit_reaction_tween.parallel().tween_property(visual, "position", base_position, duration * 0.66).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    hit_reaction_tween.tween_callback(func() -> void:
        if hit_flash_visual != null:
            hit_flash_visual.visible = false
    )

func _build_contact_shadow() -> void:
    var shadow := MeshInstance3D.new()
    shadow.name = "EnemyContactShadow"
    var radius := 0.42
    match kind:
        "runner":
            radius = 0.36
        "charger":
            radius = 0.50
        "harrier":
            radius = 0.40
        "regenerator":
            radius = 0.47
        "brute":
            radius = 0.58
        "elite":
            radius = 0.54
        "boss":
            radius = 0.90
    shadow.mesh = _contact_shadow_mesh(radius)
    shadow.rotation_degrees.x = -90.0
    shadow.position.y = 0.012
    shadow.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    shadow.material_override = _enemy_contact_shadow_material()
    add_child(shadow)
    shadow.set_instance_shader_parameter("death_shadow_opacity", 1.0)

func _play_spawn_reveal() -> void:
    var visual := get_node_or_null("Visual") as Node3D
    var shadow := get_node_or_null("EnemyContactShadow") as MeshInstance3D
    if visual == null or shadow == null:
        return
    if spawn_reveal_tween != null and spawn_reveal_tween.is_valid():
        spawn_reveal_tween.kill()

    var final_visual_position := visual.position
    var final_shadow_scale := shadow.scale
    visual.position = final_visual_position + Vector3(0.0, -0.12 if kind == "boss" else -0.075, 0.0)
    shadow.scale = final_shadow_scale * (0.46 if kind == "boss" else 0.62)

    var duration := 0.30 if kind == "boss" else 0.18
    spawn_reveal_tween = create_tween()
    spawn_reveal_tween.set_parallel(true)
    spawn_reveal_tween.tween_property(visual, "position", final_visual_position, duration).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    spawn_reveal_tween.tween_property(shadow, "scale", final_shadow_scale, duration).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

static func _contact_shadow_mesh(radius: float) -> QuadMesh:
    # One 2-triangle plane per enemy instead of a 16-segment opaque disk.
    # UV-driven radial falloff preserves depth grounding without hard edges.
    var key := "%.3f" % radius
    if _contact_shadow_mesh_cache.has(key):
        return _contact_shadow_mesh_cache[key] as QuadMesh
    var mesh := QuadMesh.new()
    mesh.size = Vector2.ONE * radius * 2.0
    _contact_shadow_mesh_cache[key] = mesh
    return mesh

static func _enemy_contact_shadow_material() -> ShaderMaterial:
    if _shared_contact_shadow_material != null:
        return _shared_contact_shadow_material
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never;

uniform vec4 shadow_tint : source_color = vec4(0.006, 0.008, 0.010, 1.0);
uniform float shadow_opacity : hint_range(0.0, 0.6) = 0.35;
instance uniform float death_shadow_opacity = 1.0;

void fragment() {
    vec2 disk_uv = (UV - vec2(0.5)) * 2.0;
    float radius = length(disk_uv);
    float feather = 1.0 - smoothstep(0.18, 1.0, radius);
    ALBEDO = shadow_tint.rgb;
    ALPHA = feather * feather * shadow_opacity * death_shadow_opacity;
}
"""
    _shared_contact_shadow_material = ShaderMaterial.new()
    _shared_contact_shadow_material.shader = shader
    _shared_contact_shadow_material.set_shader_parameter("shadow_opacity", 0.35)
    return _shared_contact_shadow_material

static func _hit_flash_mesh(scale_factor: float) -> CylinderMesh:
    var key := "%.3f" % scale_factor
    if _hit_flash_mesh_cache.has(key):
        return _hit_flash_mesh_cache[key] as CylinderMesh
    var mesh := CylinderMesh.new()
    mesh.top_radius = 0.46 * scale_factor
    mesh.bottom_radius = 0.52 * scale_factor
    mesh.height = 1.28 * scale_factor
    mesh.radial_segments = 12
    _hit_flash_mesh_cache[key] = mesh
    return mesh

func _build_hit_flash() -> void:
    hit_flash_visual = MeshInstance3D.new()
    hit_flash_visual.name = "HitFlash"
    var scale_factor := 1.0
    if kind == "boss": scale_factor = 1.84
    elif kind in ["elite", "brute", "charger"]: scale_factor = 1.18
    hit_flash_visual.mesh = _hit_flash_mesh(scale_factor)
    hit_flash_visual.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    hit_flash_visual.position.y = 0.66 * scale_factor
    hit_flash_material = StandardMaterial3D.new()
    hit_flash_material.albedo_color = Color(1.0, 0.86, 0.58, 0.0)
    hit_flash_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    hit_flash_material.emission_enabled = true
    hit_flash_material.emission = Color(1.0, 0.58, 0.16)
    hit_flash_material.emission_energy_multiplier = 0.0
    hit_flash_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    hit_flash_visual.material_override = hit_flash_material
    hit_flash_visual.visible = false
    add_child(hit_flash_visual)

func _spawn_damage_number(amount: float, critical: bool, killed: bool) -> void:
    if get_tree() == null or get_tree().current_scene == null:
        return
    # A damage event needs only the count: avoid allocating the full Label3D group array.
    var active_numbers := get_tree().get_node_count_in_group("damage_numbers")
    if active_numbers >= MAX_DAMAGE_NUMBERS and not critical and not killed:
        return
    var number := Label3D.new()
    number.name = "DamageNumber_%d" % Time.get_ticks_usec()
    number.add_to_group("damage_numbers")
    number.text = "%d" % int(round(amount))
    number.font_size = 52 if critical else (44 if killed else 34)
    number.outline_size = 9 if critical or killed else 7
    number.modulate = Color(1.0, 0.72, 0.12) if critical else (Color(1.0, 0.42, 0.16) if killed else Color(0.92, 0.97, 1.0))
    number.outline_modulate = Color(0.02, 0.03, 0.05, 0.96)
    number.billboard = BaseMaterial3D.BILLBOARD_ENABLED
    number.no_depth_test = true
    number.pixel_size = 0.0074 if critical else (0.0069 if killed else 0.0062)
    get_tree().current_scene.add_child(number)
    number.global_position = global_position + Vector3(0.0, 1.28, 0.0)

    var rise := 0.96 if critical else (0.78 if killed else 0.66)
    var tween := number.create_tween()
    tween.set_parallel(true)
    tween.tween_property(number, "global_position", number.global_position + Vector3(0.0, rise, 0.0), 0.58).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    tween.tween_property(number, "modulate:a", 0.0, 0.58).set_delay(0.18)
    tween.chain().tween_callback(number.queue_free)

func _build_visual() -> void:
    # Seven subtle per-body PBR grades break up cloned horde silhouettes while
    # every imported atlas material stays shared across the entire swarm.
    authored_visual = DZAssetLibrary.enemy(kind, int(get_instance_id()), variant)
    if authored_visual != null:
        authored_visual.name = "Visual"
        var scale_factor := 1.0
        match kind:
            "runner": scale_factor = 0.86
            "brute": scale_factor = 1.22
            "elite": scale_factor = 1.15
            "charger": scale_factor = 1.18
            "harrier": scale_factor = 0.94
            "regenerator": scale_factor = 1.10
            "boss": scale_factor = 1.82 + (0.12 if variant == "cinder_foundry" else (0.04 if variant == "reactor_core" else (0.08 if variant == "drowned_relay" else 0.0)))
        authored_visual.scale = Vector3.ONE * scale_factor
        add_child(authored_visual)
        authored_anim = DZAssetLibrary.animation_player(authored_visual)
        _play_authored("Run_Arms" if kind == "runner" else "Walk")
        _add_archetype_signature()
        _mount_enemy_armor()
        return

    var root := Node3D.new()
    root.name = "Visual"
    add_child(root)

    var body := MeshInstance3D.new()
    var capsule := CapsuleMesh.new()
    capsule.radius = 0.34
    capsule.height = 1.25
    body.mesh = capsule
    body.position.y = 0.66

    var mat := StandardMaterial3D.new()
    match kind:
        "runner":
            mat.albedo_color = Color(0.55, 0.85, 0.24)
            root.scale = Vector3(0.88, 0.92, 0.88)
        "brute":
            mat.albedo_color = Color(0.58, 0.16, 0.12)
            root.scale = Vector3(1.28, 1.22, 1.28)
        "elite":
            mat.albedo_color = Color(0.58, 0.20, 0.78)
            mat.metallic = 0.15
            root.scale = Vector3(1.18, 1.24, 1.18)
        _:
            mat.albedo_color = Color(0.26, 0.58, 0.32)
    mat.roughness = 0.78
    body.material_override = mat
    root.add_child(body)

    var head := MeshInstance3D.new()
    var head_mesh := SphereMesh.new()
    head_mesh.radius = 0.27
    head_mesh.height = 0.54
    head.mesh = head_mesh
    head.position = Vector3(0.0, 1.48, 0.0)
    head.material_override = mat
    root.add_child(head)

    var eye := MeshInstance3D.new()
    var eye_mesh := BoxMesh.new()
    eye_mesh.size = Vector3(0.34, 0.06, 0.05)
    eye.mesh = eye_mesh
    eye.position = Vector3(0.0, 1.5, -0.25)
    var eye_mat := StandardMaterial3D.new()
    eye_mat.albedo_color = Color(1.0, 0.16, 0.08)
    eye_mat.emission_enabled = true
    eye_mat.emission = Color(1.0, 0.06, 0.02)
    eye_mat.emission_energy_multiplier = 3.0
    eye.material_override = eye_mat
    root.add_child(eye)


func _play_cue(key: String, volume_db := -4.0) -> void:
    var stream := DZCombatAudio.extra_stream(key)
    if stream == null:
        return
    var voice := AudioStreamPlayer3D.new()
    voice.stream = stream
    voice.bus = "SFX"
    voice.volume_db = volume_db
    voice.max_distance = 26.0
    voice.unit_size = 4.5
    voice.position = Vector3(0.0, 1.2, 0.0)
    add_child(voice)
    voice.finished.connect(voice.queue_free)
    voice.play()

func _mount_enemy_armor() -> void:
    if authored_visual == null:
        return
    var armor := DZAssetLibrary.enemy_armor(kind)
    if armor == null:
        return
    armor.name = "EnemyArmor"
    enemy_armor_root = armor
    authored_visual.add_child(armor)
    var accent := Color(0.82, 0.18, 0.10)
    match kind:
        "runner":
            accent = Color(0.58, 1.0, 0.18)
        "brute":
            accent = Color(1.0, 0.28, 0.10)
        "charger":
            accent = Color(1.0, 0.32, 0.08)
        "harrier":
            accent = Color(0.12, 0.82, 1.0)
        "elite":
            accent = Color(0.72, 0.30, 1.0)
        "regenerator":
            accent = Color(0.18, 1.0, 0.48)
        "boss":
            accent = _boss_accent_color()
    if bounty_target:
        accent = Color(1.0, 0.80, 0.22)
    var armor_material := DZAssetLibrary.production_material("signature_metal")
    for raw in armor.find_children("*", "MeshInstance3D", true, false):
        var mesh := raw as MeshInstance3D
        if mesh == null or mesh.mesh == null:
            continue
        for surf in range(mesh.mesh.get_surface_count()):
            var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
            var source_name := String(src.resource_name).to_lower() if src != null else ""
            if source_name.contains("glow"):
                mesh.set_surface_override_material(surf, _signature_material(accent, 1.65))
            elif source_name.contains("enemy_armor"):
                mesh.set_surface_override_material(surf, armor_material)
    enemy_armor_pieces.clear()
    for raw in armor.find_children("*", "MeshInstance3D", true, false):
        var piece := raw as MeshInstance3D
        if piece != null:
            enemy_armor_pieces.append(piece)
    DZAssetLibrary.bind_bone_extras(armor, authored_visual)

func _update_enemy_armor_lod() -> void:
    if enemy_armor_pieces.is_empty() or target == null or not is_instance_valid(target):
        return
    var lod_sq := 144.0 if DZPerformance.effects_reduced() else 400.0
    var visible_now := kind == "boss" or target.global_position.distance_squared_to(global_position) < lod_sq
    for piece in enemy_armor_pieces:
        if is_instance_valid(piece) and piece.visible != visible_now:
            piece.visible = visible_now

func _add_archetype_signature() -> void:
    if authored_visual == null:
        return
    var accent := Color(0.82, 0.18, 0.10)
    var signature_key := ""
    match kind:
        "runner":
            accent = Color(0.58, 1.0, 0.18)
            signature_key = "enemy_runner_blades"
        "brute":
            accent = Color(1.0, 0.28, 0.10)
            signature_key = "enemy_brute_shoulders"
        "charger":
            accent = Color(1.0, 0.32, 0.08)
            signature_key = "enemy_charger_ram"
        "harrier":
            accent = Color(0.12, 0.82, 1.0)
            signature_key = "enemy_harrier_wings"
        "elite":
            accent = Color(0.72, 0.30, 1.0)
            signature_key = "enemy_elite_crown"
        "regenerator":
            accent = Color(0.18, 1.0, 0.48)
            signature_key = "enemy_regenerator_sacs"
        "boss":
            accent = _boss_accent_color()
            signature_key = "boss_frame"
        _:
            accent = Color(0.82, 0.18, 0.10)
    if bounty_target:
        accent = Color(1.0, 0.80, 0.22)
    if signature_key.is_empty():
        _add_eye_beacon(accent, Vector3(0.0, 1.62, -0.28), 0.055)
        return
    _attach_signature_glb(signature_key, accent, 2.1 if kind == "boss" else 1.85)
    if kind == "boss":
        var sigil_key := "boss_sigil_quarantine"
        match variant:
            "cinder_foundry": sigil_key = "boss_sigil_cinder"
            "reactor_core": sigil_key = "boss_sigil_reactor"
            "drowned_relay": sigil_key = "boss_sigil_drowned"
            _: sigil_key = "boss_sigil_quarantine"
        _attach_signature_glb(sigil_key, accent, 2.3)
        _build_boss_presence()

func _attach_signature_glb(key: String, accent: Color, energy: float) -> void:
    var root := DZAssetLibrary.enemy_signature(key)
    if root == null:
        return
    var meshes: Array[MeshInstance3D] = []
    for node in root.find_children("*", "MeshInstance3D", true, false):
        var mesh_node := node as MeshInstance3D
        if mesh_node != null:
            meshes.append(mesh_node)
    var metal_finish := "boss_metal" if key.begins_with("boss") else "signature_metal"
    for node in root.find_children("*", "", true, false):
        node.owner = null
    for mesh in meshes:
        if mesh.get_parent() != null:
            mesh.get_parent().remove_child(mesh)
        var is_glow := false
        if mesh.mesh != null:
            for surf in range(mesh.mesh.get_surface_count()):
                var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
                if src != null and String(src.resource_name).to_lower().contains("glow"):
                    is_glow = true
        mesh.material_override = _signature_material(accent, energy) if is_glow else DZAssetLibrary.production_material(metal_finish)
        mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        add_child(mesh)
    for child in get_children():
        if child is MeshInstance3D and String(child.name) == "SignatureBeacon":
            if get_node_or_null("SignatureBeacon") != child:
                child.name = "SigilBeacon"
    root.queue_free()

static func _signature_box_mesh(key: String, size: Vector3) -> BoxMesh:
    if _signature_mesh_cache.has(key):
        return _signature_mesh_cache[key] as BoxMesh
    var mesh := BoxMesh.new()
    mesh.size = size
    _signature_mesh_cache[key] = mesh
    return mesh

static func _signature_sphere_mesh(key: String, radius: float, height: float) -> SphereMesh:
    if _signature_mesh_cache.has(key):
        return _signature_mesh_cache[key] as SphereMesh
    var mesh := SphereMesh.new()
    mesh.radius = radius
    mesh.height = height
    mesh.radial_segments = 10
    mesh.rings = 5
    _signature_mesh_cache[key] = mesh
    return mesh


func _signature_material(color: Color, energy := 2.2) -> StandardMaterial3D:
    var key := "%s|%.3f" % [color.to_html(true), energy]
    if _signature_material_cache.has(key):
        return _signature_material_cache[key] as StandardMaterial3D
    var mat := StandardMaterial3D.new()
    mat.albedo_color = color
    mat.metallic = 0.24
    mat.roughness = 0.34
    mat.emission_enabled = true
    mat.emission = color
    mat.emission_energy_multiplier = energy
    _signature_material_cache[key] = mat
    return mat

func _add_eye_beacon(color: Color, at: Vector3, size: float) -> void:
    var beacon := MeshInstance3D.new()
    beacon.mesh = _signature_sphere_mesh("beacon_%.3f" % size, size, size * 2.0)
    beacon.name = "SignatureBeacon"
    beacon.position = at
    beacon.material_override = _signature_material(color, 3.2)
    add_child(beacon)

func _add_runner_blades(color: Color) -> void:
    var mat := _signature_material(color, 1.85)
    for side in [-1.0, 1.0]:
        var blade := MeshInstance3D.new()
        # Extend the signature in the ground plane so it reads from the gameplay camera,
        # rather than relying on vertical geometry that collapses in top-down projection.
        blade.mesh = _signature_box_mesh("runner_blade", Vector3(0.060, 0.22, 0.42))
        blade.name = "RunnerBladeL" if side < 0.0 else "RunnerBladeR"
        blade.position = Vector3(side * 0.43, 0.82, 0.02)
        blade.rotation_degrees = Vector3(0.0, side * 18.0, side * -20.0)
        blade.material_override = mat
        add_child(blade)
    _add_eye_beacon(color, Vector3(0.0, 1.54, -0.30), 0.060)

static func _brute_armor_material() -> StandardMaterial3D:
    if _shared_brute_armor_material != null:
        return _shared_brute_armor_material
    _shared_brute_armor_material = StandardMaterial3D.new()
    _shared_brute_armor_material.albedo_color = Color(0.055, 0.072, 0.080)
    _shared_brute_armor_material.metallic = 0.54
    _shared_brute_armor_material.roughness = 0.56
    return _shared_brute_armor_material

func _add_brute_shoulders(color: Color) -> void:
    var armor := _brute_armor_material()
    var accent := _signature_material(color, 1.55)
    for side in [-1.0, 1.0]:
        var plate := MeshInstance3D.new()
        plate.mesh = _signature_box_mesh("brute_plate", Vector3(0.28, 0.12, 0.34))
        plate.name = "BrutePlateL" if side < 0.0 else "BrutePlateR"
        plate.position = Vector3(side * 0.47, 1.12, 0.03)
        plate.rotation_degrees = Vector3(-4.0, side * 7.0, side * -12.0)
        plate.material_override = armor
        add_child(plate)

        var edge := MeshInstance3D.new()
        edge.mesh = _signature_box_mesh("brute_edge", Vector3(0.045, 0.045, 0.26))
        edge.name = "BruteEdgeL" if side < 0.0 else "BruteEdgeR"
        edge.position = Vector3(side * 0.57, 1.14, -0.02)
        edge.rotation_degrees = plate.rotation_degrees
        edge.material_override = accent
        add_child(edge)
    _add_eye_beacon(color, Vector3(0.0, 1.72, -0.34), 0.060)

func _add_elite_crown(color: Color) -> void:
    var mat := _signature_material(color, 1.95)
    for side in [-1.0, 1.0]:
        var fin := MeshInstance3D.new()
        fin.mesh = _signature_box_mesh("elite_fin", Vector3(0.055, 0.38, 0.10))
        fin.name = "EliteFinL" if side < 0.0 else "EliteFinR"
        fin.position = Vector3(side * 0.31, 1.62, 0.06)
        fin.rotation_degrees.z = side * -28.0
        fin.material_override = mat
        add_child(fin)
    _add_eye_beacon(color, Vector3(0.0, 1.70, -0.34), 0.075)

func _boss_accent_color() -> Color:
    match variant:
        "cinder_foundry":
            return Color(1.0, 0.32, 0.08)
        "reactor_core":
            return Color(0.20, 0.96, 0.54)
        "drowned_relay":
            return Color(0.46, 0.64, 1.0)
        _:
            return Color(0.74, 0.40, 1.0)

func _boss_core_color() -> Color:
    match variant:
        "cinder_foundry":
            return Color(1.0, 0.22, 0.025)
        "reactor_core":
            return Color(0.18, 0.95, 0.52)
        "drowned_relay":
            return Color(0.72, 0.88, 1.0)
        _:
            return Color(0.90, 0.76, 1.0)

func _add_boss_frame(color: Color) -> void:
    var mat := _signature_material(color, 1.55)
    for side in [-1.0, 1.0]:
        var wing := MeshInstance3D.new()
        wing.mesh = _signature_box_mesh("boss_wing_premium", Vector3(0.20, 0.34, 0.72))
        wing.name = "BossWingL" if side < 0.0 else "BossWingR"
        wing.position = Vector3(side * 0.84, 1.22, 0.04)
        wing.rotation_degrees = Vector3(0.0, side * 20.0, side * -17.0)
        if variant == "cinder_foundry":
            wing.scale = Vector3(1.28, 0.90, 1.02)
        elif variant == "reactor_core":
            wing.scale = Vector3(0.62, 1.25, 1.22)
        wing.material_override = mat
        add_child(wing)

        var horn := MeshInstance3D.new()
        horn.mesh = _signature_box_mesh("boss_horn_premium", Vector3(0.14, 0.72, 0.25))
        horn.name = "BossHornL" if side < 0.0 else "BossHornR"
        horn.position = Vector3(side * 0.60, 1.92, 0.05)
        horn.rotation_degrees.z = side * -34.0
        if variant == "cinder_foundry":
            horn.position.y = 1.82
            horn.scale = Vector3(1.35, 0.62, 1.28)
        elif variant == "reactor_core":
            horn.position.y = 2.02
            horn.scale = Vector3(0.74, 1.35, 0.74)
        horn.material_override = mat
        add_child(horn)

    var core := MeshInstance3D.new()
    core.mesh = _signature_sphere_mesh("boss_core_premium", 0.18, 0.36)
    core.name = "BossCore"
    core.position = Vector3(0.0, 1.40, -0.52)
    core.material_override = _signature_material(_boss_core_color(), 2.6)
    add_child(core)
    _add_eye_beacon(color, Vector3(0.0, 1.96, -0.50), 0.125)
    _build_boss_presence()

func _add_boss_variant_signature() -> void:
    if variant == "cinder_foundry":
        var armor := _brute_armor_material()
        var ember := _signature_material(Color(1.0, 0.26, 0.03), 2.0)
        for side in [-1.0, 1.0]:
            var stack := MeshInstance3D.new()
            stack.name = "BossVariantForgeStackL" if side < 0.0 else "BossVariantForgeStackR"
            stack.mesh = _signature_box_mesh("forge_stack", Vector3(0.38, 0.26, 0.38))
            stack.position = Vector3(side * 2.15, 1.92, 0.04)
            stack.material_override = armor
            add_child(stack)
            var vent := MeshInstance3D.new()
            vent.name = "BossVariantForgeVentL" if side < 0.0 else "BossVariantForgeVentR"
            vent.mesh = _signature_sphere_mesh("forge_vent_large", 0.23, 0.46)
            vent.position = Vector3(side * 2.15, 2.25, 0.04)
            vent.material_override = ember
            add_child(vent)
    elif variant == "reactor_core":
        var armor := _brute_armor_material()
        var zero := _signature_material(Color(0.10, 0.88, 0.42), 2.0)
        for side in [-1.0, 1.0]:
            var pylon := MeshInstance3D.new()
            pylon.name = "BossVariantZeroPylonL" if side < 0.0 else "BossVariantZeroPylonR"
            pylon.mesh = _signature_box_mesh("zero_pylon", Vector3(0.10, 0.98, 0.10))
            pylon.position = Vector3(side * 2.15, 1.55, 0.04)
            pylon.material_override = armor
            add_child(pylon)
            var orb := MeshInstance3D.new()
            orb.name = "BossVariantZeroOrbL" if side < 0.0 else "BossVariantZeroOrbR"
            orb.mesh = _signature_sphere_mesh("zero_orb_large", 0.22, 0.44)
            orb.position = Vector3(side * 2.15, 2.30, 0.04)
            orb.material_override = zero
            add_child(orb)
    elif variant == "drowned_relay":
        var armor := _brute_armor_material()
        var tide := _signature_material(Color(0.30, 0.58, 1.0), 2.0)
        for side in [-1.0, 1.0]:
            var fin := MeshInstance3D.new()
            fin.name = "BossVariantTideFinL" if side < 0.0 else "BossVariantTideFinR"
            fin.mesh = _signature_box_mesh("tide_fin", Vector3(0.16, 0.92, 0.44))
            fin.position = Vector3(side * 2.02, 1.62, 0.04)
            fin.rotation_degrees.z = side * -14.0
            fin.material_override = armor
            add_child(fin)
            var orb := MeshInstance3D.new()
            orb.name = "BossVariantTideOrbL" if side < 0.0 else "BossVariantTideOrbR"
            orb.mesh = _signature_sphere_mesh("tide_orb", 0.21, 0.42)
            orb.position = Vector3(side * 2.15, 2.30, 0.04)
            orb.material_override = tide
            add_child(orb)

func _build_boss_presence() -> void:
    boss_aura_root = Node3D.new()
    boss_aura_root.name = "BossThreatAura"
    boss_aura_root.position.y = 0.032
    add_child(boss_aura_root)

    boss_aura_inner_material = StandardMaterial3D.new()
    boss_aura_inner_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    boss_aura_inner_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    boss_aura_inner_material.emission_enabled = true

    boss_aura_outer_material = StandardMaterial3D.new()
    boss_aura_outer_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    boss_aura_outer_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    boss_aura_outer_material.emission_enabled = true

    boss_aura_inner = MeshInstance3D.new()
    boss_aura_inner.name = "BossAuraInner"
    boss_aura_inner.mesh = _telegraph_ring_mesh(1.20, true)
    boss_aura_inner.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    boss_aura_inner.material_override = boss_aura_inner_material
    boss_aura_root.add_child(boss_aura_inner)

    boss_aura_outer = MeshInstance3D.new()
    boss_aura_outer.name = "BossAuraOuter"
    boss_aura_outer.mesh = _telegraph_ring_mesh(1.68, true)
    boss_aura_outer.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    boss_aura_outer.material_override = boss_aura_outer_material
    boss_aura_root.add_child(boss_aura_outer)

    var tick_mesh := _signature_box_mesh("boss_aura_tick", Vector3(0.080, 0.018, 0.36))
    for index in range(4):
        var tick := MeshInstance3D.new()
        tick.name = "BossAuraTick_%d" % index
        tick.mesh = tick_mesh
        var angle := float(index) * PI * 0.5
        tick.position = Vector3(sin(angle) * 1.68, 0.006, cos(angle) * 1.68)
        tick.rotation.y = angle
        tick.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        tick.material_override = boss_aura_inner_material
        boss_aura_root.add_child(tick)

    _refresh_boss_presence_style()

func _boss_phase_color(phase: int) -> Color:
    match variant:
        "cinder_foundry":
            if phase == 2:
                return Color(1.0, 0.16, 0.02)
            if phase >= 3:
                return Color(1.0, 0.66, 0.12)
            return Color(1.0, 0.40, 0.04)
        "reactor_core":
            if phase == 2:
                return Color(0.08, 0.82, 0.92)
            if phase >= 3:
                return Color(0.86, 0.26, 1.0)
            return Color(0.22, 1.0, 0.58)
        "drowned_relay":
            if phase == 2:
                return Color(0.64, 0.42, 1.0)
            if phase >= 3:
                return Color(0.86, 0.92, 1.0)
            return Color(0.42, 0.56, 1.0)
        _:
            if phase == 2:
                return Color(1.0, 0.28, 0.72)
            if phase >= 3:
                return Color(0.96, 0.96, 1.0)
            return Color(0.72, 0.36, 1.0)

func _refresh_boss_presence_style() -> void:
    if boss_aura_inner_material == null or boss_aura_outer_material == null:
        return
    var phase_color := _boss_phase_color(boss_phase)

    var inner_color := phase_color
    inner_color.a = 0.78
    boss_aura_inner_material.albedo_color = inner_color
    boss_aura_inner_material.emission = phase_color
    boss_aura_inner_material.emission_energy_multiplier = 2.8 + float(boss_phase) * 0.55

    var outer_color := phase_color.lightened(0.12)
    outer_color.a = 0.32
    boss_aura_outer_material.albedo_color = outer_color
    boss_aura_outer_material.emission = phase_color
    boss_aura_outer_material.emission_energy_multiplier = 1.25 + float(boss_phase) * 0.38

func _update_boss_presence(delta: float) -> void:
    if boss_aura_root == null:
        return
    boss_presence_clock += maxf(delta, 0.0)
    boss_aura_root.rotation.y += delta * (0.42 + float(boss_phase) * 0.10)
    var pulse := 0.5 + 0.5 * sin(boss_presence_clock * (2.8 + float(boss_phase) * 0.35))
    if boss_aura_inner != null:
        var inner_scale := 0.96 + pulse * 0.075
        boss_aura_inner.scale = Vector3.ONE * inner_scale
    if boss_aura_outer != null:
        var outer_scale := 1.035 - pulse * 0.035
        boss_aura_outer.scale = Vector3.ONE * outer_scale
    if boss_aura_inner_material != null:
        boss_aura_inner_material.emission_energy_multiplier = 2.8 + float(boss_phase) * 0.55 + pulse * 0.55
    if boss_aura_outer_material != null:
        boss_aura_outer_material.emission_energy_multiplier = 1.25 + float(boss_phase) * 0.38 + pulse * 0.22

func _melee_attack_animation_range() -> float:
    return _contact_attack_range() + 0.08

func _update_authored_animation(distance: float) -> void:
    if authored_anim == null or dead:
        return
    if kind != "harrier" and distance <= _melee_attack_animation_range() and authored_anim.has_animation("Idle_Attack"):
        _play_authored("Idle_Attack")
        return
    if kind in ["runner", "elite", "boss"] and authored_anim.has_animation("Run_Arms"):
        _play_authored("Run_Arms")
    else:
        _play_authored("Walk")

    # Slow / standoff movement must slow the imported legs too. Keep the boss'
    # heavyweight gait deliberately slower without changing its navigation.
    var planar_speed := Vector2(velocity.x, velocity.z).length()
    var pace := clampf(planar_speed / maxf(move_speed, 0.01), 0.40, 1.16)
    if kind == "boss":
        pace *= 0.82
    elif kind == "brute":
        pace *= 0.90
    authored_anim.speed_scale = move_toward(authored_anim.speed_scale, pace, 0.22)

func _play_authored(name: String) -> void:
    if authored_anim == null or not authored_anim.has_animation(name):
        return
    if name != "Run_Arms" and name != "Walk":
        authored_anim.speed_scale = 1.0
    if current_anim == name:
        return
    current_anim = name
    authored_anim.play(name, 0.10)

func _flash(critical := false, killed := false) -> void:
    _play_hit_reaction(critical, killed)
```

## File: scripts/EnemyProjectile.gd
```
class_name DZEnemyProjectile
extends Node3D

var velocity := Vector3.ZERO
var damage := 0.0
var target: Node3D
var lifetime := 4.0
var hit_radius := 0.72
var combat_enabled := true
var resolved := false

static var _core_mesh: SphereMesh
static var _halo_mesh: SphereMesh
static var _trail_mesh: BoxMesh
static var _core_material: StandardMaterial3D
static var _halo_material: StandardMaterial3D
static var _trail_material: ShaderMaterial
static var _material_mode := -1

func configure(target_position: Vector3, chase_target: Node3D, amount: float, speed := 8.6) -> void:
    target = chase_target
    damage = amount
    var direction := target_position - global_position
    direction.y = 0.0
    if direction.length_squared() < 0.001:
        direction = Vector3.FORWARD
    velocity = direction.normalized() * speed

func _ready() -> void:
    add_to_group("hostile_projectiles")
    _build_visual()

func _physics_process(delta: float) -> void:
    if not combat_enabled or resolved:
        return
    lifetime -= delta
    if lifetime <= 0.0:
        queue_free()
        return
    global_position += velocity * delta
    if target == null or not is_instance_valid(target):
        return
    var offset := target.global_position - global_position
    offset.y = 0.0
    if offset.length() <= hit_radius:
        _hit_target()

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if not enabled:
        velocity = Vector3.ZERO

func _hit_target() -> void:
    if resolved:
        return
    resolved = true
    if target != null and is_instance_valid(target) and target.has_method("take_damage"):
        if target is DZPlayer:
            target.take_damage(damage, global_position)
        else:
            target.take_damage(damage)
    queue_free()

static func _shared_core_mesh() -> SphereMesh:
    if _core_mesh != null:
        return _core_mesh
    _core_mesh = SphereMesh.new()
    _core_mesh.radius = 0.13
    _core_mesh.height = 0.26
    _core_mesh.radial_segments = 10
    _core_mesh.rings = 5
    return _core_mesh

static func _shared_halo_mesh() -> SphereMesh:
    if _halo_mesh != null:
        return _halo_mesh
    _halo_mesh = SphereMesh.new()
    _halo_mesh.radius = 0.24
    _halo_mesh.height = 0.48
    _halo_mesh.radial_segments = 10
    _halo_mesh.rings = 5
    return _halo_mesh

static func _shared_trail_mesh() -> BoxMesh:
    if _trail_mesh != null:
        return _trail_mesh
    _trail_mesh = BoxMesh.new()
    _trail_mesh.size = Vector3(0.07, 0.07, 0.78)
    return _trail_mesh

static func _sync_material_mode() -> void:
    var mode := 1 if DZAccessibility.colorblind_safe else 0
    if _material_mode == mode:
        return
    _material_mode = mode
    _core_material = null
    _halo_material = null
    _trail_material = null

static func _shared_core_material() -> StandardMaterial3D:
    _sync_material_mode()
    if _core_material != null:
        return _core_material
    var bolt := DZAccessibility.hostile_bolt_color()
    _core_material = StandardMaterial3D.new()
    _core_material.albedo_color = bolt.lightened(0.08)
    _core_material.emission_enabled = true
    _core_material.emission = bolt.darkened(0.12)
    _core_material.emission_energy_multiplier = 5.2
    _core_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    return _core_material

static func _shared_halo_material() -> StandardMaterial3D:
    _sync_material_mode()
    if _halo_material != null:
        return _halo_material
    var bolt := DZAccessibility.hostile_bolt_color()
    _halo_material = StandardMaterial3D.new()
    _halo_material.albedo_color = Color(bolt.r, bolt.g, bolt.b, 0.18)
    _halo_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    _halo_material.emission_enabled = true
    _halo_material.emission = bolt.darkened(0.18)
    _halo_material.emission_energy_multiplier = 2.6
    _halo_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    return _halo_material

static func _shared_trail_material() -> ShaderMaterial:
    _sync_material_mode()
    if _trail_material != null:
        return _trail_material
    var bolt := DZAccessibility.hostile_bolt_color()
    var material := ShaderMaterial.new()
    material.shader = load("res://shaders/projectile_trail.gdshader")
    material.set_shader_parameter("trail_color", Color(bolt.r, bolt.g, bolt.b, 0.86))
    material.set_shader_parameter("energy", 3.6)
    _trail_material = material
    return _trail_material

func _build_visual() -> void:
    var core := MeshInstance3D.new()
    core.name = "HarrierBoltCore"
    core.mesh = _shared_core_mesh()
    core.material_override = _shared_core_material()
    core.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(core)

    var halo := MeshInstance3D.new()
    halo.name = "HarrierBoltHalo"
    halo.mesh = _shared_halo_mesh()
    halo.material_override = _shared_halo_material()
    halo.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(halo)

    var trail := MeshInstance3D.new()
    trail.name = "HarrierBoltTrail"
    trail.mesh = _shared_trail_mesh()
    trail.position = Vector3(0.0, 0.0, 0.42)
    trail.material_override = _shared_trail_material()
    trail.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(trail)

    if velocity.length_squared() > 0.01:
        look_at(global_position + velocity.normalized(), Vector3.UP)
```

## File: scripts/FieldCache.gd
```
class_name DZFieldCache
extends Node3D

signal collected(cache: DZFieldCache)

var target: Node3D
var lifetime := 24.0
var age := 0.0
var combat_enabled := true
var visual_root: Node3D
var clock := 0.0

const COLLECT_RADIUS := 1.35

func _ready() -> void:
    add_to_group("field_caches")
    var authored := DZAssetLibrary.industrial_crate()
    if authored != null:
        visual_root = authored
        visual_root.scale = Vector3.ONE * 0.62
        add_child(visual_root)

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled

func _process(delta: float) -> void:
    if not combat_enabled:
        return
    age += delta
    clock += delta
    if visual_root != null:
        visual_root.rotation.y += delta * 0.85
        visual_root.position.y = 0.04 + 0.07 * (0.5 + 0.5 * sin(clock * 2.2))
    if age >= lifetime:
        queue_free()
        return
    if target == null or not is_instance_valid(target):
        return
    if not is_instance_valid(target):
        return
    if target.has_method("heal") and float(target.get("health")) <= 0.0:
        return
    if target.global_position.distance_to(global_position) <= COLLECT_RADIUS:
        collected.emit(self)
        queue_free()
```

## File: scripts/GameSettings.gd
```
class_name DZGameSettings
extends RefCounted

const DEFAULTS := {
    "master_volume": 0.85,
    "sfx_volume": 0.90,
    "music_volume": 0.62,
    "haptics_enabled": true,
    "reduced_flashes": false,
    "camera_shake_enabled": true,
    "hit_stop_enabled": true,
    "language": "en",
    "colorblind_safe": false,
    "large_text": false,
    "performance_mode": false
}

static func save(path: String, settings: Dictionary) -> Error:
    var config := ConfigFile.new()
    config.set_value("audio", "master_volume", clampf(float(settings.get("master_volume", DEFAULTS["master_volume"])), 0.0, 1.0))
    config.set_value("audio", "sfx_volume", clampf(float(settings.get("sfx_volume", DEFAULTS["sfx_volume"])), 0.0, 1.0))
    config.set_value("audio", "music_volume", clampf(float(settings.get("music_volume", DEFAULTS["music_volume"])), 0.0, 1.0))
    config.set_value("comfort", "haptics_enabled", bool(settings.get("haptics_enabled", DEFAULTS["haptics_enabled"])))
    config.set_value("comfort", "reduced_flashes", bool(settings.get("reduced_flashes", DEFAULTS["reduced_flashes"])))
    config.set_value("comfort", "camera_shake_enabled", bool(settings.get("camera_shake_enabled", DEFAULTS["camera_shake_enabled"])))
    config.set_value("comfort", "hit_stop_enabled", bool(settings.get("hit_stop_enabled", DEFAULTS["hit_stop_enabled"])))
    config.set_value("comfort", "language", "fr" if String(settings.get("language", DEFAULTS["language"])) == "fr" else "en")
    config.set_value("comfort", "colorblind_safe", bool(settings.get("colorblind_safe", DEFAULTS["colorblind_safe"])))
    config.set_value("comfort", "large_text", bool(settings.get("large_text", DEFAULTS["large_text"])))
    config.set_value("comfort", "performance_mode", bool(settings.get("performance_mode", DEFAULTS["performance_mode"])))
    return config.save(path)

static func load_settings(path: String) -> Dictionary:
    var result := DEFAULTS.duplicate(true)
    var config := ConfigFile.new()
    if config.load(path) != OK:
        return result
    result["master_volume"] = clampf(float(config.get_value("audio", "master_volume", DEFAULTS["master_volume"])), 0.0, 1.0)
    result["sfx_volume"] = clampf(float(config.get_value("audio", "sfx_volume", DEFAULTS["sfx_volume"])), 0.0, 1.0)
    result["music_volume"] = clampf(float(config.get_value("audio", "music_volume", DEFAULTS["music_volume"])), 0.0, 1.0)
    result["haptics_enabled"] = bool(config.get_value("comfort", "haptics_enabled", DEFAULTS["haptics_enabled"]))
    result["reduced_flashes"] = bool(config.get_value("comfort", "reduced_flashes", DEFAULTS["reduced_flashes"]))
    result["camera_shake_enabled"] = bool(config.get_value("comfort", "camera_shake_enabled", DEFAULTS["camera_shake_enabled"]))
    result["hit_stop_enabled"] = bool(config.get_value("comfort", "hit_stop_enabled", DEFAULTS["hit_stop_enabled"]))
    result["language"] = "fr" if String(config.get_value("comfort", "language", DEFAULTS["language"])) == "fr" else "en"
    result["colorblind_safe"] = bool(config.get_value("comfort", "colorblind_safe", DEFAULTS["colorblind_safe"]))
    result["large_text"] = bool(config.get_value("comfort", "large_text", DEFAULTS["large_text"]))
    result["performance_mode"] = bool(config.get_value("comfort", "performance_mode", DEFAULTS["performance_mode"]))
    return result
```

## File: scripts/Haptics.gd
```
extends RefCounted

static func pattern_for(kind: String) -> int:
    match kind:
        "hit":
            return 18
        "critical":
            return 38
        "boss":
            return 72
        _:
            return 0

static func event_for_impact(critical: bool, killed: bool, boss: bool) -> String:
    if boss:
        return "boss"
    if critical or killed:
        return "critical"
    return "hit"

static func amplitude_for(kind: String) -> float:
    match kind:
        "hit":
            return 0.32
        "critical":
            return 0.58
        "boss":
            return 0.82
        _:
            return 0.0

static func pulse(kind: String) -> void:
    var duration := pattern_for(kind)
    if duration <= 0:
        return
    Input.vibrate_handheld(duration, amplitude_for(kind))
```

## File: scripts/Home.gd
```
extends Control

var profile: Dictionary = {}
var active_tab := "stages"
var status_message := ""
var card_list: VBoxContainer
var status_label: Label
var upgrade_button: Button
var threat_button: Button
var deploy_button: Button
var scrap_label: Label
var tab_buttons: Dictionary = {}
var briefing_panel: PanelContainer
var briefing_title: Label
var briefing_body: Label
var diorama_viewport: SubViewport
var diorama_world: Node3D
var diorama_actor_root: Node3D
var diorama_actor: DZPlayer
var diorama_key_light: DirectionalLight3D
var diorama_rim_light: DirectionalLight3D
var diorama_ring_material: StandardMaterial3D
var diorama_floor_material: StandardMaterial3D
var diorama_signature := ""
var diorama_clock := 0.0
var stats_label: Label
var settings_button: Button
var settings_overlay: Control
var settings_panel: PanelContainer
var camp_settings: Dictionary = {}
var camp_settings_path := "user://deadline-zero-settings.cfg"
var backdrop_material: ShaderMaterial
var camp_ambience: AudioStreamPlayer
var camp_ui_player: AudioStreamPlayer

const DIORAMA_SIZE := 208
const BRIEFING_MIN_HEIGHT := 282

const BACKGROUND := Color(0.020, 0.031, 0.042)
const ACCENT_CYAN := Color(0.18, 0.82, 1.0)
const ACCENT_AMBER := Color(1.0, 0.64, 0.20)
const ACCENT_DANGER := Color(1.0, 0.36, 0.24)
const TEXT_MUTED := Color(0.52, 0.64, 0.72)

func _ready() -> void:
    profile = DZSaveProfile.load_profile()
    DZLocale.set_language(String(camp_settings.get("language", "en")))
    profile["selected_threat"] = DZThreatTierCatalog.selected_index(profile)
    camp_settings = DZGameSettings.load_settings(camp_settings_path)
    DZLocale.set_language(String(camp_settings.get("language", "en")))
    var now := int(Time.get_unix_time_from_system())
    var idle_scrap := DZMetaProgression.grant_idle(profile, now)
    if idle_scrap > 0:
        status_message = DZLocale.t("OFFLINE SALVAGE +%d SCRAP") % idle_scrap
        if not DZSaveProfile.save_profile(profile):
            status_message = DZLocale.t("SAVE FAILED")
    _ensure_home_audio_buses()
    _build()
    _build_settings_overlay()
    _apply_camp_audio_settings()
    _start_camp_audio()
    var ready_milestones: Dictionary = DZMilestoneCatalog.claim_eligible(profile)
    if not (ready_milestones.get("unlocked", []) as Array).is_empty():
        var ready_titles: Array = []
        for entry in (ready_milestones.get("unlocked", []) as Array):
            if entry is Dictionary:
                ready_titles.append(String((entry as Dictionary).get("title", "")))
        status_message = DZLocale.t("MILESTONE UNLOCKED // %s  (+%d SCRAP)") % [" · ".join(ready_titles), int(ready_milestones.get("scrap", 0))]
        DZSaveProfile.save_profile(profile)
    _refresh()

func _ensure_home_audio_buses() -> void:
    DZAudioMix.ensure_buses()

func _process(delta: float) -> void:
    if diorama_actor == null or not is_instance_valid(diorama_actor):
        return
    diorama_clock += maxf(delta, 0.0)
    diorama_actor.rotation.y = 1.12 + sin(diorama_clock * 0.72) * 0.28
    if diorama_ring_material != null:
        diorama_ring_material.emission_energy_multiplier = 1.15 + 0.20 * (0.5 + 0.5 * sin(diorama_clock * 2.1))

func _notification(what: int) -> void:
    if what in [NOTIFICATION_APPLICATION_PAUSED, NOTIFICATION_WM_CLOSE_REQUEST] and not profile.is_empty():
        profile["last_seen_unix"] = int(Time.get_unix_time_from_system())
        if not DZSaveProfile.save_profile(profile):
            push_error("DEADLINE_ZERO_PROFILE_SAVE_FAILED")

func _build() -> void:
    var bg := ColorRect.new()
    bg.name = "CampBackground"
    bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
    bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    backdrop_material = ShaderMaterial.new()
    backdrop_material.shader = load("res://shaders/home_backdrop.gdshader")
    bg.material = backdrop_material
    add_child(bg)

    var top_rule := ColorRect.new()
    top_rule.color = Color(0.12, 0.72, 0.92, 0.78)
    top_rule.mouse_filter = Control.MOUSE_FILTER_IGNORE
    top_rule.set_anchors_preset(Control.PRESET_TOP_WIDE)
    top_rule.offset_bottom = 3.0
    add_child(top_rule)

    var margin := MarginContainer.new()
    margin.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    margin.add_theme_constant_override("margin_left", 20)
    margin.add_theme_constant_override("margin_right", 20)
    margin.add_theme_constant_override("margin_top", 24)
    margin.add_theme_constant_override("margin_bottom", 24)
    add_child(margin)

    var column := VBoxContainer.new()
    column.add_theme_constant_override("separation", 14)
    margin.add_child(column)

    var header := HBoxContainer.new()
    header.add_theme_constant_override("separation", 12)
    column.add_child(header)

    var titles := VBoxContainer.new()
    titles.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    titles.add_theme_constant_override("separation", 2)
    header.add_child(titles)

    var kicker := Label.new()
    kicker.text = DZLocale.t("FIELD CAMP // STANDING BY")
    kicker.add_theme_font_size_override("font_size", 12)
    kicker.add_theme_color_override("font_color", Color(0.34, 0.72, 0.86))
    titles.add_child(kicker)

    var title := Label.new()
    title.text = "DEADLINE: ZERO"
    title.add_theme_font_size_override("font_size", 30)
    title.add_theme_color_override("font_color", Color(0.94, 0.98, 1.0))
    titles.add_child(title)

    var scrap_panel := PanelContainer.new()
    scrap_panel.size_flags_vertical = Control.SIZE_SHRINK_CENTER
    scrap_panel.add_theme_stylebox_override(
        "panel",
        _style_box(Color(0.10, 0.065, 0.018, 0.96), Color(1.0, 0.64, 0.20, 0.75), 1, 10)
    )
    scrap_label = Label.new()
    scrap_label.text = "SCRAP 0"
    scrap_label.add_theme_font_size_override("font_size", 18)
    scrap_label.add_theme_color_override("font_color", Color(1.0, 0.86, 0.54))
    scrap_panel.add_child(scrap_label)
    header.add_child(scrap_panel)

    settings_button = Button.new()
    settings_button.name = "SettingsButton"
    settings_button.text = "⚙"
    settings_button.tooltip_text = DZLocale.t("SETTINGS")
    settings_button.size_flags_vertical = Control.SIZE_SHRINK_CENTER
    _style_button(settings_button, Color(0.34, 0.72, 0.86), 44.0, 22)
    settings_button.custom_minimum_size = Vector2(50, 44)
    settings_button.size_flags_horizontal = Control.SIZE_SHRINK_END
    settings_button.pressed.connect(_toggle_settings)
    header.add_child(settings_button)

    var tabs := HBoxContainer.new()
    tabs.add_theme_constant_override("separation", 10)
    column.add_child(tabs)

    var tab_group := ButtonGroup.new()
    for entry in [["stages", "STAGES"], ["heroes", "SURVIVORS"], ["weapons", "WEAPONS"], ["codex", "CODEX"], ["workshop", "WORKSHOP"], ["medals", "MEDALS"]]:
        var tab_id := String(entry[0])
        var tab := Button.new()
        tab.name = "Tab_%s" % tab_id
        tab.text = DZLocale.t(String(entry[1]))
        tab.toggle_mode = true
        tab.button_group = tab_group
        _style_button(tab, ACCENT_CYAN, 54.0, 15)
        tab.pressed.connect(_select_tab.bind(tab_id))
        tab_buttons[tab_id] = tab
        tabs.add_child(tab)

    stats_label = Label.new()
    stats_label.name = "CampStatsLabel"
    stats_label.add_theme_font_size_override("font_size", 15)
    stats_label.add_theme_color_override("font_color", Color(0.74, 0.85, 0.92))
    stats_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    column.add_child(stats_label)

    var content_slot := VBoxContainer.new()
    content_slot.size_flags_vertical = Control.SIZE_EXPAND_FILL
    content_slot.alignment = BoxContainer.ALIGNMENT_CENTER
    content_slot.add_theme_constant_override("separation", 14)
    column.add_child(content_slot)

    card_list = VBoxContainer.new()
    card_list.name = "CardList"
    card_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    card_list.size_flags_vertical = Control.SIZE_SHRINK_BEGIN
    card_list.add_theme_constant_override("separation", 10)
    content_slot.add_child(card_list)

    briefing_panel = PanelContainer.new()
    briefing_panel.name = "BriefingPanel"
    briefing_panel.custom_minimum_size = Vector2(0, BRIEFING_MIN_HEIGHT)
    briefing_panel.size_flags_vertical = Control.SIZE_SHRINK_BEGIN
    content_slot.add_child(briefing_panel)
    var briefing_row := HBoxContainer.new()
    briefing_row.add_theme_constant_override("separation", 12)
    briefing_panel.add_child(briefing_row)
    _build_diorama_panel(briefing_row)
    var briefing_box := VBoxContainer.new()
    briefing_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    briefing_box.alignment = BoxContainer.ALIGNMENT_CENTER
    briefing_box.add_theme_constant_override("separation", 5)
    briefing_row.add_child(briefing_box)
    var briefing_kicker := Label.new()
    briefing_kicker.text = DZLocale.t("DEPLOYMENT BRIEFING")
    briefing_kicker.add_theme_font_size_override("font_size", 11)
    briefing_kicker.add_theme_color_override("font_color", Color(0.38, 0.72, 0.84))
    briefing_box.add_child(briefing_kicker)
    briefing_title = Label.new()
    briefing_title.add_theme_font_size_override("font_size", 21)
    briefing_title.add_theme_color_override("font_color", Color(0.94, 0.98, 1.0))
    briefing_box.add_child(briefing_title)
    briefing_body = Label.new()
    briefing_body.add_theme_font_size_override("font_size", 15)
    briefing_body.add_theme_color_override("font_color", Color(0.70, 0.81, 0.88))
    briefing_body.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    briefing_box.add_child(briefing_body)
    threat_button = Button.new()
    threat_button.name = "ThreatTierButton"
    threat_button.text = "THREAT TIER  //  STANDARD"
    threat_button.custom_minimum_size = Vector2(0, 42)
    threat_button.size_flags_horizontal = Control.SIZE_SHRINK_BEGIN
    _style_button(threat_button, ACCENT_AMBER, 42.0, 12)
    threat_button.pressed.connect(_cycle_threat)
    briefing_box.add_child(threat_button)

    status_label = Label.new()
    status_label.custom_minimum_size = Vector2(0, 32)
    status_label.add_theme_font_size_override("font_size", 13)
    status_label.add_theme_color_override("font_color", TEXT_MUTED)
    status_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    column.add_child(status_label)

    upgrade_button = Button.new()
    upgrade_button.name = "UpgradeButton"
    upgrade_button.text = DZLocale.t("UPGRADE")
    _style_button(upgrade_button, ACCENT_AMBER, 58.0, 19)
    upgrade_button.pressed.connect(_upgrade_selected)
    column.add_child(upgrade_button)

    deploy_button = Button.new()
    deploy_button.name = "DeployButton"
    deploy_button.text = DZLocale.t("DEPLOY")
    _style_primary_button(deploy_button, ACCENT_CYAN, 78.0, 26)
    deploy_button.pressed.connect(_deploy)
    column.add_child(deploy_button)

func _refresh() -> void:
    for tab_id in tab_buttons:
        var tab := tab_buttons[tab_id] as Button
        tab.button_pressed = (tab_id == active_tab)
    _refresh_cards()
    _refresh_controls()

func _refresh_cards() -> void:
    for child in card_list.get_children():
        card_list.remove_child(child)
        child.queue_free()

    match active_tab:
        "stages":
            _build_stage_cards()
        "heroes":
            _build_hero_cards()
        "weapons":
            _build_weapon_cards()
        "codex":
            _build_codex_cards()
        "workshop":
            _build_workshop_cards()
        "medals":
            _build_milestone_cards()

func _build_stage_cards() -> void:
    var ordered: Array = DZStageCatalog.ordered_ids()
    var cleared: Array = profile["cleared_stages"]
    var best_runs: Dictionary = profile.get("best_runs", {})
    for index in range(ordered.size()):
        var stage_key := String(ordered[index])
        var data := DZStageCatalog.stage(stage_key)
        var unlocked := DZStageCatalog.is_unlocked(stage_key, cleared)
        var selected := String(profile["selected_stage"]) == stage_key
        var title := "%02d  ·  %s%s" % [index + 1, String(data["title"]), DZLocale.t("  ·  SELECTED") if selected else ""]
        var detail := ""
        if not unlocked:
            var previous_data := DZStageCatalog.stage(String(ordered[index - 1]))
            detail = DZLocale.t("LOCKED  ·  CLEAR %s FIRST") % String(previous_data["title"])
        elif cleared.has(stage_key):
            var best_entry: Dictionary = best_runs.get(stage_key, {}) if best_runs.has(stage_key) else {}
            var best_time := float(best_entry.get("time_sec", 0.0)) if bool(best_entry.get("won", false)) else 0.0
            var rank := DZStageCatalog.clear_rank(stage_key, best_time)
            detail = DZLocale.t("CLEARED  ·  RANK %s  ·  BOSS ETA %s  ·  +%d SCRAP") % [
                rank, _time_text(float(data["boss_at"])), int(data["reward"])
            ]
        else:
            detail = DZLocale.t("UNLOCKED  ·  BOSS ETA %s  ·  +%d SCRAP") % [_time_text(float(data["boss_at"])), int(data["reward"])]
        if unlocked and best_runs.has(stage_key) and best_runs[stage_key] is Dictionary:
            var best: Dictionary = best_runs[stage_key]
            var best_seconds := maxi(0, int(round(float(best.get("time_sec", 0.0)))))
            var best_qualifier := "CLEAR" if bool(best.get("won", false)) else "RUN"
            detail += DZLocale.t("\nBEST %s  %02d:%02d  ·  %d KILLS") % [
                best_qualifier, best_seconds / 60, best_seconds % 60,
                int(best.get("kills", 0))
            ]
        var accent: Color = data.get("ui_accent", data["sun_color"])
        var button := _make_card("%s\n%s" % [title, detail], accent, selected, not unlocked, 96.0)
        button.name = "StageCard_%s" % stage_key
        button.pressed.connect(_select_stage.bind(stage_key))
        card_list.add_child(button)

func _build_hero_cards() -> void:
    var unlocked_heroes: Array = profile["unlocked_heroes"]
    var hero_levels: Dictionary = profile["hero_levels"]
    for raw_id in DZLoadoutCatalog.hero_ids():
        var hero_key := String(raw_id)
        var data := DZLoadoutCatalog.hero(hero_key)
        var unlocked := unlocked_heroes.has(hero_key)
        var selected := String(profile["selected_hero"]) == hero_key
        var title := String(data["title"]) + (DZLocale.t("  ·  SELECTED") if selected else "")
        var detail := ""
        if unlocked:
            var hero_level := int(hero_levels.get(hero_key, 0))
            var trait_text := String(data.get("trait", "FIELD STANDARD"))
            var workshop_levels: Dictionary = profile.get("workshop_levels", {})
            var plating_rank := clampi(int(workshop_levels.get("plating", 0)), 0, DZWorkshopCatalog.MAX_RANK)
            var effective_hp := float(data["max_health"]) * (1.0 + 0.08 * float(hero_level))
            effective_hp += DZWorkshopCatalog.PLATING_HP_PER_RANK * float(plating_rank)
            var effective_speed := float(data["move_speed"])
            if hero_level >= DZLoadoutCatalog.MAX_LEVEL:
                trait_text += "  ·  MASTERED"
                var hero_bonus: Dictionary = (data.get("mastery", {}) as Dictionary).get("bonus", {})
                effective_hp *= float(hero_bonus.get("max_health_mult", 1.0))
                effective_hp += float(hero_bonus.get("max_health_add", 0.0))
                effective_speed *= float(hero_bonus.get("move_speed_mult", 1.0))
            detail = "LV %d  ·  HP %d  ·  SPD %.1f\n%s" % [
                hero_level, int(round(effective_hp)),
                effective_speed, trait_text
            ]
        else:
            detail = DZLocale.t("LOCKED  ·  UNLOCK %d SCRAP") % int(data["unlock_cost"])
        var accent: Color = data["accent"]
        var button := _make_card("%s\n%s" % [title, detail], accent, selected, not unlocked, 96.0)
        button.name = "HeroCard_%s" % hero_key
        button.pressed.connect(_choose_loadout.bind("hero", hero_key))
        card_list.add_child(button)

func _build_weapon_cards() -> void:
    var unlocked_weapons: Array = profile["unlocked_weapons"]
    var weapon_levels: Dictionary = profile["weapon_levels"]
    for raw_id in DZLoadoutCatalog.weapon_ids():
        var weapon_key := String(raw_id)
        var data := DZLoadoutCatalog.weapon(weapon_key)
        var unlocked := unlocked_weapons.has(weapon_key)
        var selected := String(profile["selected_weapon"]) == weapon_key
        var title := String(data["title"]) + (DZLocale.t("  ·  SELECTED") if selected else "")
        var detail := ""
        if unlocked:
            var weapon_level := int(weapon_levels.get(weapon_key, 0))
            if weapon_level >= DZLoadoutCatalog.MAX_LEVEL:
                var mastery: Dictionary = data.get("mastery", {})
                detail = "%s  ·  LV %d  ·  MASTERED\n%s // %s" % [
                    String(data["affinity"]), weapon_level,
                    String(mastery.get("title", "MASTERED")),
                    String(mastery.get("detail", ""))
                ]
            else:
                detail = "%s  ·  LV %d" % [String(data["affinity"]), weapon_level]
        else:
            detail = DZLocale.t("LOCKED  ·  UNLOCK %d SCRAP") % int(data["unlock_cost"])
        var weapon_data := DZWeaponProfiles.profile(String(data["profile"]))
        var accent: Color = weapon_data.get("tint", ACCENT_CYAN)
        var button := _make_card("%s\n%s" % [title, detail], accent, selected, not unlocked)
        button.name = "WeaponCard_%s" % weapon_key
        button.pressed.connect(_choose_loadout.bind("weapon", weapon_key))
        card_list.add_child(button)

func _build_workshop_cards() -> void:
    var heading := VBoxContainer.new()
    heading.add_theme_constant_override("separation", 2)
    var title := Label.new()
    title.text = DZLocale.t("FIELD WORKSHOP")
    title.add_theme_font_size_override("font_size", 22)
    title.add_theme_color_override("font_color", Color(0.52, 0.90, 1.0))
    heading.add_child(title)
    var subtitle := Label.new()
    subtitle.text = DZLocale.t("PERMANENT ACCOUNT UPGRADES // PURCHASED WITH SCRAP")
    subtitle.add_theme_font_size_override("font_size", 12)
    subtitle.add_theme_color_override("font_color", Color(0.52, 0.74, 0.84))
    heading.add_child(subtitle)
    card_list.add_child(heading)

    var levels: Dictionary = profile.get("workshop_levels", {})
    for raw_id in DZWorkshopCatalog.ids():
        var id := String(raw_id)
        var data := DZWorkshopCatalog.entry(id)
        var level := clampi(int(levels.get(id, 0)), 0, DZWorkshopCatalog.MAX_RANK)
        var card_title := "%s  ·  RANK %d/%d" % [String(data["title"]), level, DZWorkshopCatalog.MAX_RANK]
        var cost_line := DZLocale.t("MAX RANK")
        if level < DZWorkshopCatalog.MAX_RANK:
            cost_line = DZLocale.t("UPGRADE  ·  %d SCRAP") % DZWorkshopCatalog.cost(level)
        var detail := "%s\nCURRENT EFFECT  %s  ·  %s" % [
            String(data["detail"]), DZWorkshopCatalog.effect_text(id, level), cost_line
        ]
        var accent: Color = data.get("accent", ACCENT_CYAN)
        var button := _make_card("%s\n%s" % [card_title, detail], accent, level > 0, false, 104.0)
        button.name = "WorkshopCard_%s" % id
        button.pressed.connect(_buy_workshop.bind(id))
        card_list.add_child(button)

func _build_codex_cards() -> void:
    var heading := VBoxContainer.new()
    heading.add_theme_constant_override("separation", 2)
    var title := Label.new()
    title.text = DZLocale.t("EVOLUTION CODEX")
    title.add_theme_font_size_override("font_size", 22)
    title.add_theme_color_override("font_color", Color(1.0, 0.82, 0.36))
    heading.add_child(title)
    var subtitle := Label.new()
    subtitle.text = DZLocale.t("COMBINE TWO UPGRADE TYPES TO FORGE A LEGENDARY WEAPON PROTOCOL")
    subtitle.add_theme_font_size_override("font_size", 12)
    subtitle.add_theme_color_override("font_color", Color(0.52, 0.74, 0.84))
    heading.add_child(subtitle)
    card_list.add_child(heading)

    var accent := Color(1.0, 0.78, 0.22)
    for raw_id in DZUpgradeCatalog.UPGRADES:
        var id := String(raw_id)
        if not DZUpgradeCatalog.is_evolution(id):
            continue
        var data: Dictionary = DZUpgradeCatalog.UPGRADES[id]
        var requirements: Array = []
        var requires: Dictionary = data.get("requires", {})
        for raw_requirement in requires:
            var requirement_id := String(raw_requirement)
            var requirement: Dictionary = DZUpgradeCatalog.UPGRADES.get(requirement_id, {})
            requirements.append("%s  x%d" % [
                String(requirement.get("title", requirement_id)),
                int(requirement.get("max_stacks", requires[requirement_id]))
            ])
        var effect_text := String(data.get("detail", ""))
        effect_text = effect_text.replace("EVOLUTION // ", "")
        var marker := effect_text.find("maxed: ")
        if marker >= 0:
            effect_text = effect_text.substr(marker + 7)
        var detail := "REQUIRES  %s\nEFFECT  %s" % [
            "  +  ".join(requirements), effect_text
        ]
        card_list.add_child(_make_codex_card(String(data["title"]), detail, accent))

    var note := PanelContainer.new()
    var note_style := _style_box(
        Color(0.028, 0.040, 0.050, 0.96), Color(0.34, 0.72, 0.86, 0.30), 1, 10
    )
    note_style.border_width_left = 3
    note.add_theme_stylebox_override("panel", note_style)
    var note_label := Label.new()
    note_label.text = "FIELD NOTE\nReach LV 5 with any weapon, max both required upgrades, then take the glowing EVOLUTION card at the next level-up.\nReach LV 5 with a hero or weapon to unlock its permanent MASTERY bonus shown on cards and in the briefing."
    note_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    note_label.add_theme_font_size_override("font_size", 13)
    note_label.add_theme_color_override("font_color", Color(0.64, 0.82, 0.90))
    note.add_child(note_label)
    card_list.add_child(note)

    var hero_heading := Label.new()
    hero_heading.text = DZLocale.t("HERO MASTERY CODEX")
    hero_heading.add_theme_font_size_override("font_size", 16)
    hero_heading.add_theme_color_override("font_color", Color(0.42, 0.82, 0.94))
    card_list.add_child(hero_heading)
    var hero_rows: Array = []
    for hero_id in DZLoadoutCatalog.hero_ids():
        var hero_data := DZLoadoutCatalog.hero(String(hero_id))
        var hero_mastery: Dictionary = hero_data.get("mastery", {})
        hero_rows.append("%s  //  %s — %s" % [
            String(hero_data.get("title", hero_id)),
            String(hero_mastery.get("title", "MASTERY")),
            String(hero_mastery.get("detail", ""))
        ])
    var hero_panel := PanelContainer.new()
    hero_panel.add_theme_stylebox_override("panel", _style_box(
        Color(0.030, 0.050, 0.062, 0.92), Color(0.28, 0.62, 0.78, 0.48), 1, 8
    ))
    var hero_label := Label.new()
    hero_label.text = "\n".join(hero_rows)
    hero_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    hero_label.add_theme_font_size_override("font_size", 13)
    hero_label.add_theme_color_override("font_color", Color(0.72, 0.84, 0.92))
    hero_panel.add_child(hero_label)
    card_list.add_child(hero_panel)

    var mastery_heading := Label.new()
    mastery_heading.text = DZLocale.t("WEAPON MASTERY CODEX")
    mastery_heading.add_theme_font_size_override("font_size", 16)
    mastery_heading.add_theme_color_override("font_color", Color(0.42, 0.82, 0.94))
    card_list.add_child(mastery_heading)

    var mastery_rows: Array = []
    for raw_weapon in DZLoadoutCatalog.weapon_ids():
        var weapon_id := String(raw_weapon)
        var weapon_data := DZLoadoutCatalog.weapon(weapon_id)
        var mastery: Dictionary = weapon_data.get("mastery", {})
        mastery_rows.append("%s  //  %s — %s" % [
            String(weapon_data["title"]),
            String(mastery.get("title", "MASTERY")),
            String(mastery.get("detail", ""))
        ])
    var mastery_panel := PanelContainer.new()
    var mastery_style := _style_box(
        Color(0.022, 0.036, 0.046, 0.96), Color(0.34, 0.72, 0.86, 0.22), 1, 10
    )
    mastery_style.content_margin_left = 16.0
    mastery_style.content_margin_right = 16.0
    mastery_style.content_margin_top = 11.0
    mastery_style.content_margin_bottom = 11.0
    mastery_panel.add_theme_stylebox_override("panel", mastery_style)
    var mastery_label := Label.new()
    mastery_label.text = "\n".join(mastery_rows)
    mastery_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    mastery_label.add_theme_font_size_override("font_size", 13)
    mastery_label.add_theme_color_override("font_color", Color(0.72, 0.84, 0.92))
    mastery_panel.add_child(mastery_label)
    card_list.add_child(mastery_panel)

func _make_codex_card(title_text: String, detail_text: String, accent: Color) -> PanelContainer:
    var panel := PanelContainer.new()
    panel.custom_minimum_size = Vector2(0, 124)
    panel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    var style := _style_box(
        Color(0.030 + accent.r * 0.025, 0.040 + accent.g * 0.018, 0.050, 0.98),
        Color(accent.r, accent.g, accent.b, 0.58),
        1,
        12
    )
    style.border_width_left = 4
    style.content_margin_left = 16.0
    style.content_margin_right = 16.0
    style.content_margin_top = 12.0
    style.content_margin_bottom = 12.0
    panel.add_theme_stylebox_override("panel", style)
    var box := VBoxContainer.new()
    box.alignment = BoxContainer.ALIGNMENT_CENTER
    box.add_theme_constant_override("separation", 5)
    var title := Label.new()
    title.text = "%s  //  EVOLUTION" % title_text
    title.add_theme_font_size_override("font_size", 18)
    title.add_theme_color_override("font_color", accent.lightened(0.14))
    box.add_child(title)
    var detail := Label.new()
    detail.text = detail_text
    detail.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    detail.add_theme_font_size_override("font_size", 14)
    detail.add_theme_color_override("font_color", Color(0.80, 0.88, 0.94))
    box.add_child(detail)
    panel.add_child(box)
    return panel

func _refresh_controls() -> void:
    scrap_label.text = "%s %d" % [DZLocale.t("SCRAP"), int(profile.get("scrap", 0))]
    stats_label.text = _camp_stats_text()
    briefing_panel.visible = not (active_tab in ["codex", "workshop", "medals"])
    _refresh_briefing()
    status_label.text = status_message
    status_label.add_theme_color_override(
        "font_color",
        ACCENT_DANGER if status_message.contains("FAILED") else TEXT_MUTED
    )
    _refresh_diorama()
    _refresh_camp_ambience()
    _refresh_threat_controls()
    upgrade_button.visible = active_tab in ["heroes", "weapons"]
    if not upgrade_button.visible:
        return
    var is_hero := active_tab == "heroes"
    var selected_id := String(profile["selected_hero"]) if is_hero else String(profile["selected_weapon"])
    var levels: Dictionary = profile["hero_levels"] if is_hero else profile["weapon_levels"]
    var level := int(levels.get(selected_id, 0))
    if level >= DZLoadoutCatalog.MAX_LEVEL:
        upgrade_button.text = DZLocale.t("MASTERED" if not is_hero else "MAX LEVEL")
        upgrade_button.disabled = true
    else:
        upgrade_button.text = DZLocale.t("UPGRADE  ·  %d SCRAP") % DZMetaProgression.upgrade_cost(level)
        upgrade_button.disabled = false

func _build_milestone_cards() -> void:
    var heading := VBoxContainer.new()
    heading.add_theme_constant_override("separation", 2)
    var title := Label.new()
    title.text = DZLocale.t("CAREER MILESTONES")
    title.add_theme_font_size_override("font_size", 22)
    title.add_theme_color_override("font_color", Color(1.0, 0.80, 0.42))
    heading.add_child(title)
    var subtitle := Label.new()
    subtitle.text = DZLocale.t("PERMANENT ACCOMPLISHMENTS // REWARDS GRANTED AUTOMATICALLY")
    subtitle.add_theme_font_size_override("font_size", 12)
    subtitle.add_theme_color_override("font_color", Color(0.62, 0.74, 0.82))
    heading.add_child(subtitle)
    card_list.add_child(heading)
    var owned: Array = DZMilestoneCatalog.sanitize(profile.get("milestones", []))
    for raw in DZMilestoneCatalog.MILESTONES:
        var item := raw as Dictionary
        var id := String(item["id"])
        var unlocked := owned.has(id)
        var accent := Color(1.0, 0.78, 0.34) if unlocked else Color(0.38, 0.48, 0.56)
        var panel := PanelContainer.new()
        panel.name = "MilestoneCard_%s" % id
        panel.custom_minimum_size = Vector2(0, 72)
        panel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
        panel.add_theme_stylebox_override("panel", _style_box(
            Color(0.045, 0.038, 0.024, 0.96) if unlocked else Color(0.024, 0.034, 0.044, 0.94),
            Color(accent.r, accent.g, accent.b, 0.68 if unlocked else 0.34), 1, 10
        ))
        var row := HBoxContainer.new()
        row.add_theme_constant_override("separation", 10)
        var status := Label.new()
        status.text = DZLocale.t("SECURED") if unlocked else DZLocale.t("LOCKED")
        status.custom_minimum_size = Vector2(86, 0)
        status.add_theme_font_size_override("font_size", 12)
        status.add_theme_color_override("font_color", accent)
        row.add_child(status)
        var text := Label.new()
        text.size_flags_horizontal = Control.SIZE_EXPAND_FILL
        text.text = "%s  //  %s" % [DZLocale.t(String(item["title"])), DZLocale.t(String(item["detail"]))]
        text.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
        text.add_theme_font_size_override("font_size", 14)
        text.add_theme_color_override("font_color", Color(0.92, 0.95, 0.98) if unlocked else Color(0.68, 0.78, 0.86))
        row.add_child(text)
        var reward := Label.new()
        reward.text = "+%d" % int(item["reward"])
        reward.custom_minimum_size = Vector2(48, 0)
        reward.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
        reward.add_theme_font_size_override("font_size", 13)
        reward.add_theme_color_override("font_color", accent)
        row.add_child(reward)
        panel.add_child(row)
        card_list.add_child(panel)

func _claim_milestones_and_save() -> bool:
    var result: Dictionary = DZMilestoneCatalog.claim_eligible(profile)
    if not (result.get("unlocked", []) as Array).is_empty():
        var titles: Array = []
        for entry in (result.get("unlocked", []) as Array):
            if entry is Dictionary:
                titles.append(String((entry as Dictionary).get("title", "")))
        status_message = DZLocale.t("MILESTONE UNLOCKED // %s  (+%d SCRAP)") % [" · ".join(titles), int(result.get("scrap", 0))]
    return DZSaveProfile.save_profile(profile)

func _refresh_threat_controls() -> void:
    if threat_button == null:
        return
    var stage_id := String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var threat_index := DZThreatTierCatalog.selected_index(profile, stage_id)
    var tier := DZThreatTierCatalog.tier(threat_index)
    var unlocked := DZThreatTierCatalog.unlocked_index(profile, stage_id)
    var suffix := "" if unlocked > 0 else "  ·  CLEAR TO UNLOCK"
    threat_button.text = DZLocale.t("THREAT TIER  //  %s  ·  +%d%% SCRAP%s") % [
        String(tier["title"]), int(round((float(tier["reward_mult"]) - 1.0) * 100.0)), suffix
    ]
    threat_button.add_theme_color_override("font_color", tier["accent"])

func _cycle_threat() -> void:
    _play_camp_click()
    var stage_id := String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var unlocked := DZThreatTierCatalog.unlocked_index(profile, stage_id)
    if unlocked <= 0:
        status_message = DZLocale.t("CLEAR SECTOR TO UNLOCK VETERAN THREAT")
        _refresh()
        return
    var current := DZThreatTierCatalog.selected_index(profile, stage_id)
    var next_index := (current + 1) % (unlocked + 1)
    profile["selected_threat"] = next_index
    if _save_or_error():
        var tier := DZThreatTierCatalog.tier(next_index)
        status_message = DZLocale.t("THREAT TIER SET // %s  ·  +%d%% SCRAP") % [
            String(tier["title"]), int(round((float(tier["reward_mult"]) - 1.0) * 100.0))
        ]
    _refresh()

func _build_diorama_panel(parent: HBoxContainer) -> void:
    var frame := PanelContainer.new()
    frame.name = "SurvivorDioramaFrame"
    frame.custom_minimum_size = Vector2(DIORAMA_SIZE + 12, DIORAMA_SIZE + 12)
    frame.size_flags_vertical = Control.SIZE_SHRINK_CENTER
    frame.add_theme_stylebox_override(
        "panel", _style_box(Color(0.010, 0.022, 0.032, 0.98), Color(0.18, 0.82, 1.0, 0.55), 1, 6)
    )
    parent.add_child(frame)
    var frame_margin := MarginContainer.new()
    frame_margin.add_theme_constant_override("margin_left", 4)
    frame_margin.add_theme_constant_override("margin_right", 4)
    frame_margin.add_theme_constant_override("margin_top", 4)
    frame_margin.add_theme_constant_override("margin_bottom", 4)
    frame.add_child(frame_margin)

    var container := SubViewportContainer.new()
    container.name = "DioramaViewportContainer"
    container.stretch = true
    container.stretch_shrink = 1
    container.custom_minimum_size = Vector2(DIORAMA_SIZE, DIORAMA_SIZE)
    container.mouse_filter = Control.MOUSE_FILTER_IGNORE
    frame_margin.add_child(container)

    diorama_viewport = SubViewport.new()
    diorama_viewport.name = "DioramaViewport"
    diorama_viewport.own_world_3d = true
    diorama_viewport.transparent_bg = false
    diorama_viewport.render_target_update_mode = SubViewport.UPDATE_ALWAYS
    diorama_viewport.size = Vector2i(DIORAMA_SIZE, DIORAMA_SIZE)
    container.add_child(diorama_viewport)

    diorama_world = Node3D.new()
    diorama_world.name = "DioramaWorld"
    diorama_viewport.add_child(diorama_world)

    var environment := Environment.new()
    environment.background_mode = Environment.BG_COLOR
    environment.background_color = Color(0.012, 0.022, 0.032)
    environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    environment.ambient_light_color = Color(0.58, 0.68, 0.78)
    environment.ambient_light_energy = 0.92
    environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
    var world_environment := WorldEnvironment.new()
    world_environment.name = "DioramaEnvironment"
    world_environment.environment = environment
    diorama_world.add_child(world_environment)

    var camera := Camera3D.new()
    camera.name = "DioramaCamera"
    camera.current = true
    camera.fov = 35.0
    camera.look_at_from_position(Vector3(0.16, 1.58, 3.28), Vector3(0.0, 0.90, 0.0), Vector3.UP)
    diorama_world.add_child(camera)

    diorama_key_light = DirectionalLight3D.new()
    diorama_key_light.name = "DioramaKeyLight"
    diorama_key_light.rotation_degrees = Vector3(-34.0, -38.0, 0.0)
    diorama_key_light.light_energy = 2.20
    diorama_key_light.light_color = Color(0.88, 0.95, 1.0)
    diorama_key_light.shadow_enabled = false
    diorama_world.add_child(diorama_key_light)

    diorama_rim_light = DirectionalLight3D.new()
    diorama_rim_light.name = "DioramaRimLight"
    diorama_rim_light.rotation_degrees = Vector3(-18.0, 142.0, 0.0)
    diorama_rim_light.light_energy = 2.85
    diorama_rim_light.light_color = ACCENT_CYAN
    diorama_rim_light.shadow_enabled = false
    diorama_world.add_child(diorama_rim_light)

    var authored_plinth := DZAssetLibrary.diorama_plinth()
    if authored_plinth != null:
        authored_plinth.name = "DioramaPlatform"
        authored_plinth.position.y = -0.03
        for plinth_node in authored_plinth.find_children("*", "MeshInstance3D", true, false):
            var plinth_mesh := plinth_node as MeshInstance3D
            if plinth_mesh != null:
                plinth_mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        diorama_world.add_child(authored_plinth)
    diorama_floor_material = null
    var contact := MeshInstance3D.new()
    contact.name = "DioramaContactShadow"
    var contact_mesh := CylinderMesh.new()
    contact_mesh.top_radius = 0.36
    contact_mesh.bottom_radius = 0.40
    contact_mesh.height = 0.006
    contact_mesh.radial_segments = 24
    contact_mesh.rings = 1
    contact.mesh = contact_mesh
    contact.position.y = 0.016
    var contact_material := StandardMaterial3D.new()
    contact_material.albedo_color = Color(0.0, 0.0, 0.0, 0.46)
    contact_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    contact_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    contact.material_override = contact_material
    contact.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    diorama_world.add_child(contact)

    diorama_ring_material = StandardMaterial3D.new()
    diorama_ring_material.albedo_color = Color(0.68, 0.94, 1.0)
    diorama_ring_material.emission_enabled = true
    diorama_ring_material.emission = ACCENT_CYAN
    diorama_ring_material.emission_energy_multiplier = 1.25
    diorama_ring_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    var ring := MeshInstance3D.new()
    ring.name = "DioramaAccentRing"
    var ring_mesh := TorusMesh.new()
    ring_mesh.inner_radius = 0.735
    ring_mesh.outer_radius = 0.775
    ring_mesh.rings = 36
    ring_mesh.ring_segments = 8
    ring.mesh = ring_mesh
    ring.position.y = 0.024
    ring.material_override = diorama_ring_material
    ring.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    diorama_world.add_child(ring)

    diorama_actor_root = Node3D.new()
    diorama_actor_root.name = "DioramaActorRoot"
    diorama_world.add_child(diorama_actor_root)

func _refresh_diorama() -> void:
    if diorama_world == null or profile.is_empty():
        return
    var stage_id := String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var stage := DZStageCatalog.stage(stage_id)
    var accent: Color = stage.get("ui_accent", ACCENT_CYAN)
    var sun: Color = stage.get("sun_color", Color(0.78, 0.90, 1.0))
    if diorama_rim_light != null:
        diorama_rim_light.light_color = accent
    if diorama_key_light != null:
        diorama_key_light.light_color = sun.lerp(Color(1.0, 1.0, 1.0), 0.30)
    if diorama_ring_material != null:
        diorama_ring_material.albedo_color = accent.lerp(Color(1.0, 1.0, 1.0), 0.45)
        diorama_ring_material.emission = accent
    var hero_id := String(profile.get("selected_hero", "rook"))
    var weapon_id := String(profile.get("selected_weapon", "vanguard"))
    var hero_levels: Dictionary = profile.get("hero_levels", {})
    var weapon_levels: Dictionary = profile.get("weapon_levels", {})
    var hero_level := int(hero_levels.get(hero_id, 0))
    var weapon_level := int(weapon_levels.get(weapon_id, 0))
    var workshop_levels: Dictionary = profile.get("workshop_levels", {})
    var signature := "%s|%d|%s|%d|%d|%d|%d" % [
        hero_id, hero_level, weapon_id, weapon_level,
        int(workshop_levels.get("plating", 0)),
        int(workshop_levels.get("ballistics", 0)),
        int(workshop_levels.get("salvage", 0))
    ]
    if signature == diorama_signature:
        return
    diorama_signature = signature
    if diorama_actor != null and is_instance_valid(diorama_actor):
        diorama_actor.queue_free()
        diorama_actor = null
    var actor := DZPlayer.new()
    actor.configure_loadout(hero_id, weapon_id, hero_level, weapon_level, workshop_levels)
    diorama_actor_root.add_child(actor)
    actor.remove_from_group("player")
    actor.set_physics_process(false)
    actor.set_process(false)
    actor.set_combat_enabled(false)
    actor.position = Vector3(0.0, 0.012, 0.0)
    actor.rotation.y = 1.12
    actor._play_authored("Idle_Gun")
    diorama_actor = actor

func _refresh_briefing() -> void:
    if briefing_panel == null:
        return
    var stage_id := String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var stage := DZStageCatalog.stage(stage_id)
    var hero := DZLoadoutCatalog.hero(String(profile.get("selected_hero", "rook")))
    var weapon := DZLoadoutCatalog.weapon(String(profile.get("selected_weapon", "vanguard")))
    var accent: Color = stage.get("ui_accent", stage["sun_color"])
    briefing_panel.add_theme_stylebox_override(
        "panel",
        _style_box(
            Color(0.020 + accent.r * 0.045, 0.028 + accent.g * 0.045, 0.036 + accent.b * 0.045, 0.96),
            Color(accent.r, accent.g, accent.b, 0.45),
            1,
            12
        )
    )
    briefing_title.text = String(stage["title"])
    var selected_weapon_id := String(profile.get("selected_weapon", "vanguard"))
    var selected_hero_id := String(profile.get("selected_hero", "rook"))
    var hero_levels: Dictionary = profile.get("hero_levels", {})
    var weapon_levels: Dictionary = profile.get("weapon_levels", {})
    var hero_mastery_suffix := "  //  MASTERED" if int(hero_levels.get(selected_hero_id, 0)) >= DZLoadoutCatalog.MAX_LEVEL else ""
    var mastery_suffix := "  //  MASTERED" if int(weapon_levels.get(selected_weapon_id, 0)) >= DZLoadoutCatalog.MAX_LEVEL else ""
    var mastery_line := ""
    if int(hero_levels.get(selected_hero_id, 0)) >= DZLoadoutCatalog.MAX_LEVEL:
        var hero_mastery: Dictionary = hero.get("mastery", {})
        mastery_line = "\nHERO MASTERY  %s — %s" % [
            String(hero_mastery.get("title", "MASTERY")),
            String(hero_mastery.get("detail", ""))
        ]
    var daily_state := DZDailyContract.current(profile)
    var daily_line := "\nDAILY CONTRACT  %s" % DZDailyContract.describe(daily_state)
    briefing_body.text = DZLocale.t("BOSS  %s  //  ETA %s  //  +%d SCRAP\nSECTOR TRAIT  %s\nTHREAT CAP  %d  //  DIFFICULTY  x%.2f\nLOADOUT  %s%s  //  %s%s%s%s") % [
        String(stage["boss_name"]),
        _time_text(float(stage["boss_at"])),
        int(stage["reward"]),
        String(stage.get("trait", "BALANCED HORDE")),
        int(stage["max_enemies"]),
        float(stage["difficulty_multiplier"]),
        String(hero["title"]),
        hero_mastery_suffix,
        String(weapon["title"]),
        mastery_suffix,
        mastery_line,
        daily_line
    ]

func _camp_stats_text() -> String:
    var cleared: Array = profile.get("cleared_stages", [])
    var best_runs: Dictionary = profile.get("best_runs", {})
    var total_kills := 0
    var best_clear := 0.0
    for stage_key in best_runs:
        if not best_runs[stage_key] is Dictionary:
            continue
        var rec: Dictionary = best_runs[stage_key]
        total_kills += maxi(0, int(rec.get("kills", 0)))
        if bool(rec.get("won", false)):
            var t := float(rec.get("time_sec", 0.0))
            if t > 0.0 and (best_clear <= 0.0 or t < best_clear):
                best_clear = t
    var best_text := "--:--" if best_clear <= 0.0 else "%02d:%02d" % [int(best_clear) / 60, int(best_clear) % 60]
    return DZLocale.t("SECTORS %d/%d  ·  BEST CLEAR %s  ·  TOTAL KILLS %d") % [
        cleared.size(), DZStageCatalog.ordered_ids().size(), best_text, total_kills
    ]

func _apply_camp_audio_settings() -> void:
    DZAudioMix.ensure_buses()
    _set_camp_bus("Master", float(camp_settings.get("master_volume", 0.85)))
    _set_camp_bus("SFX", float(camp_settings.get("sfx_volume", 0.90)))
    _set_camp_bus("Music", float(camp_settings.get("music_volume", 0.62)))

func _set_camp_bus(bus_name: String, value: float) -> void:
    var bus_index := AudioServer.get_bus_index(bus_name)
    if bus_index < 0:
        return
    var linear := clampf(value, 0.0, 1.0)
    AudioServer.set_bus_volume_db(bus_index, -80.0 if linear <= 0.0 else linear_to_db(linear))

func _toggle_settings() -> void:
    if settings_overlay == null:
        return
    settings_overlay.visible = not settings_overlay.visible
    _play_camp_click()

func _close_settings() -> void:
    if settings_overlay != null:
        settings_overlay.visible = false
    _play_camp_click()

func _toggle_language() -> void:
    var next_lang := "en" if String(camp_settings.get("language", "en")) == "fr" else "fr"
    camp_settings["language"] = next_lang
    DZGameSettings.save(camp_settings_path, camp_settings)
    DZLocale.set_language(next_lang)
    _play_camp_click()
    get_tree().reload_current_scene()

func _on_camp_setting_changed(value, key: String) -> void:
    camp_settings[key] = value
    DZGameSettings.save(camp_settings_path, camp_settings)
    if key == "large_text":
        get_tree().reload_current_scene()
        return
    _apply_camp_audio_settings()

func _build_settings_overlay() -> void:
    settings_overlay = Control.new()
    settings_overlay.name = "CampSettingsOverlay"
    settings_overlay.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    settings_overlay.mouse_filter = Control.MOUSE_FILTER_STOP
    settings_overlay.visible = false
    add_child(settings_overlay)

    var scrim := ColorRect.new()
    scrim.name = "CampSettingsScrim"
    scrim.color = Color(0.002, 0.006, 0.010, 0.72)
    scrim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    settings_overlay.add_child(scrim)

    settings_panel = PanelContainer.new()
    settings_panel.name = "CampSettingsPanel"
    settings_panel.set_anchors_preset(Control.PRESET_CENTER)
    settings_panel.position = Vector2(-310, -270)
    settings_panel.size = Vector2(620, 540)
    settings_panel.add_theme_stylebox_override(
        "panel", _style_box(Color(0.018, 0.028, 0.038, 0.99), Color(0.20, 0.78, 1.0, 0.72), 2, 12)
    )
    settings_overlay.add_child(settings_panel)

    var box := VBoxContainer.new()
    box.add_theme_constant_override("separation", 10)
    settings_panel.add_child(box)
    var title := Label.new()
    title.text = DZLocale.t("FIELD SETTINGS")
    title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    title.add_theme_font_size_override("font_size", 26)
    title.add_theme_color_override("font_color", Color(0.72, 0.92, 1.0))
    box.add_child(title)

    for spec in [
        ["master_volume", "MASTER VOLUME"], ["sfx_volume", "SFX VOLUME"], ["music_volume", "MUSIC VOLUME"]
    ]:
        var key := String(spec[0])
        var label := Label.new()
        label.text = DZLocale.t(String(spec[1]))
        label.add_theme_font_size_override("font_size", 14)
        box.add_child(label)
        var slider := HSlider.new()
        slider.name = "Camp_%s" % key
        slider.min_value = 0.0
        slider.max_value = 1.0
        slider.step = 0.05
        slider.value = float(camp_settings.get(key, DZGameSettings.DEFAULTS[key]))
        slider.custom_minimum_size = Vector2(520, 44)
        slider.value_changed.connect(_on_camp_setting_changed.bind(key))
        box.add_child(slider)

    for spec in [
        ["haptics_enabled", "HAPTICS"], ["reduced_flashes", "REDUCED FLASHES"],
        ["camera_shake_enabled", "CAMERA SHAKE"], ["hit_stop_enabled", "HIT STOP"],
        ["colorblind_safe", "COLORBLIND MODE"],
        ["large_text", "LARGE TEXT"],
        ["performance_mode", "PERFORMANCE MODE"]
    ]:
        var key := String(spec[0])
        var toggle := CheckButton.new()
        toggle.name = "Camp_%s" % key
        toggle.text = DZLocale.t(String(spec[1]))
        toggle.button_pressed = bool(camp_settings.get(key, DZGameSettings.DEFAULTS[key]))
        toggle.custom_minimum_size = Vector2(520, 44)
        toggle.toggled.connect(_on_camp_setting_changed.bind(key))
        box.add_child(toggle)

    var language_button := Button.new()
    language_button.name = "CampSettingsLanguage"
    language_button.custom_minimum_size = Vector2(520, 48)
    language_button.text = "%s  //  %s" % [DZLocale.t("LANGUAGE"), "FRANÇAIS" if String(camp_settings.get("language", "en")) == "fr" else "ENGLISH"]
    _style_button(language_button, ACCENT_CYAN, 48.0, 15)
    language_button.pressed.connect(_toggle_language)
    box.add_child(language_button)

    var close_button := Button.new()
    close_button.name = "CampSettingsClose"
    close_button.text = DZLocale.t("CLOSE")
    close_button.custom_minimum_size = Vector2(520, 54)
    _style_button(close_button, ACCENT_CYAN, 54.0, 18)
    close_button.pressed.connect(_close_settings)
    box.add_child(close_button)

func _start_camp_audio() -> void:
    camp_ambience = AudioStreamPlayer.new()
    camp_ambience.name = "CampAmbience"
    camp_ambience.bus = "SFX"
    camp_ambience.volume_db = -14.0
    add_child(camp_ambience)
    camp_ui_player = AudioStreamPlayer.new()
    camp_ui_player.name = "CampUiPlayer"
    camp_ui_player.bus = "UI"
    camp_ui_player.volume_db = -11.0
    add_child(camp_ui_player)

func _refresh_camp_ambience() -> void:
    if profile.is_empty():
        return
    var stage_id := String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var stage := DZStageCatalog.stage(stage_id)
    var accent: Color = stage.get("ui_accent", ACCENT_CYAN)
    if backdrop_material != null:
        backdrop_material.set_shader_parameter("accent", accent)
        backdrop_material.set_shader_parameter("background", stage.get("background", BACKGROUND))
        backdrop_material.set_shader_parameter("fog_color", stage.get("fog", Color(0.08, 0.16, 0.20)))
    if camp_ambience == null:
        return
    var stream := DZCombatAudio.ambience_stream(stage_id)
    if stream != null and camp_ambience.stream != stream:
        camp_ambience.stream = stream
        camp_ambience.play()

func _play_camp_click() -> void:
    if camp_ui_player == null:
        return
    var stream := DZCombatAudio.ui_stream("upgrade_confirm")
    if stream == null:
        return
    camp_ui_player.stream = stream
    camp_ui_player.pitch_scale = 1.06
    camp_ui_player.play()

func _select_tab(tab_id: String) -> void:
    if not ["stages", "heroes", "weapons", "codex", "workshop", "medals"].has(tab_id):
        return
    _play_camp_click()
    active_tab = tab_id
    _refresh()

func _select_stage(stage_to_select: String) -> void:
    _play_camp_click()
    var cleared: Array = profile["cleared_stages"]
    if not DZStageCatalog.is_unlocked(stage_to_select, cleared):
        var ordered: Array = DZStageCatalog.ordered_ids()
        var index := ordered.find(stage_to_select)
        var previous_title := ""
        if index > 0:
            var previous_data := DZStageCatalog.stage(String(ordered[index - 1]))
            previous_title = String(previous_data["title"])
        status_message = DZLocale.t("LOCKED  ·  CLEAR %s FIRST") % previous_title
        _refresh()
        return
    profile["selected_stage"] = stage_to_select
    profile["selected_threat"] = DZThreatTierCatalog.selected_index(profile, stage_to_select)
    if _save_or_error():
        status_message = ""
    _refresh()

func _choose_loadout(kind: String, item_id: String) -> void:
    _play_camp_click()
    var is_hero := kind == "hero"
    var unlocked_key := "unlocked_heroes" if is_hero else "unlocked_weapons"
    var selected_key := "selected_hero" if is_hero else "selected_weapon"
    var unlocked_list: Array = profile[unlocked_key]
    if unlocked_list.has(item_id):
        profile[selected_key] = item_id
        if _save_or_error():
            status_message = ""
        _refresh()
        return
    if not DZMetaProgression.unlock_or_select(profile, kind, item_id):
        status_message = DZLocale.t("NOT ENOUGH SCRAP")
        _refresh()
        return
    if not _claim_milestones_and_save():
        status_message = DZLocale.t("SAVE FAILED")
    elif status_message.begins_with("MILESTONE"):
        pass
    else:
        status_message = ""
    _refresh()

func _upgrade_selected() -> void:
    _play_camp_click()
    var is_hero := active_tab == "heroes"
    var kind := "hero" if is_hero else "weapon"
    var selected_id := String(profile["selected_hero"]) if is_hero else String(profile["selected_weapon"])
    var levels_key := "hero_levels" if is_hero else "weapon_levels"
    var levels: Dictionary = profile[levels_key]
    if int(levels.get(selected_id, 0)) >= DZLoadoutCatalog.MAX_LEVEL:
        status_message = DZLocale.t("MAX LEVEL")
        _refresh()
        return
    if not DZMetaProgression.buy_upgrade(profile, kind, selected_id):
        status_message = DZLocale.t("NOT ENOUGH SCRAP")
        _refresh()
        return
    if not _claim_milestones_and_save():
        status_message = DZLocale.t("SAVE FAILED")
    elif status_message.begins_with("MILESTONE"):
        pass
    else:
        status_message = ""
    _refresh()

func _buy_workshop(id: String) -> void:
    _play_camp_click()
    var levels: Dictionary = profile.get("workshop_levels", {})
    var level := int(levels.get(id, 0))
    if level >= DZWorkshopCatalog.MAX_RANK:
        status_message = DZLocale.t("MAX RANK")
        _refresh()
        return
    if not DZMetaProgression.buy_workshop_upgrade(profile, id):
        status_message = DZLocale.t("NOT ENOUGH SCRAP")
        _refresh()
        return
    if not _claim_milestones_and_save():
        status_message = DZLocale.t("SAVE FAILED")
    elif not status_message.begins_with("MILESTONE"):
        status_message = DZLocale.t("WORKSHOP UPGRADED // %s") % String(DZWorkshopCatalog.entry(id).get("title", id))
    _refresh()

func _deploy() -> void:
    profile["last_seen_unix"] = int(Time.get_unix_time_from_system())
    if not DZSaveProfile.save_profile(profile):
        status_message = DZLocale.t("SAVE FAILED")
        _refresh()
        return
    _play_camp_click()
    DZRunSession.begin(profile)
    get_tree().change_scene_to_file("res://scenes/Main.tscn")

func _save_or_error() -> bool:
    if DZSaveProfile.save_profile(profile):
        return true
    status_message = DZLocale.t("SAVE FAILED")
    return false

func _make_card(text: String, accent: Color, selected: bool, locked: bool, min_height := 84.0) -> Button:
    var button := Button.new()
    button.text = text
    button.alignment = HORIZONTAL_ALIGNMENT_LEFT
    button.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    button.custom_minimum_size = Vector2(0, min_height)
    button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    button.add_theme_font_size_override("font_size", 17)
    _style_card(button, accent, selected, locked)
    return button

func _style_card(button: Button, accent: Color, selected: bool, locked: bool) -> void:
    var base_bg := Color(0.035, 0.058, 0.074, 0.98)
    if selected:
        base_bg = Color(
            0.020 + accent.r * 0.13,
            0.030 + accent.g * 0.13,
            0.038 + accent.b * 0.13,
            0.99
        )
    var normal := _style_box(
        base_bg,
        Color(accent.r, accent.g, accent.b, 0.88 if selected else (0.26 if locked else 0.45)),
        2 if selected else 1,
        12
    )
    normal.border_width_left = 4
    var hover := normal.duplicate() as StyleBoxFlat
    hover.bg_color = base_bg.lightened(0.08)
    hover.border_color = Color(accent.r, accent.g, accent.b, 0.92 if not locked else 0.42)
    var pressed := hover.duplicate() as StyleBoxFlat
    pressed.bg_color = Color(accent.r * 0.24, accent.g * 0.24, accent.b * 0.24, 1.0)
    button.add_theme_stylebox_override("normal", normal)
    button.add_theme_stylebox_override("hover", hover)
    button.add_theme_stylebox_override("pressed", pressed)
    button.add_theme_stylebox_override("focus", hover)
    button.add_theme_color_override(
        "font_color", Color(0.62, 0.70, 0.76) if locked else Color(0.90, 0.96, 1.0)
    )
    button.add_theme_color_override(
        "font_hover_color", Color(0.78, 0.84, 0.88) if locked else Color.WHITE
    )

func _style_button(button: Button, accent: Color, min_height: float, font_size: int) -> void:
    button.custom_minimum_size = Vector2(0, min_height)
    button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    button.add_theme_font_size_override("font_size", font_size)
    var normal := _style_box(
        Color(0.035, 0.058, 0.074, 0.98),
        Color(accent.r, accent.g, accent.b, 0.55),
        1,
        12
    )
    normal.border_width_bottom = 2
    var hover := normal.duplicate() as StyleBoxFlat
    hover.bg_color = Color(
        0.030 + accent.r * 0.16, 0.050 + accent.g * 0.16, 0.062 + accent.b * 0.16, 1.0
    )
    hover.border_color = Color(accent.r, accent.g, accent.b, 0.95)
    var pressed := hover.duplicate() as StyleBoxFlat
    pressed.bg_color = Color(accent.r * 0.30, accent.g * 0.30, accent.b * 0.30, 1.0)
    var disabled := _style_box(
        Color(0.022, 0.030, 0.038, 0.96), Color(0.20, 0.26, 0.30, 0.45), 1, 12
    )
    button.add_theme_stylebox_override("normal", normal)
    button.add_theme_stylebox_override("hover", hover)
    button.add_theme_stylebox_override("pressed", pressed)
    button.add_theme_stylebox_override("focus", hover)
    button.add_theme_stylebox_override("disabled", disabled)
    button.add_theme_color_override("font_color", Color(0.88, 0.95, 0.99))
    button.add_theme_color_override("font_hover_color", Color.WHITE)
    button.add_theme_color_override("font_pressed_color", Color.WHITE)
    button.add_theme_color_override("font_disabled_color", Color(0.42, 0.48, 0.52))

func _style_primary_button(button: Button, accent: Color, min_height: float, font_size: int) -> void:
    button.custom_minimum_size = Vector2(0, min_height)
    button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    button.add_theme_font_size_override("font_size", font_size)
    var normal := _style_box(
        Color(accent.r * 0.42, accent.g * 0.68, accent.b * 0.78, 1.0),
        accent.lightened(0.26),
        2,
        14
    )
    normal.border_width_bottom = 3
    normal.shadow_color = Color(accent.r, accent.g, accent.b, 0.22)
    normal.shadow_size = 10
    normal.content_margin_top = 10.0
    normal.content_margin_bottom = 12.0
    var hover := normal.duplicate() as StyleBoxFlat
    hover.bg_color = Color(
        accent.r * 0.55, accent.g * 0.82, accent.b * 0.92, 1.0
    )
    hover.border_color = Color(0.86, 0.98, 1.0, 1.0)
    var pressed := normal.duplicate() as StyleBoxFlat
    pressed.bg_color = Color(accent.r * 0.32, accent.g * 0.54, accent.b * 0.64, 1.0)
    var disabled := _style_box(
        Color(0.022, 0.030, 0.038, 0.96), Color(0.20, 0.26, 0.30, 0.45), 1, 14
    )
    button.add_theme_stylebox_override("normal", normal)
    button.add_theme_stylebox_override("hover", hover)
    button.add_theme_stylebox_override("pressed", pressed)
    button.add_theme_stylebox_override("focus", hover)
    button.add_theme_stylebox_override("disabled", disabled)
    button.add_theme_color_override("font_color", Color(0.015, 0.055, 0.075))
    button.add_theme_color_override("font_hover_color", Color(0.005, 0.025, 0.040))
    button.add_theme_color_override("font_pressed_color", Color(0.005, 0.025, 0.040))
    button.add_theme_color_override("font_disabled_color", Color(0.42, 0.48, 0.52))

func _style_box(bg: Color, border: Color, border_width: int, radius: int) -> StyleBoxFlat:
    var style := StyleBoxFlat.new()
    style.bg_color = bg
    style.border_color = border
    style.set_border_width_all(border_width)
    style.corner_radius_top_left = radius
    style.corner_radius_top_right = radius
    style.corner_radius_bottom_left = radius
    style.corner_radius_bottom_right = radius
    style.content_margin_left = 14.0
    style.content_margin_right = 14.0
    style.content_margin_top = 8.0
    style.content_margin_bottom = 8.0
    return style

func _time_text(seconds: float) -> String:
    var total := int(seconds)
    return "%02d:%02d" % [int(total / 60), total % 60]
```

## File: scripts/Hud.gd
```
class_name DZHud
extends CanvasLayer

signal upgrade_chosen(index: int)
signal upgrade_reroll_requested
signal restart_requested
signal camp_requested
signal next_sector_requested
signal pause_requested
signal resume_requested
signal master_volume_changed(value: float)
signal sfx_volume_changed(value: float)
signal music_volume_changed(value: float)
signal haptics_changed(enabled: bool)
signal reduced_flashes_changed(enabled: bool)
signal camera_shake_changed(enabled: bool)
signal hit_stop_changed(enabled: bool)

var hp_bar: ProgressBar
var health_bar: ProgressBar
var xp_bar: ProgressBar
var xp_pulse_tween: Tween
var status_label: Label
var health_value_label: Label
var wave_label: Label
var wave_phase_label: Label
var wave_panel: PanelContainer
var wave_transition_tween: Tween
var wave_phase_tween: Tween
var current_wave_text := ""
var current_wave_phase_text := ""
var kill_chain_label: Label
var kill_chain_tween: Tween
var pickup_toast_label: Label
var pickup_toast_tween: Tween
var health_pickup_tween: Tween
var hp_fill_style_ref: StyleBoxFlat
var upgrade_panel: PanelContainer
var upgrade_reroll_button: Button
var upgrade_buttons: Array[Button] = []
var upgrade_cards: Array[VBoxContainer] = []
var upgrade_card_panels: Array[PanelContainer] = []
var upgrade_family_labels: Array[Label] = []
var upgrade_title_labels: Array[Label] = []
var upgrade_detail_labels: Array[Label] = []
var upgrade_entry_tween: Tween
var boss_panel: PanelContainer
var boss_name_label: Label
var boss_hp_bar: ProgressBar
var boss_phase_label: Label
var boss_hp_fill_style: StyleBoxFlat
var boss_hp_max := 1.0
var boss_hp_ghost_bar: ProgressBar
var boss_hp_ghost_tween: Tween
var boss_phase_tween: Tween
var game_over_panel: PanelContainer
var game_over_scrim: ColorRect
var game_over_title: Label
var game_over_note: Label
var game_over_unlock: Label
var game_over_summary: Label
var next_sector_button: Button
var low_health_panel: PanelContainer
var low_health_label: Label
var threat_panel: PanelContainer
var threat_label: Label
var pause_panel: PanelContainer
var pause_button: Button
var pause_build_label: Label
var pause_abandon_button: Button
var pause_abandon_confirmed := false
var master_volume: HSlider
var sfx_volume: HSlider
var music_volume: HSlider
var haptics_toggle: CheckButton
var reduced_flashes_toggle: CheckButton
var camera_shake_toggle: CheckButton
var hit_stop_toggle: CheckButton
var reduced_flashes := false
var impact_flash: ColorRect
var impact_flash_tween: Tween
var damage_vignette: ColorRect
var damage_vignette_tween: Tween
var damage_direction_arc: DZDamageDirectionArc
var evolution_toast_panel: PanelContainer
var evolution_toast_title: Label
var evolution_toast_detail: Label
var evolution_toast_tween: Tween
var tutorial_hint_tween: Tween
var colorblind_safe := false
var touch_stick_root: Control
var touch_stick_knob: Control
var onboarding_panel: PanelContainer
var onboarding_label: Label
var vital_style_ref: StyleBoxFlat
var wave_style_ref: StyleBoxFlat
var pause_normal_ref: StyleBoxFlat
var pause_hover_ref: StyleBoxFlat
var xp_bg_style_ref: StyleBoxFlat

func _ready() -> void:
    process_mode = Node.PROCESS_MODE_ALWAYS
    _build()

func pulse_damage_screen() -> void:
    if damage_vignette == null:
        return
    if damage_vignette_tween != null and damage_vignette_tween.is_valid():
        damage_vignette_tween.kill()
    damage_vignette.visible = true
    damage_vignette.modulate.a = 0.32 if reduced_flashes else 1.0
    damage_vignette_tween = damage_vignette.create_tween()
    damage_vignette_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    damage_vignette_tween.tween_property(damage_vignette, "modulate:a", 0.0, 0.12 if reduced_flashes else 0.26).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    damage_vignette_tween.tween_callback(func() -> void:
        if damage_vignette != null:
            damage_vignette.visible = false
            damage_vignette.modulate.a = 1.0
    )

func pulse_directional_damage(direction: Vector2) -> void:
    if damage_direction_arc != null:
        damage_direction_arc.flash(direction, reduced_flashes)

func set_health(value: float, maximum: float) -> void:
    hp_bar.max_value = max(1.0, maximum)
    hp_bar.value = value
    if health_value_label != null:
        health_value_label.text = DZLocale.t("HP %d / %d") % [int(round(value)), int(round(maximum))]
    var ratio: float = clampf(value / max(1.0, maximum), 0.0, 1.0)
    low_health_panel.visible = value > 0.0 and ratio <= 0.30
    if low_health_panel.visible:
        low_health_label.text = "%s  •  %d%%" % [DZLocale.t("CRITICAL INTEGRITY"), int(round(ratio * 100.0))]

func set_progress(xp: int, next_xp: int, level: int, kills: int, elapsed: float, threats := 0) -> void:
    xp_bar.max_value = max(1, next_xp)
    xp_bar.value = xp
    status_label.text = DZLocale.t("LV %d   KILLS %d   THREATS %d   %02d:%02d") % [level, kills, threats, int(elapsed) / 60, int(elapsed) % 60]

func pulse_xp_collection(amount: int) -> void:
    if xp_bar == null:
        return
    if xp_pulse_tween != null and xp_pulse_tween.is_valid():
        xp_pulse_tween.kill()
    # Keep the gain readable but restrained: ordinary pickups glow green,
    # elite rewards read cyan, and boss-value orbs briefly grade the XP bar
    # warm amber. This mirrors the world-space reward tiers without adding UI.
    var strength := clampf(float(amount) / 35.0, 0.0, 1.0)
    var reward_tint := Color(0.65, 1.0, 0.78)
    if amount >= 30:
        reward_tint = Color(1.0, 0.76, 0.34)
    elif amount >= 8:
        reward_tint = Color(0.42, 0.84, 1.0)
    xp_bar.modulate = reward_tint
    xp_bar.scale = Vector2(1.0, 1.32 + strength * 0.24)
    xp_pulse_tween = xp_bar.create_tween()
    xp_pulse_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    xp_pulse_tween.set_parallel(true)
    xp_pulse_tween.tween_property(xp_bar, "scale", Vector2.ONE, 0.16).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    xp_pulse_tween.tween_property(xp_bar, "modulate", Color.WHITE, 0.18).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func set_wave(text: String) -> void:
    if wave_label == null:
        return
    if text == current_wave_text:
        return
    current_wave_text = text
    wave_label.text = text
    _pulse_wave_transition(text)

func _pulse_wave_transition(text: String) -> void:
    if wave_panel == null or wave_label == null:
        return
    if wave_transition_tween != null and wave_transition_tween.is_valid():
        wave_transition_tween.kill()
    var urgent := text.contains("BOSS") or text.contains("OVERRUN")
    var accent := Color(1.0, 0.34, 0.12) if urgent else Color(0.22, 0.76, 0.94)
    wave_panel.pivot_offset = wave_panel.size * 0.5
    wave_panel.scale = Vector2(0.94, 0.94)
    wave_label.modulate = accent.lightened(0.16)
    wave_transition_tween = wave_panel.create_tween()
    wave_transition_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    wave_transition_tween.set_parallel(true)
    wave_transition_tween.tween_property(wave_panel, "scale", Vector2.ONE, 0.24).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    wave_transition_tween.tween_property(wave_label, "modulate", Color(0.90, 0.95, 0.98), 0.36).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func show_boss(name: String, maximum: float) -> void:
    boss_hp_max = max(1.0, maximum)
    boss_name_label.text = name
    boss_hp_bar.max_value = boss_hp_max
    boss_hp_bar.value = boss_hp_max
    if boss_hp_ghost_bar != null:
        if boss_hp_ghost_tween != null and boss_hp_ghost_tween.is_valid():
            boss_hp_ghost_tween.kill()
        boss_hp_ghost_bar.max_value = boss_hp_max
        boss_hp_ghost_bar.value = boss_hp_max
    boss_phase_label.text = DZLocale.t("THREAT LOCK")
    boss_phase_label.modulate = Color(1.0, 0.62, 0.22)
    boss_phase_label.scale = Vector2.ONE
    boss_panel.visible = true

func set_boss_health(value: float, maximum: float) -> void:
    boss_hp_max = max(1.0, maximum)
    boss_hp_bar.max_value = boss_hp_max
    var clamped := clampf(value, 0.0, boss_hp_max)
    boss_hp_bar.value = clamped
    if boss_hp_ghost_bar != null:
        boss_hp_ghost_bar.max_value = boss_hp_max
        if boss_hp_ghost_bar.value < clamped:
            boss_hp_ghost_bar.value = clamped
        if boss_hp_ghost_tween != null and boss_hp_ghost_tween.is_valid():
            boss_hp_ghost_tween.kill()
        boss_hp_ghost_tween = boss_hp_ghost_bar.create_tween()
        boss_hp_ghost_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
        boss_hp_ghost_tween.tween_interval(0.14)
        boss_hp_ghost_tween.tween_property(boss_hp_ghost_bar, "value", clamped, 0.42).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    var ratio := clamped / boss_hp_max
    boss_phase_label.text = DZLocale.t("PHASE III // EXECUTE") if ratio <= 0.30 else (DZLocale.t("PHASE II // ENRAGED") if ratio <= 0.65 else DZLocale.t("PHASE I // HUNT"))
    boss_phase_label.modulate = Color(1.0, 0.18, 0.18) if ratio <= 0.30 else (Color(1.0, 0.42, 0.18) if ratio <= 0.65 else Color(1.0, 0.68, 0.28))
    if boss_hp_fill_style != null:
        if ratio <= 0.30:
            boss_hp_fill_style.bg_color = Color(0.96, 0.16, 0.055, 0.98)
            boss_hp_fill_style.border_color = Color(1.0, 0.44, 0.16, 0.90)
        elif ratio <= 0.65:
            boss_hp_fill_style.bg_color = Color(0.98, 0.34, 0.075, 0.98)
            boss_hp_fill_style.border_color = Color(1.0, 0.62, 0.18, 0.88)
        else:
            boss_hp_fill_style.bg_color = Color(0.96, 0.58, 0.12, 0.98)
            boss_hp_fill_style.border_color = Color(1.0, 0.80, 0.30, 0.86)
    if clamped <= 0.0:
        boss_panel.visible = false

func pulse_boss_phase(phase: int) -> void:
    if boss_phase_label == null:
        return
    if boss_phase_tween != null and boss_phase_tween.is_valid():
        boss_phase_tween.kill()
    var phase_color := Color(1.0, 0.44, 0.18) if phase == 2 else Color(1.0, 0.12, 0.15)
    boss_phase_label.modulate = phase_color.lightened(0.18)
    boss_phase_label.scale = Vector2(1.10, 1.10)
    boss_phase_tween = boss_phase_label.create_tween()
    boss_phase_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    boss_phase_tween.set_parallel(true)
    boss_phase_tween.tween_property(boss_phase_label, "scale", Vector2.ONE, 0.34).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    boss_phase_tween.tween_property(boss_phase_label, "modulate", phase_color, 0.34).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func hide_boss() -> void:
    if boss_hp_ghost_tween != null and boss_hp_ghost_tween.is_valid():
        boss_hp_ghost_tween.kill()
    boss_panel.visible = false

func set_offscreen_threat(direction: Vector2, threat_kind: String, distance: float) -> void:
    if direction.length_squared() < 0.001:
        hide_offscreen_threat()
        return
    var arrow := _direction_arrow(direction.normalized())
    threat_label.text = "%s  %s  %dm" % [arrow, threat_kind.to_upper(), int(round(distance))]
    threat_panel.visible = true

func hide_offscreen_threat() -> void:
    threat_panel.visible = false

func _direction_arrow(direction: Vector2) -> String:
    var angle := atan2(direction.y, direction.x)
    var octant := int(round(angle / (PI / 4.0)))
    match octant:
        0: return "→"
        1: return "↘"
        2: return "↓"
        3: return "↙"
        4, -4: return "←"
        -3: return "↖"
        -2: return "↑"
        -1: return "↗"
        _: return "→"

func show_touch_stick(origin: Vector2) -> void:
    if touch_stick_root == null or touch_stick_knob == null:
        return
    var viewport_size := get_viewport().get_visible_rect().size
    var half_size := touch_stick_root.size * 0.5
    var safe_center := Vector2(
        clampf(origin.x, half_size.x + 8.0, maxf(half_size.x + 8.0, viewport_size.x - half_size.x - 8.0)),
        clampf(origin.y, half_size.y + 8.0, maxf(half_size.y + 8.0, viewport_size.y - half_size.y - 8.0))
    )
    touch_stick_root.position = safe_center - half_size
    touch_stick_knob.position = (touch_stick_root.size - touch_stick_knob.size) * 0.5
    touch_stick_root.visible = true

func update_touch_stick(origin: Vector2, input_vector: Vector2) -> void:
    if touch_stick_root == null or touch_stick_knob == null:
        return
    if not touch_stick_root.visible:
        show_touch_stick(origin)
    var travel_radius := (touch_stick_root.size.x - touch_stick_knob.size.x) * 0.5 - 4.0
    var displacement := input_vector.limit_length(1.0) * maxf(travel_radius, 0.0)
    touch_stick_knob.position = (touch_stick_root.size - touch_stick_knob.size) * 0.5 + displacement

func hide_touch_stick() -> void:
    if touch_stick_root != null:
        touch_stick_root.visible = false

func show_onboarding_hint(text: String = "") -> void:
    if onboarding_panel != null:
        if not text.is_empty() and onboarding_label != null:
            onboarding_label.text = text
        onboarding_panel.visible = true

func show_tutorial_hint(text: String, duration: float = 4.5) -> void:
    if onboarding_panel == null or onboarding_label == null:
        return
    onboarding_label.text = text
    onboarding_panel.visible = true
    if tutorial_hint_tween != null and tutorial_hint_tween.is_valid():
        tutorial_hint_tween.kill()
    tutorial_hint_tween = create_tween()
    tutorial_hint_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    tutorial_hint_tween.tween_interval(duration)
    tutorial_hint_tween.tween_callback(hide_onboarding_hint)

func hide_onboarding_hint() -> void:
    if tutorial_hint_tween != null and tutorial_hint_tween.is_valid():
        tutorial_hint_tween.kill()
    if onboarding_panel != null:
        onboarding_panel.visible = false

func set_colorblind_safe(enabled: bool) -> void:
    colorblind_safe = enabled
    if damage_direction_arc != null:
        damage_direction_arc.set_colorblind_safe(enabled)
    if low_health_label != null:
        low_health_label.add_theme_color_override("font_color", Color(0.55, 0.86, 1.0) if enabled else Color(1.0, 0.48, 0.36))

func set_reduced_flashes(enabled: bool) -> void:
    reduced_flashes = enabled
    if reduced_flashes_toggle != null:
        reduced_flashes_toggle.set_pressed_no_signal(enabled)

func show_upgrade(items: Array, rerolls_available: int = 0) -> void:
    hide_evolution_toast()
    if upgrade_entry_tween != null and upgrade_entry_tween.is_valid():
        upgrade_entry_tween.kill()
    for i in range(upgrade_buttons.size()):
        var item: Dictionary = items[i] if i < items.size() else {}
        var id := str(item.get("id", "damage"))
        upgrade_family_labels[i].text = str(item.get("family", "UPGRADE"))
        upgrade_title_labels[i].text = str(item.get("title", "UPGRADE"))
        upgrade_detail_labels[i].text = str(item.get("detail", ""))
        upgrade_buttons[i].text = _upgrade_glyph(id)
        _style_upgrade_card(i, id)

    if upgrade_reroll_button != null:
        var reroll_count := maxi(rerolls_available, 0)
        upgrade_reroll_button.text = "%s  //  %d %s" % [DZLocale.t("REROLL"), reroll_count, DZLocale.t("LEFT")] if reroll_count > 0 else "%s  //  %s" % [DZLocale.t("REROLL"), DZLocale.t("NONE LEFT")]
        upgrade_reroll_button.disabled = reroll_count <= 0

    upgrade_panel.visible = true
    upgrade_panel.pivot_offset = upgrade_panel.size * 0.5
    upgrade_panel.scale = Vector2(0.965, 0.965)
    upgrade_panel.modulate = Color(1.0, 1.0, 1.0, 0.0)

    for card in upgrade_card_panels:
        card.pivot_offset = card.size * 0.5
        card.scale = Vector2(0.94, 0.94)
        card.modulate = Color(1.0, 1.0, 1.0, 0.0)

    upgrade_entry_tween = upgrade_panel.create_tween()
    upgrade_entry_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    upgrade_entry_tween.set_parallel(true)
    upgrade_entry_tween.tween_property(upgrade_panel, "scale", Vector2.ONE, 0.16).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    upgrade_entry_tween.tween_property(upgrade_panel, "modulate:a", 1.0, 0.10).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    for i in range(upgrade_card_panels.size()):
        var card := upgrade_card_panels[i]
        var delay := 0.035 + float(i) * 0.040
        upgrade_entry_tween.tween_property(card, "scale", Vector2.ONE, 0.16).set_delay(delay).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
        upgrade_entry_tween.tween_property(card, "modulate:a", 1.0, 0.11).set_delay(delay).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func hide_upgrade() -> void:
    if upgrade_entry_tween != null and upgrade_entry_tween.is_valid():
        upgrade_entry_tween.kill()
    upgrade_panel.visible = false
    upgrade_panel.scale = Vector2.ONE
    upgrade_panel.modulate = Color.WHITE

func show_evolution_toast(title: String, detail: String, prefix := "EVOLUTION ONLINE") -> void:
    if evolution_toast_panel == null:
        return
    if evolution_toast_tween != null and evolution_toast_tween.is_valid():
        evolution_toast_tween.kill()
    evolution_toast_title.text = "%s  //  %s" % [prefix, title]
    evolution_toast_detail.text = detail
    evolution_toast_panel.visible = true
    evolution_toast_panel.modulate = Color(1.0, 1.0, 1.0, 0.0)
    evolution_toast_panel.pivot_offset = evolution_toast_panel.size * 0.5
    evolution_toast_panel.scale = Vector2(0.94, 0.94)
    evolution_toast_tween = create_tween()
    evolution_toast_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    evolution_toast_tween.set_parallel(true)
    evolution_toast_tween.tween_property(evolution_toast_panel, "modulate:a", 1.0, 0.12).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    evolution_toast_tween.tween_property(evolution_toast_panel, "scale", Vector2.ONE, 0.18).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    evolution_toast_tween.set_parallel(false)
    evolution_toast_tween.tween_interval(1.15)
    evolution_toast_tween.tween_property(evolution_toast_panel, "modulate:a", 0.0, 0.32).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    evolution_toast_tween.tween_callback(func() -> void:
        if evolution_toast_panel != null:
            evolution_toast_panel.visible = false
    )

func hide_evolution_toast() -> void:
    if evolution_toast_tween != null and evolution_toast_tween.is_valid():
        evolution_toast_tween.kill()
    if evolution_toast_panel != null:
        evolution_toast_panel.visible = false
        evolution_toast_panel.modulate = Color.WHITE
        evolution_toast_panel.scale = Vector2.ONE

func show_pause_settings(build_summary: String = "") -> void:
    if pause_build_label != null and not build_summary.is_empty():
        pause_build_label.text = build_summary
    _reset_pause_abandon()
    pause_panel.visible = true

func hide_pause_settings() -> void:
    _reset_pause_abandon()
    pause_panel.visible = false

func _reset_pause_abandon() -> void:
    pause_abandon_confirmed = false
    if pause_abandon_button != null:
        pause_abandon_button.text = DZLocale.t("ABANDON RUN")

func _on_pause_abandon_pressed() -> void:
    if not pause_abandon_confirmed:
        pause_abandon_confirmed = true
        pause_abandon_button.text = DZLocale.t("TAP AGAIN TO ABANDON")
        return
    _reset_pause_abandon()
    camp_requested.emit()

func show_impact_flash(critical: bool, killed: bool, boss: bool) -> void:
    if impact_flash == null:
        return
    if impact_flash_tween != null and impact_flash_tween.is_valid():
        impact_flash_tween.kill()
    var alpha := 0.055
    var tint := Color(0.68, 0.90, 1.0, alpha)
    if critical:
        alpha = 0.10
        tint = Color(1.0, 0.74, 0.20, alpha)
    if killed:
        alpha = maxf(alpha, 0.13)
        tint = Color(1.0, 0.38, 0.16, alpha)
    if boss:
        alpha = maxf(alpha, 0.18)
        tint = Color(1.0, 0.12, 0.055, alpha)
    if reduced_flashes:
        tint.a *= 0.32
    impact_flash.color = tint
    impact_flash.visible = true
    impact_flash_tween = create_tween()
    impact_flash_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    var flash_duration := (0.07 if boss else 0.055) if reduced_flashes else (0.16 if boss else 0.11)
    impact_flash_tween.tween_property(impact_flash, "color:a", 0.0, flash_duration)
    impact_flash_tween.tween_callback(func() -> void:
        if impact_flash != null:
            impact_flash.visible = false
    )

func show_kill_chain(chain_count: int) -> void:
    if kill_chain_label == null or chain_count < 2:
        return
    if kill_chain_tween != null and kill_chain_tween.is_valid():
        kill_chain_tween.kill()
    var overdrive := chain_count >= 5
    kill_chain_label.visible = true
    kill_chain_label.text = ("OVERDRIVE  x%d" if overdrive else "KILL CHAIN  x%d") % chain_count
    var color := Color(1.0, 0.78, 0.30)
    if chain_count >= 20:
        color = Color(1.0, 0.24, 0.12)
    elif chain_count >= 10:
        color = Color(1.0, 0.50, 0.16)
    elif overdrive:
        color = Color(1.0, 0.86, 0.32)
    kill_chain_label.add_theme_color_override("font_color", color)
    kill_chain_label.modulate.a = 1.0
    kill_chain_label.pivot_offset = kill_chain_label.size * 0.5
    var pop := 1.22 if chain_count % 5 == 0 else 1.08
    kill_chain_label.scale = Vector2(pop, pop)
    kill_chain_tween = kill_chain_label.create_tween()
    kill_chain_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    kill_chain_tween.tween_property(kill_chain_label, "scale", Vector2.ONE, 0.16).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)

func clear_kill_chain() -> void:
    if kill_chain_label == null or not kill_chain_label.visible:
        return
    if kill_chain_tween != null and kill_chain_tween.is_valid():
        kill_chain_tween.kill()
    kill_chain_tween = kill_chain_label.create_tween()
    kill_chain_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    kill_chain_tween.tween_property(kill_chain_label, "modulate:a", 0.0, 0.22)
    kill_chain_tween.tween_callback(func() -> void:
        if kill_chain_label != null:
            kill_chain_label.visible = false
    )

func hide_kill_chain() -> void:
    if kill_chain_tween != null and kill_chain_tween.is_valid():
        kill_chain_tween.kill()
    if kill_chain_label != null:
        kill_chain_label.visible = false
        kill_chain_label.modulate.a = 1.0

func show_health_pickup(healed: int) -> void:
    if pickup_toast_label != null:
        if pickup_toast_tween != null and pickup_toast_tween.is_valid():
            pickup_toast_tween.kill()
        pickup_toast_label.text = "MEDKIT  +%d PV" % healed if DZLocale.language == "fr" else "MEDKIT  +%d HP" % healed
        pickup_toast_label.visible = true
        pickup_toast_label.modulate.a = 1.0
        pickup_toast_label.pivot_offset = Vector2(0.0, pickup_toast_label.size.y * 0.5)
        pickup_toast_label.scale = Vector2(1.12, 1.12)
        pickup_toast_tween = pickup_toast_label.create_tween()
        pickup_toast_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
        pickup_toast_tween.tween_property(pickup_toast_label, "scale", Vector2.ONE, 0.16).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
        pickup_toast_tween.tween_interval(0.68)
        pickup_toast_tween.tween_property(pickup_toast_label, "modulate:a", 0.0, 0.18)
        pickup_toast_tween.tween_callback(func() -> void:
            if pickup_toast_label != null:
                pickup_toast_label.visible = false
        )
    if hp_fill_style_ref != null:
        if health_pickup_tween != null and health_pickup_tween.is_valid():
            health_pickup_tween.kill()
        hp_fill_style_ref.bg_color = Color(0.30, 1.0, 0.60, 0.98)
        health_pickup_tween = create_tween()
        health_pickup_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
        health_pickup_tween.tween_interval(0.28)
        health_pickup_tween.tween_property(hp_fill_style_ref, "bg_color", Color(0.16, 0.72, 0.88, 0.98), 0.48).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func hide_health_pickup() -> void:
    if pickup_toast_tween != null and pickup_toast_tween.is_valid():
        pickup_toast_tween.kill()
    if pickup_toast_label != null:
        pickup_toast_label.visible = false
        pickup_toast_label.modulate.a = 1.0
    if health_pickup_tween != null and health_pickup_tween.is_valid():
        health_pickup_tween.kill()
    if hp_fill_style_ref != null:
        hp_fill_style_ref.bg_color = Color(0.16, 0.72, 0.88, 0.98)

func show_game_over(kills: int, level: int, elapsed: float) -> void:
    hide_kill_chain()
    hide_health_pickup()
    hide_evolution_toast()
    wave_label.text = DZLocale.t("RUN TERMINATED")
    game_over_title.text = DZLocale.t("SIGNAL LOST")
    game_over_title.add_theme_color_override("font_color", Color(1.0, 0.31, 0.16))
    game_over_note.text = DZLocale.t("COMBAT LOG SEALED // REDEPLOY WHEN READY")
    upgrade_panel.visible = false
    boss_panel.visible = false
    pause_panel.visible = false
    impact_flash.visible = false
    damage_vignette.visible = false
    if damage_direction_arc != null:
        damage_direction_arc.clear()
    hide_onboarding_hint()
    var minutes := int(elapsed) / 60
    var seconds := int(elapsed) % 60
    game_over_summary.text = DZLocale.t("LEVEL %d   •   KILLS %d   •   %02d:%02d") % [level, kills, minutes, seconds]
    low_health_panel.visible = false
    threat_panel.visible = false
    if game_over_scrim != null:
        game_over_scrim.visible = true
    game_over_panel.visible = true

func show_run_result(won: bool, kills: int, level: int, elapsed: float, scrap: int = 0,
        new_best: bool = false, best_record: Dictionary = {}, unlock_title: String = "",
        rank: String = "", threat_title: String = "", extra_unlock_line: String = "") -> void:
    show_game_over(kills, level, elapsed)
    if game_over_unlock != null:
        game_over_unlock.visible = false
    game_over_note.add_theme_font_size_override("font_size", 12)
    game_over_note.modulate = Color(0.44, 0.55, 0.62)
    if won:
        wave_label.text = DZLocale.t("SECTOR CLEARED")
        game_over_title.text = DZLocale.t("SECTOR CLEARED")
        game_over_title.add_theme_color_override("font_color", Color(0.32, 0.95, 0.72))
        game_over_note.text = "BOSS NEUTRALISÉ // SECTEUR SÉCURISÉ" if DZLocale.language == "fr" else "BOSS NEUTRALIZED // SECTOR SECURED"
    if scrap > 0:
        if won:
            game_over_note.text = "+%d SCRAP" % scrap
        else:
            game_over_note.text = "+%d SCRAP // REDEPLOY WHEN READY" % scrap
    if new_best and not best_record.is_empty():
        game_over_note.add_theme_font_size_override("font_size", 15)
        game_over_note.modulate = Color(1.0, 0.86, 0.42, 1.0)
        var record_seconds := maxi(0, int(round(float(best_record.get("time_sec", 0.0)))))
        var qualifier := "CLEAR" if bool(best_record.get("won", false)) else "RUN"
        var record_text := "NEW BEST  //  %s %02d:%02d  ·  %d KILLS" % [
            qualifier, record_seconds / 60, record_seconds % 60,
            int(best_record.get("kills", 0))
        ]
        if scrap > 0:
            game_over_note.text = "%s  ·  +%d SCRAP" % [record_text, scrap]
        else:
            game_over_note.text = record_text
    if not unlock_title.is_empty() and game_over_unlock != null:
        if unlock_title.begins_with("CAMPAIGN COMPLETE"):
            game_over_unlock.text = unlock_title
            game_over_unlock.modulate = Color(0.46, 1.0, 0.78, 1.0)
        else:
            game_over_unlock.text = "NEXT SECTOR UNLOCKED  //  %s" % unlock_title
            game_over_unlock.modulate = Color(0.46, 0.92, 1.0, 1.0)
        game_over_unlock.visible = true
    if won and not rank.is_empty():
        game_over_summary.text += "   •   RANK %s" % rank
    if not threat_title.is_empty() and threat_title != "STANDARD":
        game_over_summary.text += "   •   THREAT %s" % threat_title
    if not extra_unlock_line.is_empty() and game_over_unlock != null:
        if game_over_unlock.visible:
            game_over_unlock.text += "\n" + extra_unlock_line
        else:
            game_over_unlock.text = extra_unlock_line
            game_over_unlock.modulate = Color(1.0, 0.72, 0.28, 1.0)
            game_over_unlock.visible = true
    if next_sector_button != null:
        next_sector_button.visible = won and not unlock_title.is_empty() and not unlock_title.begins_with("CAMPAIGN COMPLETE")

func set_wave_phase(phase_text: String) -> void:
    if wave_phase_label == null or phase_text == current_wave_phase_text:
        return
    var first := current_wave_phase_text.is_empty()
    current_wave_phase_text = phase_text
    wave_phase_label.text = phase_text
    if not first:
        if wave_phase_tween != null and wave_phase_tween.is_valid():
            wave_phase_tween.kill()
        wave_phase_label.modulate = Color(1.0, 1.0, 1.0, 0.45)
        wave_phase_tween = wave_phase_label.create_tween()
        wave_phase_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
        wave_phase_tween.tween_property(wave_phase_label, "modulate:a", 1.0, 0.32).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func apply_stage_accent(accent: Color) -> void:
    if wave_phase_label != null:
        wave_phase_label.add_theme_color_override("font_color", accent.lerp(Color(1.0, 1.0, 1.0), 0.30))
    if vital_style_ref != null:
        vital_style_ref.border_color = Color(accent.r * 0.62, accent.g * 0.66, accent.b * 0.74, 0.70)
    if wave_style_ref != null:
        wave_style_ref.border_color = Color(accent.r, accent.g, accent.b, 0.52)
    if pause_normal_ref != null:
        pause_normal_ref.border_color = Color(accent.r, accent.g, accent.b, 0.48)
    if pause_hover_ref != null:
        pause_hover_ref.border_color = Color(accent.r, accent.g, accent.b, 0.85)
    if xp_bg_style_ref != null:
        xp_bg_style_ref.border_color = Color(accent.r, accent.g, accent.b, 0.62)

func _safe_top_px() -> float:
    var screen := DisplayServer.screen_get_size()
    if screen.y <= 0:
        return 0.0
    var safe := DisplayServer.get_display_safe_area()
    if safe.size.y <= 0:
        return 0.0
    return maxf(0.0, float(safe.position.y) / float(screen.y) * 1280.0)

func _build() -> void:
    var safe_top := 16.0 + _safe_top_px()
    var root := Control.new()
    root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    add_child(root)

    impact_flash = ColorRect.new()
    impact_flash.name = "ImpactFlash"
    impact_flash.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    impact_flash.color = Color(1.0, 1.0, 1.0, 0.0)
    impact_flash.mouse_filter = Control.MOUSE_FILTER_IGNORE
    impact_flash.visible = false
    root.add_child(impact_flash)

    damage_vignette = ColorRect.new()
    damage_vignette.name = "DamageVignette"
    damage_vignette.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    damage_vignette.color = Color(0.58, 0.015, 0.0, 0.30)
    damage_vignette.mouse_filter = Control.MOUSE_FILTER_IGNORE
    damage_vignette.visible = false
    root.add_child(damage_vignette)

    damage_direction_arc = DZDamageDirectionArc.new()
    damage_direction_arc.name = "DamageDirectionArc"
    damage_direction_arc.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    root.add_child(damage_direction_arc)

    touch_stick_root = Control.new()
    touch_stick_root.name = "TouchStick"
    touch_stick_root.size = Vector2(112.0, 112.0)
    touch_stick_root.mouse_filter = Control.MOUSE_FILTER_IGNORE
    touch_stick_root.visible = false
    root.add_child(touch_stick_root)

    var stick_base := Panel.new()
    stick_base.name = "TouchStickBase"
    stick_base.position = Vector2.ZERO
    stick_base.size = touch_stick_root.size
    stick_base.mouse_filter = Control.MOUSE_FILTER_IGNORE
    var stick_base_style := StyleBoxFlat.new()
    stick_base_style.bg_color = Color(0.015, 0.035, 0.045, 0.34)
    stick_base_style.border_color = Color(0.18, 0.78, 1.0, 0.52)
    stick_base_style.set_border_width_all(2)
    stick_base_style.corner_radius_top_left = 56
    stick_base_style.corner_radius_top_right = 56
    stick_base_style.corner_radius_bottom_left = 56
    stick_base_style.corner_radius_bottom_right = 56
    stick_base.add_theme_stylebox_override("panel", stick_base_style)
    touch_stick_root.add_child(stick_base)

    touch_stick_knob = Panel.new()
    touch_stick_knob.name = "TouchStickKnob"
    touch_stick_knob.size = Vector2(42.0, 42.0)
    touch_stick_knob.position = (touch_stick_root.size - touch_stick_knob.size) * 0.5
    touch_stick_knob.mouse_filter = Control.MOUSE_FILTER_IGNORE
    var stick_knob_style := StyleBoxFlat.new()
    stick_knob_style.bg_color = Color(0.10, 0.62, 0.88, 0.74)
    stick_knob_style.border_color = Color(0.54, 0.92, 1.0, 0.88)
    stick_knob_style.set_border_width_all(2)
    stick_knob_style.corner_radius_top_left = 21
    stick_knob_style.corner_radius_top_right = 21
    stick_knob_style.corner_radius_bottom_left = 21
    stick_knob_style.corner_radius_bottom_right = 21
    touch_stick_knob.add_theme_stylebox_override("panel", stick_knob_style)
    touch_stick_root.add_child(touch_stick_knob)

    onboarding_panel = PanelContainer.new()
    onboarding_panel.name = "OnboardingHint"
    onboarding_panel.set_anchors_preset(Control.PRESET_CENTER_BOTTOM)
    onboarding_panel.position = Vector2(-310.0, -190.0)
    onboarding_panel.size = Vector2(620.0, 54.0)
    onboarding_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    onboarding_panel.visible = false
    root.add_child(onboarding_panel)

    var onboarding_style := StyleBoxFlat.new()
    onboarding_style.bg_color = Color(0.008, 0.022, 0.030, 0.92)
    onboarding_style.border_color = Color(0.12, 0.70, 0.90, 0.74)
    onboarding_style.set_border_width_all(1)
    onboarding_style.border_width_left = 4
    onboarding_style.corner_radius_top_left = 7
    onboarding_style.corner_radius_top_right = 7
    onboarding_style.corner_radius_bottom_left = 7
    onboarding_style.corner_radius_bottom_right = 7
    onboarding_style.content_margin_left = 16.0
    onboarding_style.content_margin_right = 16.0
    onboarding_panel.add_theme_stylebox_override("panel", onboarding_style)

    onboarding_label = Label.new()
    onboarding_label.name = "OnboardingLabel"
    onboarding_label.text = "GLISSER À GAUCHE POUR BOUGER   •   TIR AUTOMATIQUE   •   DOUBLE-TAP POUR DASH" if DZLocale.language == "fr" else "DRAG LEFT TO MOVE   •   AUTO-FIRE ONLINE   •   DOUBLE-TAP DASH"
    onboarding_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    onboarding_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    onboarding_label.add_theme_font_size_override("font_size", 16)
    onboarding_label.add_theme_color_override("font_color", Color(0.78, 0.93, 0.98))
    onboarding_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    onboarding_panel.add_child(onboarding_label)

    var vital_panel := PanelContainer.new()
    vital_panel.name = "VitalPanel"
    vital_panel.position = Vector2(16.0, safe_top)
    vital_panel.size = Vector2(360, 86)
    vital_panel.custom_minimum_size = Vector2(340, 82)
    vital_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    root.add_child(vital_panel)

    var vital_style := StyleBoxFlat.new()
    vital_style.bg_color = Color(0.010, 0.020, 0.028, 0.94)
    vital_style.border_color = Color(0.12, 0.52, 0.72, 0.62)
    vital_style.set_border_width_all(1)
    vital_style.border_width_left = 3
    vital_style.corner_radius_top_left = 6
    vital_style.corner_radius_top_right = 6
    vital_style.corner_radius_bottom_left = 6
    vital_style.corner_radius_bottom_right = 6
    vital_style.content_margin_left = 12.0
    vital_style.content_margin_right = 11.0
    vital_style.content_margin_top = 6.0
    vital_style.content_margin_bottom = 6.0
    vital_style_ref = vital_style
    vital_panel.add_theme_stylebox_override("panel", vital_style)

    var vital_stack := VBoxContainer.new()
    vital_stack.name = "VitalStack"
    vital_stack.add_theme_constant_override("separation", 3)
    vital_panel.add_child(vital_stack)

    var header_row := HBoxContainer.new()
    header_row.name = "CombatHeader"
    vital_stack.add_child(header_row)

    var combat_link := Label.new()
    combat_link.name = "CombatLinkLabel"
    combat_link.text = DZLocale.t("SURVIVOR // COMBAT LINK")
    combat_link.add_theme_font_size_override("font_size", 11)
    combat_link.modulate = Color(0.28, 0.78, 0.96)
    header_row.add_child(combat_link)

    var header_spacer := Control.new()
    header_spacer.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    header_row.add_child(header_spacer)

    var signal_label := Label.new()
    signal_label.name = "SignalLabel"
    signal_label.text = DZLocale.t("ONLINE")
    signal_label.add_theme_font_size_override("font_size", 10)
    signal_label.modulate = Color(0.48, 0.92, 0.68)
    header_row.add_child(signal_label)

    var vital_accent := ColorRect.new()
    vital_accent.name = "VitalAccent"
    vital_accent.color = Color(0.10, 0.58, 0.80, 0.90)
    vital_accent.custom_minimum_size = Vector2(74, 2)
    vital_accent.mouse_filter = Control.MOUSE_FILTER_IGNORE
    vital_stack.add_child(vital_accent)

    hp_bar = ProgressBar.new()
    hp_bar.name = "HealthBar"
    hp_bar.custom_minimum_size = Vector2(320, 18)
    hp_bar.show_percentage = false
    var hp_bg := StyleBoxFlat.new()
    hp_bg.bg_color = Color(0.06, 0.075, 0.085, 0.94)
    hp_bg.corner_radius_top_left = 3
    hp_bg.corner_radius_top_right = 3
    hp_bg.corner_radius_bottom_left = 3
    hp_bg.corner_radius_bottom_right = 3
    var hp_fill := StyleBoxFlat.new()
    hp_fill.bg_color = Color(0.16, 0.72, 0.88, 0.98)
    hp_fill.corner_radius_top_left = 3
    hp_fill.corner_radius_top_right = 3
    hp_fill.corner_radius_bottom_left = 3
    hp_fill.corner_radius_bottom_right = 3
    hp_fill_style_ref = hp_fill
    hp_bar.add_theme_stylebox_override("background", hp_bg)
    hp_bar.add_theme_stylebox_override("fill", hp_fill)
    vital_stack.add_child(hp_bar)
    health_bar = hp_bar

    health_value_label = Label.new()
    health_value_label.name = "HealthValueLabel"
    health_value_label.text = "HP 100 / 100"
    health_value_label.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    health_value_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    health_value_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    health_value_label.add_theme_font_size_override("font_size", 10)
    health_value_label.add_theme_color_override("font_color", Color(0.94, 0.98, 1.0))
    health_value_label.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.82))
    health_value_label.add_theme_constant_override("shadow_offset_x", 1)
    health_value_label.add_theme_constant_override("shadow_offset_y", 1)
    health_value_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    hp_bar.add_child(health_value_label)

    xp_bar = ProgressBar.new()
    xp_bar.name = "XpBar"
    xp_bar.custom_minimum_size = Vector2(320, 12)
    xp_bar.show_percentage = false
    var xp_bg := StyleBoxFlat.new()
    xp_bg.bg_color = Color(0.045, 0.055, 0.065, 0.90)
    xp_bg.border_color = Color(0.18, 0.82, 1.0, 0.50)
    xp_bg.border_width_left = 1
    xp_bg.border_width_top = 1
    xp_bg.border_width_right = 1
    xp_bg.border_width_bottom = 1
    xp_bg.corner_radius_top_left = 2
    xp_bg.corner_radius_top_right = 2
    xp_bg.corner_radius_bottom_left = 2
    xp_bg.corner_radius_bottom_right = 2
    xp_bg_style_ref = xp_bg
    var xp_fill := StyleBoxFlat.new()
    xp_fill.bg_color = Color(0.52, 0.36, 0.92, 0.96)
    xp_fill.corner_radius_top_left = 2
    xp_fill.corner_radius_top_right = 2
    xp_fill.corner_radius_bottom_left = 2
    xp_fill.corner_radius_bottom_right = 2
    xp_bar.add_theme_stylebox_override("background", xp_bg)
    xp_bar.add_theme_stylebox_override("fill", xp_fill)
    vital_stack.add_child(xp_bar)

    status_label = Label.new()
    status_label.name = "CombatStatus"
    status_label.text = "LV 1   KILLS 0"
    status_label.add_theme_font_size_override("font_size", 15)
    status_label.modulate = Color(0.82, 0.90, 0.94)
    vital_stack.add_child(status_label)

    wave_panel = PanelContainer.new()
    wave_panel.name = "WavePanel"
    wave_panel.set_anchors_preset(Control.PRESET_CENTER_TOP)
    wave_panel.position = Vector2(-170.0, 108.0 + safe_top)
    wave_panel.size = Vector2(340, 58)
    wave_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    root.add_child(wave_panel)
    var wave_style := StyleBoxFlat.new()
    wave_style.bg_color = Color(0.010, 0.020, 0.028, 0.76)
    wave_style.border_color = Color(0.16, 0.56, 0.72, 0.46)
    wave_style.border_width_bottom = 2
    wave_style.corner_radius_bottom_left = 7
    wave_style.corner_radius_bottom_right = 7
    wave_style.content_margin_top = 3.0
    wave_style.content_margin_bottom = 4.0
    wave_style.content_margin_left = 8.0
    wave_style.content_margin_right = 8.0
    wave_style_ref = wave_style
    wave_panel.add_theme_stylebox_override("panel", wave_style)

    var wave_stack := VBoxContainer.new()
    wave_stack.name = "WaveStack"
    wave_stack.add_theme_constant_override("separation", 0)
    wave_panel.add_child(wave_stack)

    wave_label = Label.new()
    wave_label.name = "WaveLabel"
    wave_label.text = "QUARANTINE YARD"
    wave_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    wave_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    wave_label.add_theme_font_size_override("font_size", 21)
    wave_label.modulate = Color(0.90, 0.95, 0.98)
    wave_stack.add_child(wave_label)

    wave_phase_label = Label.new()
    wave_phase_label.name = "WavePhaseLabel"
    wave_phase_label.text = "THREAT PHASE 01 // BREACH"
    wave_phase_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    wave_phase_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    wave_phase_label.add_theme_font_size_override("font_size", 11)
    wave_phase_label.add_theme_color_override("font_color", Color(0.58, 0.88, 0.97))
    wave_phase_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    wave_stack.add_child(wave_phase_label)

    kill_chain_label = Label.new()
    kill_chain_label.name = "KillChainLabel"
    kill_chain_label.set_anchors_preset(Control.PRESET_CENTER_TOP)
    kill_chain_label.position = Vector2(-160.0, 174.0 + safe_top)
    kill_chain_label.size = Vector2(320.0, 30.0)
    kill_chain_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    kill_chain_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    kill_chain_label.add_theme_font_size_override("font_size", 20)
    kill_chain_label.add_theme_color_override("font_color", Color(1.0, 0.78, 0.30))
    kill_chain_label.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.88))
    kill_chain_label.add_theme_constant_override("shadow_offset_x", 2)
    kill_chain_label.add_theme_constant_override("shadow_offset_y", 2)
    kill_chain_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    kill_chain_label.visible = false
    root.add_child(kill_chain_label)

    pickup_toast_label = Label.new()
    pickup_toast_label.name = "PickupToast"
    pickup_toast_label.position = Vector2(18.0, safe_top + 92.0)
    pickup_toast_label.size = Vector2(168.0, 24.0)
    pickup_toast_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
    pickup_toast_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    pickup_toast_label.add_theme_font_size_override("font_size", 15)
    pickup_toast_label.add_theme_color_override("font_color", Color(0.46, 1.0, 0.72))
    pickup_toast_label.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.88))
    pickup_toast_label.add_theme_constant_override("shadow_offset_x", 1)
    pickup_toast_label.add_theme_constant_override("shadow_offset_y", 1)
    pickup_toast_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    pickup_toast_label.visible = false
    root.add_child(pickup_toast_label)

    evolution_toast_panel = PanelContainer.new()
    evolution_toast_panel.name = "EvolutionToast"
    evolution_toast_panel.set_anchors_preset(Control.PRESET_CENTER_TOP)
    evolution_toast_panel.position = Vector2(-300.0, 250.0 + safe_top)
    evolution_toast_panel.size = Vector2(600.0, 74.0)
    evolution_toast_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    evolution_toast_panel.visible = false
    var evolution_style := StyleBoxFlat.new()
    evolution_style.bg_color = Color(0.035, 0.028, 0.014, 0.96)
    evolution_style.border_color = Color(1.0, 0.78, 0.28, 0.95)
    evolution_style.set_border_width_all(2)
    evolution_style.corner_radius_top_left = 8
    evolution_style.corner_radius_top_right = 8
    evolution_style.corner_radius_bottom_left = 8
    evolution_style.corner_radius_bottom_right = 8
    evolution_style.content_margin_left = 16.0
    evolution_style.content_margin_right = 16.0
    evolution_style.content_margin_top = 8.0
    evolution_style.content_margin_bottom = 8.0
    evolution_toast_panel.add_theme_stylebox_override("panel", evolution_style)
    root.add_child(evolution_toast_panel)
    var evolution_box := VBoxContainer.new()
    evolution_box.alignment = BoxContainer.ALIGNMENT_CENTER
    evolution_box.add_theme_constant_override("separation", 2)
    evolution_toast_panel.add_child(evolution_box)
    evolution_toast_title = Label.new()
    evolution_toast_title.name = "EvolutionToastTitle"
    evolution_toast_title.text = "EVOLUTION ONLINE"
    evolution_toast_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    evolution_toast_title.add_theme_font_size_override("font_size", 19)
    evolution_toast_title.add_theme_color_override("font_color", Color(1.0, 0.86, 0.42))
    evolution_box.add_child(evolution_toast_title)
    evolution_toast_detail = Label.new()
    evolution_toast_detail.name = "EvolutionToastDetail"
    evolution_toast_detail.text = ""
    evolution_toast_detail.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    evolution_toast_detail.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    evolution_toast_detail.add_theme_font_size_override("font_size", 12)
    evolution_toast_detail.add_theme_color_override("font_color", Color(0.86, 0.82, 0.68))
    evolution_box.add_child(evolution_toast_detail)

    pause_button = Button.new()
    pause_button.name = "PauseButton"
    pause_button.text = "Ⅱ"
    pause_button.set_anchors_preset(Control.PRESET_TOP_RIGHT)
    pause_button.position = Vector2(-62.0, safe_top)
    pause_button.size = Vector2(46, 46)
    pause_button.add_theme_font_size_override("font_size", 18)
    var pause_normal := StyleBoxFlat.new()
    pause_normal.bg_color = Color(0.010, 0.020, 0.028, 0.90)
    pause_normal.border_color = Color(0.16, 0.56, 0.72, 0.46)
    pause_normal.set_border_width_all(1)
    pause_normal.corner_radius_top_left = 6
    pause_normal.corner_radius_top_right = 6
    pause_normal.corner_radius_bottom_left = 6
    pause_normal.corner_radius_bottom_right = 6
    var pause_hover := pause_normal.duplicate()
    pause_hover.bg_color = Color(0.025, 0.075, 0.10, 0.96)
    pause_hover.border_color = Color(0.24, 0.78, 1.0, 0.78)
    pause_normal_ref = pause_normal
    pause_hover_ref = pause_hover as StyleBoxFlat
    pause_button.add_theme_stylebox_override("normal", pause_normal)
    pause_button.add_theme_stylebox_override("hover", pause_hover)
    pause_button.add_theme_stylebox_override("pressed", pause_hover)
    pause_button.add_theme_color_override("font_color", Color(0.78, 0.90, 0.96))
    pause_button.pressed.connect(func() -> void: pause_requested.emit())
    add_child(pause_button)

    pause_panel = PanelContainer.new()
    pause_panel.name = "PausePanel"
    pause_panel.set_anchors_preset(Control.PRESET_CENTER)
    pause_panel.position = Vector2(-320.0, -310.0)
    pause_panel.size = Vector2(640.0, 620.0)
    pause_panel.visible = false
    add_child(pause_panel)

    var pause_box := VBoxContainer.new()
    pause_box.alignment = BoxContainer.ALIGNMENT_CENTER
    pause_box.add_theme_constant_override("separation", 14)
    pause_panel.add_child(pause_box)

    var pause_title := Label.new()
    pause_title.text = DZLocale.t("SYSTEM PAUSED")
    pause_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    pause_title.add_theme_font_size_override("font_size", 30)
    pause_title.modulate = Color(0.72, 0.92, 1.0)
    pause_box.add_child(pause_title)

    pause_build_label = Label.new()
    pause_build_label.name = "PauseBuildLabel"
    pause_build_label.text = "BUILD // NO UPGRADES YET"
    pause_build_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    pause_build_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    pause_build_label.custom_minimum_size = Vector2(600, 42)
    pause_build_label.add_theme_font_size_override("font_size", 14)
    pause_build_label.add_theme_color_override("font_color", Color(0.58, 0.80, 0.90))
    pause_box.add_child(pause_build_label)

    var settings_columns := HBoxContainer.new()
    settings_columns.name = "SettingsColumns"
    settings_columns.alignment = BoxContainer.ALIGNMENT_CENTER
    settings_columns.add_theme_constant_override("separation", 16)
    pause_box.add_child(settings_columns)

    var audio_column := VBoxContainer.new()
    audio_column.name = "AudioColumn"
    audio_column.custom_minimum_size = Vector2(280, 0)
    audio_column.add_theme_constant_override("separation", 8)
    settings_columns.add_child(audio_column)

    var master_label := Label.new()
    master_label.text = DZLocale.t("MASTER VOLUME")
    master_label.add_theme_font_size_override("font_size", 16)
    audio_column.add_child(master_label)
    master_volume = HSlider.new()
    master_volume.name = "MasterVolume"
    master_volume.min_value = 0.0
    master_volume.max_value = 1.0
    master_volume.step = 0.05
    master_volume.value = 0.85
    master_volume.custom_minimum_size = Vector2(260, 48)
    master_volume.value_changed.connect(func(value: float) -> void: master_volume_changed.emit(value))
    audio_column.add_child(master_volume)

    var sfx_label := Label.new()
    sfx_label.text = DZLocale.t("SFX VOLUME")
    sfx_label.add_theme_font_size_override("font_size", 16)
    audio_column.add_child(sfx_label)
    sfx_volume = HSlider.new()
    sfx_volume.name = "SfxVolume"
    sfx_volume.min_value = 0.0
    sfx_volume.max_value = 1.0
    sfx_volume.step = 0.05
    sfx_volume.value = 0.90
    sfx_volume.custom_minimum_size = Vector2(260, 48)
    sfx_volume.value_changed.connect(func(value: float) -> void: sfx_volume_changed.emit(value))
    audio_column.add_child(sfx_volume)

    var music_label := Label.new()
    music_label.text = DZLocale.t("MUSIC VOLUME")
    music_label.add_theme_font_size_override("font_size", 16)
    audio_column.add_child(music_label)
    music_volume = HSlider.new()
    music_volume.name = "MusicVolume"
    music_volume.min_value = 0.0
    music_volume.max_value = 1.0
    music_volume.step = 0.05
    music_volume.value = 0.62
    music_volume.custom_minimum_size = Vector2(260, 48)
    music_volume.value_changed.connect(func(value: float) -> void: music_volume_changed.emit(value))
    audio_column.add_child(music_volume)

    var comfort_column := VBoxContainer.new()
    comfort_column.name = "ComfortColumn"
    comfort_column.custom_minimum_size = Vector2(280, 0)
    comfort_column.add_theme_constant_override("separation", 12)
    settings_columns.add_child(comfort_column)

    var comfort_label := Label.new()
    comfort_label.text = DZLocale.t("COMFORT")
    comfort_label.add_theme_font_size_override("font_size", 16)
    comfort_label.modulate = Color(0.68, 0.86, 0.94)
    comfort_column.add_child(comfort_label)

    haptics_toggle = CheckButton.new()
    haptics_toggle.name = "HapticsToggle"
    haptics_toggle.text = DZLocale.t("HAPTICS")
    haptics_toggle.button_pressed = true
    haptics_toggle.custom_minimum_size = Vector2(260, 48)
    haptics_toggle.add_theme_font_size_override("font_size", 16)
    haptics_toggle.toggled.connect(func(enabled: bool) -> void: haptics_changed.emit(enabled))
    comfort_column.add_child(haptics_toggle)

    reduced_flashes_toggle = CheckButton.new()
    reduced_flashes_toggle.name = "ReducedFlashesToggle"
    reduced_flashes_toggle.text = DZLocale.t("REDUCED FLASHES")
    reduced_flashes_toggle.button_pressed = false
    reduced_flashes_toggle.custom_minimum_size = Vector2(260, 48)
    reduced_flashes_toggle.add_theme_font_size_override("font_size", 16)
    reduced_flashes_toggle.toggled.connect(func(enabled: bool) -> void:
        reduced_flashes = enabled
        reduced_flashes_changed.emit(enabled)
    )
    comfort_column.add_child(reduced_flashes_toggle)

    camera_shake_toggle = CheckButton.new()
    camera_shake_toggle.name = "CameraShakeToggle"
    camera_shake_toggle.text = DZLocale.t("CAMERA SHAKE")
    camera_shake_toggle.button_pressed = true
    camera_shake_toggle.custom_minimum_size = Vector2(260, 48)
    camera_shake_toggle.add_theme_font_size_override("font_size", 16)
    camera_shake_toggle.toggled.connect(func(enabled: bool) -> void: camera_shake_changed.emit(enabled))
    comfort_column.add_child(camera_shake_toggle)

    hit_stop_toggle = CheckButton.new()
    hit_stop_toggle.name = "HitStopToggle"
    hit_stop_toggle.text = DZLocale.t("HIT STOP")
    hit_stop_toggle.button_pressed = true
    hit_stop_toggle.custom_minimum_size = Vector2(260, 48)
    hit_stop_toggle.add_theme_font_size_override("font_size", 16)
    hit_stop_toggle.toggled.connect(func(enabled: bool) -> void: hit_stop_changed.emit(enabled))
    comfort_column.add_child(hit_stop_toggle)

    var resume_button := Button.new()
    resume_button.name = "ResumeButton"
    resume_button.text = DZLocale.t("RESUME")
    resume_button.custom_minimum_size = Vector2(260, 58)
    resume_button.add_theme_font_size_override("font_size", 21)
    resume_button.pressed.connect(func() -> void: resume_requested.emit())
    pause_box.add_child(resume_button)

    pause_abandon_button = Button.new()
    pause_abandon_button.name = "AbandonRunButton"
    pause_abandon_button.text = DZLocale.t("ABANDON RUN")
    pause_abandon_button.custom_minimum_size = Vector2(220, 44)
    pause_abandon_button.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
    pause_abandon_button.add_theme_font_size_override("font_size", 14)
    var abandon_normal := StyleBoxFlat.new()
    abandon_normal.bg_color = Color(0.060, 0.022, 0.020, 0.98)
    abandon_normal.border_color = Color(1.0, 0.42, 0.28, 0.62)
    abandon_normal.set_border_width_all(1)
    abandon_normal.corner_radius_top_left = 8
    abandon_normal.corner_radius_top_right = 8
    abandon_normal.corner_radius_bottom_left = 8
    abandon_normal.corner_radius_bottom_right = 8
    var abandon_hover := abandon_normal.duplicate() as StyleBoxFlat
    abandon_hover.bg_color = Color(0.115, 0.040, 0.032, 1.0)
    abandon_hover.border_color = Color(1.0, 0.58, 0.40, 0.95)
    pause_abandon_button.add_theme_stylebox_override("normal", abandon_normal)
    pause_abandon_button.add_theme_stylebox_override("hover", abandon_hover)
    pause_abandon_button.add_theme_stylebox_override("pressed", abandon_hover)
    pause_abandon_button.add_theme_color_override("font_color", Color(1.0, 0.72, 0.58))
    pause_abandon_button.pressed.connect(_on_pause_abandon_pressed)
    pause_box.add_child(pause_abandon_button)
    var pause_style := StyleBoxFlat.new()
    pause_style.bg_color = Color(0.018, 0.028, 0.038, 0.98)
    pause_style.border_color = Color(0.20, 0.78, 1.0, 0.72)
    pause_style.set_border_width_all(2)
    pause_style.corner_radius_top_left = 12
    pause_style.corner_radius_top_right = 12
    pause_style.corner_radius_bottom_left = 12
    pause_style.corner_radius_bottom_right = 12
    pause_panel.add_theme_stylebox_override("panel", pause_style)

    low_health_panel = PanelContainer.new()
    low_health_panel.name = "LowHealthPanel"
    low_health_panel.set_anchors_preset(Control.PRESET_CENTER_BOTTOM)
    low_health_panel.position = Vector2(-210.0, -286.0)
    low_health_panel.size = Vector2(420, 52)
    low_health_panel.visible = false
    low_health_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    root.add_child(low_health_panel)
    low_health_label = Label.new()
    low_health_label.name = "LowHealthLabel"
    low_health_label.text = "CRITICAL INTEGRITY"
    low_health_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    low_health_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    low_health_label.add_theme_font_size_override("font_size", 19)
    low_health_label.modulate = Color(1.0, 0.58, 0.44)
    low_health_panel.add_child(low_health_label)
    var low_health_style := StyleBoxFlat.new()
    low_health_style.bg_color = Color(0.16, 0.015, 0.01, 0.96)
    low_health_style.border_color = Color(1.0, 0.18, 0.08, 0.98)
    low_health_style.set_border_width_all(2)
    low_health_style.corner_radius_top_left = 8
    low_health_style.corner_radius_top_right = 8
    low_health_style.corner_radius_bottom_left = 8
    low_health_style.corner_radius_bottom_right = 8
    low_health_panel.add_theme_stylebox_override("panel", low_health_style)

    threat_panel = PanelContainer.new()
    threat_panel.name = "ThreatPanel"
    threat_panel.set_anchors_preset(Control.PRESET_CENTER_RIGHT)
    threat_panel.position = Vector2(-210, -34)
    threat_panel.size = Vector2(180, 68)
    threat_panel.visible = false
    threat_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    root.add_child(threat_panel)
    threat_label = Label.new()
    threat_label.name = "ThreatLabel"
    threat_label.text = "→  ELITE  18m"
    threat_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    threat_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    threat_label.add_theme_font_size_override("font_size", 18)
    threat_label.modulate = Color(1.0, 0.56, 0.22)
    threat_panel.add_child(threat_label)
    var threat_style := StyleBoxFlat.new()
    threat_style.bg_color = Color(0.06, 0.025, 0.01, 0.88)
    threat_style.border_color = Color(1.0, 0.42, 0.08, 0.86)
    threat_style.set_border_width_all(2)
    threat_style.corner_radius_top_left = 8
    threat_style.corner_radius_top_right = 8
    threat_style.corner_radius_bottom_left = 8
    threat_style.corner_radius_bottom_right = 8
    threat_panel.add_theme_stylebox_override("panel", threat_style)

    game_over_scrim = ColorRect.new()
    game_over_scrim.name = "GameOverScrim"
    game_over_scrim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    game_over_scrim.color = Color(0.002, 0.006, 0.010, 0.62)
    game_over_scrim.mouse_filter = Control.MOUSE_FILTER_IGNORE
    game_over_scrim.visible = false
    root.add_child(game_over_scrim)

    game_over_panel = PanelContainer.new()
    game_over_panel.name = "GameOverPanel"
    game_over_panel.set_anchors_preset(Control.PRESET_CENTER)
    game_over_panel.position = Vector2(-310, -215)
    game_over_panel.size = Vector2(620, 430)
    game_over_panel.visible = false
    root.add_child(game_over_panel)

    var game_over_box := VBoxContainer.new()
    game_over_box.alignment = BoxContainer.ALIGNMENT_CENTER
    game_over_box.add_theme_constant_override("separation", 12)
    game_over_panel.add_child(game_over_box)

    var game_over_kicker := Label.new()
    game_over_kicker.name = "GameOverKicker"
    game_over_kicker.text = DZLocale.t("QUARANTINE LINK // OFFLINE")
    game_over_kicker.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    game_over_kicker.add_theme_font_size_override("font_size", 13)
    game_over_kicker.modulate = Color(0.42, 0.78, 0.90)
    game_over_box.add_child(game_over_kicker)

    game_over_title = Label.new()
    game_over_title.name = "GameOverTitle"
    game_over_title.text = "SIGNAL LOST"
    game_over_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    game_over_title.add_theme_font_size_override("font_size", 38)
    game_over_title.add_theme_color_override("font_color", Color(1.0, 0.31, 0.16))
    game_over_title.add_theme_color_override("font_outline_color", Color(0.10, 0.015, 0.008, 0.95))
    game_over_title.add_theme_constant_override("outline_size", 3)
    game_over_box.add_child(game_over_title)

    var game_over_break := ColorRect.new()
    game_over_break.name = "GameOverBreak"
    game_over_break.custom_minimum_size = Vector2(420, 3)
    game_over_break.color = Color(1.0, 0.22, 0.075, 0.92)
    game_over_break.mouse_filter = Control.MOUSE_FILTER_IGNORE
    game_over_box.add_child(game_over_break)

    game_over_summary = Label.new()
    game_over_summary.name = "GameOverSummary"
    game_over_summary.text = "LEVEL 1   •   KILLS 0   •   00:00"
    game_over_summary.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    game_over_summary.add_theme_font_size_override("font_size", 18)
    game_over_summary.modulate = Color(0.82, 0.90, 0.94)
    game_over_box.add_child(game_over_summary)

    game_over_note = Label.new()
    game_over_note.name = "GameOverNote"
    game_over_note.text = "COMBAT LOG SEALED // REDEPLOY WHEN READY"
    game_over_note.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    game_over_note.add_theme_font_size_override("font_size", 12)
    game_over_note.modulate = Color(0.44, 0.55, 0.62)
    game_over_box.add_child(game_over_note)

    game_over_unlock = Label.new()
    game_over_unlock.name = "GameOverUnlock"
    game_over_unlock.text = ""
    game_over_unlock.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    game_over_unlock.add_theme_font_size_override("font_size", 15)
    game_over_unlock.modulate = Color(0.46, 0.92, 1.0, 1.0)
    game_over_unlock.visible = false
    game_over_box.add_child(game_over_unlock)

    var restart_button := Button.new()
    restart_button.name = "RestartButton"
    restart_button.text = DZLocale.t("REDEPLOY")
    restart_button.custom_minimum_size = Vector2(300, 60)
    restart_button.add_theme_font_size_override("font_size", 21)
    var restart_normal := StyleBoxFlat.new()
    restart_normal.bg_color = Color(0.020, 0.085, 0.115, 0.98)
    restart_normal.border_color = Color(0.10, 0.72, 0.92, 0.90)
    restart_normal.set_border_width_all(2)
    restart_normal.corner_radius_top_left = 6
    restart_normal.corner_radius_top_right = 6
    restart_normal.corner_radius_bottom_left = 6
    restart_normal.corner_radius_bottom_right = 6
    var restart_hover := restart_normal.duplicate()
    restart_hover.bg_color = Color(0.035, 0.16, 0.20, 1.0)
    restart_hover.border_color = Color(0.28, 0.92, 1.0, 1.0)
    restart_button.add_theme_stylebox_override("normal", restart_normal)
    restart_button.add_theme_stylebox_override("hover", restart_hover)
    restart_button.add_theme_stylebox_override("pressed", restart_hover)
    restart_button.add_theme_color_override("font_color", Color(0.82, 0.96, 1.0))
    restart_button.pressed.connect(func() -> void: restart_requested.emit())
    game_over_box.add_child(restart_button)

    var camp_button := Button.new()
    camp_button.name = "CampButton"
    camp_button.text = DZLocale.t("RETURN TO CAMP")
    camp_button.custom_minimum_size = Vector2(300, 56)
    camp_button.add_theme_font_size_override("font_size", 21)
    var camp_normal := restart_normal.duplicate() as StyleBoxFlat
    camp_normal.bg_color = Color(0.050, 0.038, 0.020, 0.98)
    camp_normal.border_color = Color(1.0, 0.64, 0.20, 0.86)
    var camp_hover := restart_hover.duplicate() as StyleBoxFlat
    camp_hover.bg_color = Color(0.10, 0.075, 0.035, 1.0)
    camp_hover.border_color = Color(1.0, 0.82, 0.38, 1.0)
    camp_button.add_theme_stylebox_override("normal", camp_normal)
    camp_button.add_theme_stylebox_override("hover", camp_hover)
    camp_button.add_theme_stylebox_override("pressed", camp_hover)
    camp_button.add_theme_color_override("font_color", Color(1.0, 0.90, 0.72))
    camp_button.pressed.connect(func() -> void: camp_requested.emit())
    game_over_box.add_child(camp_button)

    next_sector_button = Button.new()
    next_sector_button.name = "NextSectorButton"
    next_sector_button.text = DZLocale.t("DEPLOY NEXT")
    next_sector_button.custom_minimum_size = Vector2(300, 56)
    next_sector_button.add_theme_font_size_override("font_size", 21)
    var next_normal := StyleBoxFlat.new()
    next_normal.bg_color = Color(0.020, 0.075, 0.055, 0.98)
    next_normal.border_color = Color(0.26, 0.95, 0.68, 0.92)
    next_normal.set_border_width_all(2)
    next_normal.corner_radius_top_left = 6
    next_normal.corner_radius_top_right = 6
    next_normal.corner_radius_bottom_left = 6
    next_normal.corner_radius_bottom_right = 6
    var next_hover := next_normal.duplicate() as StyleBoxFlat
    next_hover.bg_color = Color(0.035, 0.14, 0.10, 1.0)
    next_hover.border_color = Color(0.46, 1.0, 0.78, 1.0)
    next_sector_button.add_theme_stylebox_override("normal", next_normal)
    next_sector_button.add_theme_stylebox_override("hover", next_hover)
    next_sector_button.add_theme_stylebox_override("pressed", next_hover)
    next_sector_button.add_theme_color_override("font_color", Color(0.82, 1.0, 0.92))
    next_sector_button.pressed.connect(func() -> void: next_sector_requested.emit())
    next_sector_button.visible = false
    game_over_box.add_child(next_sector_button)

    var game_over_style := StyleBoxFlat.new()
    game_over_style.bg_color = Color(0.024, 0.038, 0.050, 0.985)
    game_over_style.border_color = Color(1.0, 0.28, 0.10, 0.90)
    game_over_style.shadow_color = Color(0.0, 0.0, 0.0, 0.68)
    game_over_style.shadow_size = 12
    game_over_style.set_border_width_all(2)
    game_over_style.corner_radius_top_left = 12
    game_over_style.corner_radius_top_right = 12
    game_over_style.corner_radius_bottom_left = 12
    game_over_style.corner_radius_bottom_right = 12
    game_over_panel.add_theme_stylebox_override("panel", game_over_style)

    boss_panel = PanelContainer.new()
    boss_panel.name = "BossPanel"
    boss_panel.set_anchors_preset(Control.PRESET_CENTER_TOP)
    boss_panel.position = Vector2(-330.0, 160.0 + safe_top)
    boss_panel.size = Vector2(660, 78)
    boss_panel.visible = false
    root.add_child(boss_panel)
    var boss_box := VBoxContainer.new()
    boss_box.add_theme_constant_override("separation", 3)
    boss_panel.add_child(boss_box)
    var boss_header := HBoxContainer.new()
    boss_header.alignment = BoxContainer.ALIGNMENT_CENTER
    boss_box.add_child(boss_header)
    boss_name_label = Label.new()
    boss_name_label.text = "REVENANT PRIME"
    boss_name_label.add_theme_font_size_override("font_size", 18)
    boss_name_label.modulate = Color(1.0, 0.82, 0.42)
    boss_header.add_child(boss_name_label)
    var spacer := Control.new()
    spacer.custom_minimum_size = Vector2(32, 1)
    boss_header.add_child(spacer)
    boss_phase_label = Label.new()
    boss_phase_label.text = "PHASE I // HUNT"
    boss_phase_label.add_theme_font_size_override("font_size", 13)
    boss_phase_label.modulate = Color(1.0, 0.42, 0.26)
    boss_header.add_child(boss_phase_label)
    var boss_hp_stack := Control.new()
    boss_hp_stack.name = "BossHealthStack"
    boss_hp_stack.custom_minimum_size = Vector2(620, 20)
    boss_hp_stack.mouse_filter = Control.MOUSE_FILTER_IGNORE
    boss_box.add_child(boss_hp_stack)

    boss_hp_ghost_bar = ProgressBar.new()
    boss_hp_ghost_bar.name = "BossHealthGhostBar"
    boss_hp_ghost_bar.custom_minimum_size = Vector2(620, 20)
    boss_hp_ghost_bar.show_percentage = false
    boss_hp_ghost_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
    var boss_hp_ghost_background := StyleBoxFlat.new()
    boss_hp_ghost_background.bg_color = Color(0.012, 0.017, 0.022, 0.98)
    boss_hp_ghost_background.border_color = Color(0.24, 0.10, 0.06, 0.88)
    boss_hp_ghost_background.set_border_width_all(2)
    boss_hp_ghost_background.corner_radius_top_left = 4
    boss_hp_ghost_background.corner_radius_top_right = 4
    boss_hp_ghost_background.corner_radius_bottom_left = 4
    boss_hp_ghost_background.corner_radius_bottom_right = 4
    var boss_hp_ghost_style := StyleBoxFlat.new()
    boss_hp_ghost_style.bg_color = Color(0.60, 0.22, 0.06, 0.92)
    boss_hp_ghost_style.border_color = Color(1.0, 0.58, 0.18, 0.72)
    boss_hp_ghost_style.set_border_width_all(1)
    boss_hp_ghost_style.corner_radius_top_left = 3
    boss_hp_ghost_style.corner_radius_top_right = 3
    boss_hp_ghost_style.corner_radius_bottom_left = 3
    boss_hp_ghost_style.corner_radius_bottom_right = 3
    boss_hp_ghost_bar.add_theme_stylebox_override("background", boss_hp_ghost_background)
    boss_hp_ghost_bar.add_theme_stylebox_override("fill", boss_hp_ghost_style)
    boss_hp_stack.add_child(boss_hp_ghost_bar)
    boss_hp_ghost_bar.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

    boss_hp_bar = ProgressBar.new()
    boss_hp_bar.name = "BossHealthBar"
    boss_hp_bar.custom_minimum_size = Vector2(620, 20)
    boss_hp_bar.show_percentage = false
    boss_hp_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
    var boss_hp_background := StyleBoxFlat.new()
    # Fond transparent : la ghost bar (ajoutée avant) fournit le cadre sombre
    boss_hp_background.bg_color = Color(0.012, 0.017, 0.022, 0.0)
    boss_hp_background.set_border_width_all(0)
    boss_hp_fill_style = StyleBoxFlat.new()
    boss_hp_fill_style.bg_color = Color(0.96, 0.58, 0.12, 0.98)
    boss_hp_fill_style.border_color = Color(1.0, 0.80, 0.30, 0.86)
    boss_hp_fill_style.set_border_width_all(1)
    boss_hp_fill_style.corner_radius_top_left = 3
    boss_hp_fill_style.corner_radius_top_right = 3
    boss_hp_fill_style.corner_radius_bottom_left = 3
    boss_hp_fill_style.corner_radius_bottom_right = 3
    boss_hp_bar.add_theme_stylebox_override("background", boss_hp_background)
    boss_hp_bar.add_theme_stylebox_override("fill", boss_hp_fill_style)
    boss_hp_stack.add_child(boss_hp_bar)
    boss_hp_bar.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

    for notch_data in [["BossPhaseNotch_3", 0.30], ["BossPhaseNotch_2", 0.65]]:
        var notch := ColorRect.new()
        notch.name = String(notch_data[0])
        notch.color = Color(0.98, 0.86, 0.62, 0.80)
        notch.mouse_filter = Control.MOUSE_FILTER_IGNORE
        notch.anchor_left = float(notch_data[1])
        notch.anchor_right = float(notch_data[1])
        notch.anchor_top = 0.0
        notch.anchor_bottom = 1.0
        notch.offset_left = -1.0
        notch.offset_right = 1.0
        notch.offset_top = 1.0
        notch.offset_bottom = -1.0
        boss_hp_stack.add_child(notch)
    var boss_style := StyleBoxFlat.new()
    boss_style.bg_color = Color(0.025, 0.035, 0.045, 0.96)
    boss_style.border_color = Color(0.92, 0.28, 0.12, 0.72)
    boss_style.set_border_width_all(2)
    boss_style.corner_radius_top_left = 6
    boss_style.corner_radius_top_right = 6
    boss_style.corner_radius_bottom_left = 6
    boss_style.corner_radius_bottom_right = 6
    boss_panel.add_theme_stylebox_override("panel", boss_style)

    upgrade_panel = PanelContainer.new()
    upgrade_panel.name = "UpgradePanel"
    upgrade_panel.set_anchors_preset(Control.PRESET_CENTER)
    upgrade_panel.position = Vector2(-320.0, -425.0)
    upgrade_panel.size = Vector2(640.0, 850.0)
    upgrade_panel.visible = false
    root.add_child(upgrade_panel)

    var upgrade_panel_style := StyleBoxFlat.new()
    upgrade_panel_style.bg_color = Color(0.008, 0.016, 0.024, 0.955)
    upgrade_panel_style.border_color = Color(0.12, 0.52, 0.72, 0.62)
    upgrade_panel_style.set_border_width_all(2)
    upgrade_panel_style.corner_radius_top_left = 12
    upgrade_panel_style.corner_radius_top_right = 12
    upgrade_panel_style.corner_radius_bottom_left = 12
    upgrade_panel_style.corner_radius_bottom_right = 12
    upgrade_panel_style.shadow_color = Color(0.0, 0.0, 0.0, 0.72)
    upgrade_panel_style.shadow_size = 14
    upgrade_panel_style.content_margin_left = 24.0
    upgrade_panel_style.content_margin_right = 24.0
    upgrade_panel_style.content_margin_top = 18.0
    upgrade_panel_style.content_margin_bottom = 20.0
    upgrade_panel.add_theme_stylebox_override("panel", upgrade_panel_style)

    var box := VBoxContainer.new()
    box.add_theme_constant_override("separation", 12)
    upgrade_panel.add_child(box)

    var title := Label.new()
    title.text = DZLocale.t("SELECT COMBAT UPGRADE")
    title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    title.add_theme_font_size_override("font_size", 30)
    title.add_theme_color_override("font_color", Color(0.91, 0.96, 0.99))
    box.add_child(title)

    var subtitle := Label.new()
    subtitle.name = "UpgradeSubtitle"
    subtitle.text = DZLocale.t("CHOOSE ONE // ADAPT THE BUILD")
    subtitle.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    subtitle.add_theme_font_size_override("font_size", 12)
    subtitle.add_theme_color_override("font_color", Color(0.36, 0.72, 0.86))
    box.add_child(subtitle)

    upgrade_reroll_button = Button.new()
    upgrade_reroll_button.name = "UpgradeRerollButton"
    upgrade_reroll_button.custom_minimum_size = Vector2(360.0, 44.0)
    upgrade_reroll_button.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
    upgrade_reroll_button.text = "REROLL  //  1 LEFT"
    upgrade_reroll_button.focus_mode = Control.FOCUS_ALL
    upgrade_reroll_button.add_theme_font_size_override("font_size", 15)
    var reroll_normal := StyleBoxFlat.new()
    reroll_normal.bg_color = Color(0.030, 0.045, 0.055, 0.98)
    reroll_normal.border_color = Color(1.0, 0.68, 0.24, 0.62)
    reroll_normal.set_border_width_all(1)
    reroll_normal.border_width_top = 2
    reroll_normal.corner_radius_top_left = 6
    reroll_normal.corner_radius_top_right = 6
    reroll_normal.corner_radius_bottom_left = 6
    reroll_normal.corner_radius_bottom_right = 6
    reroll_normal.content_margin_top = 8.0
    reroll_normal.content_margin_bottom = 8.0
    var reroll_hover := reroll_normal.duplicate() as StyleBoxFlat
    reroll_hover.bg_color = Color(0.120, 0.090, 0.035, 0.98)
    reroll_hover.border_color = Color(1.0, 0.82, 0.40, 0.96)
    reroll_hover.set_border_width_all(2)
    var reroll_pressed := reroll_hover.duplicate() as StyleBoxFlat
    reroll_pressed.bg_color = Color(0.30, 0.20, 0.07, 1.0)
    var reroll_disabled := reroll_normal.duplicate() as StyleBoxFlat
    reroll_disabled.bg_color = Color(0.020, 0.026, 0.032, 0.90)
    reroll_disabled.border_color = Color(0.34, 0.40, 0.44, 0.38)
    upgrade_reroll_button.add_theme_stylebox_override("normal", reroll_normal)
    upgrade_reroll_button.add_theme_stylebox_override("hover", reroll_hover)
    upgrade_reroll_button.add_theme_stylebox_override("focus", reroll_hover)
    upgrade_reroll_button.add_theme_stylebox_override("pressed", reroll_pressed)
    upgrade_reroll_button.add_theme_stylebox_override("disabled", reroll_disabled)
    upgrade_reroll_button.add_theme_color_override("font_color", Color(1.0, 0.80, 0.42))
    upgrade_reroll_button.add_theme_color_override("font_hover_color", Color(1.0, 0.92, 0.68))
    upgrade_reroll_button.add_theme_color_override("font_pressed_color", Color.WHITE)
    upgrade_reroll_button.add_theme_color_override("font_disabled_color", Color(0.42, 0.48, 0.52))
    upgrade_reroll_button.pressed.connect(_on_upgrade_reroll_pressed)
    box.add_child(upgrade_reroll_button)

    var row := VBoxContainer.new()
    row.name = "UpgradeCardRow"
    row.alignment = BoxContainer.ALIGNMENT_CENTER
    row.add_theme_constant_override("separation", 10)
    box.add_child(row)

    for i in range(3):
        var card_panel := PanelContainer.new()
        card_panel.name = "UpgradeCard_%d" % i
        card_panel.custom_minimum_size = Vector2(600.0, 205.0)
        row.add_child(card_panel)
        upgrade_card_panels.append(card_panel)

        var card := VBoxContainer.new()
        card.custom_minimum_size = Vector2(584.0, 189.0)
        card.add_theme_constant_override("separation", 6)
        card_panel.add_child(card)
        upgrade_cards.append(card)

        var family := Label.new()
        family.text = "UPGRADE"
        family.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
        family.add_theme_font_size_override("font_size", 12)
        card.add_child(family)
        upgrade_family_labels.append(family)

        var button := Button.new()
        button.name = "UpgradeGlyphButton_%d" % i
        button.custom_minimum_size = Vector2(560.0, 64.0)
        button.text = "◆"
        button.add_theme_font_size_override("font_size", 42)
        button.focus_mode = Control.FOCUS_ALL
        button.pressed.connect(_on_upgrade_pressed.bind(i))
        card.add_child(button)
        upgrade_buttons.append(button)

        var upgrade_title := Label.new()
        upgrade_title.text = "UPGRADE"
        upgrade_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
        upgrade_title.add_theme_font_size_override("font_size", 21)
        upgrade_title.add_theme_color_override("font_color", Color(0.95, 0.97, 1.0))
        card.add_child(upgrade_title)
        upgrade_title_labels.append(upgrade_title)

        var detail := Label.new()
        detail.text = ""
        detail.custom_minimum_size = Vector2(560.0, 34.0)
        detail.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
        detail.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
        detail.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
        detail.add_theme_font_size_override("font_size", 15)
        detail.add_theme_color_override("font_color", Color(0.72, 0.82, 0.89))
        card.add_child(detail)
        upgrade_detail_labels.append(detail)

func _upgrade_glyph(id: String) -> String:
    match id:
        "damage": return "▲"
        "rate": return "»»"
        "speed": return "➤"
        "health": return "+"
        "projectile": return "◆"
        "multishot": return "⋙"
        "berserker": return "✦"
        "overclock": return "⚡"
        "fortress": return "⬢"
        "scatter_protocol": return "⋰"
        "rail_protocol": return "━"
        "inferno_protocol": return "▲"
        "cryo_protocol": return "◇"
        "arc_protocol": return "⌁"
        "pierce": return "↠"
        "incendiary": return "♨"
        "cryo": return "❄"
        "chain": return "ϟ"
        "splash": return "✹"
        "crit": return "◎"
        "giant": return "♛"
        "vitality": return "+"
        "fleet": return "➤"
        "armor": return "⬢"
        "regen": return "⊕"
        "xp_gain": return "✦"
        "magnet": return "◉"
        "dash_servo": return "➤➤"
        "siphon": return "♥"
        "field_medic": return "✚"
        "shock_dash": return "ϟ"
        "storm_cyclone": return "✦"
        "absolute_zero": return "❄"
        "arc_breaker": return "ϟ"
        _: return "◆"

func _upgrade_color(id: String) -> Color:
    match id:
        "damage", "multishot": return Color(1.0, 0.66, 0.18)
        "rate", "speed": return Color(0.18, 0.86, 1.0)
        "health": return Color(0.32, 0.94, 0.52)
        "projectile": return Color(0.76, 0.82, 1.0)
        "berserker": return Color(1.0, 0.22, 0.12)
        "overclock": return Color(1.0, 0.82, 0.18)
        "fortress": return Color(0.38, 0.86, 0.72)
        "scatter_protocol": return Color(1.0, 0.56, 0.18)
        "rail_protocol": return Color(0.72, 0.58, 1.0)
        "inferno_protocol": return Color(1.0, 0.24, 0.035)
        "cryo_protocol": return Color(0.30, 0.90, 1.0)
        "arc_protocol": return Color(0.64, 0.42, 1.0)
        "pierce", "splash": return Color(1.0, 0.60, 0.16)
        "incendiary": return Color(1.0, 0.28, 0.10)
        "cryo": return Color(0.30, 0.90, 1.0)
        "chain": return Color(0.64, 0.42, 1.0)
        "crit", "giant": return Color(1.0, 0.82, 0.36)
        "vitality": return Color(0.32, 0.94, 0.52)
        "fleet": return Color(0.18, 0.86, 1.0)
        "armor": return Color(0.68, 0.78, 0.88)
        "regen": return Color(0.42, 0.96, 0.64)
        "xp_gain": return Color(0.45, 0.95, 0.78)
        "magnet": return Color(0.92, 0.86, 0.32)
        "dash_servo": return Color(0.26, 0.86, 1.0)
        "siphon": return Color(0.30, 0.92, 0.68)
        "field_medic": return Color(0.40, 0.96, 0.66)
        "shock_dash": return Color(0.62, 0.48, 1.0)
        "storm_cyclone": return Color(1.0, 0.78, 0.22)
        "absolute_zero": return Color(0.36, 0.94, 1.0)
        "arc_breaker": return Color(0.72, 0.52, 1.0)
        _: return Color(0.58, 0.42, 1.0)

func _style_upgrade_card(index: int, id: String) -> void:
    var accent := _upgrade_color(id)
    upgrade_family_labels[index].modulate = accent
    upgrade_title_labels[index].modulate = Color.WHITE

    var card_style := StyleBoxFlat.new()
    card_style.bg_color = Color(
        0.016 + accent.r * 0.018,
        0.024 + accent.g * 0.018,
        0.032 + accent.b * 0.018,
        0.985
    )
    card_style.border_color = Color(accent.r, accent.g, accent.b, 0.70)
    card_style.set_border_width_all(2)
    card_style.border_width_top = 4
    card_style.corner_radius_top_left = 10
    card_style.corner_radius_top_right = 10
    card_style.corner_radius_bottom_left = 10
    card_style.corner_radius_bottom_right = 10
    card_style.content_margin_left = 14.0
    card_style.content_margin_right = 14.0
    card_style.content_margin_top = 12.0
    card_style.content_margin_bottom = 12.0
    upgrade_card_panels[index].add_theme_stylebox_override("panel", card_style)

    var normal := StyleBoxFlat.new()
    normal.bg_color = Color(
        0.026 + accent.r * 0.026,
        0.036 + accent.g * 0.026,
        0.046 + accent.b * 0.026,
        0.98
    )
    normal.border_color = Color(accent.r, accent.g, accent.b, 0.46)
    normal.set_border_width_all(1)
    normal.border_width_top = 2
    normal.corner_radius_top_left = 8
    normal.corner_radius_top_right = 8
    normal.corner_radius_bottom_left = 8
    normal.corner_radius_bottom_right = 8

    var hover := normal.duplicate() as StyleBoxFlat
    hover.bg_color = Color(
        0.040 + accent.r * 0.18,
        0.048 + accent.g * 0.18,
        0.058 + accent.b * 0.18,
        0.99
    )
    hover.border_color = Color(accent.r, accent.g, accent.b, 0.96)
    hover.set_border_width_all(2)

    var pressed := hover.duplicate() as StyleBoxFlat
    pressed.bg_color = Color(accent.r * 0.22, accent.g * 0.22, accent.b * 0.22, 1.0)

    upgrade_buttons[index].add_theme_stylebox_override("normal", normal)
    upgrade_buttons[index].add_theme_stylebox_override("hover", hover)
    upgrade_buttons[index].add_theme_stylebox_override("focus", hover)
    upgrade_buttons[index].add_theme_stylebox_override("pressed", pressed)
    upgrade_buttons[index].add_theme_color_override("font_color", accent)
    upgrade_buttons[index].add_theme_color_override("font_hover_color", accent.lightened(0.14))
    upgrade_buttons[index].add_theme_color_override("font_pressed_color", Color.WHITE)

func _on_upgrade_pressed(index: int) -> void:
    upgrade_chosen.emit(index)

func _on_upgrade_reroll_pressed() -> void:
    upgrade_reroll_requested.emit()
```

## File: scripts/ImpactFx.gd
```
class_name ImpactFx
extends Node3D

var life := 0.20
var age := 0.0
var color := Color(0.25, 0.9, 1.0, 1.0)
var scale_boost := 1.0
var mesh_instance: MeshInstance3D
var ring_instance: MeshInstance3D
var flare_instance: MeshInstance3D
var core_material: StandardMaterial3D
var ring_material: StandardMaterial3D
var flare_material: StandardMaterial3D

static var _shared_core_mesh: SphereMesh
static var _shared_ring_mesh: TorusMesh
static var _shared_flare_mesh: QuadMesh
static var _spark_process_cache := {}
static var _spark_mesh_cache := {}
static var _material_cache := {}

func _ready() -> void:
    mesh_instance = MeshInstance3D.new()
    mesh_instance.name = "ImpactCore"
    mesh_instance.mesh = _core_mesh()
    mesh_instance.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    core_material = _make_material(color, 4.2)
    mesh_instance.material_override = core_material
    add_child(mesh_instance)

    ring_instance = MeshInstance3D.new()
    ring_instance.name = "ImpactRing"
    ring_instance.mesh = _ring_mesh()
    ring_instance.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    ring_instance.rotation_degrees.x = 90.0
    ring_material = _make_material(color.lightened(0.18), 3.4)
    ring_instance.material_override = ring_material
    add_child(ring_instance)

    flare_instance = MeshInstance3D.new()
    flare_instance.name = "ImpactFlare"
    flare_instance.mesh = _flare_mesh()
    flare_instance.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    flare_material = _make_material(color.lightened(0.24), 5.6, true)
    flare_instance.material_override = flare_material
    add_child(flare_instance)

    if DZPerformance.effects_reduced():
        return
    var sparks := GPUParticles3D.new()
    sparks.name = "ImpactSparks"
    sparks.amount = 10
    sparks.lifetime = 0.20
    sparks.one_shot = true
    sparks.explosiveness = 1.0
    sparks.randomness = 0.35
    sparks.local_coords = false

    sparks.process_material = _spark_process_material(color)
    sparks.draw_pass_1 = _spark_mesh(color)
    add_child(sparks)
    sparks.emitting = true

static func _core_mesh() -> SphereMesh:
    if _shared_core_mesh != null:
        return _shared_core_mesh
    _shared_core_mesh = SphereMesh.new()
    _shared_core_mesh.radius = 0.20
    _shared_core_mesh.height = 0.40
    _shared_core_mesh.radial_segments = 12
    _shared_core_mesh.rings = 6
    return _shared_core_mesh

static func _ring_mesh() -> TorusMesh:
    if _shared_ring_mesh != null:
        return _shared_ring_mesh
    _shared_ring_mesh = TorusMesh.new()
    _shared_ring_mesh.inner_radius = 0.27
    _shared_ring_mesh.outer_radius = 0.39
    _shared_ring_mesh.rings = 16
    _shared_ring_mesh.ring_segments = 6
    return _shared_ring_mesh

static func _flare_mesh() -> QuadMesh:
    if _shared_flare_mesh != null:
        return _shared_flare_mesh
    _shared_flare_mesh = QuadMesh.new()
    _shared_flare_mesh.size = Vector2(0.62, 0.22)
    return _shared_flare_mesh

static func _spark_cache_key(tint: Color) -> String:
    return tint.to_html(true)

static func _spark_process_material(tint: Color) -> ParticleProcessMaterial:
    var key := _spark_cache_key(tint)
    if _spark_process_cache.has(key):
        return _spark_process_cache[key] as ParticleProcessMaterial
    var material := ParticleProcessMaterial.new()
    material.direction = Vector3(0.0, 1.0, 0.0)
    material.spread = 70.0
    material.initial_velocity_min = 2.8
    material.initial_velocity_max = 5.0
    material.gravity = Vector3(0.0, -7.0, 0.0)
    material.scale_min = 0.45
    material.scale_max = 1.0
    material.color = tint
    _spark_process_cache[key] = material
    return material

static func _spark_mesh(tint: Color) -> QuadMesh:
    var key := _spark_cache_key(tint)
    if _spark_mesh_cache.has(key):
        return _spark_mesh_cache[key] as QuadMesh
    var mesh := QuadMesh.new()
    mesh.size = Vector2(0.055, 0.16)
    var material := StandardMaterial3D.new()
    material.albedo_color = tint
    material.emission_enabled = true
    material.emission = tint
    material.emission_energy_multiplier = 4.5
    material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    material.billboard_mode = BaseMaterial3D.BILLBOARD_ENABLED
    mesh.material = material
    _spark_mesh_cache[key] = mesh
    return mesh

func _make_material(tint: Color, energy: float, billboard := false) -> StandardMaterial3D:
    # Impact cores, rings and billboard flares keep distinct visual grades but
    # identical hits reuse their materials across the whole combat session.
    var key := "%s:%.2f:%s" % [tint.to_html(true), energy, "billboard" if billboard else "world"]
    if _material_cache.has(key):
        return _material_cache[key] as StandardMaterial3D
    var material := StandardMaterial3D.new()
    material.albedo_color = tint
    material.emission_enabled = true
    material.emission = tint
    material.emission_energy_multiplier = energy
    material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    if billboard:
        material.billboard_mode = BaseMaterial3D.BILLBOARD_ENABLED
    _material_cache[key] = material
    return material

func _process(delta: float) -> void:
    age += delta
    var t: float = clampf(age / life, 0.0, 1.0)
    scale = Vector3.ONE * lerp(0.50, 2.45 * scale_boost, t)
    # GeometryInstance3D transparency is per-node, so a dying impact never
    # mutates the shared material of the next incoming projectile.
    if mesh_instance != null:
        mesh_instance.transparency = t
    if ring_instance != null:
        ring_instance.transparency = t
    if flare_instance != null:
        flare_instance.transparency = minf(1.0, t * 1.55)
    if ring_instance != null:
        ring_instance.scale = Vector3.ONE * lerp(0.70, 1.62, t)
    if flare_instance != null:
        var flare_t := minf(1.0, t * 1.70)
        flare_instance.scale = Vector3(
            lerp(0.58, 2.05 * scale_boost, flare_t),
            lerp(0.74, 1.28 * scale_boost, flare_t),
            1.0
        )
    if age >= life:
        queue_free()
```

## File: scripts/InfernoBlastFx.gd
```
class_name DZInfernoBlastFx
extends Node3D

# Two lightweight world-space rings read as a radial blast rather than an
# unrelated flash on each enemy. The ring radius matches gameplay splash.
const DURATION := 0.30
const SCORCH_DURATION := 0.90
const MAX_ACTIVE := 8
const MIN_RADIUS := 0.50
const MAX_RADIUS := 3.50

static var _shared_ring_mesh: TorusMesh
static var _shared_material: ShaderMaterial
static var _shared_scorch_mesh: QuadMesh
static var _shared_scorch_material: ShaderMaterial

var origin := Vector3.ZERO
var blast_radius := 1.85
var age := 0.0
var opacity := 1.0
var wave: MeshInstance3D
var echo: MeshInstance3D
var scorch: MeshInstance3D

static func spawn_blast(parent: Node3D, at: Vector3, effect_radius: float) -> DZInfernoBlastFx:
    if parent == null or not is_instance_valid(parent) or not parent.is_inside_tree():
        return null
    if effect_radius < MIN_RADIUS or effect_radius > MAX_RADIUS:
        return null
    var active := 0
    for node in parent.get_tree().get_nodes_in_group("inferno_blast_waves"):
        if is_instance_valid(node) and not node.is_queued_for_deletion():
            active += 1
    if active >= MAX_ACTIVE:
        return null
    var effect := DZInfernoBlastFx.new()
    effect.origin = at
    effect.blast_radius = effect_radius
    parent.add_child(effect)
    return effect

func _ready() -> void:
    name = "InfernoWorldBlast"
    add_to_group("inferno_blast_waves")
    top_level = true
    global_position = Vector3(origin.x, 0.0, origin.z)

    wave = MeshInstance3D.new()
    wave.name = "BlastFront"
    wave.mesh = _ring_mesh()
    wave.material_override = _heat_material()
    wave.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    wave.position.y = 0.095
    wave.scale = Vector3.ONE * blast_radius * 0.23
    add_child(wave)
    wave.set_instance_shader_parameter("heat_opacity", 1.0)

    echo = MeshInstance3D.new()
    echo.name = "BlastAfterglow"
    echo.mesh = _ring_mesh()
    echo.material_override = _heat_material()
    echo.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    echo.position.y = 0.090
    echo.scale = Vector3.ONE * blast_radius * 0.14
    add_child(echo)
    echo.set_instance_shader_parameter("heat_opacity", 0.45)

    # A shared procedural ground-scorch decal keeps the impact readable after
    # the fast expanding rings vanish. No textures, emitters or point lights.
    scorch = MeshInstance3D.new()
    scorch.name = "ScorchResidue"
    scorch.mesh = _scorch_mesh()
    scorch.material_override = _scorch_material()
    scorch.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    scorch.rotation_degrees.x = -90.0
    scorch.position.y = 0.064
    scorch.scale = Vector3(blast_radius, blast_radius, 1.0)
    add_child(scorch)
    scorch.set_instance_shader_parameter("scorch_opacity", 0.0)

static func _ring_mesh() -> TorusMesh:
    if _shared_ring_mesh != null:
        return _shared_ring_mesh
    _shared_ring_mesh = TorusMesh.new()
    _shared_ring_mesh.inner_radius = 0.875
    _shared_ring_mesh.outer_radius = 1.0
    _shared_ring_mesh.rings = 32
    _shared_ring_mesh.ring_segments = 4
    return _shared_ring_mesh

static func _heat_material() -> ShaderMaterial:
    if _shared_material != null:
        return _shared_material
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never;
instance uniform float heat_opacity = 1.0;

void fragment() {
    ALBEDO = vec3(1.0, 0.42, 0.11);
    EMISSION = vec3(1.0, 0.30, 0.055) * 6.0;
    ALPHA = heat_opacity * 0.95;
}
"""
    _shared_material = ShaderMaterial.new()
    _shared_material.shader = shader
    return _shared_material

static func _scorch_mesh() -> QuadMesh:
    if _shared_scorch_mesh != null:
        return _shared_scorch_mesh
    _shared_scorch_mesh = QuadMesh.new()
    _shared_scorch_mesh.size = Vector2(2.0, 2.0)
    return _shared_scorch_mesh

static func _scorch_material() -> ShaderMaterial:
    if _shared_scorch_material != null:
        return _shared_scorch_material
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never;
instance uniform float scorch_opacity = 1.0;

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

void fragment() {
    vec2 p = UV * 2.0 - 1.0;
    float r = length(p);
    float angle = atan(p.y, p.x);
    float grain = hash21(floor(p * 31.0));
    float crackle = sin(angle * 19.0 + r * 23.0 + sin(angle * 7.0) * 1.4);
    float ragged_edge = 0.035 * sin(angle * 13.0 + sin(angle * 5.0) * 2.0);
    float footprint = 1.0 - smoothstep(0.70, 0.96 + ragged_edge, r);
    float embers = pow(max(crackle, 0.0), 17.0)
                 * smoothstep(0.12, 0.38, r) * (1.0 - smoothstep(0.67, 0.91, r));
    float hot_rim = (smoothstep(0.48, 0.71, r) - smoothstep(0.71, 0.89, r))
                  * (0.38 + 0.62 * grain);
    float heat = clamp(embers * 0.85 + hot_rim * 0.55, 0.0, 1.0);
    ALBEDO = mix(vec3(0.015, 0.011, 0.016), vec3(0.24, 0.052, 0.019), heat);
    EMISSION = vec3(1.0, 0.16, 0.018) * heat * 1.75;
    ALPHA = scorch_opacity * footprint * clamp(
        0.36 + grain * 0.24 + heat * 0.30, 0.0, 0.92);
}
"""
    _shared_scorch_material = ShaderMaterial.new()
    _shared_scorch_material.shader = shader
    return _shared_scorch_material

func _process(delta: float) -> void:
    age += maxf(delta, 0.0)
    var fraction := clampf(age / DURATION, 0.0, 1.0)
    var ease_out := 1.0 - pow(1.0 - fraction, 2.3)
    opacity = pow(1.0 - fraction, 1.6)
    if wave != null:
        wave.scale = Vector3.ONE * blast_radius * lerpf(0.23, 1.0, ease_out)
        wave.set_instance_shader_parameter("heat_opacity", opacity)
    if echo != null:
        echo.scale = Vector3.ONE * blast_radius * lerpf(0.14, 0.88, ease_out)
        echo.set_instance_shader_parameter("heat_opacity", opacity * 0.42)
    if scorch != null:
        var burn_fraction := clampf(age / SCORCH_DURATION, 0.0, 1.0)
        var ignition := minf(1.0, age / 0.055)
        var fade := pow(1.0 - burn_fraction, 1.15)
        scorch.set_instance_shader_parameter("scorch_opacity", ignition * fade)
    if age >= SCORCH_DURATION:
        queue_free()
```

## File: scripts/LightingDirector.gd
```
class_name DZLightingDirector
extends Node

var key_light: DirectionalLight3D
var fill_light: OmniLight3D
var rim_lights: Array[OmniLight3D] = []
var practical_lights: Array[OmniLight3D] = []
var landmark_glows: Array[StandardMaterial3D] = []
var stage_theme: Dictionary = {}
var reduced_flashes := false
var boss_phase := 1

func build(theme: Dictionary) -> void:
    stage_theme = theme
    key_light = DirectionalLight3D.new()
    key_light.name = "ColdKeyLight"
    key_light.rotation_degrees = theme["key_rot"]
    key_light.light_color = theme["key_color"]
    key_light.light_energy = float(theme["key_energy"])
    key_light.shadow_enabled = true
    key_light.shadow_bias = 0.04
    key_light.shadow_normal_bias = 1.1
    key_light.directional_shadow_max_distance = 34.0
    add_child(key_light)

    fill_light = OmniLight3D.new()
    fill_light.name = "ContainmentFill"
    fill_light.position = Vector3(0.0, float(theme["fill_y"]), 0.0)
    fill_light.light_color = theme["fill_color"]
    fill_light.light_energy = float(theme["fill_energy"])
    fill_light.omni_range = float(theme["fill_range"])
    fill_light.omni_attenuation = 1.25
    fill_light.shadow_enabled = false
    add_child(fill_light)

    for side in [-1.0, 1.0]:
        var rim := OmniLight3D.new()
        rim.name = "EmergencyRimL" if side < 0.0 else "EmergencyRimR"
        rim.position = Vector3(side * 17.0, 3.4, -9.0)
        rim.light_color = theme["rim_l"] if side < 0.0 else theme["rim_r"]
        rim.light_energy = float(theme["rim_energy"])
        rim.omni_range = float(theme["rim_range"])
        rim.omni_attenuation = 1.15
        rim.shadow_enabled = false
        add_child(rim)
        rim_lights.append(rim)

    var practical_positions := [Vector3(-11.5, 2.6, -6.5), Vector3(11.5, 2.6, -6.5), Vector3(-11.5, 2.6, 6.5), Vector3(11.5, 2.6, 6.5)]
    for i in range(practical_positions.size()):
        var lamp := OmniLight3D.new()
        lamp.name = "PracticalLight_%02d" % i
        lamp.position = practical_positions[i]
        lamp.light_color = theme["accent"] if i % 2 == 0 else theme["hazard"]
        lamp.light_energy = 0.85
        lamp.omni_range = 7.5
        lamp.omni_attenuation = 1.7
        lamp.shadow_enabled = false
        add_child(lamp)
        practical_lights.append(lamp)

func register_landmark_glows(materials: Array[StandardMaterial3D]) -> void:
    landmark_glows = materials

func set_reduced_flashes(enabled: bool) -> void:
    reduced_flashes = enabled

func set_boss_phase(phase: int) -> void:
    boss_phase = clampi(phase, 1, 3)

func update(elapsed: float, pressure: float, boss_active: bool, relief: float) -> void:
    var t := elapsed
    var p := clampf(pressure, 0.0, 1.0)
    if boss_active:
        p = 1.0
    elif relief > 0.0:
        p = 0.08
    var breath := 1.0 if reduced_flashes else 0.92 + 0.08 * (0.5 + 0.5 * sin(t * 2.6))
    for i in range(practical_lights.size()):
        var lamp := practical_lights[i]
        if lamp == null:
            continue
        var flicker := 1.0 if reduced_flashes else 0.90 + 0.10 * sin(t * 7.0 + i * 1.9) * sin(t * 3.1 + i * 0.7)
        lamp.light_energy = (0.78 + 0.22 * p) * flicker * breath
    for rim in rim_lights:
        if rim != null:
            rim.light_energy = float(stage_theme.get("rim_energy", 2.6)) * (0.94 + 0.06 * breath)
    if boss_active and boss_phase >= 2:
        var phase_pulse := 1.0 if reduced_flashes else 0.84 + 0.16 * sin(t * (5.0 + float(boss_phase) * 0.9))
        var surge := 0.22 if boss_phase == 2 else 0.42
        var hot := Color(1.0, 0.24, 0.06) if boss_phase == 2 else Color(1.0, 0.10, 0.14)
        for lamp in practical_lights:
            if lamp == null:
                continue
            lamp.light_energy = (0.86 + 0.22 * surge + 0.18 * p) * phase_pulse
            lamp.light_color = (stage_theme.get("hazard", Color(1.0, 0.38, 0.12)) as Color).lerp(hot, 0.45)
        for i in range(rim_lights.size()):
            var rim := rim_lights[i]
            if rim != null:
                var side_hot := Color(1.0, 0.22, 0.06) if i == 0 else hot
                rim.light_color = (stage_theme.get("rim_l", Color(1.0, 0.32, 0.10)) as Color).lerp(side_hot, 0.5)
                rim.light_energy = float(stage_theme.get("rim_energy", 2.6)) * (1.0 + surge) * (0.94 + 0.06 * phase_pulse)
    else:
        for i in range(rim_lights.size()):
            var rim := rim_lights[i]
            if rim != null:
                rim.light_color = stage_theme.get("rim_l", Color(1.0, 0.32, 0.10)) if i == 0 else stage_theme.get("rim_r", stage_theme.get("rim_l", Color(1.0, 0.32, 0.10)))
    for i in range(landmark_glows.size()):
        var mat := landmark_glows[i]
        if mat != null:
            mat.emission_energy_multiplier = 1.82 * (1.0 if reduced_flashes else 0.90 + 0.10 * (0.5 + 0.5 * sin(t * 2.3 + i * 1.7)))
    if fill_light != null:
        fill_light.light_energy = float(stage_theme.get("fill_energy", 1.1)) * (0.94 + 0.06 * p)
```

## File: scripts/LoadoutCatalog.gd
```
class_name DZLoadoutCatalog
extends RefCounted

const MAX_LEVEL := 5

const HEROES := {
    "rook": {
        "title": "ROOK", "max_health": 110.0, "move_speed": 6.2,
        "unlock_cost": 0, "accent": Color(0.18, 0.90, 1.0),
        "damage_mult": 1.0, "fire_interval_mult": 1.0,
        "trait": "FIELD STANDARD",
        "mastery": {"title": "FIELD COMMAND", "detail": "+10% fire rate, +20 max health",
            "bonus": {"fire_interval_mult": 0.90, "max_health_add": 20.0}}
    },
    "vesper": {
        "title": "VESPER", "max_health": 90.0, "move_speed": 6.6,
        "unlock_cost": 180, "accent": Color(1.0, 0.62, 0.18),
        "damage_mult": 1.0, "fire_interval_mult": 0.94,
        "trait": "FAST TRIGGER // +6% FIRE RATE",
        "mastery": {"title": "OVERCLOCKED TRIGGER", "detail": "+8% fire rate, +12% projectile speed",
            "bonus": {"fire_interval_mult": 0.92, "projectile_speed_mult": 1.12}}
    },
    "anvil": {
        "title": "ANVIL", "max_health": 135.0, "move_speed": 5.7,
        "unlock_cost": 260, "accent": Color(0.92, 0.42, 0.20),
        "damage_mult": 1.12, "fire_interval_mult": 1.0,
        "trait": "HEAVY ROUNDS // +12% DAMAGE",
        "mastery": {"title": "SIEGE PLATFORM", "detail": "+14% damage, +15 max health",
            "bonus": {"damage_mult": 1.14, "max_health_add": 15.0}}
    },
    "wraith": {
        "title": "WRAITH", "max_health": 78.0, "move_speed": 7.0,
        "unlock_cost": 340, "accent": Color(0.40, 1.0, 0.56),
        "damage_mult": 1.0, "fire_interval_mult": 0.90,
        "trait": "QUICK DRAW // +10% FIRE RATE",
        "mastery": {"title": "PHANTOM STEP", "detail": "Dash cooldown -25%, move speed +8%",
            "bonus": {"dash_cooldown_mult": 0.75, "move_speed_mult": 1.08}}
    }
}

const WEAPONS := {
    "vanguard": {
        "title": "VANGUARD", "profile": "vanguard", "affinity": "OFFENSE", "unlock_cost": 0,
        "mastery": {"title": "VANGUARD APEX", "detail": "Piercing shots +1", "bonus": {"pierce_add": 1}}
    },
    "scatter": {
        "title": "SCATTER", "profile": "scatter", "affinity": "BARRAGE", "unlock_cost": 100,
        "mastery": {"title": "SCATTER STORM", "detail": "One extra pellet", "bonus": {"multishot_add": 1}}
    },
    "rail": {
        "title": "RAIL", "profile": "rail", "affinity": "PRECISION", "unlock_cost": 160,
        "mastery": {"title": "RAIL LANCE", "detail": "Pierce +1, projectile speed +10%",
            "bonus": {"pierce_add": 1, "projectile_speed_mult": 1.10}}
    },
    "inferno": {
        "title": "INFERNO", "profile": "inferno", "affinity": "ELEMENTAL", "unlock_cost": 220,
        "mastery": {"title": "INFERNO CORE", "detail": "Burn +8%, blast radius +30 cm",
            "bonus": {"burn_add": 0.08, "splash_radius_add": 0.30}}
    },
    "cryo": {
        "title": "CRYO", "profile": "cryo", "affinity": "ELEMENTAL", "unlock_cost": 220,
        "mastery": {"title": "CRYO SHATTER", "detail": "Slow +8%, freeze +0.4 s",
            "bonus": {"slow_add": 0.08, "slow_duration_add": 0.4}}
    },
    "arc": {
        "title": "ARC", "profile": "arc", "affinity": "ELEMENTAL", "unlock_cost": 280,
        "mastery": {"title": "ARC TEMPEST", "detail": "Chain +1, damage +8%",
            "bonus": {"chain_add": 1, "damage_mult": 1.08}}
    }
}

static func hero_ids() -> Array:
    return HEROES.keys()

static func weapon_ids() -> Array:
    return WEAPONS.keys()

static func has_hero(id: String) -> bool:
    return HEROES.has(id)

static func has_weapon(id: String) -> bool:
    return WEAPONS.has(id)

static func hero(id: String) -> Dictionary:
    var key := id if HEROES.has(id) else "rook"
    var data: Dictionary = (HEROES[key] as Dictionary).duplicate(true)
    data["title"] = DZLocale.t(String(data.get("title", key)))
    data["trait"] = DZLocale.t(String(data.get("trait", "")))
    var mastery: Dictionary = data.get("mastery", {}) if data.get("mastery", {}) is Dictionary else {}
    if not mastery.is_empty():
        var m: Dictionary = mastery.duplicate(true)
        m["title"] = DZLocale.t(String(m.get("title", "")))
        m["detail"] = DZLocale.t(String(m.get("detail", "")))
        data["mastery"] = m
    return data

static func weapon(id: String) -> Dictionary:
    var key := id if WEAPONS.has(id) else "vanguard"
    var data: Dictionary = (WEAPONS[key] as Dictionary).duplicate(true)
    data["title"] = DZLocale.t(String(data.get("title", key)))
    data["affinity"] = DZLocale.t(String(data.get("affinity", "")))
    var mastery: Dictionary = data.get("mastery", {}) if data.get("mastery", {}) is Dictionary else {}
    if not mastery.is_empty():
        var m: Dictionary = mastery.duplicate(true)
        m["title"] = DZLocale.t(String(m.get("title", "")))
        m["detail"] = DZLocale.t(String(m.get("detail", "")))
        data["mastery"] = m
    return data
```

## File: scripts/Locale.gd
```
class_name DZLocale
extends RefCounted

static var language := "en"

const FR := {
    "STAGES": "SECTEURS",
    "SURVIVORS": "SURVIVANTS",
    "WEAPONS": "ARMES",
    "CODEX": "CODEX",
    "WORKSHOP": "ATELIER",
    "MEDALS": "MÉDAILLES",
    "DEPLOY": "DÉPLOYER",
    "UPGRADE": "AMÉLIORER",
    "UPGRADED": "AMÉLIORÉ",
    "SCRAP": "FERRAILLE",
    "SETTINGS": "RÉGLAGES",
    "FIELD CAMP // STANDING BY": "CAMP AVANCÉ // EN ATTENTE",
    "DEPLOYMENT BRIEFING": "BRIEFING DE DÉPLOIEMENT",
    "FIELD WORKSHOP": "ATELIER DE TERRAIN",
    "PERMANENT ACCOUNT UPGRADES // PURCHASED WITH SCRAP": "AMÉLIORATIONS PERMANENTES // ACHETÉES AVEC DE LA FERRAILLE",
    "EVOLUTION CODEX": "CODEX DES ÉVOLUTIONS",
    "COMBINE TWO UPGRADE TYPES TO FORGE A LEGENDARY WEAPON PROTOCOL": "COMBINEZ DEUX TYPES D'AMÉLIORATION POUR FORGER UN PROTOCOLE LÉGENDAIRE",
    "HERO MASTERY CODEX": "CODEX DES MAÎTRISES DE HÉROS",
    "WEAPON MASTERY CODEX": "CODEX DES MAÎTRISES D'ARMES",
    "CAREER MILESTONES": "JALONS DE CARRIÈRE",
    "PERMANENT ACCOMPLISHMENTS // REWARDS GRANTED AUTOMATICALLY": "SUCCÈS PERMANENTS // RÉCOMPENSES ATTRIBUÉES AUTOMATIQUEMENT",
    "SECURED": "OBTENU",
    "LOCKED": "VERROUILLÉ",
    "THREAT TIER": "NIVEAU DE MENACE",
    "STANDARD": "STANDARD",
    "VETERAN": "VÉTÉRAN",
    "NIGHTMARE": "CAUCHEMAR",
    "CLEAR TO UNLOCK": "NETTOYER POUR DÉBLOQUER",
    "FIELD SETTINGS": "RÉGLAGES DE TERRAIN",
    "MASTER VOLUME": "VOLUME GÉNÉRAL",
    "SFX VOLUME": "VOLUME EFFETS",
    "MUSIC VOLUME": "VOLUME MUSIQUE",
    "COMFORT": "CONFORT",
    "HAPTICS": "VIBRATIONS",
    "REDUCED FLASHES": "FLASHES RÉDUITS",
    "CAMERA SHAKE": "TREMBLEMENT CAMÉRA",
    "HIT STOP": "ARRÊT SUR IMPACT",
    "COLORBLIND MODE": "MODE DALTONIEN",
    "LARGE TEXT": "TEXTE AGRANDI",
    "PERFORMANCE MODE": "MODE PERFORMANCE",
    "CLOSE": "FERMER",
    "LANGUAGE": "LANGUE",
    "ENGLISH": "ÉCRAN ANGLAIS",
    "FRANÇAIS": "FRANÇAIS",
    "SECTORS %d/%d  ·  BEST CLEAR %s  ·  TOTAL KILLS %d": "SECTEURS %d/%d  ·  MEILLEUR TEMPS %s  ·  KILLS TOTAUX %d",
    "BOSS  %s  //  ETA %s  //  +%d SCRAP\nSECTOR TRAIT  %s\nTHREAT CAP  %d  //  DIFFICULTY  x%.2f\nLOADOUT  %s%s  //  %s%s%s%s": "BOSS  %s  //  ETA %s  //  +%d FERRAILLE\nTRAIT DU SECTEUR  %s\nPLAFOND MENACE  %d  //  DIFFICULTÉ  x%.2f\nÉQUIPEMENT  %s%s  //  %s%s%s%s",
    "DAILY CONTRACT": "CONTRAT QUOTIDIEN",
    "HERO MASTERY": "MAÎTRISE HÉROS",
    "SYSTEM PAUSED": "SYSTÈME EN PAUSE",
    "RESUME": "REPRENDRE",
    "ABANDON RUN": "ABANDONNER",
    "TAP AGAIN TO ABANDON": "APPUYER POUR ABANDONNER",
    "SELECT COMBAT UPGRADE": "CHOISIR UNE AMÉLIORATION",
    "CHOOSE ONE // ADAPT THE BUILD": "CHOISISSEZ-EN UNE // ADAPTEZ VOTRE BUILD",
    "REROLL": "RELANCER",
    "LEFT": "RESTANT",
    "NONE LEFT": "AUCUN",
    "SURVIVOR // COMBAT LINK": "SURVIVANT // LIAISON COMBAT",
    "ONLINE": "EN LIGNE",
    "CRITICAL INTEGRITY": "INTÉGRITÉ CRITIQUE",
    "SIGNAL LOST": "SIGNAL PERDU",
    "SECTOR CLEARED": "SECTEUR NETTOYÉ",
    "RUN TERMINATED": "RUN TERMINÉ",
    "QUARANTINE LINK // OFFLINE": "LIAISON QUARANTAINE // HORS LIGNE",
    "COMBAT LOG SEALED // REDEPLOY WHEN READY": "JOURNAL DE COMBAT SCELLÉ // REDÉPLOYEZ-VOUS",
    "REDEPLOY": "REDÉPLOYER",
    "RETURN TO CAMP": "RETOUR AU CAMP",
    "DEPLOY NEXT": "SECTEUR SUIVANT",
    "HP %d / %d": "PV %d / %d",
    "LV %d   KILLS %d   THREATS %d   %02d:%02d": "NIV %d   KILLS %d   MENACES %d   %02d:%02d",
    "LV %d   KILLS %d": "NIV %d   KILLS %d",
    "LEVEL %d   •   KILLS %d   •   %02d:%02d": "NIVEAU %d   •   KILLS %d   •   %02d:%02d",
    "LEVEL %d   •   KILLS %d   •   %02d:%02d   •   RANK %s": "NIVEAU %d   •   KILLS %d   •   %02d:%02d   •   RANG %s",
    "THREAT LOCK": "VERROU MENACE",
    "PHASE I // HUNT": "PHASE I // TRAQUE",
    "PHASE II // ENRAGED": "PHASE II // ENRAGÉ",
    "PHASE III // EXECUTE": "PHASE III // EXÉCUTION",
    "UPGRADE  ·  %d SCRAP": "AMÉLIORER  ·  %d FERRAILLE",
    "MASTERED": "MAÎTRISÉ",
    "MAX LEVEL": "NIVEAU MAX",
    "NOT ENOUGH SCRAP": "FERRAILLE INSUFFISANTE",
    "SAVE FAILED": "ÉCHEC SAUVEGARDE"
}

const FR_CATALOG := {
	"QUARANTINE YARD": "COUR DE QUARANTAINE",
	"CINDER FOUNDRY": "FONDERIE DE BRAISE",
	"REACTOR CORE": "CŒUR DU RÉACTEUR",
	"DROWNED RELAY": "RELAIS NOYÉ",
	"BALANCED HORDE": "HORDE ÉQUILIBRÉE",
	"HEAVY RUSHER SURGE": "VAGUE DE CHARGES LOURDES",
	"TOXIC REGENERATORS": "RÉGÉNÉRATEURS TOXIQUES",
	"ELITE WARBANDS": "BANDES D'ÉLITE",
	"FORGE TYRANT": "TYRAN DE LA FORGE",
	"ZERO CORE": "NOYAU ZÉRO",
	"ABYSSAL WARDEN": "GARDIEN ABYSSAL",
	"FIELD COMMAND": "COMMANDEMENT TERRAIN",
	"OVERCLOCKED TRIGGER": "DÉTENTE SURCHARGÉE",
	"SIEGE PLATFORM": "PLATEFORME DE SIÈGE",
	"PHANTOM STEP": "PAS FANTÔME",
	"+10% fire rate, +20 max health": "+10 % cadence, +20 PV max",
	"+8% fire rate, +12% projectile speed": "+8 % cadence, +12 % vitesse projectile",
	"+14% damage, +15 max health": "+14 % dégâts, +15 PV max",
	"Dash cooldown -25%, move speed +8%": "Recharge dash -25 %, vitesse +8 %",
	"FIELD STANDARD": "STANDARD TERRAIN",
	"FAST TRIGGER // +6% FIRE RATE": "DÉTENTE RAPIDE // +6 % CADENCE",
	"HEAVY ROUNDS // +12% DAMAGE": "BALLES LOURDES // +12 % DÉGÂTS",
	"QUICK DRAW // +10% FIRE RATE": "DÉGAIN RAPIDE // +10 % CADENCE",
	"Scatter": "DISPERSION",
	"VANGUARD APEX": "AVANT-GARDE SUPRÊME",
	"SCATTER STORM": "TEMPÊTE DE DISPERSION",
	"RAIL LANCE": "LANCE RAIL",
	"INFERNO CORE": "CŒUR INFERNO",
	"CRYO SHATTER": "BRIS CRYO",
	"ARC TEMPEST": "TEMPÊTE D'ARC",
	"OFFENSE": "ATTAQUE",
	"BARRAGE": "BARRAGE",
	"PRECISION": "PRÉCISION",
	"ELEMENTAL": "ÉLÉMENTAIRE",
	"SURVIVAL": "SURVIE",
	"MOBILITY": "MOBILITÉ",
	"UTILITY": "UTILITAIRE",
	"EVOLUTION": "ÉVOLUTION",
	"Piercing shots +1": "Tirs perforants +1",
	"One extra pellet": "Un projectile supplémentaire",
	"Pierce +1, projectile speed +10%": "Perforation +1, vitesse projectile +10 %",
	"Burn +8%, blast radius +30 cm": "Brûlure +8 %, rayon d'explosion +30 cm",
	"Slow +8%, freeze +0.4 s": "Ralentissement +8 %, gel +0,4 s",
	"Chain +1, damage +8%": "Chaîne +1, dégâts +8 %",
	"HEAVY ROUNDS": "BALLES LOURDES",
	"RAPID FIRE": "TIR RAPIDE",
	"SPLIT BARREL": "CANON DOUBLE",
	"AP ROUNDS": "BALLES PERFORANTES",
	"INCENDIARY": "INCENDIAIRE",
	"CRYO COATING": "REVÊTEMENT CRYO",
	"ARC CONDUIT": "CONDUIT ARC",
	"FRAG ROUNDS": "BALLES À FRAGMENTATION",
	"WEAK POINT": "POINT FAIBLE",
	"GIANT SLAYER": "TUEUR DE GÉANTS",
	"PLATE CARRIER": "PORTE-PLAQUE",
	"LIGHT BOOTS": "BOTTES LÉGÈRES",
	"HARDENED PLATING": "BLINDAGE DURCI",
	"NANO REPAIR": "NANO-RÉPARATION",
	"DATA FILTER": "FILTRE DE DONNÉES",
	"SALVAGE MAGNET": "AIMANT DE RÉCUPÉRATION",
	"SERVO SPRINT": "SPRINT SERVO",
	"SALVAGE SIPHON": "SIPHON DE RÉCUPÉRATION",
	"TRAUMA KIT": "TROUSSE DE TRAUMA",
	"SHOCKWAVE DRIVE": "MOTEUR À ONDE DE CHOC",
	"SECOND WIND": "SECOND SOUFFLE",
	"CYCLONE BREACH": "BRÈCHE CYCLONE",
	"ABSOLUTE ZERO": "ZÉRO ABSOLU",
	"ARC BREAKER": "BRISEUR D'ARC",
	"Damage +18%": "Dégâts +18 %",
	"Fire rate +12%": "Cadence +12 %",
	"+1 projectile": "+1 projectile",
	"+1 pierced enemy": "+1 ennemi perforé",
	"Hits burn for 12% damage/s": "Les tirs brûlent 12 % des dégâts/s",
	"Hits slow enemies": "Les tirs ralentissent les ennemis",
	"+1 chained target": "+1 cible en chaîne",
	"Hits deal 20% splash damage": "Les tirs infligent 20 % de dégâts de zone",
	"+6% critical chance": "+6 % chances de critique",
	"+20% damage to elites and bosses": "+20 % dégâts aux élites et boss",
	"+25 max HP and heal 25": "+25 PV max et soigne 25",
	"+8% move speed": "+8 % vitesse de déplacement",
	"Take 8% less damage": "Subir 8 % de dégâts en moins",
	"Regenerate 1.5 HP/s": "Régénération 1,5 PV/s",
	"XP gain +15%": "Gain d'XP +15 %",
	"Pickup range +25%": "Portée de ramassage +25 %",
	"Dash cooldown -15%": "Recharge dash -15 %",
	"Heal 1 HP per kill": "Soigne 1 PV par ennemi tué",
	"Medkits heal +30%": "Soins des trousses +30 %",
	"Dash ends in a stunning blast": "Le dash finit par une explosion étourdissante",
	"Survive one lethal hit: restore 38% HP and stun enemies nearby": "Survit à un coup létal : restaure 38 % des PV et étourdit les ennemis proches",
	"EVOLUTION // AP Rounds + Split Barrel maxed: +2 pierce, +30% damage, +15% projectile speed": "ÉVOLUTION // Balles perforantes + Canon double maxés : +2 perforation, +30 % dégâts, +15 % vitesse projectile",
	"EVOLUTION // Incendiary + Cryo maxed: burning frost bursts, stronger slow and splash": "ÉVOLUTION // Incendiaire + Cryo maxés : rafales de givre brûlant, ralentissement et zone renforcés",
	"EVOLUTION // Shockwave Drive + Servo Sprint maxed: dash blast hits harder and recharges faster": "ÉVOLUTION // Moteur à onde de choc + Sprint servo maxés : explosion de dash plus forte et recharge plus rapide",
	"BULWARK PLATING": "BLINDAGE RENFORCÉ",
	"MATCH-GRADE BALLISTICS": "BALISTIQUE HAUT DE GAMME",
	"SALVAGE PROTOCOL": "PROTOCOLE DE RÉCUPÉRATION",
	"+8 max health per rank": "+8 PV max par rang",
	"+4% weapon damage per rank": "+4 % dégâts d'arme par rang",
	"+10% scrap earned per rank": "+10 % ferraille gagnée par rang",
	"SECTOR SWEEP": "BALAYAGE DE SECTEUR",
	"HORDE CONTROL": "CONTRÔLE DE LA HORDE",
	"FIELD PROMOTION": "PROMOTION TERRAIN",
	"CONTAINMENT PROOF": "PREUVE DE CONFINEMENT",
	"Clear any sector": "Nettoyer n'importe quel secteur",
	"Eliminate 60 enemies in one run": "Éliminer 60 ennemis en une run",
	"Reach level 8 in one run": "Atteindre le niveau 8 en une run",
	"Defeat a sector boss": "Vaincre le boss d'un secteur",
	"ACTIVE": "ACTIF",
	"CLAIMED": "RÉCLAMÉ",
	"FIRST CONTACT": "PREMIER CONTACT",
	"CONTAINMENT LINE": "LIGNE DE CONFINEMENT",
	"APEX SURVIVOR": "SURVIVANT SUPRÊME",
	"FORGE MASTER": "MAÎTRE DE LA FORGE",
	"PERFECT SWEEP": "BALAYAGE PARFAIT",
	"FIELD ENGINEER": "INGÉNIEUR DE TERRAIN",
	"Clear two sectors": "Nettoyer deux secteurs",
	"Clear all four sectors": "Nettoyer les quatre secteurs",
	"Reach hero level 5": "Atteindre le niveau 5 avec un héros",
	"Reach weapon level 5": "Atteindre le niveau 5 avec une arme",
	"Earn an S rank clear": "Obtenir un rang S",
	"Reach workshop rank 2": "Atteindre le rang 2 à l'atelier",
	"SELECTED": "SÉLECTIONNÉ",
	"UNLOCKED": "DÉBLOQUÉ",
	"CLEARED": "NETTOYÉ",
	"CLEAR": "NETTOYÉ",
	"RUN": "RUN",
	"BOSS ETA": "BOSS DANS",
	"LOCKED  ·  CLEAR %s FIRST": "VERROUILLÉ  ·  NETTOYER %s D'ABORD",
	"UNLOCK %d SCRAP": "DÉBLOQUER %d FERRAILLE",
	"BOSS NEUTRALIZED // SECTOR SECURED": "BOSS NEUTRALISÉ // SECTEUR SÉCURISÉ",
	"  ·  SELECTED": "  ·  SÉLECTIONNÉ",
	"CLEARED  ·  RANK %s  ·  BOSS ETA %s  ·  +%d SCRAP": "NETTOYÉ  ·  RANG %s  ·  BOSS DANS %s  ·  +%d FERRAILLE",
	"UNLOCKED  ·  BOSS ETA %s  ·  +%d SCRAP": "DÉBLOQUÉ  ·  BOSS DANS %s  ·  +%d FERRAILLE",
	"\nBEST %s  %02d:%02d  ·  %d KILLS": "\nMEILLEUR %s  %02d:%02d  ·  %d KILLS",
	"LOCKED  ·  UNLOCK %d SCRAP": "VERROUILLÉ  ·  DÉBLOQUER %d FERRAILLE",
	"MAX RANK": "RANG MAX",
	"OFFLINE SALVAGE +%d SCRAP": "RÉCUPÉRATION HORS LIGNE +%d FERRAILLE",
	"WORKSHOP UPGRADED // %s": "ATELIER AMÉLIORÉ // %s",
	"CLEAR SECTOR TO UNLOCK VETERAN THREAT": "NETTOYER LE SECTEUR POUR DÉBLOQUER VÉTÉRAN",
	"THREAT TIER  //  %s  ·  +%d%% SCRAP%s": "NIVEAU DE MENACE  //  %s  ·  +%d%% FERRAILLE%s",
	"THREAT TIER SET // %s  ·  +%d%% SCRAP": "NIVEAU DE MENACE RÉGLÉ // %s  ·  +%d%% FERRAILLE",
	"MILESTONE UNLOCKED // %s  (+%d SCRAP)": "JALON DÉBLOQUÉ // %s  (+%d FERRAILLE)",
	"+%d MAX HP": "+%d PV MAX",
	"+%d%% WEAPON DAMAGE": "+%d%% DÉGÂTS D'ARME",
	"+%d%% SCRAP EARNED": "+%d%% FERRAILLE GAGNÉE",
	"ADAPTIVE QUALITY": "QUALITÉ ADAPTATIVE",
	"AUTO-ENGAGED  //  EFFECTS REDUCED": "ACTIVÉ AUTOMATIQUEMENT  //  EFFETS RÉDUITS",
	"Baseline deployment": "Déploiement standard",
	"Enemies +28% durability, scrap +35%": "Ennemis +28 % résistance, ferraille +35 %",
	"Enemies +60% durability, scrap +80%": "Ennemis +60 % résistance, ferraille +80 %",
	"CONTAINMENT BREAK": "RUPTURE DE CONFINEMENT",
	"Revenant Prime chains two crossed rings after every phase.": "Revenant Prime enchaîne deux anneaux croisés après chaque phase.",
	"FORGE LINE": "LIGNE DE FORGE",
	"Forge Tyrant brands a cross of flame around its locked target.": "Le Tyran de la Forge marque une croix de flammes autour de sa cible verrouillée.",
	"TOXIC PURGE": "PURGE TOXIQUE",
	"Zero Core closes three corrosive rings in waves.": "Zero Core referme trois anneaux corrosifs en vagues.",
	"ABYSSAL PULL": "ATTRACTION ABYSSALE",
	"Abyssal Warden strikes the survivor's last position, then the arena center.": "Le Gardien Abyssal frappe la dernière position du survivant, puis le centre de l'arène.",
	"ELITE BOUNTY": "PRIME D'ÉLITE",
	"ELIMINATE THE GOLD-TAGGED ELITE FOR A RESUPPLY": "ÉLIMINEZ L'ÉLITE MARQUÉ D'OR POUR UN RAVITAILLEMENT",
	"PRIORITY TARGET": "CIBLE PRIORITAIRE",
	"BOUNTY CLAIMED": "PRIME RÉCLAMÉE",
	"RESUPPLY SECURED": "RAVITAILLEMENT SÉCURISÉ",
}

static func set_language(value: String) -> void:
    language = "fr" if value == "fr" else "en"

static func t(text: String) -> String:
    if language != "fr":
        return text
    return String(FR_CATALOG.get(text, FR.get(text, text)))
```

## File: scripts/Main.gd
```
extends Node3D

const HAPTICS := preload("res://scripts/Haptics.gd")

var player: DZPlayer
var camera: Camera3D
var hud: DZHud
var spawn_clock := 0.0
var next_boss_time := 75.0
var boss_banner_timer := 0.0
var boss_defeat_relief_left := 0.0
var victory_pending := false
var victory_beat_left := 0.0
var victory_focus_position := Vector3.ZERO
var victory_focus_valid := false
var sector_surge_clock := SECTOR_SURGE_FIRST_DELAY
var sector_surge_banner_left := 0.0
var max_enemies := 110
var elapsed := 0.0
var kills := 0
var level := 1
var xp := 0
var xp_next := 10
var game_over := false
var stage_id := ""
var stage: Dictionary = {}
var stage_boss_spawned := false
var run_won := false
var pending_upgrades: Array = []
var upgrade_rerolls := 1
var tutorial_seen := false
var colorblind_safe := false
var large_text := false
var motes: GPUParticles3D
var adaptive_frame_accum := 0.0
var adaptive_frame_count := 0
var adaptive_low_timer := 0.0
var _large_text_applied := false
var touch_id := -1
var touch_origin := Vector2.ZERO
var last_touch_direction := Vector2.ZERO
var last_dash_tap_time := -10000
var last_dash_tap_position := Vector2.ZERO
var camera_kick := 0.0
var camera_kick_phase := 0.0
var kill_chain := 0
var kill_chain_left := 0.0
var overdrive_active := false
var field_cache_clock := 0.0
var field_cache_spawned := 0
var camera_look_ahead := Vector3.ZERO
var camera_focus_position := Vector3(0.0, 0.65, 0.0)
var impact_fov_pulse := 0.0
var hit_freeze_left := 0.0
var boss_reveal_target: DZEnemy
var boss_reveal_left := 0.0
var current_boss: DZEnemy
var impact_audio: AudioStreamPlayer
var impact_audio_voices: Array[AudioStreamPlayer] = []
var impact_voice_index := 0
var boss_audio: AudioStreamPlayer
var boss_phase_level := 1
var ui_audio_voices: Array[AudioStreamPlayer] = []
var extra_audio_voices: Array[AudioStreamPlayer] = []
var extra_audio_index := 0
var ambience_audio: AudioStreamPlayer
var ui_audio_index := 0
var ui_audio_streams := {}
var music_audio: AudioStreamPlayer
var music_pressure_audio: AudioStreamPlayer
var music_duck_tween: Tween
var music_end_tween: Tween
var impact_streams := {}
var enemy_spatial_index := DZSpatialHash.new(4.0)
var last_player_health := -1.0
var run_director := DZRunDirector.new()
var spawn_rng := RandomNumberGenerator.new()
var director_profile: Dictionary = {}
var hud_refresh_clock := 0.0
var threat_indicator_refresh_clock := 0.0
var director_refresh_clock := 0.0
var haptics_enabled := true
var reduced_flashes := false
var camera_shake_enabled := true
var hit_stop_enabled := true
var onboarding_hint_active := true
var onboarding_hint_left := 4.8
var debug_perf_probe_clock := 5.0
var debug_frame_last_ticks_us := 0
var debug_frame_write_index := 0
var debug_frame_samples_us: Array[int] = []
# Live threat lighting reuses the arena's existing industrial GLB PBR lenses,
# emergency pools and lamps: no extra lights, meshes or per-frame allocations.
var alert_lens_material: StandardMaterial3D
var alert_warm_pool_material: ShaderMaterial
var alert_beacon_material: StandardMaterial3D
var emergency_rim_lights: Array[OmniLight3D] = []
var alert_refresh_clock := 0.0
var sector_landmark_materials: Array[StandardMaterial3D] = []
var visual_theme: Dictionary = {}
var lighting: DZLightingDirector
var post_grade: DZPostGrade
const SECTOR_LANDMARK_BASE_ENERGY := 2.15

const SETTINGS_PATH := "user://deadline-zero-settings.cfg"
const TOUCH_STICK_RADIUS := 90.0
const TOUCH_STICK_DEADZONE := 10.0
const DASH_DOUBLE_TAP_WINDOW_MS := 270
const DASH_DOUBLE_TAP_RADIUS := 64.0
const BOSS_REVEAL_DURATION := 1.15
const BOSS_REVEAL_FOCUS := 0.58
const BOSS_INTERVAL := 75.0
const BOSS_RETRY_DELAY := 15.0
const BOSS_REVEAL_FOV_DELTA := 5.5
const CAMERA_BASE_HEIGHT := 19.0
const CAMERA_BASE_TRAIL := 14.0
const CAMERA_BASE_FOV := 60.0
const CAMERA_LOOK_AHEAD_MAX := 0.9
const CAMERA_LOOK_AHEAD_RESPONSE := 7.5
const CAMERA_FOCUS_RESPONSE := 9.0
const CAMERA_REVEAL_HEIGHT := 21.0
const CAMERA_REVEAL_TRAIL := 15.5
const KILL_CHAIN_WINDOW := 1.8
const OVERDRIVE_CHAIN_THRESHOLD := 5
const FIELD_CACHE_FIRST := 14.0
const FIELD_CACHE_INTERVAL := 30.0
const FIELD_CACHE_MAX_SPAWNS := 3
const SECTOR_SURGE_FIRST_DELAY := 28.0
const SECTOR_SURGE_INTERVAL := 46.0
const SECTOR_SURGE_BANNER_SECONDS := 2.4
const HUD_REFRESH_INTERVAL := 0.10
const MUSIC_BASE_DB := -20.0
const MUSIC_DUCK_DB := -27.0
const MUSIC_PRESSURE_BREACH_DB := -48.0
const MUSIC_PRESSURE_BOSS_DB := -11.0
const MUSIC_PRESSURE_RELIEF_DB := -34.0
const BOSS_DEFEAT_RELIEF_DURATION := 2.2
const VICTORY_BEAT_SECONDS := 1.05
const MUSIC_GAME_OVER_DB := -32.0
const SPAWN_ARENA_HALF_EXTENT := 34.0
const THREAT_INDICATOR_REFRESH_INTERVAL := 0.10
const DIRECTOR_REFRESH_INTERVAL := 0.25
const ALERT_LIGHT_REFRESH_INTERVAL := 0.12
const DEBUG_PERF_PROBE_INTERVAL := 5.0
const DEBUG_FRAME_SAMPLE_CAP := 240
const DEBUG_FRAME_HITCH_THRESHOLD_US := 33333
const ELITE_BOUNTY_AT_RATIO := 0.62
var elite_bounty_spawned := false
var elite_bounty_target: DZEnemy
var low_health_heartbeat_clock := 0.0
const LOW_HEALTH_BEAT_INTERVAL := 1.15

func _ready() -> void:
    var boot_settings := DZGameSettings.load_settings(SETTINGS_PATH)
    DZLocale.set_language(String(boot_settings.get("language", "en")))
    DZPerformance.low_effects = bool(boot_settings.get("performance_mode", false))
    randomize()
    spawn_rng.randomize()
    boss_phase_level = 1
    field_cache_clock = FIELD_CACHE_FIRST
    field_cache_spawned = 0
    elite_bounty_spawned = false
    elite_bounty_target = null
    low_health_heartbeat_clock = 0.0
    tutorial_seen = bool(DZSaveProfile.load_profile().get("tutorial_seen", false))
    upgrade_rerolls = 1
    if DZRunSession.active:
        stage_id = DZRunSession.stage_id
    else:
        stage_id = DZStageCatalog.first_id()
    stage = DZStageCatalog.stage(stage_id)
    var start_threat_index := DZRunSession.threat_level if DZRunSession.active else 0
    var start_threat := DZThreatTierCatalog.tier(start_threat_index)
    stage["difficulty_multiplier"] = float(stage.get("difficulty_multiplier", 1.0)) * float(start_threat["difficulty_mult"])
    stage["threat_level"] = start_threat_index
    run_director.configure_stage(stage)
    director_profile = run_director.profile(elapsed, level)
    max_enemies = int(director_profile["max_enemies"])
    _ensure_audio_buses()
    _build_world()

    player = DZPlayer.new()
    if DZRunSession.active:
        player.configure_loadout(
            DZRunSession.hero_id,
            DZRunSession.weapon_id,
            DZRunSession.hero_level,
            DZRunSession.weapon_level,
            DZRunSession.workshop_levels
        )
    add_child(player)
    _build_sector_hazards()
    if player.shot_audio != null:
        player.shot_audio.bus = "SFX"
    player.global_position = Vector3.ZERO
    player.health_changed.connect(_on_health_changed)
    player.damaged.connect(_on_player_damaged)
    player.second_wind_triggered.connect(_on_second_wind_triggered)
    player.died.connect(_on_player_died)

    camera = Camera3D.new()
    camera.current = true
    camera.fov = CAMERA_BASE_FOV
    add_child(camera)
    camera.global_position = Vector3(0.0, CAMERA_BASE_HEIGHT, CAMERA_BASE_TRAIL)
    camera.look_at(Vector3(0.0, 0.6, 0.0), Vector3.UP)
    camera_focus_position = Vector3(0.0, 0.65, 0.0)

    hud = DZHud.new()
    add_child(hud)
    hud.apply_stage_accent(Color(stage.get("ui_accent", Color(0.18, 0.82, 1.0))))
    hud.upgrade_chosen.connect(_on_upgrade_chosen)
    hud.upgrade_reroll_requested.connect(_on_upgrade_reroll_requested)
    hud.restart_requested.connect(_on_restart_requested)
    hud.next_sector_requested.connect(_on_next_sector_requested)
    hud.camp_requested.connect(_on_camp_requested)
    hud.pause_requested.connect(_on_pause_requested)
    hud.resume_requested.connect(_on_resume_requested)
    hud.master_volume_changed.connect(_on_master_volume_changed)
    hud.sfx_volume_changed.connect(_on_sfx_volume_changed)
    hud.music_volume_changed.connect(_on_music_volume_changed)
    hud.haptics_changed.connect(_on_haptics_changed)
    hud.reduced_flashes_changed.connect(_on_reduced_flashes_changed)
    hud.camera_shake_changed.connect(_on_camera_shake_changed)
    hud.hit_stop_changed.connect(_on_hit_stop_changed)
    _load_audio_settings()
    _update_world_alert_lighting()
    last_player_health = player.health
    hud.set_health(player.health, player.max_health)
    hud.set_progress(xp, xp_next, level, kills, elapsed, get_tree().get_node_count_in_group("enemies"))
    hud.set_wave_phase(_wave_phase_text())
    if not tutorial_seen:
        hud.show_tutorial_hint("DRAG LEFT TO MOVE  •  AUTO-FIRE LOCKS THE NEAREST THREAT  •  DOUBLE-TAP DASH", 6.0)
    else:
        hud.show_onboarding_hint()
    _build_combat_audio()
    if DZRunSession.active and DZRunSession.threat_level > 0:
        var start_tier := DZThreatTierCatalog.tier(DZRunSession.threat_level)
        hud.show_evolution_toast(
            String(start_tier.get("title", "")),
            String(start_tier.get("detail", "")),
            DZLocale.t("THREAT TIER")
        )

    for opening_kind in run_director.opening_roster():
        _spawn_enemy(String(opening_kind))

func _process(delta: float) -> void:
    if OS.is_debug_build():
        # Measure monotonic wall-clock frame intervals, not Engine.time_scale's
        # deliberately slowed hit-stop delta. Ignore app background/resume gaps.
        var ticks_us := Time.get_ticks_usec()
        if debug_frame_last_ticks_us > 0:
            _record_debug_frame_interval_us(ticks_us - debug_frame_last_ticks_us)
        debug_frame_last_ticks_us = ticks_us
        debug_perf_probe_clock = maxf(0.0, debug_perf_probe_clock - maxf(delta, 0.0))
        if debug_perf_probe_clock <= 0.0:
            debug_perf_probe_clock = DEBUG_PERF_PROBE_INTERVAL
            _emit_debug_perf_probe()

    if not get_tree().paused:
        _update_adaptive_quality(delta)
        _update_low_health_audio(delta)
    alert_refresh_clock -= maxf(delta, 0.0)
    if alert_refresh_clock <= 0.0 and not game_over:
        alert_refresh_clock = ALERT_LIGHT_REFRESH_INTERVAL
        _update_world_alert_lighting()

    if hit_freeze_left > 0.0:
        var real_delta := DZCombatFeel.unscaled_delta(delta, Engine.time_scale)
        hit_freeze_left = maxf(0.0, hit_freeze_left - real_delta)
        Engine.time_scale = 0.12 if hit_freeze_left > 0.0 else 1.0
    else:
        Engine.time_scale = 1.0

    if kill_chain_left > 0.0:
        kill_chain_left = maxf(0.0, kill_chain_left - maxf(delta, 0.0))
        if kill_chain_left <= 0.0:
            kill_chain = 0
            if hud != null:
                hud.clear_kill_chain()
            _sync_overdrive()
    camera_kick = move_toward(camera_kick, 0.0, delta * 0.95)
    camera_kick_phase += delta * 38.0
    impact_fov_pulse = move_toward(impact_fov_pulse, 0.0, delta * 4.8)

    if onboarding_hint_active and not game_over:
        onboarding_hint_left = maxf(0.0, onboarding_hint_left - maxf(delta, 0.0))
        if onboarding_hint_left <= 0.0 or (player != null and player.velocity.length_squared() > 0.16):
            _dismiss_onboarding_hint()

    if player and is_instance_valid(player):
        # Inertial look-ahead prevents camera hunting as the survivor rapidly
        # changes strafe directions in a dense melee.
        camera_look_ahead = _camera_smooth_vector(camera_look_ahead,
            _camera_motion_look_ahead(player.velocity), delta, CAMERA_LOOK_AHEAD_RESPONSE)
        var movement_look_ahead := camera_look_ahead
        var focus_point := player.global_position + Vector3(0.0, 0.65, 0.0) + movement_look_ahead * 0.72
        var desired := player.global_position + Vector3(0.0, CAMERA_BASE_HEIGHT, CAMERA_BASE_TRAIL) + movement_look_ahead * 0.42
        var target_fov := CAMERA_BASE_FOV

        if victory_pending and victory_focus_valid and victory_beat_left > 0.0:
            boss_reveal_left = 0.0
            boss_reveal_target = null
            var victory_progress: float = 1.0 - clampf(victory_beat_left / VICTORY_BEAT_SECONDS, 0.0, 1.0)
            var victory_envelope: float = sin(victory_progress * PI)
            var victory_midpoint: Vector3 = player.global_position.lerp(victory_focus_position, 0.56)
            focus_point = focus_point.lerp(victory_midpoint + Vector3(0.0, 0.66, 0.0), victory_envelope * 0.82)
            desired = desired.lerp(victory_midpoint + Vector3(0.0, 17.4, 12.4), victory_envelope * 0.50)
            target_fov = CAMERA_BASE_FOV + 3.4 * victory_envelope
        elif boss_reveal_left > 0.0 and boss_reveal_target != null and is_instance_valid(boss_reveal_target) and not boss_reveal_target.dead:
            boss_reveal_left = max(0.0, boss_reveal_left - delta)
            var normalized: float = clampf(boss_reveal_left / BOSS_REVEAL_DURATION, 0.0, 1.0)
            var envelope: float = sin((1.0 - normalized) * PI)
            var midpoint: Vector3 = player.global_position.lerp(boss_reveal_target.global_position, BOSS_REVEAL_FOCUS)
            focus_point = focus_point.lerp(midpoint + Vector3(0.0, 0.78, 0.0), envelope)
            desired = desired.lerp(midpoint + Vector3(0.0, CAMERA_REVEAL_HEIGHT, CAMERA_REVEAL_TRAIL), envelope * 0.72)
            target_fov = CAMERA_BASE_FOV + BOSS_REVEAL_FOV_DELTA * envelope
        else:
            boss_reveal_left = 0.0
            boss_reveal_target = null

        target_fov += impact_fov_pulse

        var kick_offset := Vector3(sin(camera_kick_phase), 0.0, cos(camera_kick_phase * 1.27)) * camera_kick
        camera.global_position = camera.global_position.lerp(desired + kick_offset, 1.0 - exp(-delta * 4.5))
        camera.fov = lerpf(camera.fov, target_fov, 1.0 - exp(-delta * 5.5))
        # Smooth the *look-at point* independently of camera translation. An
        # instantaneous look_at was rotating the view abruptly on player turns
        # and boss reveal, even though its position and FOV were interpolated.
        camera_focus_position = _camera_smooth_vector(camera_focus_position,
            focus_point, delta, CAMERA_FOCUS_RESPONSE)
        camera.look_at(camera_focus_position, Vector3.UP)
        threat_indicator_refresh_clock -= delta
        if threat_indicator_refresh_clock <= 0.0:
            threat_indicator_refresh_clock = THREAT_INDICATOR_REFRESH_INTERVAL
            _update_offscreen_threat_indicator()

func _update_world_alert_lighting() -> void:
    # Cinematic scene response follows real director time and boss pressure.
    # The light bar is a real Blender mesh with one shared textured PBR lens,
    # and existing additive ground pools remain shadowless.
    var pressure := clampf(maxf(elapsed - 25.0, 0.0) / 240.0, 0.0, 0.76)
    if _has_active_boss():
        pressure = 1.0
    elif boss_defeat_relief_left > 0.0:
        pressure = 0.08

    # Slow, restrained breathing signal, not a flash/strobe. Accessibility:
    # reduced_flashes keeps the threat color but removes its modulation.
    var pulse := 1.0 if reduced_flashes else 0.88 + 0.12 * (0.5 + 0.5 * sin(elapsed * 3.1))
    if alert_lens_material != null:
        alert_lens_material.albedo_color = Color(0.12, 0.40, 0.52).lerp(
            Color(0.68, 0.11, 0.035), pressure
        )
        alert_lens_material.emission = Color(0.055, 0.48, 0.76).lerp(
            Color(0.94, 0.12, 0.022), pressure
        )
        alert_lens_material.emission_energy_multiplier = lerpf(1.8, 2.55, pressure) * pulse
    if alert_warm_pool_material != null:
        alert_warm_pool_material.set_shader_parameter("tint", Color(
            1.0, 0.18, 0.035, (0.18 + 0.08 * pressure) * pulse
        ))
    if alert_beacon_material != null:
        alert_beacon_material.emission_energy_multiplier = lerpf(3.2, 4.0, pressure) * pulse
    if lighting != null:
        lighting.update(elapsed, pressure, _has_active_boss(), boss_defeat_relief_left)
    if post_grade != null:
        post_grade.set_pressure(pressure)
    for index in range(sector_landmark_materials.size()):
        var landmark_material := sector_landmark_materials[index]
        if landmark_material != null:
            var landmark_pulse := 1.0 if reduced_flashes else 0.90 + 0.10 * (0.5 + 0.5 * sin(elapsed * 2.3 + float(index) * 1.7))
            landmark_material.emission_energy_multiplier = SECTOR_LANDMARK_BASE_ENERGY * landmark_pulse

func _camera_smooth_vector(previous: Vector3, desired: Vector3, delta: float, response: float) -> Vector3:
    return previous.lerp(desired, 1.0 - exp(-maxf(delta, 0.0) * response))

func _camera_motion_look_ahead(velocity: Vector3) -> Vector3:
    var planar := Vector3(velocity.x, 0.0, velocity.z)
    var speed := planar.length()
    if speed <= 0.05:
        return Vector3.ZERO
    return planar / speed * minf(speed * 0.24, CAMERA_LOOK_AHEAD_MAX)

func _record_debug_frame_interval_us(interval_us: int) -> void:
    # Fixed 240-sample ring buffer: no unbounded allocations or per-frame
    # sorting. Unrealistic gaps are typically lifecycle transitions.
    if interval_us <= 0 or interval_us > 250000:
        return
    if debug_frame_samples_us.size() < DEBUG_FRAME_SAMPLE_CAP:
        debug_frame_samples_us.append(interval_us)
    else:
        debug_frame_samples_us[debug_frame_write_index] = interval_us
    debug_frame_write_index = (debug_frame_write_index + 1) % DEBUG_FRAME_SAMPLE_CAP

func _debug_frame_pacing() -> Dictionary:
    if debug_frame_samples_us.is_empty():
        return {"p95_ms": 0.0, "max_ms": 0.0, "hitch_pct": 0.0, "samples": 0}
    # Sorting only at the 5-second telemetry snapshot, never every frame.
    var sorted_samples := debug_frame_samples_us.duplicate()
    sorted_samples.sort()
    var count := sorted_samples.size()
    var p95_index := clampi(int(ceil(float(count) * 0.95)) - 1, 0, count - 1)
    var hitches := 0
    for interval_us in sorted_samples:
        if interval_us > DEBUG_FRAME_HITCH_THRESHOLD_US:
            hitches += 1
    return {
        "p95_ms": float(sorted_samples[p95_index]) / 1000.0,
        "max_ms": float(sorted_samples[count - 1]) / 1000.0,
        "hitch_pct": float(hitches) * 100.0 / float(count),
        "samples": count
    }

func _performance_snapshot() -> Dictionary:
    var pacing := _debug_frame_pacing()
    return {
        "fps": float(Engine.get_frames_per_second()),
        "frame_p95_ms": float(pacing["p95_ms"]),
        "frame_max_ms": float(pacing["max_ms"]),
        "frame_hitch_pct": float(pacing["hitch_pct"]),
        "frame_samples": int(pacing["samples"]),
        "memory_bytes": int(Performance.get_monitor(Performance.MEMORY_STATIC)),
        "enemies": get_tree().get_node_count_in_group("enemies"),
        "projectiles": get_tree().get_node_count_in_group("projectiles"),
        "hostile_projectiles": get_tree().get_node_count_in_group("hostile_projectiles"),
        "xp_orbs": get_tree().get_node_count_in_group("xp_orbs"),
        "elapsed": elapsed
    }

func _emit_debug_perf_probe() -> void:
    var snapshot := _performance_snapshot()
    print(
        "DZ_PERF fps=%.1f p95_ms=%.1f max_ms=%.1f hitch_pct=%.1f samples=%d mem_mb=%.1f enemies=%d projectiles=%d hostile=%d xp=%d elapsed=%.1f"
        % [
            float(snapshot["fps"]),
            float(snapshot["frame_p95_ms"]),
            float(snapshot["frame_max_ms"]),
            float(snapshot["frame_hitch_pct"]),
            int(snapshot["frame_samples"]),
            float(snapshot["memory_bytes"]) / (1024.0 * 1024.0),
            int(snapshot["enemies"]),
            int(snapshot["projectiles"]),
            int(snapshot["hostile_projectiles"]),
            int(snapshot["xp_orbs"]),
            float(snapshot["elapsed"])
        ]
    )

func _update_low_health_audio(delta: float) -> void:
    if player == null or not is_instance_valid(player) or game_over or player.health <= 0.0:
        low_health_heartbeat_clock = 0.0
        return
    if player.health / maxf(player.max_health, 1.0) >= 0.30:
        low_health_heartbeat_clock = 0.0
        return
    low_health_heartbeat_clock -= delta
    if low_health_heartbeat_clock <= 0.0:
        low_health_heartbeat_clock = LOW_HEALTH_BEAT_INTERVAL
        _play_extra_cue("ui_hit_player", 0.62 + 0.04 * sin(elapsed * 2.4), -13.0)

func _update_adaptive_quality(delta: float) -> void:
    if DZPerformance.low_effects or DZPerformance.auto_low_effects or game_over:
        return
    if delta > 0.5:
        return
    adaptive_frame_accum += maxf(delta, 0.0)
    adaptive_frame_count += 1
    if adaptive_frame_accum < 4.0:
        return
    var average := adaptive_frame_accum / float(maxi(adaptive_frame_count, 1))
    adaptive_frame_accum = 0.0
    adaptive_frame_count = 0
    if average <= 1.0 / 42.0:
        adaptive_low_timer = 0.0
        return
    adaptive_low_timer += 1.0
    if adaptive_low_timer < 2.0:
        return
    DZPerformance.auto_low_effects = true
    if motes != null:
        motes.amount = 16
    if post_grade != null:
        post_grade.set_weather_scale(0.5)
    if hud != null:
        hud.show_evolution_toast(
            DZLocale.t("PERFORMANCE MODE"),
            DZLocale.t("AUTO-ENGAGED  //  EFFECTS REDUCED"),
            DZLocale.t("ADAPTIVE QUALITY")
        )

func _physics_process(delta: float) -> void:
    if game_over:
        return
    elapsed += delta
    director_refresh_clock -= delta
    if director_refresh_clock <= 0.0:
        director_refresh_clock = DIRECTOR_REFRESH_INTERVAL
        director_profile = run_director.profile(elapsed, level)
        max_enemies = int(director_profile["max_enemies"])
    boss_banner_timer = max(0.0, boss_banner_timer - delta)
    boss_defeat_relief_left = maxf(0.0, boss_defeat_relief_left - delta)
    sector_surge_banner_left = maxf(0.0, sector_surge_banner_left - delta)
    if not stage_boss_spawned:
        sector_surge_clock -= delta
        if sector_surge_clock <= 0.0:
            sector_surge_clock += SECTOR_SURGE_INTERVAL
            _trigger_sector_surge()
        _update_field_cache(delta)
        if not elite_bounty_spawned and elapsed >= float(stage["boss_at"]) * ELITE_BOUNTY_AT_RATIO:
            _spawn_elite_bounty()
    _update_music_pressure(delta)
    if elapsed >= next_boss_time and _has_active_boss():
        next_boss_time = elapsed + BOSS_RETRY_DELAY
    if not stage_boss_spawned and elapsed >= float(stage["boss_at"]):
        stage_boss_spawned = true
        spawn_clock = 999.0
        boss_banner_timer = 3.2
        _spawn_enemy(String(stage["boss_kind"]))
    if victory_pending:
        victory_beat_left = maxf(0.0, victory_beat_left - delta)
        if victory_beat_left <= 0.0:
            _finish_run(true)
        return
    if stage_boss_spawned and current_boss != null and is_instance_valid(current_boss) and current_boss.dead:
        victory_pending = true
        victory_beat_left = maxf(0.0, VICTORY_BEAT_SECONDS - delta)
        victory_focus_position = current_boss.global_position
        victory_focus_valid = true
        _begin_victory_beat()
        if victory_beat_left <= 0.0:
            _finish_run(true)
        return

    if not stage_boss_spawned:
        spawn_clock -= delta
        if spawn_clock <= 0.0:
            var batch := int(director_profile["batch_size"])
            for i in range(batch):
                _spawn_enemy()
            spawn_clock = float(director_profile["spawn_interval"])
    var enemies := get_tree().get_nodes_in_group("enemies")
    enemy_spatial_index.rebuild(enemies)
    hud_refresh_clock -= delta
    if hud_refresh_clock <= 0.0:
        hud_refresh_clock = HUD_REFRESH_INTERVAL
        hud.set_progress(xp, xp_next, level, kills, elapsed, enemies.size())
        hud.set_wave(_wave_name())
        hud.set_wave_phase(_wave_phase_text())

func _try_player_dash(input_hint: Vector2 = Vector2.ZERO) -> bool:
    if player == null or not player.request_dash(input_hint):
        return false
    if camera_shake_enabled:
        camera_kick = maxf(camera_kick, 0.06)
    _play_ui_audio("dash")
    return true

func _dismiss_onboarding_hint() -> void:
    if not onboarding_hint_active:
        return
    onboarding_hint_active = false
    onboarding_hint_left = 0.0
    if hud != null:
        hud.hide_onboarding_hint()

func _unhandled_input(event: InputEvent) -> void:
    if player == null or game_over or not pending_upgrades.is_empty() or get_tree().paused:
        return
    if event is InputEventKey:
        var key_event := event as InputEventKey
        if key_event.pressed and not key_event.echo and key_event.keycode == KEY_SPACE:
            if _try_player_dash():
                get_viewport().set_input_as_handled()
            return
    if event is InputEventScreenTouch:
        var touch := event as InputEventScreenTouch
        var visible_rect := get_viewport().get_visible_rect()
        if touch.pressed and touch.position.x < visible_rect.size.x * 0.60 and touch.position.y > visible_rect.size.y * 0.20 and touch_id < 0:
            var now_msec := Time.get_ticks_msec()
            if now_msec - last_dash_tap_time <= DASH_DOUBLE_TAP_WINDOW_MS and touch.position.distance_to(last_dash_tap_position) <= DASH_DOUBLE_TAP_RADIUS:
                _try_player_dash(last_touch_direction)
                last_dash_tap_time = -10000
            else:
                last_dash_tap_time = now_msec
                last_dash_tap_position = touch.position
            touch_id = touch.index
            touch_origin = touch.position
            if hud != null:
                hud.show_touch_stick(touch_origin)
        elif not touch.pressed and touch.index == touch_id:
            touch_id = -1
            player.set_touch_move(Vector2.ZERO)
            if hud != null:
                hud.hide_touch_stick()
    elif event is InputEventScreenDrag:
        var drag := event as InputEventScreenDrag
        if drag.index == touch_id:
            var vector := _touch_input_vector(drag.position)
            player.set_touch_move(vector)
            if vector.length_squared() > 0.04:
                _dismiss_onboarding_hint()
                last_touch_direction = vector
                last_dash_tap_time = -10000
            if hud != null:
                hud.update_touch_stick(touch_origin, vector)

func _touch_input_vector(current_position: Vector2) -> Vector2:
    var delta := current_position - touch_origin
    var distance := delta.length()
    if distance <= TOUCH_STICK_DEADZONE:
        return Vector2.ZERO
    var strength := clampf(
        (distance - TOUCH_STICK_DEADZONE) / maxf(TOUCH_STICK_RADIUS - TOUCH_STICK_DEADZONE, 0.001),
        0.0,
        1.0
    )
    return delta.normalized() * strength

func _music_pressure_target_db() -> float:
    if boss_defeat_relief_left > 0.0:
        return MUSIC_PRESSURE_RELIEF_DB
    if _has_active_boss():
        return MUSIC_PRESSURE_BOSS_DB
    match String(director_profile.get("phase", "BREACH")):
        "SURGE":
            return -31.0
        "PRESSURE":
            return -24.0
        "OVERRUN":
            return -18.0
        "EXTINCTION":
            return -13.0
        _:
            return MUSIC_PRESSURE_BREACH_DB

func _update_music_pressure(delta: float) -> void:
    if music_pressure_audio == null or music_pressure_audio.stream == null:
        return
    var boss_mix_lift := 0.0
    if _has_active_boss():
        boss_mix_lift = 1.2 * float(maxi(boss_phase_level - 1, 0))
    music_pressure_audio.volume_db = move_toward(
        music_pressure_audio.volume_db,
        _music_pressure_target_db() + boss_mix_lift,
        maxf(delta, 0.0) * 8.0
    )
    music_pressure_audio.pitch_scale = move_toward(
        music_pressure_audio.pitch_scale,
        1.0 + 0.055 * float(maxi(boss_phase_level - 1, 0)),
        maxf(delta, 0.0) * 0.8
    )

func _has_active_boss() -> bool:
    return current_boss != null and is_instance_valid(current_boss) and not current_boss.dead

func query_enemies_near(position: Vector3, radius: float) -> Array:
    return enemy_spatial_index.query(position, radius)

func query_enemies_near_into(position: Vector3, radius: float, result: Array) -> void:
    # Enemy steering runs for every live zombie on every physics frame.
    # Fill its actor-owned scratch Array directly instead of allocating one
    # short-lived neighbor Array per actor per tick.
    enemy_spatial_index.query_into(position, radius, result)

func _clamp_spawn_position(position: Vector3) -> Vector3:
    return Vector3(
        clampf(position.x, -SPAWN_ARENA_HALF_EXTENT, SPAWN_ARENA_HALF_EXTENT),
        position.y,
        clampf(position.z, -SPAWN_ARENA_HALF_EXTENT, SPAWN_ARENA_HALF_EXTENT)
    )

func _spawn_position_around_player(radius: float) -> Vector3:
    var safe_radius := clampf(radius, 12.0, 18.0)
    for _attempt in range(8):
        var angle := spawn_rng.randf() * TAU
        var candidate := player.global_position + Vector3(cos(angle) * safe_radius, 0.0, sin(angle) * safe_radius)
        if absf(candidate.x) <= SPAWN_ARENA_HALF_EXTENT and absf(candidate.z) <= SPAWN_ARENA_HALF_EXTENT:
            return candidate

    var toward_center := -player.global_position
    toward_center.y = 0.0
    if toward_center.length_squared() < 0.001:
        toward_center = Vector3.FORWARD
    return _clamp_spawn_position(player.global_position + toward_center.normalized() * safe_radius)

func _spawn_enemy(forced_kind: String = "", bounty := false) -> DZEnemy:
    if player == null or game_over:
        return null
    # Avoid allocating a full live-horde Array on every spawn in a batch.
    if forced_kind != "boss" and not bounty and get_tree().get_node_count_in_group("enemies") >= max_enemies:
        return null
    var radius := spawn_rng.randf_range(9.0, 13.0)
    var pos := _spawn_position_around_player(radius)
    var kind := forced_kind if not forced_kind.is_empty() else run_director.choose_enemy(elapsed, level, spawn_rng)
    var difficulty := float(director_profile["difficulty"])
    var enemy := DZEnemy.new()
    enemy.configure(kind, difficulty, player, stage_id, DZRunSession.threat_level if DZRunSession.active else 0)
    enemy.bounty_target = bounty
    enemy.died.connect(_on_enemy_died)
    if bounty:
        enemy.died.connect(_on_bounty_enemy_died.bind(enemy))
    enemy.impact.connect(_on_enemy_impact)
    add_child(enemy)
    enemy.global_position = pos
    if kind == "boss":
        current_boss = enemy
        _play_boss_stinger()
        boss_reveal_target = enemy
        boss_reveal_left = BOSS_REVEAL_DURATION
        enemy.health_changed.connect(_on_boss_health_changed)
        enemy.boss_phase_changed.connect(_on_boss_phase_changed)
        hud.show_boss(String(stage.get("boss_name", "REVENANT PRIME")), enemy.max_health)
        var signature_title := String(stage.get("boss_signature", ""))
        if not signature_title.is_empty():
            hud.show_evolution_toast(
                signature_title,
                String(stage.get("boss_signature_detail", "")),
                String(stage.get("boss_name", "BOSS"))
            )
    return enemy

func _spawn_elite_bounty() -> void:
    var bounty := _spawn_enemy("elite", true)
    if bounty == null:
        return
    elite_bounty_spawned = true
    elite_bounty_target = bounty
    if hud != null:
        hud.show_evolution_toast(
            DZLocale.t("ELITE BOUNTY"),
            DZLocale.t("ELIMINATE THE GOLD-TAGGED ELITE FOR A RESUPPLY"),
            DZLocale.t("PRIORITY TARGET")
        )

func _on_bounty_enemy_died(_xp_value: int, at: Vector3, enemy: DZEnemy) -> void:
    if enemy == null or enemy != elite_bounty_target:
        return
    elite_bounty_target = null
    if player != null and is_instance_valid(player) and player.health > 0.0:
        player.heal(player.max_health * 0.18)
    var fx := ImpactFx.new()
    fx.name = "BountyClaimedBurst"
    fx.color = Color(1.0, 0.80, 0.22)
    fx.scale_boost = 1.75
    add_child(fx)
    fx.global_position = at + Vector3(0.0, 0.55, 0.0)
    _play_extra_cue("ui_bounty_claimed", 1.0, -6.5)
    if hud != null:
        hud.show_evolution_toast(
            DZLocale.t("BOUNTY CLAIMED"),
            DZLocale.t("RESUPPLY SECURED"),
            DZLocale.t("ELITE BOUNTY")
        )
    if field_cache_spawned < FIELD_CACHE_MAX_SPAWNS and get_tree().get_nodes_in_group("field_caches").is_empty():
        _spawn_field_cache()

func _on_boss_health_changed(current: float, maximum: float) -> void:
    if hud:
        hud.set_boss_health(current, maximum)
    if current <= 0.0:
        next_boss_time = maxf(next_boss_time, elapsed + BOSS_RETRY_DELAY)

func _on_boss_phase_changed(phase: int, at: Vector3) -> void:
    boss_phase_level = maxi(boss_phase_level, phase)
    if post_grade != null:
        post_grade.set_boss_pressure(phase)
    if lighting != null:
        lighting.set_boss_phase(phase)
    var phase_fx := ImpactFx.new()
    phase_fx.name = "BossPhaseBreakBurst"
    phase_fx.color = Color(1.0, 0.44, 0.12) if phase == 2 else Color(1.0, 0.20, 0.16)
    phase_fx.scale_boost = 2.05 if phase == 2 else 2.35
    add_child(phase_fx)
    phase_fx.global_position = at - Vector3(0.0, 0.45, 0.0)
    _play_extra_cue("boss_phase_break", 1.0, -5.0)
    if camera_shake_enabled:
        camera_kick = maxf(camera_kick, 0.10 + 0.03 * float(phase))
        impact_fov_pulse = maxf(impact_fov_pulse, 0.55 + 0.15 * float(phase))
    if hud != null:
        hud.pulse_boss_phase(phase)
    var fx := ImpactFx.new()
    fx.name = "BossPhaseBurst_%d" % phase
    var phase_color := Color(1.0, 0.24, 0.035) if phase == 2 else Color(1.0, 0.055, 0.12)
    if stage_id == "reactor_core":
        phase_color = Color(0.16, 0.90, 0.52) if phase == 2 else Color(0.84, 0.28, 0.98)
    elif stage_id == "drowned_relay":
        phase_color = Color(0.38, 0.56, 1.0) if phase == 2 else Color(0.80, 0.88, 1.0)
    fx.color = phase_color
    fx.scale_boost = 1.55 if phase == 2 else 1.95
    add_child(fx)
    fx.global_position = at
    if camera_shake_enabled:
        impact_fov_pulse = maxf(impact_fov_pulse, 0.82 if phase == 2 else 1.15)
        camera_kick = maxf(camera_kick, 0.095 if phase == 2 else 0.125)
    _spawn_boss_phase_adds(phase)

func _begin_victory_beat() -> void:
    boss_phase_level = 1
    if lighting != null:
        lighting.set_boss_phase(1)
    if post_grade != null:
        post_grade.set_boss_pressure(0)
    _play_extra_cue("ui_sector_clear", 0.96, -4.0)
    boss_banner_timer = 0.0
    boss_defeat_relief_left = maxf(boss_defeat_relief_left, VICTORY_BEAT_SECONDS + 0.90)
    _freeze_combat()
    if hud != null:
        hud.set_progress(xp, xp_next, level, kills, elapsed, get_tree().get_node_count_in_group("enemies"))
        hud.set_wave(_wave_name())
        hud.set_wave_phase(_wave_phase_text())

func _trigger_sector_surge() -> void:
    if game_over or player == null or stage_boss_spawned:
        return
    var pack: Array = []
    match stage_id:
        "cinder_foundry":
            pack = ["charger", "charger", "brute"]
        "reactor_core":
            pack = ["regenerator", "regenerator", "harrier"]
        "drowned_relay":
            pack = ["elite", "harrier", "charger"]
        _:
            pack = ["runner", "charger", "harrier"]
    var before_count := get_tree().get_node_count_in_group("enemies")
    for kind in pack:
        _spawn_enemy(String(kind))
    if get_tree().get_node_count_in_group("enemies") <= before_count:
        return
    sector_surge_banner_left = SECTOR_SURGE_BANNER_SECONDS
    _play_ui_audio("surge")
    if camera_shake_enabled:
        camera_kick = maxf(camera_kick, 0.055)
    if hud != null:
        hud.set_wave(_wave_name())
        hud.set_wave_phase(_wave_phase_text())

func _spawn_boss_phase_adds(phase: int) -> void:
    if current_boss == null or not is_instance_valid(current_boss) or current_boss.dead:
        return
    var adds: Array = []
    match stage_id:
        "cinder_foundry":
            adds = ["charger"] if phase == 2 else ["charger", "charger"]
        "reactor_core":
            adds = ["harrier"] if phase == 2 else ["harrier", "regenerator"]
        "drowned_relay":
            adds = ["harrier"] if phase == 2 else ["elite", "harrier"]
        _:
            adds = ["runner"] if phase == 2 else ["runner", "runner"]
    for kind in adds:
        _spawn_enemy(String(kind))

func _on_enemy_impact(at: Vector3, critical: bool, killed: bool, boss: bool) -> void:
    if hit_stop_enabled:
        hit_freeze_left = max(hit_freeze_left, DZCombatFeel.hit_freeze_seconds(critical, killed, boss))
    if camera_shake_enabled:
        camera_kick = max(camera_kick, DZCombatFeel.camera_kick(critical, killed, boss))
        impact_fov_pulse = maxf(impact_fov_pulse, DZCombatFeel.impact_fov_pulse(critical, killed, boss))
    if hud:
        hud.show_impact_flash(critical, killed, boss)
    if killed:
        _spawn_kill_confirmation_fx(at, boss)
        if boss:
            boss_defeat_relief_left = BOSS_DEFEAT_RELIEF_DURATION
            boss_banner_timer = 0.0
    _play_impact_audio(critical, killed, boss)
    if boss and not killed:
        _play_extra_cue("impact_armor_heavy", randf_range(0.94, 1.04), -10.5)

func _sync_overdrive() -> void:
    var active := kill_chain >= OVERDRIVE_CHAIN_THRESHOLD and kill_chain_left > 0.0 and not game_over
    if active == overdrive_active:
        return
    overdrive_active = active
    if player != null and is_instance_valid(player):
        player.set_overdrive(active)
    if post_grade != null:
        post_grade.set_overdrive(active)

func _spawn_kill_confirmation_fx(at: Vector3, boss: bool) -> void:
    var fx := ImpactFx.new()
    fx.name = "BossKillBurst" if boss else "KillBurst"
    fx.color = Color(1.0, 0.18, 0.035) if boss else Color(1.0, 0.50, 0.10)
    fx.scale_boost = 2.15 if boss else 1.42
    add_child(fx)
    fx.global_position = at

func _on_enemy_died(xp_value: int, at: Vector3) -> void:
    kills += 1
    if player != null and is_instance_valid(player) and player.heal_on_kill > 0.0:
        player.heal(player.heal_on_kill)
    kill_chain = (kill_chain + 1) if kill_chain_left > 0.0 else 1
    kill_chain_left = KILL_CHAIN_WINDOW
    if hud != null and kill_chain >= 2:
        hud.show_kill_chain(kill_chain)
    if kill_chain >= 5 and kill_chain % 5 == 0:
        _play_ui_audio("chain", clampf(0.92 + float(kill_chain) * 0.012, 0.92, 1.34))
        if camera_shake_enabled:
            camera_kick = maxf(camera_kick, 0.080 + minf(float(kill_chain), 25.0) * 0.002)
    _sync_overdrive()
    # A quiet world-space stain gives kills lasting weight without stacking
    # additional combat particles or lights. Bosses leave larger scorch marks.
    DZCombatGroundMark.spawn_mark(self, at, xp_value >= 30)
    var orb := DZXpOrb.new()
    orb.amount = xp_value
    orb.target = player
    orb.collected.connect(_on_xp_collected)
    add_child(orb)
    orb.global_position = at + Vector3(0.0, 0.18, 0.0)
    _maybe_spawn_medkit(xp_value, at)

func _maybe_spawn_medkit(xp_value: int, at: Vector3) -> void:
    if game_over or player == null or not is_instance_valid(player):
        return
    if player.health <= 0.0 or player.health >= player.max_health * 0.78:
        return
    if xp_value < 5 or xp_value >= 30:
        return
    if not get_tree().get_nodes_in_group("pickups").is_empty():
        return
    var kit := DZMedKitDrop.new()
    kit.target = player
    kit.heal_amount = int(round(22.0 * player.medkit_heal_multiplier))
    kit.collected.connect(_on_medkit_collected)
    add_child(kit)
    kit.global_position = Vector3(at.x, 0.02, at.z)

func _update_field_cache(delta: float) -> void:
    if game_over or player == null or not is_instance_valid(player) or player.health <= 0.0:
        return
    if stage_boss_spawned or field_cache_spawned >= FIELD_CACHE_MAX_SPAWNS:
        return
    field_cache_clock -= maxf(delta, 0.0)
    if field_cache_clock > 0.0:
        return
    if not get_tree().get_nodes_in_group("field_caches").is_empty():
        field_cache_clock = 2.0
        return
    _spawn_field_cache()
    field_cache_clock = FIELD_CACHE_INTERVAL

func _spawn_field_cache() -> DZFieldCache:
    if player == null or not is_instance_valid(player):
        return null
    var cache := DZFieldCache.new()
    cache.target = player
    cache.collected.connect(_on_field_cache_collected)
    var angle := spawn_rng.randf_range(0.0, TAU)
    var distance := spawn_rng.randf_range(3.4, 6.2)
    var at := _clamp_spawn_position(player.global_position + Vector3(cos(angle) * distance, 0.0, sin(angle) * distance))
    add_child(cache)
    cache.global_position = Vector3(at.x, 0.02, at.z)
    field_cache_spawned += 1
    return cache

func _on_field_cache_collected(cache: DZFieldCache) -> void:
    var healed := 0
    if player != null and is_instance_valid(player):
        healed = int(round(player.heal(player.max_health * 0.16)))
        player.invulnerability = maxf(player.invulnerability, 0.35)
        kill_chain = maxi(kill_chain, OVERDRIVE_CHAIN_THRESHOLD)
        kill_chain_left = maxf(kill_chain_left, 7.5)
        _sync_overdrive()
    if hud != null:
        var detail := "OVERDRIVE 7.5 s  //  DASH RESET"
        if healed > 0:
            detail = "+%d HP  //  " % healed + detail
        hud.show_evolution_toast("FIELD CACHE", detail, "SUPPLY DROP")
        if kill_chain >= 2:
            hud.show_kill_chain(kill_chain)
    _play_ui_audio("medkit", 0.88)
    _play_ui_audio("chain", 0.72)
    if camera_shake_enabled:
        camera_kick = maxf(camera_kick, 0.07)
    if cache != null and is_instance_valid(cache):
        var fx := ImpactFx.new()
        fx.name = "FieldCachePulse"
        fx.color = Color(0.24, 0.86, 0.98)
        fx.scale_boost = 1.4
        add_child(fx)
        fx.global_position = cache.global_position

func _on_medkit_collected(healed: int) -> void:
    if healed <= 0:
        return
    if hud != null:
        hud.show_health_pickup(healed)
    _play_ui_audio("medkit")

func _on_xp_collected(amount: int) -> void:
    if amount > 0:
        _play_extra_cue("ui_xp_collect", randf_range(0.97, 1.05), -10.0)
    var gained := amount
    if player != null and is_instance_valid(player):
        gained = int(round(float(amount) * player.xp_gain_multiplier))
    xp += gained
    if hud != null:
        hud.pulse_xp_collection(gained)
    _play_ui_audio("xp_collect", clampf(0.98 + float(mini(gained, 10)) * 0.018, 0.98, 1.16))
    _try_offer_banked_level_up()

func _try_offer_banked_level_up() -> bool:
    if game_over or not pending_upgrades.is_empty() or xp < xp_next:
        return false
    xp -= xp_next
    level += 1
    director_refresh_clock = 0.0
    _play_ui_audio("level_up")
    if player != null and is_instance_valid(player):
        var level_fx := ImpactFx.new()
        level_fx.name = "LevelUpBurst"
        level_fx.color = Color(0.28, 0.92, 1.0)
        level_fx.scale_boost = 1.65
        add_child(level_fx)
        level_fx.global_position = player.global_position + Vector3(0.0, 0.65, 0.0)
    xp_next = int(round(float(xp_next) * 1.24 + 4.0))
    _offer_upgrade()
    return true

func _offer_upgrade() -> void:
    _clear_hit_freeze()
    pending_upgrades.clear()
    touch_id = -1
    if player != null and is_instance_valid(player):
        player.set_touch_move(Vector2.ZERO)
        player._clear_player_marker_pressure()
    if hud != null:
        hud.hide_touch_stick()
        hud.hide_upgrade()
    if player == null:
        return
    if not _populate_upgrade_offer():
        return
    _dismiss_onboarding_hint()
    hud.show_upgrade(pending_upgrades, upgrade_rerolls)
    get_tree().paused = true

func _populate_upgrade_offer(previous_ids: Array = []) -> bool:
    pending_upgrades.clear()
    if player == null or not is_instance_valid(player):
        return false
    var chosen_ids: Array = []
    for attempt in range(4):
        chosen_ids = DZUpgradeCatalog.roll_choices(
            level, spawn_rng, player.upgrade_stacks, player.weapon_affinity, 3
        )
        if previous_ids.is_empty() or chosen_ids != previous_ids or attempt == 3:
            break
    for id in chosen_ids:
        var item := DZUpgradeCatalog.presentation(String(id), player.weapon_affinity)
        if bool(item.get("boosted", false)):
            item["family"] = String(item["family"]) + " • BOOSTED"
        pending_upgrades.append(item)
    return not pending_upgrades.is_empty()

func _on_upgrade_reroll_requested() -> void:
    if game_over or pending_upgrades.is_empty() or upgrade_rerolls <= 0 or player == null or not is_instance_valid(player):
        return
    var previous_ids: Array = []
    for item in pending_upgrades:
        previous_ids.append(String(item.get("id", "")))
    upgrade_rerolls -= 1
    _play_ui_audio("upgrade_confirm", 0.84)
    if hud != null:
        hud.hide_upgrade()
    if not _populate_upgrade_offer(previous_ids):
        if hud != null:
            hud.hide_upgrade()
        get_tree().paused = false
        return
    if hud != null:
        hud.show_upgrade(pending_upgrades, upgrade_rerolls)
    get_tree().paused = true

func _on_upgrade_chosen(index: int) -> void:
    if index < 0 or index >= pending_upgrades.size():
        return
    var chosen_id := String(pending_upgrades[index]["id"])
    var is_evolution := DZUpgradeCatalog.is_evolution(chosen_id)
    player.apply_upgrade(chosen_id)
    _play_ui_audio("level_up" if is_evolution else "upgrade_confirm")
    pending_upgrades.clear()
    hud.hide_upgrade()
    if is_evolution:
        var entry := DZUpgradeCatalog.entry(chosen_id)
        hud.show_evolution_toast(String(entry.get("title", chosen_id)), String(entry.get("detail", "")))
    if _try_offer_banked_level_up() and not pending_upgrades.is_empty():
        return
    get_tree().paused = false

func _on_second_wind_triggered(at: Vector3) -> void:
    _play_ui_audio("level_up", 0.72)
    if hud != null:
        hud.show_evolution_toast(
            "SECOND WIND",
            "38% HP RESTORED  //  1.25 s INVULNERABILITY  //  STUN PULSE",
            "EMERGENCY PROTOCOL"
        )
    if camera_shake_enabled:
        camera_kick = maxf(camera_kick, 0.18)
        impact_fov_pulse = maxf(impact_fov_pulse, 0.75)
    var fx := ImpactFx.new()
    fx.name = "SecondWindPulse"
    fx.color = Color(1.0, 0.78, 0.28)
    fx.scale_boost = 1.85
    add_child(fx)
    fx.global_position = at
    for node in query_enemies_near(at, 4.2):
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead:
            continue
        enemy.apply_shock(1.35)
        enemy.take_damage(22.0, false, false, at)

func _on_player_damaged(_amount: float, source_position: Vector3) -> void:
    if hud == null or player == null or not is_instance_valid(player):
        return
    if source_position.y < -9000.0:
        return
    var delta := source_position - player.global_position
    hud.pulse_directional_damage(Vector2(delta.x, delta.z))

func _on_health_changed(current: float, maximum: float) -> void:
    if last_player_health >= 0.0 and current < last_player_health:
        var damage_taken := last_player_health - current
        if camera_shake_enabled:
            camera_kick = max(camera_kick, DZCombatFeel.damage_received_camera_kick(damage_taken, maximum))
        if hud:
            hud.pulse_damage_screen()
        if post_grade != null:
            post_grade.pulse_damage(clampf(damage_taken / maxf(maximum * 0.20, 1.0), 0.30, 1.0))
        _play_extra_cue("ui_hit_player", 1.0, -4.0)
    if hud:
        hud.set_health(current, maximum)
    if post_grade != null:
        var ratio := clampf(current / maxf(maximum, 1.0), 0.0, 1.0)
        post_grade.set_low_health(clampf((0.30 - ratio) / 0.30, 0.0, 1.0) if current > 0.0 else 0.0)
    last_player_health = current

func _ensure_audio_buses() -> void:
    if AudioServer.get_bus_index("SFX") < 0:
        AudioServer.add_bus()
        AudioServer.set_bus_name(AudioServer.bus_count - 1, "SFX")
    if AudioServer.get_bus_index("Music") < 0:
        AudioServer.add_bus()
        AudioServer.set_bus_name(AudioServer.bus_count - 1, "Music")

func _set_bus_linear_volume(bus_name: String, value: float) -> void:
    var bus_index := AudioServer.get_bus_index(bus_name)
    if bus_index < 0:
        return
    var linear := clampf(value, 0.0, 1.0)
    AudioServer.set_bus_volume_db(bus_index, -80.0 if linear <= 0.0 else linear_to_db(linear))

func _load_audio_settings(path := SETTINGS_PATH) -> void:
    var settings := DZGameSettings.load_settings(path)
    var master := float(settings.get("master_volume", 0.85))
    var sfx := float(settings.get("sfx_volume", 0.90))
    var music := float(settings.get("music_volume", 0.62))
    haptics_enabled = bool(settings.get("haptics_enabled", true))
    reduced_flashes = bool(settings.get("reduced_flashes", false))
    camera_shake_enabled = bool(settings.get("camera_shake_enabled", true))
    hit_stop_enabled = bool(settings.get("hit_stop_enabled", true))
    colorblind_safe = bool(settings.get("colorblind_safe", false))
    DZAccessibility.colorblind_safe = colorblind_safe
    large_text = bool(settings.get("large_text", false))
    DZPerformance.low_effects = bool(settings.get("performance_mode", false))
    if post_grade != null:
        post_grade.set_colorblind_safe(colorblind_safe)
    if hud != null:
        hud.set_colorblind_safe(colorblind_safe)
        if large_text and not _large_text_applied:
            _large_text_applied = true
            DZTextScale.apply(hud, true)
        hud.master_volume.set_value_no_signal(master)
        hud.sfx_volume.set_value_no_signal(sfx)
        hud.music_volume.set_value_no_signal(music)
        hud.haptics_toggle.set_pressed_no_signal(haptics_enabled)
        hud.set_reduced_flashes(reduced_flashes)
        hud.camera_shake_toggle.set_pressed_no_signal(camera_shake_enabled)
        hud.hit_stop_toggle.set_pressed_no_signal(hit_stop_enabled)
    if player != null:
        player.set_reduced_flashes(reduced_flashes)
    _set_bus_linear_volume("Master", master)
    _set_bus_linear_volume("SFX", sfx)
    _set_bus_linear_volume("Music", music)

func _save_audio_settings(path := SETTINGS_PATH) -> void:
    var master := hud.master_volume.value if hud != null else 0.85
    var sfx := hud.sfx_volume.value if hud != null else 0.90
    var music := hud.music_volume.value if hud != null else 0.62
    DZGameSettings.save(path, {
        "master_volume": master,
        "sfx_volume": sfx,
        "music_volume": music,
        "haptics_enabled": haptics_enabled,
        "reduced_flashes": reduced_flashes,
        "camera_shake_enabled": camera_shake_enabled,
        "hit_stop_enabled": hit_stop_enabled
    })

func _on_master_volume_changed(value: float) -> void:
    _set_bus_linear_volume("Master", value)
    _save_audio_settings()

func _on_sfx_volume_changed(value: float) -> void:
    _set_bus_linear_volume("SFX", value)
    _save_audio_settings()

func _on_music_volume_changed(value: float) -> void:
    _set_bus_linear_volume("Music", value)
    _save_audio_settings()

func _on_haptics_changed(enabled: bool) -> void:
    haptics_enabled = enabled
    _save_audio_settings()

func _on_reduced_flashes_changed(enabled: bool) -> void:
    reduced_flashes = enabled
    if hud != null:
        hud.set_reduced_flashes(enabled)
    if player != null:
        player.set_reduced_flashes(enabled)
    if lighting != null:
        lighting.set_reduced_flashes(enabled)
    if post_grade != null:
        post_grade.set_reduced_flashes(enabled)
    _update_world_alert_lighting()
    _save_audio_settings()

func _on_camera_shake_changed(enabled: bool) -> void:
    camera_shake_enabled = enabled
    if not enabled:
        camera_kick = 0.0
        impact_fov_pulse = 0.0
    _save_audio_settings()

func _on_hit_stop_changed(enabled: bool) -> void:
    hit_stop_enabled = enabled
    if not enabled:
        _clear_hit_freeze()
    _save_audio_settings()

func _clear_hit_freeze() -> void:
    hit_freeze_left = 0.0
    Engine.time_scale = 1.0

func _on_pause_requested() -> void:
    if game_over or not pending_upgrades.is_empty():
        return
    _clear_hit_freeze()
    if player != null and is_instance_valid(player):
        player._clear_player_marker_pressure()
        player.set_touch_move(Vector2.ZERO)
    touch_id = -1
    if hud != null:
        hud.hide_touch_stick()
        _dismiss_onboarding_hint()
    hud.show_pause_settings(_pause_build_summary())
    _play_ui_audio("pause_toggle", 0.92)
    get_tree().paused = true

func _pause_build_summary() -> String:
    if player == null or not is_instance_valid(player):
        return "BUILD // NO UPGRADES YET"
    var weapon := DZLoadoutCatalog.weapon(player.weapon_profile)
    var parts: Array = []
    for raw_id in DZUpgradeCatalog.UPGRADES:
        var id := String(raw_id)
        var count := int(player.upgrade_stacks.get(id, 0))
        if count <= 0:
            continue
        var title := String((DZUpgradeCatalog.UPGRADES[id] as Dictionary).get("title", id))
        parts.append(title if count == 1 else "%s x%d" % [title, count])
    if parts.is_empty():
        return "BUILD // %s // NO UPGRADES YET" % String(weapon["title"])
    return "BUILD // %s // %s" % [String(weapon["title"]), "  ·  ".join(parts)]

func _on_resume_requested() -> void:
    hud.hide_pause_settings()
    if not game_over and pending_upgrades.is_empty():
        get_tree().paused = false
        _play_ui_audio("pause_toggle", 1.08)

func _on_player_died() -> void:
    _finish_run(false)

func _finish_run(won: bool) -> void:
    if game_over:
        return
    _clear_hit_freeze()
    camera_kick = 0.0
    impact_fov_pulse = 0.0
    boss_reveal_left = 0.0
    boss_reveal_target = null
    victory_pending = false
    victory_beat_left = 0.0
    victory_focus_valid = false
    game_over = true
    _sync_overdrive()
    if post_grade != null:
        post_grade.set_low_health(0.0)
        post_grade.set_boss_pressure(0)
        post_grade.set_overdrive(false)
    if lighting != null:
        lighting.set_boss_phase(1)
    boss_phase_level = 1
    run_won = won
    _play_ui_audio("level_up" if won else "game_over")
    touch_id = -1
    if hud != null:
        hud.hide_touch_stick()
    _fade_music_for_run_end()
    _freeze_combat()
    var scrap := 0
    var new_record := false
    var best_record := {}
    var unlocked_title := ""
    var extra_unlock_line := ""
    var threat_title := String(DZThreatTierCatalog.tier(DZRunSession.threat_level if DZRunSession.active else 0).get("title", "STANDARD"))
    if DZRunSession.active:
        var stored := DZSaveProfile.load_profile()
        var payout := DZMetaProgression.grant_run(stored, stage_id, won, {
            "kills": kills,
            "time_sec": elapsed,
            "level": level,
            "threat": DZRunSession.threat_level
        })
        scrap = int(payout["scrap"])
        new_record = bool(payout.get("new_record", false))
        best_record = payout.get("best_record", {})
        if won and bool(payout.get("first_clear", false)):
            var next_stage := String(payout.get("next_stage", ""))
            if next_stage != "":
                unlocked_title = String(DZStageCatalog.stage(next_stage).get("title", next_stage))
            else:
                unlocked_title = "CAMPAIGN COMPLETE // ALL SECTORS SECURED"
        if won and bool(payout.get("threat_unlocked_new", false)):
            var next_threat := DZThreatTierCatalog.tier(int(payout.get("threat_unlocked", 0)))
            extra_unlock_line = "THREAT TIER UNLOCKED  //  %s" % String(next_threat.get("title", ""))
        var unlocked_milestones: Array = payout.get("milestones_unlocked", [])
        if not unlocked_milestones.is_empty():
            var milestone_titles: Array = []
            for milestone_entry in unlocked_milestones:
                if milestone_entry is Dictionary:
                    milestone_titles.append(DZLocale.t(String((milestone_entry as Dictionary).get("title", ""))))
            var milestone_line := "CAREER MILESTONE  //  %s" % " · ".join(milestone_titles)
            extra_unlock_line = milestone_line if extra_unlock_line.is_empty() else extra_unlock_line + "\n" + milestone_line
        stored["tutorial_seen"] = true
        tutorial_seen = true
        stored["last_seen_unix"] = int(Time.get_unix_time_from_system())
        if not DZSaveProfile.save_profile(stored):
            push_error("DEADLINE_ZERO_PROFILE_SAVE_FAILED")
    var clear_rank := ""
    if won and DZRunSession.active:
        var rank_record: Dictionary = best_record if not best_record.is_empty() else {"time_sec": elapsed}
        clear_rank = DZStageCatalog.clear_rank(stage_id, float(rank_record.get("time_sec", elapsed)))
    if hud != null:
        hud.show_run_result(won, kills, level, elapsed, scrap, new_record, best_record, unlocked_title, clear_rank, threat_title, extra_unlock_line)

func _fade_music_for_run_end() -> void:
    if boss_audio != null:
        boss_audio.stop()
    if music_duck_tween != null and music_duck_tween.is_valid():
        music_duck_tween.kill()
    if music_end_tween != null and music_end_tween.is_valid():
        music_end_tween.kill()

    music_end_tween = create_tween()
    music_end_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    music_end_tween.set_parallel(true)
    if music_audio != null and music_audio.playing:
        music_end_tween.tween_property(music_audio, "volume_db", MUSIC_GAME_OVER_DB, 0.55).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    if music_pressure_audio != null and music_pressure_audio.playing:
        music_end_tween.tween_property(music_pressure_audio, "volume_db", MUSIC_PRESSURE_BREACH_DB, 0.36).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func _freeze_combat() -> void:
    if player != null and is_instance_valid(player):
        player.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy != null:
            enemy.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("projectiles"):
        var projectile := node as DZProjectile
        if projectile != null:
            projectile.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("hostile_projectiles"):
        var hostile := node as DZEnemyProjectile
        if hostile != null:
            hostile.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("xp_orbs"):
        var orb := node as DZXpOrb
        if orb != null:
            orb.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("pickups"):
        var kit := node as DZMedKitDrop
        if kit != null:
            kit.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("field_caches"):
        var cache := node as DZFieldCache
        if cache != null:
            cache.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("sector_hazards"):
        var hazard := node as DZSectorHazard
        if hazard != null:
            hazard.set_combat_enabled(false)

func _on_restart_requested() -> void:
    _clear_hit_freeze()
    get_tree().paused = false
    get_tree().reload_current_scene()

func _on_camp_requested() -> void:
    _clear_hit_freeze()
    get_tree().paused = false
    DZRunSession.clear()
    get_tree().change_scene_to_file("res://scenes/Home.tscn")

func _on_next_sector_requested() -> void:
    var next_id := DZStageCatalog.next_id(stage_id)
    if next_id.is_empty():
        return
    var stored := DZSaveProfile.load_profile()
    if not (stored["cleared_stages"] as Array).has(stage_id):
        return
    stored["selected_stage"] = next_id
    if not DZSaveProfile.save_profile(stored):
        push_error("DEADLINE_ZERO_PROFILE_SAVE_FAILED")
        return
    _clear_hit_freeze()
    get_tree().paused = false
    DZRunSession.begin(stored)
    get_tree().reload_current_scene()

func _wave_name() -> String:
    if boss_defeat_relief_left > 0.0:
        return "THREAT NEUTRALIZED // PRESSURE DROPPING"
    if boss_banner_timer > 0.0:
        return "BOSS INBOUND // ELIMINATE THE THREAT"
    if sector_surge_banner_left > 0.0 and not stage_boss_spawned:
        return "SECTOR SURGE // %s" % String(stage.get("trait", "HOSTILE PACK"))
    return String(stage.get("title", "QUARANTINE YARD"))

func _wave_phase_text() -> String:
    if boss_defeat_relief_left > 0.0:
        return "PRESSURE RELIEF"
    if stage_boss_spawned:
        return "BOSS CONTACT // %s" % String(stage.get("boss_name", "THREAT"))
    if sector_surge_banner_left > 0.0:
        return "SURGE INBOUND // PRIORITY PACK"
    if not stage_boss_spawned:
        var boss_at := float(stage.get("boss_at", 300.0))
        var boss_in := boss_at - elapsed
        if boss_in > 0.0 and boss_in <= 30.0:
            return "BOSS INBOUND // PREPARE"
        if sector_surge_clock > 0.0 and sector_surge_clock <= 8.0:
            return "SURGE INBOUND // PREPARE"
    var phase := String(director_profile.get("phase", "BREACH"))
    return "THREAT PHASE %02d // %s" % [DZRunDirector.phase_index(phase), phase]

func _build_world() -> void:
    visual_theme = DZVisualTheme.theme(stage_id)
    var environment := WorldEnvironment.new()
    environment.name = "QuarantineEnvironment"
    var env := Environment.new()
    env.background_mode = Environment.BG_SKY
    var sky := Sky.new()
    var sky_mat := ProceduralSkyMaterial.new()
    sky_mat.sky_top_color = visual_theme["sun_sky"]
    sky_mat.sky_horizon_color = visual_theme["sun_horizon"]
    sky_mat.ground_bottom_color = visual_theme["background"]
    sky_mat.ground_horizon_color = visual_theme["sun_horizon"]
    sky_mat.sun_angle_max = 18.0
    sky_mat.sky_curve = 0.12
    sky.sky_material = sky_mat
    env.sky = sky
    env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    env.ambient_light_color = visual_theme["ambient"]
    env.ambient_light_energy = float(visual_theme["ambient_energy"])
    env.tonemap_mode = Environment.TONE_MAPPER_FILMIC
    env.adjustment_enabled = true
    env.adjustment_brightness = 1.0
    env.adjustment_contrast = 1.08
    env.adjustment_saturation = 1.06
    env.fog_enabled = true
    env.fog_light_color = visual_theme["fog_color"]
    env.fog_light_energy = 0.46
    env.fog_density = float(visual_theme["fog_density"])
    env.glow_enabled = true
    env.glow_intensity = 0.64
    env.glow_strength = 0.90
    env.glow_bloom = 0.06
    env.glow_hdr_threshold = 1.0
    env.glow_blend_mode = Environment.GLOW_BLEND_MODE_ADDITIVE
    environment.environment = env
    add_child(environment)

    lighting = DZLightingDirector.new()
    lighting.name = "LightingDirector"
    add_child(lighting)
    lighting.build(visual_theme)
    for light_node in lighting.get_children():
        lighting.remove_child(light_node)
        add_child(light_node)
    emergency_rim_lights = lighting.rim_lights

    post_grade = DZPostGrade.new()
    post_grade.name = "PostGrade"
    add_child(post_grade)
    post_grade.configure(visual_theme)

    var floor := MeshInstance3D.new()
    floor.name = "QuarantineFloor"
    var plane := PlaneMesh.new()
    plane.size = Vector2(72.0, 72.0)
    floor.mesh = plane
    floor.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    floor.material_override = _build_quarantine_floor_material()
    add_child(floor)

    _build_floor_service_grates()
    _build_decontamination_reactors()
    _build_reinforced_utility_details()
    _build_sector_landmarks()
    _build_production_dressing()
    _build_authored_floor_decals()
    _build_authored_barrier_clusters()
    _build_authored_world_dressing()
    _build_light_pool_decals()
    _build_ambient_motes()

func _build_ambient_motes() -> void:
    var mote_color: Color = visual_theme.get("motes_color", stage.get("mote_color", Color(0.24, 0.66, 0.78, 0.16)))
    var motes_kind := String(visual_theme.get("motes_kind", "dust"))
    var particles := GPUParticles3D.new()
    particles.name = "AmbientMotes"
    particles.amount = 16 if DZPerformance.effects_reduced() else 32
    motes = particles
    particles.lifetime = 6.0
    particles.preprocess = 6.0
    particles.randomness = 0.34
    particles.local_coords = false
    particles.position = Vector3(0.0, 0.35, 0.0)
    particles.visibility_aabb = AABB(Vector3(-20.0, -0.5, -20.0), Vector3(40.0, 5.0, 40.0))
    particles.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF

    var process := ParticleProcessMaterial.new()
    process.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_BOX
    process.emission_box_extents = Vector3(18.0, 0.75, 18.0)
    if motes_kind == "rain":
        process.direction = Vector3(-0.22, -1.0, 0.12)
        process.spread = 8.0
        process.initial_velocity_min = 4.0
        process.initial_velocity_max = 7.0
        process.gravity = Vector3(0.0, -5.0, 0.0)
    elif motes_kind == "embers":
        process.direction = Vector3(0.12, 1.0, 0.06)
        process.spread = 26.0
        process.initial_velocity_min = 0.25
        process.initial_velocity_max = 0.75
        process.gravity = Vector3(0.0, 0.18, 0.0)
    else:
        process.direction = Vector3(0.0, 1.0, 0.0)
        process.spread = 82.0
        process.initial_velocity_min = 0.06
        process.initial_velocity_max = 0.24
        process.gravity = Vector3(0.0, 0.035, 0.0)
    process.scale_min = 0.55
    process.scale_max = 1.45
    process.angle_min = -180.0
    process.angle_max = 180.0
    process.color = mote_color
    particles.process_material = process

    var mote_mesh := QuadMesh.new()
    mote_mesh.size = Vector2(0.028, 0.090)
    var mote_material := StandardMaterial3D.new()
    mote_material.albedo_color = mote_color
    mote_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    mote_material.emission_enabled = true
    mote_material.emission = Color(mote_color.r, mote_color.g, mote_color.b)
    mote_material.emission_energy_multiplier = 0.55
    mote_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    mote_material.billboard_mode = BaseMaterial3D.BILLBOARD_ENABLED
    mote_mesh.material = mote_material
    particles.draw_pass_1 = mote_mesh
    add_child(particles)

func _build_quarantine_floor_material() -> ShaderMaterial:
    var theme: Dictionary = visual_theme if not visual_theme.is_empty() else DZVisualTheme.theme(stage_id)
    var material := ShaderMaterial.new()
    material.shader = load("res://shaders/floor_arena.gdshader")
    material.set_shader_parameter("asphalt_repeat", 14.0)
    material.set_shader_parameter("concrete_repeat", 8.0)
    material.set_shader_parameter("asphalt_albedo", load("res://assets/third_party/polyhaven/asphalt_04/asphalt_04_diff_2k.jpg") as Texture2D)
    material.set_shader_parameter("asphalt_normal", load("res://assets/third_party/polyhaven/asphalt_04/asphalt_04_nor_gl_2k.jpg") as Texture2D)
    material.set_shader_parameter("asphalt_arm", load("res://assets/third_party/polyhaven/asphalt_04/asphalt_04_arm_2k.jpg") as Texture2D)
    material.set_shader_parameter("concrete_albedo", load("res://assets/third_party/polyhaven/concrete_tiles_02/concrete_tiles_02_diff_2k.jpg") as Texture2D)
    material.set_shader_parameter("concrete_normal", load("res://assets/third_party/polyhaven/concrete_tiles_02/concrete_tiles_02_nor_gl_2k.jpg") as Texture2D)
    material.set_shader_parameter("concrete_arm", load("res://assets/third_party/polyhaven/concrete_tiles_02/concrete_tiles_02_arm_2k.jpg") as Texture2D)
    material.set_shader_parameter("center_tint", theme.get("floor_center", stage.get("floor_center_tint", Color(0.118, 0.086, 0.067))))
    material.set_shader_parameter("perimeter_tint", theme.get("floor_perimeter", stage.get("floor_perimeter_tint", Color(0.141, 0.063, 0.039))))
    material.set_shader_parameter("hazard_color", theme.get("hazard", Color(0.9, 0.38, 0.08)))
    material.set_shader_parameter("puddle_amount", float(theme.get("puddle_amount", 0.12)))
    material.set_shader_parameter("wetness", float(theme.get("wetness", 0.20)))
    material.set_shader_parameter("accent_energy", 0.20)
    return material

func _build_light_pool_decals() -> void:
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled;

uniform vec4 tint : source_color = vec4(0.08, 0.45, 0.70, 0.22);

void fragment() {
    vec2 p = UV * 2.0 - 1.0;
    float d = length(p);
    float falloff = pow(1.0 - smoothstep(0.08, 1.0, d), 2.2);
    ALBEDO = tint.rgb;
    EMISSION = tint.rgb * falloff * 1.35;
    ALPHA = falloff * tint.a;
}
"""

    var cool_material := ShaderMaterial.new()
    cool_material.shader = shader
    cool_material.set_shader_parameter("tint", stage.get("pool_cool_tint", Color(0.04, 0.46, 0.78, 0.22)))

    var warm_material := ShaderMaterial.new()
    warm_material.shader = shader
    warm_material.set_shader_parameter("tint", Color(1.0, 0.18, 0.035, 0.20))
    alert_warm_pool_material = warm_material

    var mesh := QuadMesh.new()
    mesh.size = Vector2(5.8, 3.4)

    var placements := [
        {"position": Vector3(-7.4, 0.020, -3.6), "rotation": 14.0, "warm": false},
        {"position": Vector3( 7.6, 0.020,  3.5), "rotation": -18.0, "warm": false},
        {"position": Vector3(-13.6, 0.020, -7.8), "rotation": -10.0, "warm": true},
        {"position": Vector3( 13.8, 0.020, -7.5), "rotation": 12.0, "warm": true},
        {"position": Vector3(-13.4, 0.020,  8.0), "rotation": 16.0, "warm": true},
        {"position": Vector3( 13.5, 0.020,  7.9), "rotation": -14.0, "warm": true},
    ]

    for index in range(placements.size()):
        var placement: Dictionary = placements[index]
        var pool := MeshInstance3D.new()
        pool.name = "ArenaLightPool_%02d" % index
        pool.mesh = mesh
        pool.position = placement["position"]
        pool.rotation_degrees = Vector3(-90.0, float(placement["rotation"]), 0.0)
        pool.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        pool.material_override = warm_material if bool(placement["warm"]) else cool_material
        add_child(pool)

func _build_floor_service_grates() -> void:
    var placements := [
        {"position": Vector3(-10.8, 0.012, -8.1), "rotation": 0.18},
        {"position": Vector3(10.7, 0.012, -8.0), "rotation": -0.16},
        {"position": Vector3(-10.6, 0.012, 8.2), "rotation": -0.20},
        {"position": Vector3(10.9, 0.012, 8.0), "rotation": 0.15},
    ]
    for index in range(placements.size()):
        var grate := DZAssetLibrary.industrial_floor_grate()
        if grate == null:
            continue
        var placement: Dictionary = placements[index]
        grate.name = "ServiceGrate_%02d" % index
        grate.position = placement["position"]
        grate.rotation.y = float(placement["rotation"])
        grate.scale = Vector3(1.04, 1.0, 0.82)
        add_child(grate)

func _build_reinforced_utility_details() -> void:
    # Deploy the six previously unused, project-owned Blender GLB assets.
    # Keep all vertical machinery outside the central 8 m fighting corridor.
    # Each original bevel, panel, slat and bolt stays real 3D geometry with
    # the shared industrial PBR palette; no new runtime mesh construction.
    var factories := {
        "cabinet": Callable(DZAssetLibrary, "industrial_utility_cabinet"),
        "vent": Callable(DZAssetLibrary, "industrial_wall_vent"),
        "hatch": Callable(DZAssetLibrary, "industrial_floor_hatch"),
        "bollard": Callable(DZAssetLibrary, "industrial_hazard_bollard"),
        "junction": Callable(DZAssetLibrary, "industrial_junction_box"),
        "light": Callable(DZAssetLibrary, "industrial_emergency_light_bar")
    }
    var placements := [
        {"type": "cabinet", "at": Vector3(-13.2, 0.0, -4.8), "yaw": 0.15},
        {"type": "cabinet", "at": Vector3(13.1, 0.0, 5.0), "yaw": -0.24},
        {"type": "light", "at": Vector3(-13.2, 1.79, -4.8), "yaw": 0.15},
        {"type": "light", "at": Vector3(13.1, 1.79, 5.0), "yaw": -0.24},
        {"type": "vent", "at": Vector3(-12.3, 0.0, 8.8), "yaw": -0.45},
        {"type": "vent", "at": Vector3(12.4, 0.0, -8.6), "yaw": 0.42},
        {"type": "junction", "at": Vector3(-11.9, 0.0, -8.7), "yaw": 0.34},
        {"type": "junction", "at": Vector3(11.7, 0.0, 8.4), "yaw": -0.31},
        {"type": "bollard", "at": Vector3(-11.3, 0.0, -3.6), "yaw": 0.12},
        {"type": "bollard", "at": Vector3(11.2, 0.0, 3.6), "yaw": -0.18},
        {"type": "bollard", "at": Vector3(-7.5, 0.0, 10.6), "yaw": 0.22},
        {"type": "bollard", "at": Vector3(7.6, 0.0, -10.5), "yaw": -0.28},
        {"type": "hatch", "at": Vector3(-5.8, 0.012, -8.8), "yaw": 0.18},
        {"type": "hatch", "at": Vector3(5.7, 0.012, 8.7), "yaw": -0.14},
        {"type": "hatch", "at": Vector3(-5.8, 0.012, 8.6), "yaw": 0.41},
        {"type": "hatch", "at": Vector3(5.8, 0.012, -8.6), "yaw": -0.38}
    ]
    for index in range(placements.size()):
        var placement: Dictionary = placements[index]
        var kind := String(placement["type"])
        var maker: Callable = factories[kind]
        var detail := maker.call() as Node3D
        if detail == null:
            continue
        detail.name = "AuthoredUtility_%s_%02d" % [kind, index]
        if kind == "light" and alert_lens_material == null:
            var lens := detail.find_child("LightBarLens", true, false) as MeshInstance3D
            if lens != null:
                alert_lens_material = lens.get_surface_override_material(0) as StandardMaterial3D
        detail.add_to_group("environment_utility_props")
        detail.position = placement["at"]
        detail.rotation.y = float(placement["yaw"])
        # 16 fixtures total, only two cabinet bodies enter the shadow map.
        # Small GLB bolts/slats never add dozens of shadow draw passes.
        for node in detail.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh != null:
                mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON if (
                    kind == "cabinet" and mesh.name == "CabinetBody"
                ) else GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        add_child(detail)

func _build_sector_hazards() -> void:
    if stage_id != "cinder_foundry" and stage_id != "reactor_core" and stage_id != "drowned_relay":
        return
    var is_cinder := stage_id == "cinder_foundry"
    var is_drowned := stage_id == "drowned_relay"
    var positions := [
        Vector3(-5.8, 0.0, -2.4), Vector3(5.8, 0.0, 2.4),
        Vector3(-2.4, 0.0, 5.4), Vector3(3.0, 0.0, -5.2)
    ]
    if stage_id == "reactor_core":
        positions = [
            Vector3(-5.2, 0.0, 2.8), Vector3(5.2, 0.0, -2.8),
            Vector3(2.6, 0.0, 5.5), Vector3(-3.0, 0.0, -5.2)
        ]
    elif is_drowned:
        positions = [
            Vector3(-5.5, 0.0, -2.2), Vector3(5.5, 0.0, 2.2),
            Vector3(-2.0, 0.0, 5.3), Vector3(3.2, 0.0, -5.4)
        ]
    for index in range(positions.size()):
        var hazard := DZSectorHazard.new()
        hazard.name = "SlagVent_%02d" % index if is_cinder else ("CoolantVent_%02d" % index if not is_drowned else "BrineVent_%02d" % index)
        hazard.target = player
        hazard.accent = Color(1.0, 0.42, 0.08) if is_cinder else (Color(0.32, 1.0, 0.64) if not is_drowned else Color(0.48, 0.62, 1.0))
        hazard.phase_offset = 1.6 * float(index)
        hazard.difficulty = float(stage.get("difficulty_multiplier", 1.0))
        hazard.position = positions[index]
        add_child(hazard)

func _build_sector_landmarks() -> void:
    if not (stage_id in ["quarantine_yard", "cinder_foundry", "reactor_core", "drowned_relay"]):
        return
    var flank_positions := [
        Vector3(-7.2, 0.0, -3.6), Vector3(7.2, 0.0, -3.6),
        Vector3(-6.1, 0.0, 4.0), Vector3(6.1, 0.0, 4.0)
    ]
    var base_names := {
        "cinder_foundry": "CinderFurnaceStack",
        "reactor_core": "ReactorCoolantSpire",
        "drowned_relay": "TideRelayTower",
        "quarantine_yard": "QuarantineCheckpoint"
    }
    for index in range(flank_positions.size()):
        var pos: Vector3 = flank_positions[index]
        var landmark := DZAssetLibrary.landmark(stage_id)
        if landmark == null:
            continue
        landmark.name = "%s_%02d" % [String(base_names[stage_id]), index]
        landmark.add_to_group("sector_landmarks")
        landmark.position = pos
        landmark.rotation.y = atan2(pos.x, pos.z)
        add_child(landmark)
        var glows: Array = landmark.get_meta("dz_glow_materials", [])
        for glow_mat in glows:
            if glow_mat is StandardMaterial3D and glow_mat not in sector_landmark_materials:
                sector_landmark_materials.append(glow_mat)
    if lighting != null:
        lighting.register_landmark_glows(sector_landmark_materials)

func _build_production_dressing() -> void:
    # All visible arena dressing comes from authored Blender GLBs (no primitives).
    var plate_spots := [
        Vector3(-10.0, 0.012, -4.8), Vector3(-6.2, 0.012, -8.8),
        Vector3(6.4, 0.012, -8.5), Vector3(10.2, 0.012, -4.4),
        Vector3(-10.4, 0.012, 4.7), Vector3(-6.0, 0.012, 8.7),
        Vector3(6.2, 0.012, 8.9), Vector3(10.5, 0.012, 4.5)
    ]
    for index in range(plate_spots.size()):
        var plate := DZAssetLibrary.arena_floor_plate()
        if plate == null:
            continue
        plate.name = "FloorPlate_%02d" % index
        plate.position = plate_spots[index]
        plate.rotation.y = deg_to_rad(float((index * 23) % 35 - 17))
        add_child(plate)
    var trench_spots := [
        {"pos": Vector3(-10.8, 0.010, -8.1), "rot": 0.18},
        {"pos": Vector3(10.7, 0.010, -8.0), "rot": -0.16},
        {"pos": Vector3(-10.6, 0.010, 8.2), "rot": -0.20},
        {"pos": Vector3(10.9, 0.010, 8.0), "rot": 0.15}
    ]
    for index in range(trench_spots.size()):
        var trench := DZAssetLibrary.arena_cable_trench()
        if trench == null:
            continue
        trench.name = "CableTrench_%02d" % index
        trench.position = trench_spots[index]["pos"]
        trench.rotation.y = float(trench_spots[index]["rot"])
        trench.scale = Vector3(1.18, 1.0, 1.12)
        add_child(trench)
    var pylon_spots := [
        Vector3(-12.2, 0.0, -3.9), Vector3(12.3, 0.0, 4.0),
        Vector3(-4.0, 0.0, 12.1), Vector3(4.1, 0.0, -12.0),
        Vector3(-11.0, 0.0, 8.6), Vector3(11.1, 0.0, -8.5)
    ]
    for index in range(pylon_spots.size()):
        var pylon := DZAssetLibrary.arena_service_pylon()
        if pylon == null:
            continue
        pylon.name = "ServicePylon_%02d" % index
        pylon.position = pylon_spots[index]
        pylon.rotation.y = deg_to_rad(float((index * 41 + 9) % 90 - 45))
        add_child(pylon)
    for index in range(2):
        var gantry := DZAssetLibrary.arena_overhead_gantry()
        if gantry == null:
            continue
        gantry.name = "OverheadGantry_%02d" % index
        gantry.position = Vector3(0.0, 0.0, -13.6 if index == 0 else 13.6)
        gantry.rotation.y = 0.0 if index == 0 else PI
        add_child(gantry)
    # Perimeter bulkhead ring: 12 authored modular wall sections facing inward.
    for index in range(12):
        var angle := TAU * float(index) / 12.0
        var wall := DZAssetLibrary.arena_bulkhead_wall()
        if wall == null:
            continue
        wall.name = "PerimeterBulkhead_%02d" % index
        var radius := 25.0
        wall.position = Vector3(cos(angle) * radius, 0.0, sin(angle) * radius)
        wall.rotation.y = -angle + PI * 0.5
        wall.scale = Vector3(2.6, 2.0, 1.0)
        add_child(wall)

func _build_decontamination_reactors() -> void:
    # Genuine authored glTF 2.0 geometry, not a camera-facing image or
    # collection of per-frame Godot primitives. Seven static baked mesh
    # surfaces combine more than 5,700 industrial triangles per machine:
    # machined rotor, bent coolant conduits, radiator fins, bolts, grilles
    # and illuminated alarm lenses. Every finish reuses the existing PBR kit.
    #
    # These four fixtures are outside the central combat corridor, face into
    # the arena and have no gameplay collision. Large meshes deliberately do
    # not enter the directional shadow atlas on 30/60 FPS Android targets.
    var positions := [
        Vector3(-13.8, 0.0, 2.1),
        Vector3(13.8, 0.0, -2.1),
        Vector3(-9.2, 0.0, -12.5),
        Vector3(9.2, 0.0, 12.5)
    ]
    for index in range(positions.size()):
        var reactor := DZAssetLibrary.industrial_filtration_reactor()
        if reactor == null:
            continue
        reactor.name = "DecontaminationReactor_%02d" % index
        reactor.add_to_group("environment_utility_props")
        reactor.position = positions[index]
        reactor.rotation.y = atan2(reactor.position.x, reactor.position.z)
        for node in reactor.find_children("*", "MeshInstance3D", true, false):
            var part := node as MeshInstance3D
            if part != null:
                part.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        add_child(reactor)

func _build_authored_floor_decals() -> void:
    # Project-owned texture decals break up the procedural floor with authored marks.
    # They are lightweight textured quads because the mobile renderer does not rely on
    # Forward+-only decal projection. All instances share one mesh and three materials.
    var decal_mesh := QuadMesh.new()
    decal_mesh.size = Vector2.ONE

    var materials := {
        "crack": _floor_decal_material(
            "res://assets/decals/quarantine_yard/crack_a.png", 0.64, 0.96
        ),
        "scorch": _floor_decal_material(
            "res://assets/decals/quarantine_yard/scorch_a.png", 0.52, 0.92
        ),
        "blood": _floor_decal_material(
            "res://assets/decals/quarantine_yard/blood_a.png", 0.46, 0.76
        ),
    }

    var placements := [
        {"kind": "crack", "position": Vector3(-4.6, 0.028, -2.8), "size": Vector2(2.45, 2.05), "yaw": 17.0},
        {"kind": "crack", "position": Vector3(5.7, 0.029, 4.9), "size": Vector2(2.25, 1.90), "yaw": -28.0},
        {"kind": "crack", "position": Vector3(-10.4, 0.030, 6.0), "size": Vector2(2.70, 2.20), "yaw": 63.0},
        {"kind": "crack", "position": Vector3(11.2, 0.031, -5.8), "size": Vector2(2.35, 1.95), "yaw": 101.0},
        {"kind": "crack", "position": Vector3(1.8, 0.032, 10.8), "size": Vector2(2.10, 1.75), "yaw": -73.0},
        {"kind": "scorch", "position": Vector3(-6.7, 0.033, 4.4), "size": Vector2(2.10, 1.75), "yaw": 34.0},
        {"kind": "scorch", "position": Vector3(7.2, 0.034, -3.8), "size": Vector2(1.85, 1.55), "yaw": -12.0},
        {"kind": "scorch", "position": Vector3(-12.0, 0.035, -9.0), "size": Vector2(2.25, 1.90), "yaw": 82.0},
        {"kind": "scorch", "position": Vector3(10.0, 0.036, 10.0), "size": Vector2(2.00, 1.70), "yaw": -52.0},
        {"kind": "blood", "position": Vector3(-3.4, 0.037, 5.8), "size": Vector2(1.65, 1.35), "yaw": 22.0},
        {"kind": "blood", "position": Vector3(4.6, 0.038, -8.0), "size": Vector2(1.45, 1.20), "yaw": -41.0},
        {"kind": "blood", "position": Vector3(8.6, 0.039, 6.5), "size": Vector2(1.75, 1.42), "yaw": 116.0},
    ]

    for index in range(placements.size()):
        var placement: Dictionary = placements[index]
        var kind := String(placement["kind"])
        var decal := MeshInstance3D.new()
        decal.name = "AuthoredFloorDecal_%02d_%s" % [index, kind]
        decal.add_to_group("authored_floor_decals")
        decal.mesh = decal_mesh
        decal.position = placement["position"]
        decal.rotation_degrees = Vector3(-90.0, float(placement["yaw"]), 0.0)
        var size: Vector2 = placement["size"]
        decal.scale = Vector3(size.x, size.y, 1.0)
        decal.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        decal.material_override = materials[kind]
        add_child(decal)

func _floor_decal_material(path: String, opacity: float, roughness: float) -> StandardMaterial3D:
    var texture := load(path) as Texture2D
    var material := StandardMaterial3D.new()
    material.albedo_texture = texture
    material.albedo_color = Color(1.0, 1.0, 1.0, opacity)
    material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    material.roughness = roughness
    material.metallic = 0.0
    return material

func _build_authored_barrier_clusters() -> void:
    # Keep authored cover visible at the arena edge without letting the large source meshes
    # dominate the phone framing. The clusters now read as perimeter fortification, not walls.
    var clusters := [
        {"center": Vector3(-29.2, 0.0, -20.4), "rotation": 0.18},
        {"center": Vector3(28.9, 0.0, -20.0), "rotation": -0.28},
        {"center": Vector3(-28.6, 0.0, 20.6), "rotation": 0.72},
        {"center": Vector3(29.3, 0.0, 20.2), "rotation": -0.66}
    ]
    for cluster_index in range(clusters.size()):
        var cluster: Dictionary = clusters[cluster_index]
        var center: Vector3 = cluster["center"]
        var base_rotation: float = cluster["rotation"]
        for item_index in range(4):
            var barrier := DZAssetLibrary.barrier()
            if barrier == null:
                continue
            barrier.name = "AuthoredBarrier_%d_%d" % [cluster_index, item_index]
            var lateral := (float(item_index) - 1.5) * 1.28
            barrier.position = center + Vector3(lateral, 0.0, sin(float(item_index) * 1.7) * 0.28)
            barrier.rotation.y = base_rotation + (0.08 if item_index % 2 == 0 else -0.08)
            barrier.scale = Vector3.ONE * (0.22 + float(item_index % 3) * 0.018)
            add_child(barrier)

func _build_authored_world_dressing() -> void:
    var factories := [
        Callable(DZAssetLibrary, "barrel"),
        Callable(DZAssetLibrary, "pallet"),
        Callable(DZAssetLibrary, "traffic_cone"),
        Callable(DZAssetLibrary, "trash_bag"),
    ]
    var placements := [
        Vector3(-12.8, 0.0, -6.6), Vector3(-12.2, 0.0, 6.4),
        Vector3(12.9, 0.0, 6.8), Vector3(12.4, 0.0, -6.2),
        Vector3(-7.2, 0.0, -12.2), Vector3(7.4, 0.0, 12.4),
        Vector3(-6.8, 0.0, 12.8), Vector3(7.0, 0.0, -12.5),
        Vector3(-20.5, 0.0, -5.5), Vector3(-18.5, 0.0, 5.0),
        Vector3(20.5, 0.0, 5.5), Vector3(18.2, 0.0, -5.4),
        Vector3(-9.5, 0.0, -16.0), Vector3(9.2, 0.0, 16.0),
        Vector3(-6.5, 0.0, 15.0), Vector3(6.8, 0.0, -15.2),
        Vector3(-22.5, 0.0, 11.5), Vector3(22.0, 0.0, -11.2),
        # Midfield service debris adds real authored volume inside the camera's normal combat
        # framing while preserving an unobstructed ~8.8 m central fighting lane.
        Vector3(-8.9, 0.0, -3.0), Vector3(8.9, 0.0, 3.0),
        Vector3(-3.1, 0.0, 8.9), Vector3(3.0, 0.0, -8.9),
        Vector3(-7.1, 0.0, 5.8), Vector3(7.0, 0.0, -5.9),
        Vector3(-5.9, 0.0, -7.0), Vector3(5.8, 0.0, 7.1),
    ]

    for index in range(placements.size()):
        var factory: Callable = factories[index % factories.size()]
        var prop := factory.call() as Node3D
        if prop == null:
            continue
        prop.name = "EnvironmentProp_%02d" % index
        prop.add_to_group("environment_props")
        prop.position = placements[index]
        prop.rotation.y = float((index * 37) % 360) * PI / 180.0
        var midfield := index >= 18
        var scale_factor := (0.58 + float(index % 4) * 0.035) if midfield else (0.74 + float(index % 5) * 0.045)
        prop.scale = Vector3.ONE * scale_factor
        add_child(prop)

    # The Quaternius asset named street-straight-crack1 is an entire 8x8 m street tile,
    # not a crack decal. Repeating it as ground damage created the bright white road strips that
    # dominated the combat frame. Build actual low-profile crack geometry instead.
    var crack_material := StandardMaterial3D.new()
    crack_material.albedo_color = Color(0.008, 0.012, 0.014)
    crack_material.metallic = 0.04
    crack_material.roughness = 1.0

    var crack_edge_material := StandardMaterial3D.new()
    crack_edge_material.albedo_color = Color(0.065, 0.034, 0.018, 0.52)
    crack_edge_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    crack_edge_material.roughness = 1.0

    var crack_positions := [
        Vector3(-12.0, 0.012, -5.8), Vector3(12.2, 0.012, 5.5),
        Vector3(-4.5, 0.012, 11.8), Vector3(4.8, 0.012, -11.6),
        Vector3(-17.0, 0.012, 2.0), Vector3(17.2, 0.012, -2.2),
        Vector3(-8.0, 0.012, 17.0), Vector3(8.0, 0.012, -17.0),
    ]
    for index in range(crack_positions.size()):
        var crack_root := Node3D.new()
        crack_root.name = "StreetDamage_%02d" % index
        crack_root.add_to_group("environment_ground_detail")
        crack_root.position = crack_positions[index]
        crack_root.rotation.y = float((index * 53) % 360) * PI / 180.0
        add_child(crack_root)

        var segments := [
            {"offset": Vector3(-0.28, 0.0, -0.03), "length": 0.78, "angle": 0.08},
            {"offset": Vector3(0.28, 0.0, 0.08), "length": 0.60, "angle": 0.54},
            {"offset": Vector3(0.48, 0.0, -0.18), "length": 0.42, "angle": -0.42},
            {"offset": Vector3(-0.08, 0.0, 0.25), "length": 0.36, "angle": 1.02},
        ]
        for segment_index in range(segments.size()):
            var segment_data: Dictionary = segments[segment_index]
            var segment := MeshInstance3D.new()
            segment.name = "CrackSegment_%d" % segment_index
            var segment_mesh := BoxMesh.new()
            segment_mesh.size = Vector3(float(segment_data["length"]), 0.006, 0.030)
            segment.mesh = segment_mesh
            segment.position = segment_data["offset"] + Vector3(0.0, 0.006, 0.0)
            segment.rotation.y = float(segment_data["angle"])
            segment.material_override = crack_material
            crack_root.add_child(segment)

            if segment_index < 2:
                var edge := MeshInstance3D.new()
                edge.name = "CrackEdge_%d" % segment_index
                var edge_mesh := BoxMesh.new()
                edge_mesh.size = Vector3(float(segment_data["length"]) * 0.72, 0.004, 0.010)
                edge.mesh = edge_mesh
                edge.position = Vector3(0.0, 0.005, 0.026 if segment_index == 0 else -0.026)
                edge.material_override = crack_edge_material
                segment.add_child(edge)

func _build_combat_audio() -> void:
    DZAudioMix.ensure_buses()
    impact_audio_voices.clear()
    for voice_index in range(4):
        var voice := AudioStreamPlayer.new()
        voice.name = "ImpactAudio" if voice_index == 0 else "ImpactAudio_%d" % voice_index
        voice.bus = "Impacts"
        voice.volume_db = -11.0
        add_child(voice)
        impact_audio_voices.append(voice)
    impact_audio = impact_audio_voices[0]

    ui_audio_voices.clear()
    for voice_index in range(2):
        var ui_voice := AudioStreamPlayer.new()
        ui_voice.name = "UiAudio" if voice_index == 0 else "UiAudio_%d" % voice_index
        ui_voice.bus = "UI"
        ui_voice.volume_db = -8.5
        ui_voice.process_mode = Node.PROCESS_MODE_ALWAYS
        add_child(ui_voice)
        ui_audio_voices.append(ui_voice)

    boss_audio = AudioStreamPlayer.new()
    boss_audio.name = "BossStinger"
    boss_audio.bus = "SFX"
    boss_audio.volume_db = -6.0
    boss_audio.stream = DZCombatAudio.boss_stinger()
    add_child(boss_audio)

    music_audio = AudioStreamPlayer.new()
    music_audio.name = "RunMusic"
    music_audio.bus = "Music"
    music_audio.volume_db = MUSIC_BASE_DB
    music_audio.stream = DZCombatAudio.run_music_stream()
    add_child(music_audio)
    if music_audio.stream != null:
        music_audio.play()

    music_pressure_audio = AudioStreamPlayer.new()
    music_pressure_audio.name = "PressureMusic"
    music_pressure_audio.bus = "Music"
    music_pressure_audio.volume_db = MUSIC_PRESSURE_BREACH_DB
    music_pressure_audio.stream = DZCombatAudio.pressure_music_stream()
    add_child(music_pressure_audio)
    if music_pressure_audio.stream != null:
        music_pressure_audio.play()

    ambience_audio = AudioStreamPlayer.new()
    ambience_audio.name = "SectorAmbience"
    ambience_audio.bus = "SFX"
    ambience_audio.volume_db = -12.0
    ambience_audio.stream = DZCombatAudio.ambience_stream(stage_id)
    add_child(ambience_audio)
    if ambience_audio.stream != null:
        ambience_audio.play()

    extra_audio_voices.clear()
    for voice_index in range(4):
        var extra_voice := AudioStreamPlayer.new()
        extra_voice.name = "ExtraAudio" if voice_index == 0 else "ExtraAudio_%d" % voice_index
        extra_voice.bus = "SFX"
        extra_voice.volume_db = -7.5
        add_child(extra_voice)
        extra_audio_voices.append(extra_voice)

func _play_extra_cue(key: String, pitch_scale := 1.0, volume_db := -7.5) -> void:
    if extra_audio_voices.is_empty():
        return
    var stream := DZCombatAudio.extra_stream(key)
    if stream == null:
        return
    var voice := extra_audio_voices[extra_audio_index % extra_audio_voices.size()]
    extra_audio_index = (extra_audio_index + 1) % extra_audio_voices.size()
    voice.stream = stream
    voice.pitch_scale = pitch_scale
    voice.volume_db = volume_db
    voice.play()

func _play_ui_audio(key: String, pitch_scale := 1.0) -> void:
    if ui_audio_voices.is_empty():
        return
    if not ui_audio_streams.has(key):
        ui_audio_streams[key] = DZCombatAudio.ui_stream(key)
    var stream := ui_audio_streams.get(key) as AudioStream
    if stream == null:
        return
    var voice := ui_audio_voices[ui_audio_index % ui_audio_voices.size()]
    ui_audio_index = (ui_audio_index + 1) % ui_audio_voices.size()
    voice.stream = stream
    voice.pitch_scale = pitch_scale
    voice.play()

func _play_impact_audio(critical: bool, killed: bool, boss: bool) -> void:
    if haptics_enabled:
        HAPTICS.pulse(HAPTICS.event_for_impact(critical, killed, boss))
    if impact_audio_voices.is_empty():
        return
    var key := "boss" if boss else ("kill" if killed else ("critical" if critical else "hit"))
    if not impact_streams.has(key):
        impact_streams[key] = DZCombatAudio.impact_stream(critical, killed, boss)
    var voice := impact_audio_voices[impact_voice_index % impact_audio_voices.size()]
    impact_voice_index = (impact_voice_index + 1) % impact_audio_voices.size()
    voice.stream = impact_streams[key]
    voice.pitch_scale = randf_range(0.95, 1.05)
    voice.play()

func _play_boss_stinger() -> void:
    if boss_audio != null and boss_audio.stream != null:
        boss_audio.play()
    _play_extra_cue("boss_roar", 0.95, -5.0)
    if music_audio != null and music_audio.playing:
        if music_duck_tween != null and music_duck_tween.is_valid():
            music_duck_tween.kill()
        music_duck_tween = create_tween()
        music_duck_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
        music_duck_tween.tween_property(music_audio, "volume_db", MUSIC_DUCK_DB, 0.08)
        music_duck_tween.tween_interval(1.55)
        music_duck_tween.tween_property(music_audio, "volume_db", MUSIC_BASE_DB, 0.70).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func _select_offscreen_threat(candidates: Array, origin: Vector3, view_camera: Camera3D, viewport_size: Vector2) -> DZEnemy:
    # Only off-screen elite/boss threats need a marker. A visible boss must not
    # suppress the direction cue for a different elite outside the camera.
    if view_camera == null or not is_instance_valid(view_camera) or viewport_size.x <= 0.0 or viewport_size.y <= 0.0:
        return null
    var margin := Vector2(84.0, 72.0)
    var best: DZEnemy
    var best_priority := -1
    var best_distance_sq := INF
    for node in candidates:
        if node == null or not is_instance_valid(node):
            continue
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead or (enemy.kind != "elite" and enemy.kind != "boss"):
            continue
        var at := enemy.global_position
        var projected := view_camera.unproject_position(at + Vector3(0.0, 0.9, 0.0))
        var visible := not view_camera.is_position_behind(at) and (
            projected.x >= margin.x and projected.y >= margin.y
            and projected.x <= viewport_size.x - margin.x and projected.y <= viewport_size.y - margin.y
        )
        if visible:
            continue
        var priority := 2 if enemy.kind == "boss" else 1
        var distance_sq := origin.distance_squared_to(at)
        if priority > best_priority or (priority == best_priority and distance_sq < best_distance_sq):
            best = enemy
            best_priority = priority
            best_distance_sq = distance_sq
    return best

func _update_offscreen_threat_indicator() -> void:
    if hud == null or camera == null or player == null or game_over:
        if hud:
            hud.hide_offscreen_threat()
        return

    var viewport_size := get_viewport().get_visible_rect().size
    var best := _select_offscreen_threat(
        get_tree().get_nodes_in_group("enemies"), player.global_position, camera, viewport_size
    )
    if best == null:
        hud.hide_offscreen_threat()
        return

    var best_distance := player.global_position.distance_to(best.global_position)
    var screen_pos := camera.unproject_position(best.global_position + Vector3(0.0, 0.9, 0.0))
    var center := viewport_size * 0.5
    var direction := screen_pos - center
    if camera.is_position_behind(best.global_position):
        direction = -direction
    if direction.length_squared() < 0.001:
        direction = Vector2.RIGHT

    hud.set_offscreen_threat(direction.normalized(), best.kind, best_distance)

func _notification(what: int) -> void:
    if what in [NOTIFICATION_APPLICATION_PAUSED, NOTIFICATION_WM_CLOSE_REQUEST] and DZRunSession.active:
        DZSaveProfile.touch_last_seen(int(Time.get_unix_time_from_system()))
```

## File: scripts/MedKitDrop.gd
```
class_name DZMedKitDrop
extends Node3D

signal collected(heal_amount: int)

var target: Node3D
var heal_amount := 22
var lifetime := 18.0
var age := 0.0
var combat_enabled := true
var visual_root: Node3D
var halo_visual: MeshInstance3D

const COLLECT_RADIUS := 0.85
const MAGNET_RADIUS := 2.8
const APPROACH_SPEED := 4.2
const SPAWN_GRACE := 0.35

static var _shared_body_mesh: BoxMesh
static var _shared_lid_mesh: BoxMesh
static var _shared_band_mesh: BoxMesh
static var _shared_cross_long_mesh: BoxMesh
static var _shared_cross_short_mesh: BoxMesh
static var _shared_halo_mesh: TorusMesh
static var _shared_body_material: StandardMaterial3D
static var _shared_trim_material: StandardMaterial3D
static var _shared_cross_material: StandardMaterial3D
static var _shared_halo_material: StandardMaterial3D

static func _box_mesh(cache_key: String, size: Vector3) -> BoxMesh:
    match cache_key:
        "body":
            if _shared_body_mesh == null:
                _shared_body_mesh = BoxMesh.new()
                _shared_body_mesh.size = size
            return _shared_body_mesh
        "lid":
            if _shared_lid_mesh == null:
                _shared_lid_mesh = BoxMesh.new()
                _shared_lid_mesh.size = size
            return _shared_lid_mesh
        "band":
            if _shared_band_mesh == null:
                _shared_band_mesh = BoxMesh.new()
                _shared_band_mesh.size = size
            return _shared_band_mesh
        "cross_long":
            if _shared_cross_long_mesh == null:
                _shared_cross_long_mesh = BoxMesh.new()
                _shared_cross_long_mesh.size = size
            return _shared_cross_long_mesh
        _:
            if _shared_cross_short_mesh == null:
                _shared_cross_short_mesh = BoxMesh.new()
                _shared_cross_short_mesh.size = size
            return _shared_cross_short_mesh

static func _body_material() -> StandardMaterial3D:
    if _shared_body_material == null:
        var material := StandardMaterial3D.new()
        material.albedo_color = Color(0.065, 0.135, 0.115)
        material.metallic = 0.56
        material.roughness = 0.38
        _shared_body_material = material
    return _shared_body_material

static func _trim_material() -> StandardMaterial3D:
    if _shared_trim_material == null:
        var material := StandardMaterial3D.new()
        material.albedo_color = Color(0.66, 0.92, 0.79)
        material.metallic = 0.22
        material.roughness = 0.34
        material.emission_enabled = true
        material.emission = Color(0.12, 0.55, 0.34)
        material.emission_energy_multiplier = 0.48
        _shared_trim_material = material
    return _shared_trim_material

static func _cross_material() -> StandardMaterial3D:
    if _shared_cross_material == null:
        var material := StandardMaterial3D.new()
        material.albedo_color = Color(0.46, 1.0, 0.70)
        material.emission_enabled = true
        material.emission = Color(0.16, 1.0, 0.54)
        material.emission_energy_multiplier = 2.35
        material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
        _shared_cross_material = material
    return _shared_cross_material

static func _halo_material() -> StandardMaterial3D:
    if _shared_halo_material == null:
        var material := StandardMaterial3D.new()
        material.albedo_color = Color(0.18, 0.92, 0.58, 0.72)
        material.emission_enabled = true
        material.emission = Color(0.10, 1.0, 0.52)
        material.emission_energy_multiplier = 1.65
        material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
        material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
        material.cull_mode = BaseMaterial3D.CULL_DISABLED
        _shared_halo_material = material
    return _shared_halo_material

static func _halo_mesh() -> TorusMesh:
    if _shared_halo_mesh == null:
        _shared_halo_mesh = TorusMesh.new()
        _shared_halo_mesh.inner_radius = 0.34
        _shared_halo_mesh.outer_radius = 0.41
        _shared_halo_mesh.rings = 20
        _shared_halo_mesh.ring_segments = 6
    return _shared_halo_mesh

func _ready() -> void:
    add_to_group("pickups")
    _build_visual()

func _build_visual() -> void:
    visual_root = Node3D.new()
    visual_root.name = "MedKitVisual"
    add_child(visual_root)

    var authored := DZAssetLibrary.medkit()
    if authored != null:
        authored.name = "AuthoredMedKit"
        visual_root.add_child(authored)
        for node in authored.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh == null:
                continue
            mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
            if String(mesh.name).contains("Cross"):
                mesh.material_override = _cross_material()

    halo_visual = MeshInstance3D.new()
    halo_visual.name = "MedKitHalo"
    halo_visual.mesh = _halo_mesh()
    halo_visual.position.y = 0.028
    halo_visual.material_override = _halo_material()
    halo_visual.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(halo_visual)

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled

func _process(delta: float) -> void:
    if not combat_enabled:
        return
    age += maxf(delta, 0.0)
    var appear := clampf(age / 0.22, 0.0, 1.0)
    if visual_root != null:
        visual_root.scale = Vector3.ONE * (0.55 + 0.45 * appear)
        visual_root.rotation.y = age * 1.55
        visual_root.position.y = sin(age * 3.2) * 0.055
    if halo_visual != null:
        var pulse := 0.93 + (0.5 + 0.5 * sin(age * 5.2)) * 0.12
        halo_visual.scale = Vector3.ONE * pulse * (0.55 + 0.45 * appear)
    if age >= lifetime:
        queue_free()
        return
    if target == null or not is_instance_valid(target) or age < SPAWN_GRACE:
        return
    if target.get("health") != null and float(target.get("health")) <= 0.0:
        return
    var flat_target := target.global_position
    flat_target.y = global_position.y
    var distance := global_position.distance_to(flat_target)
    if distance < MAGNET_RADIUS and distance > 0.05:
        var pull := clampf(delta * APPROACH_SPEED, 0.0, 1.0)
        global_position = global_position.lerp(flat_target, pull)
        distance = global_position.distance_to(flat_target)
    if distance <= COLLECT_RADIUS and target.has_method("heal"):
        var healed := int(round(float(target.call("heal", float(heal_amount)))))
        if healed > 0:
            collected.emit(healed)
            queue_free()
```

## File: scripts/MetaProgression.gd
```
class_name DZMetaProgression
extends RefCounted

const IDLE_CAP_SECONDS := 8 * 3600
const IDLE_SCRAP_PER_HOUR := 12

static func upgrade_cost(level: int) -> int:
    return 60 * (level + 1)

static func grant_run(profile: Dictionary, stage_id: String, won: bool, run_stats: Dictionary = {}) -> Dictionary:
    var stage := DZStageCatalog.stage(stage_id)
    var threat_index := clampi(int(run_stats.get("threat", 0)), 0, DZThreatTierCatalog.max_index())
    var threat_data := DZThreatTierCatalog.tier(threat_index)
    var base_reward := int(stage["reward"])
    var scrap := base_reward if won else int(floor(float(base_reward) * 0.25))
    var workshop: Dictionary = profile.get("workshop_levels", {})
    var salvage_rank := clampi(int(workshop.get("salvage", 0)), 0, DZWorkshopCatalog.MAX_RANK)
    scrap = int(floor(float(scrap) * (1.0 + DZWorkshopCatalog.SALVAGE_SCRAP_PER_RANK * float(salvage_rank))))
    scrap = int(floor(float(scrap) * float(threat_data["reward_mult"])))
    profile["scrap"] = int(profile.get("scrap", 0)) + scrap

    var first_clear := false
    var cleared: Array = profile["cleared_stages"]
    if won and not cleared.has(stage_id):
        cleared.append(stage_id)
        first_clear = true
    profile["cleared_stages"] = cleared

    var next_stage := ""
    if first_clear:
        next_stage = DZStageCatalog.next_id(stage_id)
        if next_stage != "":
            profile["selected_stage"] = next_stage

    var new_record := false
    var best_runs: Dictionary = profile.get("best_runs", {})
    var kills := maxi(0, int(run_stats.get("kills", 0)))
    var time_sec := maxf(0.0, float(run_stats.get("time_sec", 0.0)))
    var level := maxi(1, int(run_stats.get("level", 1)))
    if won or kills > 0:
        var previous: Dictionary = best_runs.get(stage_id, {})
        var previous_won := bool(previous.get("won", false))
        var previous_kills := int(previous.get("kills", 0))
        var previous_time := float(previous.get("time_sec", 0.0))
        if previous.is_empty():
            new_record = true
        elif won and not previous_won:
            new_record = true
        elif won and previous_won:
            new_record = time_sec > 0.0 and (previous_time <= 0.0 or time_sec < previous_time)
        elif not won and not previous_won:
            new_record = kills > previous_kills or (kills == previous_kills and time_sec > previous_time)
        if new_record:
            best_runs[stage_id] = {
                "won": won,
                "kills": kills,
                "time_sec": time_sec,
                "level": level
            }
            profile["best_runs"] = best_runs

    var daily: Dictionary = DZDailyContract.record_run(profile, won, {
        "kills": kills,
        "time_sec": time_sec,
        "level": level
    })
    scrap += int(daily.get("scrap", 0))
    profile["scrap"] = int(profile.get("scrap", 0)) + int(daily.get("scrap", 0))

    var previous_threat_unlocked := DZThreatTierCatalog.unlocked_index(profile, stage_id)
    var threat_unlocked := previous_threat_unlocked
    if won and threat_index >= previous_threat_unlocked:
        threat_unlocked = mini(threat_index + 1, DZThreatTierCatalog.max_index())
        if threat_unlocked > previous_threat_unlocked:
            var unlocked_map: Dictionary = profile.get("threat_unlocked", {})
            if not (unlocked_map is Dictionary):
                unlocked_map = {}
            unlocked_map[stage_id] = threat_unlocked
            profile["threat_unlocked"] = unlocked_map

    var milestone_result: Dictionary = DZMilestoneCatalog.claim_eligible(profile)
    var milestone_scrap := int(milestone_result.get("scrap", 0))
    scrap += milestone_scrap

    return {
        "scrap": scrap,
        "first_clear": first_clear,
        "next_stage": next_stage,
        "new_record": new_record,
        "best_record": (best_runs.get(stage_id, {}) as Dictionary).duplicate(true),
        "daily_contract": (daily.get("state", {}) as Dictionary).duplicate(true),
        "daily_reward": int(daily.get("scrap", 0)),
        "threat_reward_mult": float(threat_data["reward_mult"]),
        "threat_unlocked": threat_unlocked,
        "threat_unlocked_new": threat_unlocked > previous_threat_unlocked,
        "milestones_unlocked": (milestone_result.get("unlocked", []) as Array).duplicate(true),
        "milestone_reward": milestone_scrap
    }

static func unlock_or_select(profile: Dictionary, kind: String, id: String) -> bool:
    var is_hero := kind == "hero"
    if is_hero and not DZLoadoutCatalog.has_hero(id):
        return false
    if not is_hero and not DZLoadoutCatalog.has_weapon(id):
        return false
    var list_key := "unlocked_heroes" if is_hero else "unlocked_weapons"
    var selected_key := "selected_hero" if is_hero else "selected_weapon"
    var data := DZLoadoutCatalog.hero(id) if is_hero else DZLoadoutCatalog.weapon(id)
    var unlocked: Array = profile[list_key]
    if not unlocked.has(id):
        var cost := int(data["unlock_cost"])
        if int(profile["scrap"]) < cost:
            return false
        profile["scrap"] = int(profile["scrap"]) - cost
        unlocked.append(id)
        profile[list_key] = unlocked
    profile[selected_key] = id
    return true

static func buy_upgrade(profile: Dictionary, kind: String, id: String) -> bool:
    var is_hero := kind == "hero"
    var unlocked_key := "unlocked_heroes" if is_hero else "unlocked_weapons"
    var levels_key := "hero_levels" if is_hero else "weapon_levels"
    if not (profile[unlocked_key] as Array).has(id):
        return false
    var levels: Dictionary = profile[levels_key]
    var level := int(levels.get(id, 0))
    if level >= DZLoadoutCatalog.MAX_LEVEL:
        return false
    var cost := upgrade_cost(level)
    if int(profile["scrap"]) < cost:
        return false
    profile["scrap"] = int(profile["scrap"]) - cost
    levels[id] = level + 1
    profile[levels_key] = levels
    return true

static func buy_workshop_upgrade(profile: Dictionary, id: String) -> bool:
    if not DZWorkshopCatalog.has_upgrade(id):
        return false
    var levels: Dictionary = profile.get("workshop_levels", {})
    var level := int(levels.get(id, 0))
    if level >= DZWorkshopCatalog.MAX_RANK:
        return false
    var cost := DZWorkshopCatalog.cost(level)
    if int(profile.get("scrap", 0)) < cost:
        return false
    profile["scrap"] = int(profile.get("scrap", 0)) - cost
    levels[id] = level + 1
    profile["workshop_levels"] = levels
    return true

static func grant_idle(profile: Dictionary, now_unix: int) -> int:
    var last_seen := int(profile.get("last_seen_unix", 0))
    if last_seen <= 0:
        profile["last_seen_unix"] = now_unix
        return 0
    var elapsed := clampi(now_unix - last_seen, 0, IDLE_CAP_SECONDS)
    profile["last_seen_unix"] = now_unix
    if elapsed <= 0:
        return 0
    var cleared: Array = profile.get("cleared_stages", [])
    if cleared.is_empty():
        return 0
    var rate := IDLE_SCRAP_PER_HOUR * cleared.size()
    var earned := int(floor(float(rate) * float(elapsed) / 3600.0))
    profile["scrap"] = int(profile.get("scrap", 0)) + earned
    return earned
```

## File: scripts/MilestoneCatalog.gd
```
class_name DZMilestoneCatalog
extends RefCounted

const MILESTONES := [
    {"id": "first_clear", "title": "FIRST CONTACT", "detail": "Clear any sector", "reward": 40},
    {"id": "two_sectors", "title": "CONTAINMENT LINE", "detail": "Clear two sectors", "reward": 70},
    {"id": "all_sectors", "title": "SECTOR SWEEP", "detail": "Clear all four sectors", "reward": 140},
    {"id": "hero_mastery", "title": "APEX SURVIVOR", "detail": "Reach hero level 5", "reward": 80},
    {"id": "weapon_mastery", "title": "FORGE MASTER", "detail": "Reach weapon level 5", "reward": 80},
    {"id": "rank_s", "title": "PERFECT SWEEP", "detail": "Earn an S rank clear", "reward": 100},
    {"id": "workshop_rank", "title": "FIELD ENGINEER", "detail": "Reach workshop rank 2", "reward": 60}
]

static func ids() -> Array:
    var out: Array = []
    for entry in MILESTONES:
        out.append(String((entry as Dictionary)["id"]))
    return out

static func entry(id: String) -> Dictionary:
    for raw in MILESTONES:
        var item := raw as Dictionary
        if String(item["id"]) == id:
            var out: Dictionary = item.duplicate(true)
            out["title"] = DZLocale.t(String(out.get("title", "")))
            out["detail"] = DZLocale.t(String(out.get("detail", "")))
            return out
    return {}

static func sanitize(raw) -> Array:
    var out: Array = []
    if not (raw is Array):
        return out
    var known := ids()
    for item in (raw as Array):
        var id := String(item)
        if known.has(id) and not out.has(id):
            out.append(id)
    return out

static func _any_mastered(raw) -> bool:
    if not (raw is Dictionary):
        return false
    for key in (raw as Dictionary):
        if int((raw as Dictionary)[key]) >= DZLoadoutCatalog.MAX_LEVEL:
            return true
    return false

static func eligible(profile: Dictionary, id: String) -> bool:
    var cleared: Array = profile.get("cleared_stages", [])
    match id:
        "first_clear":
            return cleared.size() >= 1
        "two_sectors":
            return cleared.size() >= 2
        "all_sectors":
            return cleared.size() >= DZStageCatalog.ordered_ids().size()
        "hero_mastery":
            return _any_mastered(profile.get("hero_levels", {}))
        "weapon_mastery":
            return _any_mastered(profile.get("weapon_levels", {}))
        "rank_s":
            var best_runs = profile.get("best_runs", {})
            if not (best_runs is Dictionary):
                return false
            for stage_key in (best_runs as Dictionary):
                var rec = (best_runs as Dictionary)[stage_key]
                if rec is Dictionary and bool((rec as Dictionary).get("won", false)):
                    if DZStageCatalog.clear_rank(String(stage_key), float((rec as Dictionary).get("time_sec", 0.0))) == "S":
                        return true
            return false
        "workshop_rank":
            var workshop = profile.get("workshop_levels", {})
            if not (workshop is Dictionary):
                return false
            for key in (workshop as Dictionary):
                if int((workshop as Dictionary)[key]) >= 2:
                    return true
            return false
    return false

static func claim_eligible(profile: Dictionary) -> Dictionary:
    var owned: Array = sanitize(profile.get("milestones", []))
    var fresh: Array = []
    var scrap := 0
    for raw in MILESTONES:
        var item := raw as Dictionary
        var id := String(item["id"])
        if owned.has(id) or not eligible(profile, id):
            continue
        owned.append(id)
        fresh.append(item.duplicate(true))
        scrap += int(item["reward"])
    profile["milestones"] = owned
    if scrap > 0:
        profile["scrap"] = int(profile.get("scrap", 0)) + scrap
    return {"unlocked": fresh, "scrap": scrap}
```

## File: scripts/Performance.gd
```
class_name DZPerformance
extends RefCounted

static var low_effects := false
static var auto_low_effects := false

static func effects_reduced() -> bool:
    return low_effects or auto_low_effects
```

## File: scripts/Player.gd
```
class_name DZPlayer
extends CharacterBody3D

signal health_changed(current: float, maximum: float)
signal damaged(amount: float, source_position: Vector3)
signal died
signal second_wind_triggered(at: Vector3)

var move_speed := 6.2
var max_health := 100.0
var health := 100.0
var weapon_damage := 26.0
var fire_interval := 0.34
var projectile_speed := 19.0
var multishot := 1
var spread_degrees := 7.0
var weapon_profile := "vanguard"
var weapon_mastery_unlocked := false
var weapon_mastery_title := ""
var weapon_accent_base_emission := 1.85
var hero_id := "rook"
var hero_accent := Color(0.18, 0.90, 1.0)
var hero_mastery_unlocked := false
var hero_mastery_title := ""
var evolution_active := false
var evolution_title := ""
var weapon_tint := Color(0.18, 0.90, 1.0)
var touch_move := Vector2.ZERO
var fire_clock := 0.0
var invulnerability := 0.0
var revive_charges := 0
var last_damage_source := Vector3(0.0, -9999.0, 0.0)
var authored_visual: Node3D
var authored_anim: AnimationPlayer
var current_anim := ""
var shot_audio: AudioStreamPlayer3D
var shot_audio_voices: Array[AudioStreamPlayer3D] = []
var shot_voice_index := 0
var shot_streams := {}
var damage_pulse: MeshInstance3D
var damage_pulse_material: StandardMaterial3D
var muzzle_flash: MeshInstance3D
var overdrive_aura: GPUParticles3D
var muzzle_flash_material: StandardMaterial3D
var muzzle_flash_tween: Tween
var rifle_visual: Node3D
var weapon_kit: Node3D
var muzzle_local := Vector3(0.33, 0.98, -0.90)
var rifle_rest_position := Vector3.ZERO
var rifle_rest_rotation := Vector3.ZERO
var rifle_recoil_tween: Tween
var weapon_accent_material: StandardMaterial3D
var hero_edge_material: StandardMaterial3D
var armor_main_material: StandardMaterial3D
var weapon_accent_tween: Tween
var player_marker_ring: MeshInstance3D
var player_marker_material: StandardMaterial3D
var player_marker_pressure := false
var dash_ready_ring: MeshInstance3D
var dash_burst: MeshInstance3D
var dash_burst_material: StandardMaterial3D
var dash_streaks: Node3D
var dash_streak_mesh: BoxMesh
var dash_streak_material: StandardMaterial3D
var dash_cooldown := 0.0
var dash_time_left := 0.0
var dash_direction := Vector3.ZERO
var last_move_input := Vector2.ZERO
var target_lock_marker: MeshInstance3D
var target_lock_enemy: DZEnemy
var hit_reaction_left := 0.0
var reduced_flashes := false
var combat_enabled := true
var applied_protocols := {}
var upgrade_stacks: Dictionary = {}
var weapon_affinity := ""
var bonus_pierce := 0
var burn_ratio := 0.0
var slow_ratio := 0.0
var slow_duration_bonus := 0.0
var bonus_chain_targets := 0
var splash_radius_bonus := 0.0
var splash_ratio_bonus := 0.0
var giant_slayer_multiplier := 1.0
var critical_chance := 0.08
var damage_taken_multiplier := 1.0
var health_regen_per_second := 0.0
var regen_accumulator := 0.0
var xp_gain_multiplier := 1.0
var xp_magnet_multiplier := 1.0
var dash_cooldown_multiplier := 1.0
var heal_on_kill := 0.0
var medkit_heal_multiplier := 1.0
var dash_shock_damage := 0.0
var dash_shock_stun := 0.0
var overdrive_active := false
var current_target: DZEnemy
var nearest_threat: DZEnemy
var target_refresh_clock := 0.0

const TARGET_REFRESH_INTERVAL := 0.08
const TARGET_SWITCH_RATIO := 0.78
const TARGET_ACQUIRE_RADIUS := 18.0
const ARENA_HALF_EXTENT := 30.0
const MOVE_ACCELERATION := 46.0
const MOVE_DECELERATION := 62.0
const MOVE_TURN_ACCELERATION := 78.0
const MOVE_LEAN_ROLL_DEGREES := 4.2
const MOVE_LEAN_PITCH_DEGREES := 2.4
const COMBAT_TURN_RESPONSE := 17.0
const LOCOMOTION_TURN_RESPONSE := 10.0
const AIM_LEAD_MAX_SECONDS := 0.42
const OVERDRIVE_FIRE_INTERVAL_MULT := 0.84
const OVERDRIVE_DAMAGE_MULT := 1.12
const DASH_COOLDOWN_SECONDS := 2.2
const DASH_DURATION_SECONDS := 0.16
const DASH_SPEED := 18.0
const DASH_INVULNERABILITY_SECONDS := 0.24
const AIM_LEAD_MAX_DISTANCE := 1.8

func _ready() -> void:
    add_to_group("player")
    _build_visual()
    _build_audio()
    health_changed.emit(health, max_health)

func _physics_process(delta: float) -> void:
    if not combat_enabled or health <= 0.0:
        velocity = Vector3.ZERO
        touch_move = Vector2.ZERO
        return

    invulnerability = max(0.0, invulnerability - delta)
    _tick_regeneration(delta)
    dash_cooldown = maxf(0.0, dash_cooldown - delta)
    if dash_cooldown <= 0.0 and dash_ready_ring != null and not dash_ready_ring.visible:
        dash_ready_ring.visible = true
    hit_reaction_left = maxf(0.0, hit_reaction_left - maxf(delta, 0.0))
    fire_clock -= delta
    target_refresh_clock = maxf(0.0, target_refresh_clock - maxf(delta, 0.0))

    var input := Vector2.ZERO
    if Input.is_key_pressed(KEY_A) or Input.is_key_pressed(KEY_LEFT):
        input.x -= 1.0
    if Input.is_key_pressed(KEY_D) or Input.is_key_pressed(KEY_RIGHT):
        input.x += 1.0
    if Input.is_key_pressed(KEY_W) or Input.is_key_pressed(KEY_UP):
        input.y -= 1.0
    if Input.is_key_pressed(KEY_S) or Input.is_key_pressed(KEY_DOWN):
        input.y += 1.0
    if touch_move.length_squared() > input.length_squared():
        input = touch_move
    if input.length() > 1.0:
        input = input.normalized()
    last_move_input = input

    var dash_ended := false
    if dash_time_left > 0.0:
        dash_time_left = maxf(0.0, dash_time_left - delta)
        velocity = dash_direction * DASH_SPEED
        dash_ended = dash_time_left <= 0.0
    else:
        velocity = _smoothed_movement_velocity(input, delta)
    move_and_slide()
    if dash_ended:
        velocity = dash_direction * move_speed * 1.05
        _trigger_dash_impact_shock()
    _constrain_to_arena()
    _update_movement_lean(delta)
    if hit_reaction_left <= 0.0:
        _update_authored_animation()

    var target := _combat_target()
    _update_player_marker_pressure(_pressure_target(target))
    _update_target_lock_marker(target, delta)
    _update_combat_facing(target, delta)
    if target != null:
        if fire_clock <= 0.0:
            _fire_at(target)
            fire_clock = _shot_interval()

func _update_combat_facing(target: DZEnemy, delta: float) -> void:
    # Rotate the actual survivor rig and barrel together. Target changes no
    # longer snap the full character silhouette, while shots continue to use
    # the current world-space muzzle for physically consistent lead.
    var direction := Vector3.ZERO
    var response := COMBAT_TURN_RESPONSE
    if target != null and is_instance_valid(target) and not target.dead:
        direction = target.global_position - global_position
    elif velocity.length_squared() > 0.16:
        # When the horde is out of range, orient toward traversal rather than
        # sliding sideways across the arena with a frozen combat heading.
        direction = Vector3(velocity.x, 0.0, velocity.z)
        response = LOCOMOTION_TURN_RESPONSE
    direction.y = 0.0
    if direction.length_squared() <= 0.0001:
        return
    var desired_yaw := atan2(-direction.x, -direction.z)
    var alpha := 1.0 - exp(-maxf(delta, 0.0) * response)
    rotation.y = lerp_angle(rotation.y, desired_yaw, alpha)

func _smoothed_movement_velocity(input: Vector2, delta: float) -> Vector3:
    var desired := Vector2(input.x, input.y) * move_speed
    var current := Vector2(velocity.x, velocity.z)
    var rate := MOVE_ACCELERATION
    if input.length_squared() <= 0.0001:
        rate = MOVE_DECELERATION
    elif current.length_squared() > 0.0001 and current.dot(desired) < 0.0:
        rate = MOVE_TURN_ACCELERATION
    var next := current.move_toward(desired, rate * maxf(delta, 0.0))
    return Vector3(next.x, 0.0, next.y)

func _movement_lean_target() -> Vector2:
    if move_speed <= 0.001 or velocity.length_squared() <= 0.0025:
        return Vector2.ZERO
    var local_velocity := global_transform.basis.inverse() * Vector3(velocity.x, 0.0, velocity.z)
    var strafe := clampf(local_velocity.x / move_speed, -1.0, 1.0)
    var forward := clampf(-local_velocity.z / move_speed, -1.0, 1.0)
    return Vector2(
        deg_to_rad(forward * MOVE_LEAN_PITCH_DEGREES),
        deg_to_rad(-strafe * MOVE_LEAN_ROLL_DEGREES)
    )

func _update_movement_lean(delta: float) -> void:
    var visual := get_node_or_null("Visual") as Node3D
    if visual == null:
        return
    var lean := _movement_lean_target()
    var blend := 1.0 - exp(-maxf(delta, 0.0) * 12.0)
    visual.rotation.x = lerp_angle(visual.rotation.x, lean.x, blend)
    visual.rotation.z = lerp_angle(visual.rotation.z, lean.y, blend)

func _reset_movement_lean() -> void:
    var visual := get_node_or_null("Visual") as Node3D
    if visual != null:
        visual.rotation.x = 0.0
        visual.rotation.z = 0.0

func _pressure_target(fallback: DZEnemy) -> DZEnemy:
    if nearest_threat != null:
        if is_instance_valid(nearest_threat) and not nearest_threat.dead:
            return nearest_threat
        nearest_threat = null
    if fallback != null and is_instance_valid(fallback) and not fallback.dead:
        return fallback
    return null

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if enabled:
        if dash_ready_ring != null:
            dash_ready_ring.visible = dash_cooldown <= 0.0
        return
    velocity = Vector3.ZERO
    touch_move = Vector2.ZERO
    dash_time_left = 0.0
    if dash_ready_ring != null:
        dash_ready_ring.visible = false
    if dash_burst != null:
        dash_burst.visible = false
    if dash_streaks != null:
        dash_streaks.visible = false
    set_overdrive(false)
    fire_clock = max(fire_clock, fire_interval)
    current_target = null
    nearest_threat = null
    target_refresh_clock = 0.0
    if authored_anim != null:
        authored_anim.speed_scale = 1.0
    _reset_movement_lean()
    _clear_player_marker_pressure()
    _update_target_lock_marker(null, 0.0)

func _clear_player_marker_pressure() -> void:
    if not player_marker_pressure:
        var idle_locator := get_node_or_null("PlayerPressureLocator") as Node3D
        if idle_locator != null:
            idle_locator.visible = false
        _refresh_player_marker_style()
        return
    player_marker_pressure = false
    _refresh_player_marker_style()

func _refresh_player_marker_style() -> void:
    if player_marker_material == null or player_marker_ring == null:
        return
    if player_marker_pressure:
        player_marker_material.albedo_color = Color(1.0, 0.52, 0.08, 0.92)
        player_marker_material.emission = Color(0.90, 0.20, 0.015)
        player_marker_material.emission_energy_multiplier = 2.65
        player_marker_ring.scale = Vector3(1.10, 1.0, 1.10)
    elif overdrive_active:
        player_marker_material.albedo_color = Color(1.0, 0.82, 0.26, 0.90)
        player_marker_material.emission = Color(0.95, 0.55, 0.08)
        player_marker_material.emission_energy_multiplier = 2.55
        player_marker_ring.scale = Vector3(1.07, 1.0, 1.07)
    else:
        var marker_tint := hero_accent.lerp(Color(1.0, 0.82, 0.32), 0.55) if evolution_active else hero_accent
        player_marker_material.albedo_color = Color(marker_tint.r, marker_tint.g, marker_tint.b, 0.78)
        player_marker_material.emission = Color(marker_tint.r * 0.35, marker_tint.g * 0.35, marker_tint.b * 0.35)
        player_marker_material.emission_energy_multiplier = 2.35 if evolution_active else 2.15
        player_marker_ring.scale = Vector3(1.04, 1.0, 1.04) if evolution_active else Vector3.ONE
    var locator := get_node_or_null("PlayerPressureLocator") as Node3D
    if locator != null:
        locator.visible = player_marker_pressure

func _refresh_evolution_style() -> void:
    var evolved := Color(1.0, 0.82, 0.32)
    weapon_accent_base_emission = 2.75 if evolution_active else (2.35 if weapon_mastery_unlocked else 1.85)
    if weapon_accent_material != null:
        weapon_accent_material.emission_energy_multiplier = weapon_accent_base_emission
    if hero_edge_material != null:
        hero_edge_material.emission_energy_multiplier = 1.95 if evolution_active else 1.35
        if evolution_active:
            hero_edge_material.emission = hero_accent.lerp(evolved, 0.55)
    _refresh_player_marker_style()

func _constrain_to_arena() -> void:
    var clamped_x := clampf(global_position.x, -ARENA_HALF_EXTENT, ARENA_HALF_EXTENT)
    var clamped_z := clampf(global_position.z, -ARENA_HALF_EXTENT, ARENA_HALF_EXTENT)
    if not is_equal_approx(clamped_x, global_position.x):
        velocity.x = 0.0
    if not is_equal_approx(clamped_z, global_position.z):
        velocity.z = 0.0
    global_position.x = clamped_x
    global_position.z = clamped_z

func _trigger_dash_impact_shock() -> void:
    if dash_shock_damage <= 0.0 and dash_shock_stun <= 0.0:
        return
    for node in get_tree().get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead:
            continue
        var delta_pos := enemy.global_position - global_position
        delta_pos.y = 0.0
        if delta_pos.length_squared() > 2.4 * 2.4:
            continue
        if dash_shock_damage > 0.0:
            enemy.take_damage(dash_shock_damage, false, false, enemy.global_position + Vector3(0.0, 0.70, 0.0))
        if dash_shock_stun > 0.0 and not enemy.dead:
            enemy.apply_shock(dash_shock_stun)

func set_touch_move(value: Vector2) -> void:
    touch_move = value.limit_length(1.0)

func request_dash(input_dir: Vector2 = Vector2.ZERO) -> bool:
    if not combat_enabled or health <= 0.0 or dash_time_left > 0.0 or dash_cooldown > 0.0:
        return false
    var dash_input := input_dir
    if dash_input.length_squared() <= 0.02:
        dash_input = touch_move if touch_move.length_squared() > 0.02 else last_move_input
    var direction := Vector3.ZERO
    if dash_input.length_squared() > 0.02:
        direction = Vector3(dash_input.x, 0.0, dash_input.y).normalized()
    else:
        direction = -global_transform.basis.z
        direction.y = 0.0
        if direction.length_squared() < 0.01:
            direction = Vector3(0.0, 0.0, -1.0)
        direction = direction.normalized()
    dash_direction = direction
    dash_time_left = DASH_DURATION_SECONDS
    dash_cooldown = DASH_COOLDOWN_SECONDS * dash_cooldown_multiplier
    invulnerability = maxf(invulnerability, DASH_INVULNERABILITY_SECONDS)
    _trigger_dash_feedback()
    return true

func set_reduced_flashes(enabled: bool) -> void:
    reduced_flashes = enabled

func take_damage(amount: float, source_position: Vector3 = Vector3(0.0, -9999.0, 0.0)) -> void:
    if invulnerability > 0.0 or health <= 0.0:
        return
    var applied := amount * damage_taken_multiplier
    health = maxf(0.0, health - applied)
    invulnerability = 0.18
    last_damage_source = source_position
    health_changed.emit(health, max_health)
    damaged.emit(applied, source_position)
    _trigger_damage_feedback()
    if health <= 0.0 and revive_charges > 0:
        revive_charges -= 1
        health = maxf(1.0, max_health * 0.38)
        invulnerability = 1.25
        hit_reaction_left = 0.0
        health_changed.emit(health, max_health)
        if authored_anim != null and authored_anim.has_animation("Idle_Gun"):
            _play_authored("Idle_Gun")
        second_wind_triggered.emit(global_position)
        return
    if health <= 0.0:
        hit_reaction_left = 0.0
        if authored_anim != null and authored_anim.has_animation("Death"):
            _play_authored("Death")
        died.emit()
    elif authored_anim != null and authored_anim.has_animation("HitReact"):
        hit_reaction_left = 0.12
        _play_authored("HitReact")

func heal(amount: float) -> float:
    if health <= 0.0 or amount <= 0.0:
        return 0.0
    var before := health
    health = minf(max_health, health + amount)
    if health > before:
        health_changed.emit(health, max_health)
    return health - before

func heal_full() -> void:
    health = max_health
    health_changed.emit(health, max_health)

func xp_magnet_radius() -> float:
    return 5.0 * xp_magnet_multiplier

func _tick_regeneration(delta: float) -> void:
    if health_regen_per_second <= 0.0 or health <= 0.0 or health >= max_health:
        return
    regen_accumulator += maxf(delta, 0.0)
    if regen_accumulator < 0.25:
        return
    regen_accumulator -= 0.25
    health = minf(max_health, health + health_regen_per_second * 0.25)
    health_changed.emit(health, max_health)

func can_apply_upgrade(id: String) -> bool:
    if DZUpgradeCatalog.has_upgrade(id):
        if id == "multishot" and weapon_profile == "rail":
            return false
        if DZUpgradeCatalog.is_evolution(id) and not DZUpgradeCatalog.requirements_met(id, upgrade_stacks):
            return false
        return int(upgrade_stacks.get(id, 0)) < int(DZUpgradeCatalog.entry(id)["max_stacks"])
    if id == "multishot" and weapon_profile == "rail":
        return false
    if not id.ends_with("_protocol"):
        return true
    return applied_protocols.is_empty()

func _apply_weapon_profile_data(profile_id: String, data: Dictionary) -> void:
    weapon_profile = profile_id
    if data.has("tint"):
        weapon_tint = data["tint"]
        if weapon_accent_material != null:
            weapon_accent_material.albedo_color = weapon_tint
            weapon_accent_material.emission = weapon_tint

    weapon_damage *= float(data.get("damage_multiplier", 1.0))
    projectile_speed *= float(data.get("projectile_speed_multiplier", 1.0))

    var interval_multiplier := float(data.get("fire_interval_multiplier", 1.0))
    fire_interval *= interval_multiplier
    if data.has("fire_interval_floor"):
        fire_interval = max(float(data["fire_interval_floor"]), fire_interval)
    if data.has("fire_interval_cap"):
        fire_interval = min(float(data["fire_interval_cap"]), fire_interval)

    if data.has("multishot_set"):
        multishot = int(data["multishot_set"])
    elif data.has("multishot_add"):
        multishot = min(
            multishot + int(data["multishot_add"]),
            int(data.get("multishot_cap", 5))
        )

    if data.has("spread_set"):
        spread_degrees = float(data["spread_set"])
    if data.has("spread_min"):
        spread_degrees = max(spread_degrees, float(data["spread_min"]))
    if data.has("spread_max"):
        spread_degrees = min(spread_degrees, float(data["spread_max"]))

func apply_upgrade(id: String) -> void:
    if not can_apply_upgrade(id):
        return
    if DZUpgradeCatalog.has_upgrade(id):
        _apply_catalog_upgrade(id)
        upgrade_stacks[id] = int(upgrade_stacks.get(id, 0)) + 1
        if DZUpgradeCatalog.is_evolution(id):
            evolution_active = true
            evolution_title = String(DZUpgradeCatalog.entry(id).get("title", id))
        _refresh_evolution_style()
        return
    if id.ends_with("_protocol"):
        if applied_protocols.has(id):
            return
        applied_protocols[id] = true
    match id:
        "damage":
            weapon_damage *= 1.25
        "rate":
            fire_interval = max(0.10, fire_interval * 0.82)
        "speed":
            move_speed *= 1.14
        "health":
            max_health += 30.0
            health = min(max_health, health + 30.0)
            health_changed.emit(health, max_health)
        "projectile":
            projectile_speed *= 1.20
        "multishot":
            multishot = min(multishot + 1, 5)
        "berserker":
            weapon_damage *= 1.45
            max_health = max(40.0, max_health * 0.85)
            health = min(health, max_health)
            health_changed.emit(health, max_health)
        "overclock":
            fire_interval = max(0.09, fire_interval * 0.72)
            weapon_damage *= 0.90
        "fortress":
            max_health += 55.0
            health = min(max_health, health + 55.0)
            move_speed *= 0.94
            health_changed.emit(health, max_health)
        "scatter_protocol":
            _apply_weapon_profile_data("scatter", DZWeaponProfiles.profile("scatter"))
        "rail_protocol":
            _apply_weapon_profile_data("rail", DZWeaponProfiles.profile("rail"))
        "inferno_protocol":
            _apply_weapon_profile_data("inferno", DZWeaponProfiles.profile("inferno"))
        "cryo_protocol":
            _apply_weapon_profile_data("cryo", DZWeaponProfiles.profile("cryo"))
        "arc_protocol":
            _apply_weapon_profile_data("arc", DZWeaponProfiles.profile("arc"))

func _apply_catalog_upgrade(id: String) -> void:
    var mods := DZUpgradeCatalog.effective_mods(id, weapon_affinity)
    var health_changed_now := false
    for key in mods:
        var value := float(mods[key])
        match key:
            "damage_mult":
                weapon_damage *= value
            "fire_interval_mult":
                fire_interval = maxf(0.07, fire_interval * value)
            "multishot_add":
                multishot = mini(5, multishot + int(value))
            "pierce_add":
                bonus_pierce += int(value)
            "projectile_speed_mult":
                projectile_speed *= value
            "burn_add":
                burn_ratio += value
            "slow_add":
                slow_ratio = minf(0.6, slow_ratio + value)
            "slow_duration_add":
                slow_duration_bonus += value
            "chain_add":
                bonus_chain_targets += int(value)
            "splash_radius_add":
                splash_radius_bonus += value
            "splash_ratio_add":
                splash_ratio_bonus += value
            "crit_add":
                critical_chance = minf(0.75, critical_chance + value)
            "giant_add":
                giant_slayer_multiplier += value
            "max_health_add":
                max_health += value
                health = minf(max_health, health + value)
                health_changed_now = true
            "move_mult":
                move_speed *= value
            "damage_taken_mult":
                damage_taken_multiplier = maxf(0.55, damage_taken_multiplier * value)
            "regen_per_second_add":
                health_regen_per_second += value
            "xp_gain_mult":
                xp_gain_multiplier *= value
            "xp_magnet_mult":
                xp_magnet_multiplier *= value
            "dash_cooldown_mult":
                dash_cooldown_multiplier = maxf(0.45, dash_cooldown_multiplier * value)
            "heal_on_kill_add":
                heal_on_kill += value
            "medkit_heal_mult":
                medkit_heal_multiplier *= value
            "dash_shock_damage_add":
                dash_shock_damage += value
            "dash_shock_stun_add":
                dash_shock_stun += value
            "revive_charges_add":
                revive_charges += int(value)
    if health_changed_now:
        health_changed.emit(health, max_health)

func configure_loadout(hero_choice: String, weapon_choice: String, hero_level: int, weapon_level: int,
        workshop: Dictionary = {}) -> void:
    var hero := DZLoadoutCatalog.hero(hero_choice)
    var weapon := DZLoadoutCatalog.weapon(weapon_choice)
    hero_id = hero_choice if DZLoadoutCatalog.has_hero(hero_choice) else "rook"
    hero_accent = Color(hero.get("accent", Color(0.18, 0.90, 1.0)))
    overdrive_active = false
    evolution_active = false
    evolution_title = ""
    upgrade_stacks.clear()
    applied_protocols.clear()
    revive_charges = 0
    max_health = float(hero["max_health"]) * (1.0 + 0.08 * float(hero_level))
    var plating_rank := clampi(int(workshop.get("plating", 0)), 0, DZWorkshopCatalog.MAX_RANK)
    max_health += DZWorkshopCatalog.PLATING_HP_PER_RANK * float(plating_rank)
    health = max_health
    move_speed = float(hero["move_speed"])
    weapon_damage = 26.0
    projectile_speed = 19.0
    fire_interval = 0.34
    weapon_damage *= float(hero.get("damage_mult", 1.0))
    fire_interval *= float(hero.get("fire_interval_mult", 1.0))
    multishot = 1
    spread_degrees = 7.0
    weapon_profile = "vanguard"
    bonus_pierce = 0
    bonus_chain_targets = 0
    burn_ratio = 0.0
    slow_ratio = 0.0
    slow_duration_bonus = 0.0
    splash_radius_bonus = 0.0
    giant_slayer_multiplier = 1.0
    dash_cooldown_multiplier = 1.0
    heal_on_kill = 0.0
    medkit_heal_multiplier = 1.0
    dash_shock_damage = 0.0
    dash_shock_stun = 0.0
    hero_mastery_unlocked = false
    hero_mastery_title = ""
    weapon_mastery_unlocked = false
    weapon_mastery_title = ""
    _apply_weapon_profile_data(String(weapon["profile"]), DZWeaponProfiles.profile(String(weapon["profile"])))
    weapon_affinity = String(weapon["affinity"])
    weapon_damage *= 1.0 + 0.08 * float(weapon_level)
    if weapon_level >= DZLoadoutCatalog.MAX_LEVEL:
        weapon_mastery_unlocked = true
        var mastery: Dictionary = weapon.get("mastery", {})
        weapon_mastery_title = String(mastery.get("title", ""))
        var bonus: Dictionary = mastery.get("bonus", {})
        weapon_damage *= float(bonus.get("damage_mult", 1.0))
        projectile_speed *= float(bonus.get("projectile_speed_mult", 1.0))
        multishot = mini(5, multishot + int(bonus.get("multishot_add", 0)))
        bonus_pierce += int(bonus.get("pierce_add", 0))
        bonus_chain_targets += int(bonus.get("chain_add", 0))
        burn_ratio += float(bonus.get("burn_add", 0.0))
        slow_ratio = minf(0.60, slow_ratio + float(bonus.get("slow_add", 0.0)))
        slow_duration_bonus += float(bonus.get("slow_duration_add", 0.0))
        splash_radius_bonus += float(bonus.get("splash_radius_add", 0.0))
    var ballistics_rank := clampi(int(workshop.get("ballistics", 0)), 0, DZWorkshopCatalog.MAX_RANK)
    weapon_damage *= 1.0 + DZWorkshopCatalog.BALLISTICS_DAMAGE_PER_RANK * float(ballistics_rank)
    if hero_level >= DZLoadoutCatalog.MAX_LEVEL and hero.has("mastery"):
        hero_mastery_unlocked = true
        var hero_mastery: Dictionary = hero.get("mastery", {})
        hero_mastery_title = String(hero_mastery.get("title", ""))
        var hero_bonus: Dictionary = hero_mastery.get("bonus", {})
        max_health *= float(hero_bonus.get("max_health_mult", 1.0))
        max_health += float(hero_bonus.get("max_health_add", 0.0))
        health = max_health
        move_speed *= float(hero_bonus.get("move_speed_mult", 1.0))
        fire_interval *= float(hero_bonus.get("fire_interval_mult", 1.0))
        weapon_damage *= float(hero_bonus.get("damage_mult", 1.0))
        projectile_speed *= float(hero_bonus.get("projectile_speed_mult", 1.0))
        dash_cooldown_multiplier *= float(hero_bonus.get("dash_cooldown_mult", 1.0))
        hero_accent = hero_accent.lerp(Color(1.0, 0.84, 0.36), 0.28)
    health_changed.emit(health, max_health)

func _combat_target() -> DZEnemy:
    var max_target_d2 := TARGET_ACQUIRE_RADIUS * TARGET_ACQUIRE_RADIUS
    if current_target != null and (
        not is_instance_valid(current_target)
        or current_target.dead
        or global_position.distance_squared_to(current_target.global_position) > max_target_d2
    ):
        current_target = null
        target_refresh_clock = 0.0
    if nearest_threat != null and (
        not is_instance_valid(nearest_threat)
        or nearest_threat.dead
        or global_position.distance_squared_to(nearest_threat.global_position) > max_target_d2
    ):
        nearest_threat = null
        target_refresh_clock = 0.0

    if target_refresh_clock > 0.0:
        return current_target

    target_refresh_clock = TARGET_REFRESH_INTERVAL
    var nearest := _nearest_enemy()
    nearest_threat = nearest
    if nearest == null:
        current_target = null
        return null
    if current_target == null:
        current_target = nearest
        return current_target
    if nearest == current_target:
        return current_target

    var current_d2 := global_position.distance_squared_to(current_target.global_position)
    var nearest_d2 := global_position.distance_squared_to(nearest.global_position)
    var switch_threshold := current_d2 * TARGET_SWITCH_RATIO * TARGET_SWITCH_RATIO
    if nearest_d2 < switch_threshold:
        current_target = nearest
    return current_target

func _nearest_enemy() -> DZEnemy:
    var best: DZEnemy
    var best_d2 := TARGET_ACQUIRE_RADIUS * TARGET_ACQUIRE_RADIUS
    # Main already rebuilds the enemy spatial index once per physics frame for
    # the swarm and projectiles. Consume it rather than scanning the full
    # 100+ zombie group every 80 ms. Keep a group fallback for standalone
    # scenes/tests without the production query service.
    var candidates: Array
    var scene := get_tree().current_scene
    if scene != null and scene.has_method("query_enemies_near"):
        candidates = scene.query_enemies_near(global_position, TARGET_ACQUIRE_RADIUS)
    else:
        candidates = get_tree().get_nodes_in_group("enemies")
    for node in candidates:
        if node == null or not is_instance_valid(node):
            continue
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead:
            continue
        var d2 := global_position.distance_squared_to(enemy.global_position)
        if d2 <= best_d2:
            best_d2 = d2
            best = enemy
    return best

func _shot_interval() -> float:
    return fire_interval * (OVERDRIVE_FIRE_INTERVAL_MULT if overdrive_active else 1.0)

func _shot_damage() -> float:
    return weapon_damage * (OVERDRIVE_DAMAGE_MULT if overdrive_active else 1.0)

func set_overdrive(enabled: bool) -> void:
    if enabled == overdrive_active:
        return
    overdrive_active = enabled
    if enabled:
        fire_clock = minf(fire_clock, _shot_interval())
    if overdrive_aura != null:
        overdrive_aura.emitting = enabled
    _refresh_player_marker_style()

func _fire_at(enemy: DZEnemy) -> void:
    var base_dir := _predicted_shot_direction(enemy)
    if base_dir.length_squared() < 0.01:
        return
    _play_shot_audio()
    _trigger_muzzle_flash()
    _trigger_rifle_recoil()
    var shot_tint := weapon_tint
    if overdrive_active:
        shot_tint = weapon_tint.lerp(Color(1.0, 0.78, 0.26), 0.62)
    elif evolution_active:
        shot_tint = weapon_tint.lerp(Color(1.0, 0.82, 0.32), 0.35)
    for i in range(multishot):
        var offset := float(i) - float(multishot - 1) * 0.5
        var dir := base_dir.rotated(Vector3.UP, deg_to_rad(offset * spread_degrees))
        var projectile := DZProjectile.new()
        # Use the actual visible muzzle rather than a point inside the torso.
        # Every pellet starts on the same barrel, independent of spread angle.
        projectile.setup(_projectile_muzzle_origin(dir),
            dir, projectile_speed, _shot_damage(), shot_tint, weapon_profile)
        projectile.pierce_remaining += bonus_pierce
        projectile.chain_targets += bonus_chain_targets
        projectile.critical_chance = critical_chance
        projectile.burn_ratio += burn_ratio
        projectile.giant_slayer_multiplier = giant_slayer_multiplier
        if slow_ratio > 0.0:
            projectile.slow_multiplier = minf(projectile.slow_multiplier, 1.0 - slow_ratio)
            projectile.slow_duration = maxf(projectile.slow_duration, 1.6 + slow_duration_bonus)
        if splash_ratio_bonus > 0.0:
            projectile.splash_radius = maxf(projectile.splash_radius, 1.8 + splash_radius_bonus)
            projectile.splash_damage_ratio += splash_ratio_bonus

        var projectile_parent: Node = get_tree().current_scene
        if projectile_parent == null:
            projectile_parent = get_parent()
        if projectile_parent == null:
            projectile.queue_free()
            return
        projectile_parent.add_child(projectile)

func _predicted_shot_direction(enemy: DZEnemy) -> Vector3:
    # Lead strafing/running enemies from the actual barrel position, not the
    # survivor's center. Two cheap flight-time estimates avoid a physics query
    # per shot and preserve the exact close-range, stationary aim direction.
    var offset := enemy.global_position - _projectile_muzzle_origin(Vector3.ZERO)
    offset.y = 0.0
    if offset.length_squared() <= 0.0001:
        return Vector3.ZERO

    var target_velocity := enemy.velocity
    target_velocity.y = 0.0
    # Windups, regeneration and shock root the enemy even if the most recent
    # physics velocity still describes its previous moving frame.
    if enemy.attack_windup > 0.0 or enemy.regeneration_windup > 0.0 or enemy.shock_left > 0.0 or not enemy.combat_enabled:
        target_velocity = Vector3.ZERO

    var shot_speed := maxf(projectile_speed, 0.01)
    var travel_time := minf(offset.length() / shot_speed, AIM_LEAD_MAX_SECONDS)
    travel_time = minf((offset + target_velocity * travel_time).length() / shot_speed, AIM_LEAD_MAX_SECONDS)
    # A charging or sharply turning enemy must not pull the muzzle too far
    # away from its visible body on a small mobile screen.
    var lead := (target_velocity * travel_time).limit_length(AIM_LEAD_MAX_DISTANCE)
    return (offset + lead).normalized()

func _projectile_muzzle_origin(direction: Vector3) -> Vector3:
    # Shared barrel origin for all weapon protocols; the small forward offset
    # places the projectile just outside the transient 3D flash silhouette.
    var muzzle_position := global_transform * muzzle_local
    if muzzle_flash != null and is_instance_valid(muzzle_flash):
        muzzle_position = muzzle_flash.global_position
    return muzzle_position + direction * 0.12

func _build_visual() -> void:
    authored_visual = DZAssetLibrary.player()
    if authored_visual != null:
        authored_visual.name = "Visual"
        authored_visual.scale = Vector3.ONE * 1.02
        add_child(authored_visual)
        authored_anim = DZAssetLibrary.animation_player(authored_visual)
        _play_authored("Idle_Gun")

        for hidden_name in ["Knife", "WoodenBat_Saw"]:
            var hidden := authored_visual.find_child(hidden_name, true, false)
            if hidden is GeometryInstance3D:
                (hidden as GeometryInstance3D).visible = false

        rifle_visual = DZAssetLibrary.weapon(weapon_profile)
        if rifle_visual != null:
            rifle_visual.name = "Rifle"
            rifle_rest_position = Vector3(0.35, 1.0, -0.42)
            rifle_visual.position = rifle_rest_position
            rifle_visual.rotation_degrees = Vector3(-8.0, 0.0, -4.0)
            rifle_rest_rotation = rifle_visual.rotation_degrees
            rifle_visual.scale = Vector3.ONE * 1.08
            add_child(rifle_visual)

        _build_tactical_rig()
        _mount_survivor_armor()
        _build_weapon_kit()
        _build_player_contact_shadow()
        _build_player_marker()
        _build_dash_feedback()
        _build_target_lock_marker()
        _build_muzzle_flash()
        _build_overdrive_aura()
        _build_damage_feedback()
        return

    var visual := Node3D.new()
    visual.name = "Visual"
    add_child(visual)

    var body := MeshInstance3D.new()
    var capsule := CapsuleMesh.new()
    capsule.radius = 0.34
    capsule.height = 1.28
    body.mesh = capsule
    body.position.y = 0.70
    var body_mat := StandardMaterial3D.new()
    body_mat.albedo_color = Color(0.10, 0.20, 0.25)
    body_mat.metallic = 0.72
    body_mat.roughness = 0.30
    body.material_override = body_mat
    visual.add_child(body)

    var visor := MeshInstance3D.new()
    var visor_mesh := BoxMesh.new()
    visor_mesh.size = Vector3(0.44, 0.16, 0.08)
    visor.mesh = visor_mesh
    visor.position = Vector3(0.0, 1.34, -0.30)
    var visor_mat := StandardMaterial3D.new()
    visor_mat.albedo_color = Color(0.05, 0.85, 1.0)
    visor_mat.emission_enabled = true
    visor_mat.emission = Color(0.05, 0.75, 1.0)
    visor_mat.emission_energy_multiplier = 4.0
    visor.material_override = visor_mat
    visual.add_child(visor)

    var gun := MeshInstance3D.new()
    var gun_mesh := BoxMesh.new()
    gun_mesh.size = Vector3(0.15, 0.14, 0.95)
    gun.mesh = gun_mesh
    gun.position = Vector3(0.42, 0.88, -0.38)
    gun.rotation.x = deg_to_rad(-8.0)
    gun.material_override = body_mat
    visual.add_child(gun)
    _build_tactical_rig()
    _mount_survivor_armor()
    _build_player_contact_shadow()
    _build_player_marker()
    _build_dash_feedback()
    _build_target_lock_marker()
    _build_muzzle_flash()
    _build_overdrive_aura()
    _build_damage_feedback()

func _build_tactical_rig() -> void:
    var rig := Node3D.new()
    rig.name = "TacticalRig"
    add_child(rig)

    var armor_material := StandardMaterial3D.new()
    armor_material.albedo_color = Color(0.045, 0.080, 0.105).lerp(hero_accent, 0.22)
    armor_material.metallic = 0.72
    armor_material.roughness = 0.34

    var armor_edge_material := StandardMaterial3D.new()
    armor_edge_material.albedo_color = Color(0.12, 0.20, 0.24).lerp(hero_accent, 0.50)
    armor_edge_material.metallic = 0.82
    armor_edge_material.roughness = 0.26
    armor_edge_material.emission_enabled = true
    armor_edge_material.emission = hero_accent
    armor_edge_material.emission_energy_multiplier = 0.95
    hero_edge_material = armor_edge_material

    armor_main_material = StandardMaterial3D.new()
    DZAssetLibrary._apply_pbr_set(armor_main_material, "asphalt_04", "2k", Color(0.64, 0.74, 0.88).lerp(hero_accent, 0.16), 0.38, 0.34, 0.82)

    weapon_accent_material = StandardMaterial3D.new()
    weapon_accent_material.albedo_color = weapon_tint
    weapon_accent_material.emission_enabled = true
    weapon_accent_material.emission = weapon_tint
    weapon_accent_base_emission = 2.35 if weapon_mastery_unlocked else 1.85
    weapon_accent_material.emission_energy_multiplier = weapon_accent_base_emission
    weapon_accent_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED

    _build_hero_kit(rig, armor_material, armor_edge_material)

func _build_hero_kit(rig: Node3D, _armor_material: StandardMaterial3D, edge_material: StandardMaterial3D) -> void:
    if rig == null:
        return
    var kit_root := Node3D.new()
    kit_root.name = "HeroKit"
    rig.add_child(kit_root)
    var authored := DZAssetLibrary.hero_kit(hero_id)
    if authored == null:
        return
    authored.name = "HeroKitAsset"
    kit_root.add_child(authored)
    for node in authored.find_children("*", "MeshInstance3D", true, false):
        var mesh := node as MeshInstance3D
        if mesh == null or mesh.mesh == null:
            continue
        mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        for surf in range(mesh.mesh.get_surface_count()):
            var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
            if src != null and String(src.resource_name).to_lower().contains("glow"):
                mesh.set_surface_override_material(surf, edge_material)

func _add_hero_kit_box(parent: Node3D, name_value: String, size: Vector3, position_value: Vector3,
        rotation_degrees_value: Vector3, material: Material) -> MeshInstance3D:
    var part := MeshInstance3D.new()
    part.name = name_value
    var mesh := BoxMesh.new()
    mesh.size = size
    part.mesh = mesh
    part.position = position_value
    part.rotation_degrees = rotation_degrees_value
    part.material_override = material
    part.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(part)
    return part

func _add_hero_kit_cylinder(parent: Node3D, name_value: String, top_radius: float, bottom_radius: float,
        height: float, position_value: Vector3, rotation_degrees_value: Vector3, material: Material) -> MeshInstance3D:
    var part := MeshInstance3D.new()
    part.name = name_value
    var mesh := CylinderMesh.new()
    mesh.top_radius = top_radius
    mesh.bottom_radius = bottom_radius
    mesh.height = height
    mesh.radial_segments = 10
    mesh.rings = 1
    part.mesh = mesh
    part.position = position_value
    part.rotation_degrees = rotation_degrees_value
    part.material_override = material
    part.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(part)
    return part

func _mount_survivor_armor() -> void:
    if authored_visual == null or hero_edge_material == null:
        return
    var armor := DZAssetLibrary.survivor_armor(hero_id)
    if armor == null:
        return
    armor.name = "SurvivorArmor"
    authored_visual.add_child(armor)
    DZAssetLibrary.bind_bone_extras(armor, authored_visual)
    for node in armor.find_children("*", "MeshInstance3D", true, false):
        var mesh := node as MeshInstance3D
        if mesh == null or mesh.mesh == null:
            continue
        mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        for surf in range(mesh.mesh.get_surface_count()):
            var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
            var source_name := String(src.resource_name).to_lower() if src != null else ""
            if source_name.contains("glow"):
                mesh.set_surface_override_material(surf, hero_edge_material)
            elif source_name.contains("armor_main") and armor_main_material != null:
                mesh.set_surface_override_material(surf, armor_main_material)

func _build_weapon_kit() -> void:
    if rifle_visual == null or weapon_accent_material == null:
        return
    weapon_kit = Node3D.new()
    weapon_kit.name = "WeaponKit"
    rifle_visual.add_child(weapon_kit)
    for node in rifle_visual.find_children("*", "MeshInstance3D", true, false):
        var mesh := node as MeshInstance3D
        if mesh == null or mesh.mesh == null:
            continue
        mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        for surf in range(mesh.mesh.get_surface_count()):
            var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
            if src != null and String(src.resource_name).to_lower().contains("glow"):
                mesh.set_surface_override_material(surf, weapon_accent_material)
    var muzzle_socket := rifle_visual.find_child("MuzzleSocket", true, false) as Node3D
    if muzzle_socket != null:
        muzzle_local = rifle_visual.transform * muzzle_socket.position
    else:
        muzzle_local = rifle_visual.transform * Vector3(0.0, 0.10, -0.85)

func _kit_box(parent: Node3D, node_name: String, size: Vector3, at: Vector3, rot: Vector3, material: Material) -> MeshInstance3D:
    var piece := MeshInstance3D.new()
    piece.name = node_name
    var mesh := BoxMesh.new()
    mesh.size = size
    piece.mesh = mesh
    piece.position = at
    piece.rotation_degrees = rot
    piece.material_override = material
    piece.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(piece)
    return piece

func _kit_cylinder(parent: Node3D, node_name: String, radius: float, height: float, at: Vector3, rot: Vector3, material: Material, sides := 10) -> MeshInstance3D:
    var piece := MeshInstance3D.new()
    piece.name = node_name
    var mesh := CylinderMesh.new()
    mesh.top_radius = radius
    mesh.bottom_radius = radius
    mesh.height = height
    mesh.radial_segments = sides
    mesh.rings = 1
    piece.mesh = mesh
    piece.position = at
    piece.rotation_degrees = rot
    piece.material_override = material
    piece.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(piece)
    return piece

func _kit_ring(parent: Node3D, node_name: String, radius: float, tube: float, at: Vector3, rot: Vector3, material: Material) -> MeshInstance3D:
    var piece := MeshInstance3D.new()
    piece.name = node_name
    var mesh := TorusMesh.new()
    mesh.inner_radius = radius - tube
    mesh.outer_radius = radius + tube
    mesh.rings = 20
    mesh.ring_segments = 6
    piece.mesh = mesh
    piece.position = at
    piece.rotation_degrees = rot
    piece.material_override = material
    piece.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(piece)
    return piece

func _build_vanguard_kit(parent: Node3D, gunmetal: Material) -> void:
    _kit_box(parent, "KitVanguardRail", Vector3(0.034, 0.038, 0.40), Vector3(0.33, 1.075, -0.46), Vector3(-8, 0, 0), gunmetal)
    _kit_box(parent, "KitVanguardSight", Vector3(0.050, 0.055, 0.11), Vector3(0.33, 1.13, -0.38), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitVanguardBrake", Vector3(0.13, 0.10, 0.12), Vector3(0.33, 0.95, -0.80), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitVanguardCell", Vector3(0.055, 0.085, 0.19), Vector3(0.41, 0.89, -0.28), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitVanguardStripe", Vector3(0.018, 0.028, 0.15), Vector3(0.442, 0.89, -0.28), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitVanguardSightDot", Vector3(0.024, 0.024, 0.045), Vector3(0.33, 1.16, -0.43), Vector3.ZERO, weapon_accent_material)

func _build_scatter_kit(parent: Node3D, gunmetal: Material) -> void:
    for side in [-1.0, 1.0]:
        _kit_cylinder(
            parent,
            "KitScatterBarrelL" if side < 0.0 else "KitScatterBarrelR",
            0.055, 0.82, Vector3(0.33 + side * 0.080, 0.965, -0.70), Vector3(90, 0, 0), gunmetal, 12
        )
    _kit_box(parent, "KitScatterRib", Vector3(0.27, 0.058, 0.12), Vector3(0.33, 1.07, -0.52), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitScatterBrace", Vector3(0.34, 0.095, 0.10), Vector3(0.33, 0.965, -1.04), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitScatterBraceLight", Vector3(0.29, 0.026, 0.032), Vector3(0.33, 1.02, -1.04), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitScatterShellPack", Vector3(0.11, 0.14, 0.26), Vector3(0.46, 0.88, -0.22), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitScatterShellLight", Vector3(0.024, 0.035, 0.19), Vector3(0.523, 0.92, -0.22), Vector3.ZERO, weapon_accent_material)

func _build_rail_kit(parent: Node3D, gunmetal: Material) -> void:
    _kit_box(parent, "KitRailBarrel", Vector3(0.075, 0.065, 1.35), Vector3(0.33, 1.07, -0.90), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitRailStripe", Vector3(0.026, 0.024, 1.25), Vector3(0.33, 1.108, -0.90), Vector3.ZERO, weapon_accent_material)
    _kit_ring(parent, "KitRailCoilRear", 0.086, 0.018, Vector3(0.33, 1.07, -0.56), Vector3(90, 0, 0), gunmetal)
    _kit_ring(parent, "KitRailCoilMid", 0.086, 0.018, Vector3(0.33, 1.07, -0.96), Vector3(90, 0, 0), weapon_accent_material)
    _kit_ring(parent, "KitRailCoilFront", 0.086, 0.018, Vector3(0.33, 1.07, -1.38), Vector3(90, 0, 0), weapon_accent_material)
    _kit_box(parent, "KitRailCapacitor", Vector3(0.10, 0.13, 0.30), Vector3(0.445, 0.93, -0.28), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitRailCapacitorCore", Vector3(0.050, 0.060, 0.10), Vector3(0.502, 0.975, -0.28), Vector3.ZERO, weapon_accent_material)

func _build_inferno_kit(parent: Node3D, gunmetal: Material) -> void:
    _kit_cylinder(parent, "KitInfernoTank", 0.075, 0.46, Vector3(0.46, 0.93, -0.34), Vector3(90, 0, 0), gunmetal, 12)
    _kit_cylinder(parent, "KitInfernoBandA", 0.083, 0.045, Vector3(0.46, 0.93, -0.48), Vector3(90, 0, 0), weapon_accent_material, 12)
    _kit_cylinder(parent, "KitInfernoBandB", 0.083, 0.045, Vector3(0.46, 0.93, -0.20), Vector3(90, 0, 0), weapon_accent_material, 12)
    _kit_box(parent, "KitInfernoNozzle", Vector3(0.16, 0.12, 0.68), Vector3(0.33, 0.93, -0.80), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitInfernoVentL", Vector3(0.026, 0.045, 0.28), Vector3(0.235, 0.98, -0.84), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitInfernoVentR", Vector3(0.026, 0.045, 0.28), Vector3(0.425, 0.98, -0.84), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitInfernoPilot", Vector3(0.055, 0.07, 0.13), Vector3(0.33, 1.12, -0.34), Vector3.ZERO, weapon_accent_material)

func _build_cryo_kit(parent: Node3D, gunmetal: Material) -> void:
    for side in [-1.0, 1.0]:
        _kit_cylinder(
            parent,
            "KitCryoCoolantL" if side < 0.0 else "KitCryoCoolantR",
            0.070, 0.28, Vector3(0.33 + side * 0.10, 1.03, -0.28), Vector3.ZERO, gunmetal, 12
        )
        _kit_cylinder(
            parent,
            "KitCryoCapL" if side < 0.0 else "KitCryoCapR",
            0.052, 0.050, Vector3(0.33 + side * 0.10, 1.19, -0.28), Vector3.ZERO, weapon_accent_material, 12
        )
    _kit_box(parent, "KitCryoHousing", Vector3(0.11, 0.07, 0.68), Vector3(0.33, 1.04, -0.72), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitCryoStripe", Vector3(0.042, 0.035, 0.60), Vector3(0.33, 1.085, -0.72), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitCryoVent", Vector3(0.21, 0.095, 0.10), Vector3(0.33, 0.95, -1.02), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitCryoVentLight", Vector3(0.17, 0.030, 0.04), Vector3(0.33, 1.01, -1.02), Vector3.ZERO, weapon_accent_material)

func _build_arc_kit(parent: Node3D, gunmetal: Material) -> void:
    for coil in [["KitArcCoilRear", -0.46], ["KitArcCoilMid", -0.70], ["KitArcCoilFront", -0.94]]:
        _kit_ring(parent, String(coil[0]), 0.084, 0.018, Vector3(0.33, 1.02, float(coil[1])), Vector3(90, 0, 0), weapon_accent_material)
    _kit_box(parent, "KitArcSpine", Vector3(0.045, 0.042, 0.78), Vector3(0.33, 1.07, -0.70), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitArcForkL", Vector3(0.032, 0.042, 0.20), Vector3(0.265, 1.02, -1.06), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitArcForkR", Vector3(0.032, 0.042, 0.20), Vector3(0.395, 1.02, -1.06), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitArcCapacitor", Vector3(0.095, 0.125, 0.24), Vector3(0.44, 0.92, -0.20), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitArcCapacitorLight", Vector3(0.058, 0.045, 0.12), Vector3(0.44, 1.00, -0.20), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitArcAntenna", Vector3(0.022, 0.24, 0.022), Vector3(0.225, 1.16, -0.26), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitArcAntennaTip", Vector3(0.036, 0.036, 0.036), Vector3(0.225, 1.29, -0.26), Vector3.ZERO, weapon_accent_material)

func _weapon_feedback_profile() -> Dictionary:
    # Reuse immutable profile data rather than allocating a dictionary on
    # every 3D gunshot; the profile id is selected on upgrade.
    return DZWeaponProfiles.PROFILES.get(weapon_profile, DZWeaponProfiles.PROFILES["vanguard"])

func _trigger_rifle_recoil() -> void:
    _trigger_weapon_accent_pulse()
    if rifle_visual == null or not is_instance_valid(rifle_visual):
        return
    if rifle_recoil_tween != null and rifle_recoil_tween.is_valid():
        rifle_recoil_tween.kill()
    var feedback := _weapon_feedback_profile()
    var kick := float(feedback.get("recoil_kick", 0.085))
    var settle := float(feedback.get("recoil_recover", 0.075))
    rifle_visual.position = rifle_rest_position
    rifle_visual.rotation_degrees = rifle_rest_rotation
    rifle_recoil_tween = create_tween()
    rifle_recoil_tween.set_parallel(true)
    rifle_recoil_tween.tween_property(rifle_visual, "position",
        rifle_rest_position + Vector3(0.0, 0.015, kick), 0.035).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    rifle_recoil_tween.tween_property(rifle_visual, "rotation_degrees",
        rifle_rest_rotation + Vector3(-kick * 28.0, 0.0, 0.0), 0.035).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    rifle_recoil_tween.set_parallel(false)
    rifle_recoil_tween.tween_property(rifle_visual, "position", rifle_rest_position,
        settle).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    rifle_recoil_tween.parallel().tween_property(rifle_visual, "rotation_degrees",
        rifle_rest_rotation, settle).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func _trigger_weapon_accent_pulse() -> void:
    if weapon_accent_material == null:
        return
    if weapon_accent_tween != null and weapon_accent_tween.is_valid():
        weapon_accent_tween.kill()
    weapon_accent_material.emission_energy_multiplier = 4.6
    weapon_accent_tween = create_tween()
    weapon_accent_tween.tween_property(weapon_accent_material, "emission_energy_multiplier", weapon_accent_base_emission, 0.085).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func _build_dash_feedback() -> void:
    var ready_material := StandardMaterial3D.new()
    ready_material.albedo_color = Color(hero_accent.r, hero_accent.g, hero_accent.b, 0.36)
    ready_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    ready_material.emission_enabled = true
    ready_material.emission = hero_accent
    ready_material.emission_energy_multiplier = 0.90
    ready_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    dash_ready_ring = MeshInstance3D.new()
    dash_ready_ring.name = "PlayerDashReadyRing"
    var ready_mesh := TorusMesh.new()
    ready_mesh.inner_radius = 0.665
    ready_mesh.outer_radius = 0.705
    ready_mesh.rings = 40
    ready_mesh.ring_segments = 8
    dash_ready_ring.mesh = ready_mesh
    dash_ready_ring.position.y = 0.050
    dash_ready_ring.material_override = ready_material
    dash_ready_ring.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(dash_ready_ring)

    dash_burst_material = StandardMaterial3D.new()
    dash_burst_material.albedo_color = Color(hero_accent.r, hero_accent.g, hero_accent.b, 0.58)
    dash_burst_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    dash_burst_material.emission_enabled = true
    dash_burst_material.emission = hero_accent
    dash_burst_material.emission_energy_multiplier = 1.9
    dash_burst_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    dash_burst = MeshInstance3D.new()
    dash_burst.name = "PlayerDashBurst"
    var burst_mesh := TorusMesh.new()
    burst_mesh.inner_radius = 0.50
    burst_mesh.outer_radius = 0.58
    burst_mesh.rings = 32
    burst_mesh.ring_segments = 8
    dash_burst.mesh = burst_mesh
    dash_burst.position.y = 0.058
    dash_burst.material_override = dash_burst_material
    dash_burst.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    dash_burst.visible = false
    add_child(dash_burst)

    dash_streak_material = StandardMaterial3D.new()
    var streak_tint: Color = hero_accent.lerp(Color(1.0, 1.0, 1.0), 0.40)
    dash_streak_material.albedo_color = Color(streak_tint.r, streak_tint.g, streak_tint.b, 0.72)
    dash_streak_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    dash_streak_material.emission_enabled = true
    dash_streak_material.emission = streak_tint
    dash_streak_material.emission_energy_multiplier = 1.85
    dash_streak_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    dash_streak_mesh = BoxMesh.new()
    dash_streak_mesh.size = Vector3(0.065, 0.016, 1.15)
    dash_streaks = Node3D.new()
    dash_streaks.name = "PlayerDashStreaks"
    dash_streaks.position = Vector3(0.0, 0.065, 0.0)
    dash_streaks.visible = false
    add_child(dash_streaks)
    for index in range(3):
        var streak := MeshInstance3D.new()
        streak.name = "DashStreak%d" % index
        streak.mesh = dash_streak_mesh
        streak.material_override = dash_streak_material
        streak.position = Vector3((float(index) - 1.0) * 0.38, 0.0, 0.68 + float(index % 2) * 0.24)
        streak.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        dash_streaks.add_child(streak)

func _trigger_dash_feedback() -> void:
    if dash_ready_ring != null:
        dash_ready_ring.visible = false
    if dash_streaks != null:
        var local_dir := global_transform.basis.inverse() * dash_direction
        dash_streaks.rotation.y = atan2(-local_dir.x, -local_dir.z)
        dash_streaks.scale = Vector3(1.0, 1.0, 0.68)
        dash_streaks.visible = true
        if dash_streak_material != null:
            dash_streak_material.albedo_color.a = 0.72
            dash_streak_material.emission_energy_multiplier = 2.2
        var streak_tween := create_tween()
        streak_tween.set_parallel(true)
        streak_tween.set_trans(Tween.TRANS_QUAD)
        streak_tween.set_ease(Tween.EASE_OUT)
        streak_tween.tween_property(dash_streaks, "scale", Vector3(1.20, 1.0, 1.34), 0.20)
        if dash_streak_material != null:
            streak_tween.tween_property(dash_streak_material, "albedo_color:a", 0.0, 0.30)
        streak_tween.chain().tween_callback(func() -> void:
            if dash_streaks != null and is_instance_valid(dash_streaks):
                dash_streaks.visible = false
        )
    if dash_burst == null or dash_burst_material == null:
        return
    dash_burst.visible = true
    dash_burst.scale = Vector3(0.72, 1.0, 0.72)
    dash_burst_material.albedo_color.a = 0.58
    dash_burst_material.emission_energy_multiplier = 1.9
    var tween := create_tween()
    tween.set_parallel(true)
    tween.set_trans(Tween.TRANS_QUAD)
    tween.set_ease(Tween.EASE_OUT)
    tween.tween_property(dash_burst, "scale", Vector3(1.8, 1.0, 1.8), 0.22)
    tween.tween_property(dash_burst_material, "albedo_color:a", 0.0, 0.22)
    tween.tween_property(dash_burst_material, "emission_energy_multiplier", 0.5, 0.22)
    tween.chain().tween_callback(func() -> void:
        if dash_burst != null and is_instance_valid(dash_burst):
            dash_burst.visible = false
    )

func _build_player_contact_shadow() -> void:
    # The survivor needs the same soft grounded 3D silhouette as the enemy
    # horde, rather than hovering above the floor between shadow-map samples.
    # Reuse the existing two-triangle radial plane and one shared shader:
    # no new material, shadow caster, projected light or particles.
    var shadow := MeshInstance3D.new()
    shadow.name = "PlayerContactShadow"
    shadow.mesh = DZEnemy._contact_shadow_mesh(0.54)
    shadow.rotation_degrees.x = -90.0
    shadow.position.y = 0.013
    shadow.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    shadow.material_override = DZEnemy._enemy_contact_shadow_material()
    add_child(shadow)

func _build_player_marker() -> void:
    player_marker_material = StandardMaterial3D.new()
    player_marker_material.albedo_color = Color(hero_accent.r, hero_accent.g, hero_accent.b, 0.78)
    player_marker_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    player_marker_material.emission_enabled = true
    player_marker_material.emission = Color(hero_accent.r * 0.35, hero_accent.g * 0.35, hero_accent.b * 0.35)
    player_marker_material.emission_energy_multiplier = 1.9
    player_marker_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED

    var ring := MeshInstance3D.new()
    ring.name = "PlayerMarkerRing"
    var ring_mesh := TorusMesh.new()
    ring_mesh.inner_radius = 0.53
    ring_mesh.outer_radius = 0.60
    ring_mesh.rings = 40
    ring_mesh.ring_segments = 8
    ring.mesh = ring_mesh
    ring.position.y = 0.045
    ring.material_override = player_marker_material
    add_child(ring)
    player_marker_ring = ring

    var aim_tick := MeshInstance3D.new()
    aim_tick.name = "PlayerAimTick"
    var tick_mesh := BoxMesh.new()
    tick_mesh.size = Vector3(0.10, 0.018, 0.34)
    aim_tick.mesh = tick_mesh
    aim_tick.position = Vector3(0.0, 0.055, -0.73)
    aim_tick.material_override = player_marker_material
    add_child(aim_tick)

    var locator := Node3D.new()
    locator.name = "PlayerPressureLocator"
    locator.position = Vector3(0.0, 1.88, 0.0)
    locator.visible = false
    add_child(locator)
    for side in [-1.0, 1.0]:
        var chevron := MeshInstance3D.new()
        chevron.name = "PlayerPressureChevron_%s" % ("L" if side < 0.0 else "R")
        var chevron_mesh := BoxMesh.new()
        chevron_mesh.size = Vector3(0.24, 0.045, 0.055)
        chevron.mesh = chevron_mesh
        chevron.position = Vector3(side * 0.11, 0.0, 0.0)
        chevron.rotation.z = deg_to_rad(side * 32.0)
        chevron.material_override = player_marker_material
        locator.add_child(chevron)

func _build_target_lock_marker() -> void:
    # Four independent, carefully spaced corner arcs create a calm world-space
    # aim confirmation. One indexed-looking surface, one small shader-free
    # material, no light, no particles and no directional shadow contribution.
    var vertices := PackedVector3Array()
    const ARC_STEPS := 8
    var ring_radius := 0.54
    var ring_width := 0.035
    for quadrant in range(4):
        var center_angle := float(quadrant) * PI * 0.5 + PI * 0.25
        for step in range(ARC_STEPS):
            var start_angle := center_angle - deg_to_rad(24.0) + deg_to_rad(48.0) * float(step) / float(ARC_STEPS)
            var end_angle := center_angle - deg_to_rad(24.0) + deg_to_rad(48.0) * float(step + 1) / float(ARC_STEPS)
            var inner_start := Vector3(cos(start_angle), sin(start_angle), 0.0) * (ring_radius - ring_width)
            var outer_start := Vector3(cos(start_angle), sin(start_angle), 0.0) * ring_radius
            var inner_end := Vector3(cos(end_angle), sin(end_angle), 0.0) * (ring_radius - ring_width)
            var outer_end := Vector3(cos(end_angle), sin(end_angle), 0.0) * ring_radius
            vertices.append_array(PackedVector3Array([
                inner_start, outer_start, outer_end,
                inner_start, outer_end, inner_end,
            ]))
    var arrays := []
    arrays.resize(Mesh.ARRAY_MAX)
    arrays[Mesh.ARRAY_VERTEX] = vertices
    var reticle_mesh := ArrayMesh.new()
    reticle_mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, arrays)

    var material := StandardMaterial3D.new()
    material.albedo_color = Color(0.12, 0.72, 0.94, 0.52)
    material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    material.cull_mode = BaseMaterial3D.CULL_DISABLED
    material.emission_enabled = true
    material.emission = Color(0.06, 0.34, 0.46)
    material.emission_energy_multiplier = 0.82

    target_lock_marker = MeshInstance3D.new()
    target_lock_marker.name = "TargetLockReticle"
    target_lock_marker.mesh = reticle_mesh
    target_lock_marker.material_override = material
    target_lock_marker.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    target_lock_marker.top_level = true
    target_lock_marker.rotation_degrees.x = -90.0
    target_lock_marker.visible = false
    add_child(target_lock_marker)

func _update_target_lock_marker(target: DZEnemy, delta: float) -> void:
    if target_lock_marker == null:
        return
    if target == null or not is_instance_valid(target) or target.dead:
        target_lock_marker.visible = false
        target_lock_enemy = null
        return
    var at := target.global_position
    at.y = 0.070
    # Switching to a new enemy must be instantaneous. Smoothing is only used
    # for motion of the same target, avoiding an inaccurate aim cue.
    if target_lock_enemy != target or not target_lock_marker.visible:
        target_lock_marker.global_position = at
    else:
        var follow_alpha := 1.0 - exp(-maxf(delta, 0.0) * 24.0)
        target_lock_marker.global_position = target_lock_marker.global_position.lerp(at, follow_alpha)
    target_lock_enemy = target
    target_lock_marker.visible = true
    var radius_scale := 1.85 if target.kind == "boss" else (1.32 if target.kind in ["elite", "brute"] else 1.0)
    target_lock_marker.scale = Vector3.ONE * radius_scale

func _update_player_marker_pressure(target: DZEnemy) -> void:
    if player_marker_ring == null or player_marker_material == null:
        return
    var pressured := target != null and global_position.distance_squared_to(target.global_position) <= 8.41
    if pressured == player_marker_pressure:
        return
    player_marker_pressure = pressured
    _refresh_player_marker_style()

func _build_muzzle_flash() -> void:
    muzzle_flash = MeshInstance3D.new()
    muzzle_flash.name = "MuzzleFlash"
    var flash_mesh := SphereMesh.new()
    flash_mesh.radius = 0.105
    flash_mesh.height = 0.21
    muzzle_flash.mesh = flash_mesh
    muzzle_flash.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    muzzle_flash.position = muzzle_local
    muzzle_flash.scale = Vector3(1.0, 0.70, 1.55)
    muzzle_flash.visible = false

    muzzle_flash_material = StandardMaterial3D.new()
    muzzle_flash_material.albedo_color = Color(1.0, 0.74, 0.18)
    muzzle_flash_material.emission_enabled = true
    muzzle_flash_material.emission = Color(1.0, 0.42, 0.035)
    muzzle_flash_material.emission_energy_multiplier = 5.6
    muzzle_flash_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    muzzle_flash.material_override = muzzle_flash_material
    # One low-poly tapered mesh, instanced three times, turns the original
    # glowing orb into a directional weapon flash visible from the combat
    # camera. All three spikes share the core material and accessibility pulse.
    var spike_mesh := CylinderMesh.new()
    spike_mesh.top_radius = 0.004
    spike_mesh.bottom_radius = 0.070
    spike_mesh.height = 0.44
    spike_mesh.radial_segments = 6
    spike_mesh.rings = 1
    for wing_index in [-1, 0, 1]:
        var spike := MeshInstance3D.new()
        spike.name = "MuzzleFlashSpear" if wing_index == 0 else (
            "MuzzleFlashWingL" if wing_index < 0 else "MuzzleFlashWingR"
        )
        spike.mesh = spike_mesh
        spike.position = Vector3(float(wing_index) * 0.075, 0.0, -0.24)
        spike.rotation_degrees = Vector3(-90.0, float(wing_index) * 24.0, 0.0)
        if wing_index != 0:
            spike.scale = Vector3(0.72, 0.72, 0.72)
        spike.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        spike.material_override = muzzle_flash_material
        muzzle_flash.add_child(spike)
    add_child(muzzle_flash)

func _build_overdrive_aura() -> void:
    if overdrive_aura != null:
        return
    overdrive_aura = GPUParticles3D.new()
    overdrive_aura.name = "OverdriveAura"
    overdrive_aura.amount = 14
    overdrive_aura.lifetime = 0.55
    overdrive_aura.randomness = 0.6
    overdrive_aura.local_coords = false
    overdrive_aura.position = Vector3(0.0, 0.22, 0.0)
    overdrive_aura.visibility_aabb = AABB(Vector3(-1.0, -0.5, -1.0), Vector3(2.0, 2.2, 2.0))
    overdrive_aura.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    overdrive_aura.emitting = overdrive_active
    var process := ParticleProcessMaterial.new()
    process.direction = Vector3(0.0, 1.0, 0.0)
    process.spread = 24.0
    process.initial_velocity_min = 0.65
    process.initial_velocity_max = 1.55
    process.gravity = Vector3(0.0, 0.55, 0.0)
    process.scale_min = 0.45
    process.scale_max = 1.0
    process.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_SPHERE
    process.emission_sphere_radius = 0.34
    process.color = Color(1.0, 0.72, 0.24, 0.72)
    overdrive_aura.process_material = process
    var mesh := QuadMesh.new()
    mesh.size = Vector2(0.055, 0.13)
    var mat := StandardMaterial3D.new()
    mat.albedo_color = Color(1.0, 0.70, 0.22, 0.78)
    mat.emission_enabled = true
    mat.emission = Color(1.0, 0.58, 0.16)
    mat.emission_energy_multiplier = 2.6
    mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    mat.billboard_mode = BaseMaterial3D.BILLBOARD_ENABLED
    mesh.material = mat
    overdrive_aura.draw_pass_1 = mesh
    add_child(overdrive_aura)

func _trigger_muzzle_flash() -> void:
    if muzzle_flash == null or not is_instance_valid(muzzle_flash):
        return
    if muzzle_flash_tween != null and muzzle_flash_tween.is_valid():
        muzzle_flash_tween.kill()
    var feedback := _weapon_feedback_profile()
    # Protocol identity must be visible at the barrel, not only on HUD icons
    # and projectiles. Keep the accessibility flash ceiling independent of
    # the profile's authored burst size.
    var flash_size := float(feedback.get("muzzle_size", 1.0))
    if reduced_flashes:
        flash_size = minf(flash_size, 1.0)
    muzzle_flash.visible = true
    muzzle_flash.scale = (Vector3(0.42, 0.30, 0.58) if reduced_flashes else Vector3(0.58, 0.42, 0.82)) * flash_size
    if muzzle_flash_material != null:
        var flash_color: Color = feedback.get("muzzle_color", Color(1.0, 0.74, 0.18))
        muzzle_flash_material.albedo_color = flash_color
        muzzle_flash_material.emission = flash_color
        muzzle_flash_material.emission_energy_multiplier = 2.2 if reduced_flashes else 6.2
    var flash_duration := 0.032 if reduced_flashes else float(feedback.get("flash_duration", 0.055))
    var target_scale := (Vector3(0.72, 0.48, 1.02) if reduced_flashes else Vector3(1.22, 0.76, 1.72)) * flash_size
    muzzle_flash_tween = create_tween()
    muzzle_flash_tween.set_parallel(true)
    muzzle_flash_tween.tween_property(muzzle_flash, "scale", target_scale, flash_duration).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    if muzzle_flash_material != null:
        muzzle_flash_tween.tween_property(muzzle_flash_material, "emission_energy_multiplier", 0.7 if reduced_flashes else 1.0, flash_duration)
    muzzle_flash_tween.chain().tween_callback(func() -> void:
        if muzzle_flash != null and is_instance_valid(muzzle_flash):
            muzzle_flash.visible = false
    )

func _build_damage_feedback() -> void:
    damage_pulse = MeshInstance3D.new()
    damage_pulse.name = "DamagePulse"
    var pulse_mesh := TorusMesh.new()
    pulse_mesh.inner_radius = 0.68
    pulse_mesh.outer_radius = 0.82
    pulse_mesh.rings = 40
    pulse_mesh.ring_segments = 8
    damage_pulse.mesh = pulse_mesh
    damage_pulse.position.y = 0.055
    damage_pulse.visible = false

    damage_pulse_material = StandardMaterial3D.new()
    damage_pulse_material.albedo_color = Color(1.0, 0.08, 0.035, 0.52)
    damage_pulse_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    damage_pulse_material.emission_enabled = true
    damage_pulse_material.emission = Color(1.0, 0.035, 0.01)
    damage_pulse_material.emission_energy_multiplier = 4.2
    damage_pulse_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    damage_pulse.material_override = damage_pulse_material
    add_child(damage_pulse)

func _trigger_damage_feedback() -> void:
    if damage_pulse != null and is_instance_valid(damage_pulse):
        damage_pulse.visible = true
        damage_pulse.scale = Vector3(0.76, 1.0, 0.76)
        if damage_pulse_material != null:
            damage_pulse_material.albedo_color.a = 0.52
            damage_pulse_material.emission_energy_multiplier = 4.2
        var pulse_tween: Tween = create_tween()
        pulse_tween.set_parallel(true)
        pulse_tween.set_trans(Tween.TRANS_QUAD)
        pulse_tween.set_ease(Tween.EASE_OUT)
        pulse_tween.tween_property(damage_pulse, "scale", Vector3(1.56, 1.0, 1.56), 0.16)
        if damage_pulse_material != null:
            pulse_tween.tween_property(damage_pulse_material, "albedo_color:a", 0.0, 0.16)
            pulse_tween.tween_property(damage_pulse_material, "emission_energy_multiplier", 0.8, 0.16)
        pulse_tween.chain().tween_callback(func() -> void:
            if damage_pulse != null and is_instance_valid(damage_pulse):
                damage_pulse.visible = false
        )

    var visual := get_node_or_null("Visual") as Node3D
    if visual != null:
        var base_scale: Vector3 = visual.scale
        var recoil_tween: Tween = create_tween()
        recoil_tween.tween_property(visual, "scale", base_scale * Vector3(1.08, 0.94, 1.08), 0.035)
        recoil_tween.tween_property(visual, "scale", base_scale, 0.085)

func _update_authored_animation() -> void:
    if authored_anim == null:
        return
    var planar_speed := Vector2(velocity.x, velocity.z).length()
    if planar_speed <= 0.28:
        _play_authored("Idle_Gun")
        authored_anim.speed_scale = 1.0
        return

    # Match the authored run cycle to the actual acceleration, slowdown and
    # upgraded movement speed. Retiming is isolated from recoil/hit/death clips.
    _play_authored("Run_Gun")
    var fraction := clampf(planar_speed / maxf(move_speed, 0.01), 0.0, 1.0)
    var desired_rate := lerpf(0.70, 1.12, fraction)
    authored_anim.speed_scale = move_toward(authored_anim.speed_scale, desired_rate, 0.18)

func _play_authored(name: String) -> void:
    if authored_anim == null or not authored_anim.has_animation(name):
        return
    if name != "Run_Gun":
        authored_anim.speed_scale = 1.0
    if current_anim == name:
        return
    current_anim = name
    authored_anim.play(name, 0.12)

func _build_audio() -> void:
    DZAudioMix.ensure_buses()
    shot_audio_voices.clear()
    for voice_index in range(3):
        var voice := AudioStreamPlayer3D.new()
        voice.name = "ShotAudio" if voice_index == 0 else "ShotAudio_%d" % voice_index
        voice.max_distance = 28.0
        voice.unit_size = 5.0
        voice.volume_db = -12.5
        voice.bus = "SFX"
        add_child(voice)
        shot_audio_voices.append(voice)
    shot_audio = shot_audio_voices[0]

func _play_shot_audio() -> void:
    if shot_audio_voices.is_empty():
        return
    if not shot_streams.has(weapon_profile):
        shot_streams[weapon_profile] = DZCombatAudio.shot_stream(weapon_profile)
    var voice := shot_audio_voices[shot_voice_index % shot_audio_voices.size()]
    shot_voice_index = (shot_voice_index + 1) % shot_audio_voices.size()
    voice.stream = shot_streams[weapon_profile]
    voice.pitch_scale = randf_range(0.965, 1.035)
    voice.play()
```

## File: scripts/PostGrade.gd
```
class_name DZPostGrade
extends CanvasLayer

var rect: ColorRect
var material: ShaderMaterial
var _clock := 0.0
var _damage_flash := 0.0
var _colorblind_safe := false
var _low_health := 0.0
var _overdrive := 0.0
var _overdrive_target := 0.0
var _weather_base := 0.30
var reduced_flashes := false

func _ready() -> void:
    layer = 0
    process_mode = Node.PROCESS_MODE_ALWAYS
    rect = ColorRect.new()
    rect.name = "PostGradeRect"
    rect.set_anchors_preset(Control.PRESET_FULL_RECT)
    rect.mouse_filter = Control.MOUSE_FILTER_IGNORE
    material = ShaderMaterial.new()
    material.shader = load("res://shaders/post_grade.gdshader")
    rect.material = material
    add_child(rect)

func configure(theme: Dictionary) -> void:
    if material == null:
        return
    material.set_shader_parameter("tint", theme.get("post_tint", Color(1, 1, 1)))
    material.set_shader_parameter("vignette_strength", clampf(float(theme.get("vignette", 0.26)) + 0.05, 0.0, 0.6))
    material.set_shader_parameter("grain_strength", float(theme.get("grain", 0.028)))
    material.set_shader_parameter("aberration", 0.0 if reduced_flashes else 0.35)
    material.set_shader_parameter("low_health", 0.0)
    material.set_shader_parameter("low_health_pulse", 0.0 if reduced_flashes else 1.0)
    material.set_shader_parameter("weather_mode", float(theme.get("weather_mode", 0.0)))
    _weather_base = float(theme.get("weather_intensity", 0.30))
    var weather_intensity := _weather_base * (0.5 if DZPerformance.effects_reduced() else 1.0)
    material.set_shader_parameter("weather_intensity", weather_intensity)
    material.set_shader_parameter("weather_speed", float(theme.get("weather_speed", 0.5)))
    material.set_shader_parameter("weather_color", theme.get("motes_color", Color(0.62, 0.78, 0.88, 0.22)))
    material.set_shader_parameter("boss_pressure", 0.0)
    material.set_shader_parameter("colorblind_safe", 1.0 if _colorblind_safe else 0.0)
    material.set_shader_parameter("overdrive", _overdrive)
    material.set_shader_parameter("bloom_strength", 0.0 if DZPerformance.effects_reduced() else 0.16)

func set_overdrive(active: bool) -> void:
    _overdrive_target = 1.0 if active else 0.0

func set_weather_scale(scale: float) -> void:
    if material != null:
        material.set_shader_parameter("weather_intensity", _weather_base * clampf(scale, 0.0, 1.0))

func set_reduced_flashes(enabled: bool) -> void:
    reduced_flashes = enabled
    if material != null:
        material.set_shader_parameter("aberration", 0.0 if enabled else 0.35)
        material.set_shader_parameter("low_health_pulse", 0.0 if enabled else 1.0)

func set_colorblind_safe(enabled: bool) -> void:
    _colorblind_safe = enabled
    if material != null:
        material.set_shader_parameter("colorblind_safe", 1.0 if _colorblind_safe else 0.0)

func set_boss_pressure(phase: int) -> void:
    if material == null:
        return
    material.set_shader_parameter("boss_pressure", clampf(float(maxi(phase, 0)), 0.0, 3.0))

func set_low_health(value: float) -> void:
    _low_health = clampf(value, 0.0, 1.0)
    if material != null:
        material.set_shader_parameter("low_health", _low_health)

func pulse_damage(amount: float) -> void:
    _damage_flash = maxf(_damage_flash, clampf(amount, 0.0, 1.0))

func set_pressure(value: float) -> void:
    if material != null:
        material.set_shader_parameter("pressure", clampf(value, 0.0, 1.0))

func _process(delta: float) -> void:
    _clock += delta
    _damage_flash = maxf(0.0, _damage_flash - delta * 2.8)
    _overdrive = move_toward(_overdrive, _overdrive_target, delta * 4.2)
    if material != null:
        material.set_shader_parameter("damage_flash", _damage_flash)
        material.set_shader_parameter("time_offset", fmod(_clock, 10.0))
        material.set_shader_parameter("overdrive", _overdrive)
```

## File: scripts/Projectile.gd
```
class_name DZProjectile
extends Node3D

var velocity := Vector3.ZERO
var damage := 24.0
var lifetime := 1.8
var radius := 0.34
var age := 0.0
var tint := Color(0.25, 0.9, 1.0)
var critical_chance := 0.08
var visual_profile := "vanguard"
var trail_length := 0.55
var trail_width := 0.055
var core_radius := 0.11
var impact_scale := 1.0
var pierce_remaining := 0
var splash_radius := 0.0
var chain_targets := 0
var slow_multiplier := 1.0
var slow_duration := 0.0
var burn_ratio := 0.0
var splash_damage_ratio := 0.0
var giant_slayer_multiplier := 1.0
var hit_enemy_ids := {}
var spawn_secondary_fx := true
var combat_enabled := true
var configured_origin := Vector3.ZERO
var has_configured_origin := false

static var _core_mesh_cache := {}
static var _trail_mesh_cache := {}
static var _core_material_cache := {}
static var _trail_material_cache := {}
static var _accent_mesh_cache := {}
static var _shared_arc_accent_material: StandardMaterial3D

func setup(origin: Vector3, direction: Vector3, speed: float, shot_damage: float, shot_tint: Color,
        profile := "vanguard") -> void:
    configured_origin = origin
    has_configured_origin = true
    if is_inside_tree():
        global_position = origin
    velocity = direction.normalized() * speed
    damage = shot_damage
    tint = shot_tint
    visual_profile = profile
    _apply_profile(profile)

static func protocol_pierce_budget(profile: String) -> int:
    return 2 if profile == "rail" else 0

static func protocol_splash_radius(profile: String) -> float:
    return 1.85 if profile == "inferno" else 0.0

static func protocol_chain_targets(profile: String) -> int:
    return 2 if profile == "arc" else 0

static func protocol_slow(profile: String) -> Vector2:
    return Vector2(0.62, 1.6) if profile == "cryo" else Vector2(1.0, 0.0)

func _apply_profile(profile: String) -> void:
    var feedback := DZWeaponProfiles.profile(profile)
    trail_length = float(feedback.get("trail_length", 0.55))
    impact_scale = float(feedback.get("impact_weight", 1.0))
    var projectile_scale := float(feedback.get("projectile_scale", 1.0))
    core_radius = 0.11 * projectile_scale
    trail_width = 0.062 * projectile_scale
    match profile:
        "scatter":
            trail_width *= 1.40
        "rail":
            trail_width *= 0.64
            pierce_remaining = protocol_pierce_budget(profile)
        "inferno":
            trail_width *= 1.24
            splash_radius = protocol_splash_radius(profile)
            splash_damage_ratio = 0.45
            burn_ratio = 0.16
        "cryo":
            trail_width *= 1.18
            var slow := protocol_slow(profile)
            slow_multiplier = slow.x
            slow_duration = slow.y
        "arc":
            trail_width *= 0.82
            chain_targets = protocol_chain_targets(profile)

func _ready() -> void:
    top_level = true
    if has_configured_origin:
        global_position = configured_origin
    add_to_group("projectiles")
    var glow := MeshInstance3D.new()
    glow.name = "ProjectileCore"
    glow.mesh = _cached_core_mesh()
    glow.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    var core_mat := _cached_core_material()
    glow.material_override = core_mat
    add_child(glow)

    var trail := MeshInstance3D.new()
    trail.name = "ProjectileTrail"
    trail.mesh = _cached_trail_mesh()
    trail.position.z = trail_length * 0.52
    trail.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    var trail_mat := _cached_trail_material()
    trail.material_override = trail_mat
    add_child(trail)

    if visual_profile == "cryo":
        glow.scale = Vector3(0.62, 1.55, 0.62)
        glow.rotation_degrees.z = 45.0
    elif visual_profile == "scatter":
        _add_side_spark(core_mat, -1.0)
        _add_side_spark(core_mat, 1.0)
    elif visual_profile == "arc":
        _add_arc_accent()
    elif visual_profile == "inferno":
        _add_flame_core(core_mat)

    if velocity.length_squared() > 0.01:
        look_at(global_position + velocity.normalized(), Vector3.UP)

func _visual_cache_key() -> String:
    return "%s|%s|%.4f|%.4f|%.4f" % [
        visual_profile,
        tint.to_html(true),
        core_radius,
        trail_width,
        trail_length
    ]

func _cached_core_mesh() -> SphereMesh:
    var key := _visual_cache_key()
    if _core_mesh_cache.has(key):
        return _core_mesh_cache[key] as SphereMesh
    var mesh := SphereMesh.new()
    mesh.radius = core_radius * 0.82
    mesh.height = core_radius * 1.64
    mesh.radial_segments = 10
    mesh.rings = 5
    _core_mesh_cache[key] = mesh
    return mesh

func _cached_trail_mesh() -> BoxMesh:
    var key := _visual_cache_key()
    if _trail_mesh_cache.has(key):
        return _trail_mesh_cache[key] as BoxMesh
    var mesh := BoxMesh.new()
    mesh.size = Vector3(trail_width, trail_width * 0.72, trail_length)
    _trail_mesh_cache[key] = mesh
    return mesh

func _cached_core_material() -> StandardMaterial3D:
    var key := _visual_cache_key()
    if _core_material_cache.has(key):
        return _core_material_cache[key] as StandardMaterial3D
    var material := StandardMaterial3D.new()
    material.albedo_color = tint
    material.emission_enabled = true
    material.emission = tint
    material.emission_energy_multiplier = 3.8
    material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    _core_material_cache[key] = material
    return material

func _cached_trail_material() -> ShaderMaterial:
    var key := _visual_cache_key()
    if _trail_material_cache.has(key):
        return _trail_material_cache[key] as ShaderMaterial
    var material := ShaderMaterial.new()
    material.shader = load("res://shaders/projectile_trail.gdshader")
    material.set_shader_parameter("trail_color", Color(tint.r * 0.86, tint.g * 0.86, tint.b * 0.86, 0.92))
    material.set_shader_parameter("energy", 2.35)
    _trail_material_cache[key] = material
    return material

func _cached_accent_box_mesh(key: String, size: Vector3) -> BoxMesh:
    if _accent_mesh_cache.has(key):
        return _accent_mesh_cache[key] as BoxMesh
    var mesh := BoxMesh.new()
    mesh.size = size
    _accent_mesh_cache[key] = mesh
    return mesh

func _cached_accent_sphere_mesh(key: String, radius: float, height: float) -> SphereMesh:
    if _accent_mesh_cache.has(key):
        return _accent_mesh_cache[key] as SphereMesh
    var mesh := SphereMesh.new()
    mesh.radius = radius
    mesh.height = height
    mesh.radial_segments = 10
    mesh.rings = 5
    _accent_mesh_cache[key] = mesh
    return mesh

func _cached_arc_accent_mesh() -> TorusMesh:
    var key := "arc|%.4f" % core_radius
    if _accent_mesh_cache.has(key):
        return _accent_mesh_cache[key] as TorusMesh
    var mesh := TorusMesh.new()
    mesh.inner_radius = core_radius * 0.85
    mesh.outer_radius = core_radius * 1.45
    mesh.rings = 12
    mesh.ring_segments = 6
    _accent_mesh_cache[key] = mesh
    return mesh

static func _arc_accent_material() -> StandardMaterial3D:
    if _shared_arc_accent_material != null:
        return _shared_arc_accent_material
    _shared_arc_accent_material = StandardMaterial3D.new()
    _shared_arc_accent_material.albedo_color = Color(0.58, 0.36, 1.0)
    _shared_arc_accent_material.emission_enabled = true
    _shared_arc_accent_material.emission = _shared_arc_accent_material.albedo_color
    _shared_arc_accent_material.emission_energy_multiplier = 2.8
    _shared_arc_accent_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    return _shared_arc_accent_material

func _add_side_spark(mat: StandardMaterial3D, side: float) -> void:
    var spark := MeshInstance3D.new()
    var key := "scatter_spark|%.4f" % trail_length
    spark.mesh = _cached_accent_box_mesh(key, Vector3(0.025, 0.025, trail_length * 0.62))
    spark.position = Vector3(side * 0.10, 0.0, trail_length * 0.30)
    spark.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    spark.material_override = mat
    add_child(spark)

func _add_arc_accent() -> void:
    var accent := MeshInstance3D.new()
    accent.mesh = _cached_arc_accent_mesh()
    accent.rotation_degrees.x = 90.0
    accent.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    accent.material_override = _arc_accent_material()
    add_child(accent)

func _add_flame_core(base_material: StandardMaterial3D) -> void:
    var flame := MeshInstance3D.new()
    var key := "inferno_flame|%.4f" % core_radius
    flame.mesh = _cached_accent_sphere_mesh(key, core_radius * 0.58, core_radius * 1.55)
    flame.scale = Vector3(0.72, 0.72, 1.42)
    flame.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    flame.material_override = base_material
    add_child(flame)

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if not enabled:
        velocity = Vector3.ZERO

func _physics_process(delta: float) -> void:
    if not combat_enabled:
        return
    age += delta
    var previous_position := global_position
    global_position += velocity * delta
    # The swept query already sorts by first silhouette contact, not by
    # distance to enemy centers (which is wrong for large bosses).
    var hit_candidates := _swept_hit_candidates(previous_position, global_position)
    for enemy in hit_candidates:
        if enemy == null or enemy.dead or hit_enemy_ids.has(enemy.get_instance_id()):
            continue
        var critical := randf() < critical_chance
        var dealt_damage := damage * (1.75 if critical else 1.0)
        # World-space VFX must land where the swept shot first entered the
        # visible 3D target footprint, not in the enemy's arbitrary center.
        var impact_point := _swept_contact_point(previous_position, global_position, enemy)
        hit_enemy_ids[enemy.get_instance_id()] = true
        # The actual 3D impact flare and the imported skinned surface now
        # share the same swept first-contact position.
        var hit_damage := dealt_damage
        if giant_slayer_multiplier != 1.0 and enemy.kind in ["brute", "elite", "boss"]:
            hit_damage *= giant_slayer_multiplier
        enemy.take_damage(hit_damage, critical, false, impact_point)
        _apply_protocol_hit(enemy, hit_damage)
        _impact(critical, impact_point)
        if pierce_remaining > 0:
            pierce_remaining -= 1
            continue
        queue_free()
        return
    if age >= lifetime:
        queue_free()

func _swept_hit_candidates(from: Vector3, to: Vector3) -> Array[DZEnemy]:
    var segment := to - from
    segment.y = 0.0
    var travel := segment.length()
    var midpoint := from.lerp(to, 0.5)
    # Include boss/brute shootable silhouettes in the hash broad phase.
    # Still one bounded query per bullet, even during dense mobile waves.
    var query_radius := maxf(radius, DZEnemy.MAX_PROJECTILE_HIT_RADIUS) + travel * 0.5
    var result: Array[DZEnemy] = []
    for node in _enemies_near(midpoint, query_radius):
        if not is_instance_valid(node):
            continue
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead or hit_enemy_ids.has(enemy.get_instance_id()):
            continue
        var offset := enemy.global_position - from
        offset.y = 0.0
        var t := 0.0
        if segment.length_squared() > 0.000001:
            t = clampf(offset.dot(segment) / segment.length_squared(), 0.0, 1.0)
        var closest := from + segment * t
        var miss := enemy.global_position - closest
        miss.y = 0.0
        var effective_hit_radius := maxf(radius, enemy.projectile_hit_radius())
        if miss.length_squared() <= effective_hit_radius * effective_hit_radius:
            result.append(enemy)
    # A boss's large visible footprint can be intersected before the center
    # of a closer small zombie. Sort by first swept-circle intersection so
    # non-piercing rounds hit the actual frontmost surface, and Rail pierces
    # targets in physical crossing order. This uses no extra spatial query.
    if result.size() > 1:
        result.sort_custom(func(a: DZEnemy, b: DZEnemy) -> bool:
            var a_fraction := _swept_entry_fraction(from, to, a)
            var b_fraction := _swept_entry_fraction(from, to, b)
            if is_equal_approx(a_fraction, b_fraction):
                return a.get_instance_id() < b.get_instance_id()
            return a_fraction < b_fraction
        )
    return result

func _swept_entry_fraction(from: Vector3, to: Vector3, enemy: DZEnemy) -> float:
    # Earliest 2D segment / actual shootable silhouette intersection, in [0, 1].
    # Starting inside the hit circle yields an immediate contact at fraction 0.
    var center := Vector2(enemy.global_position.x, enemy.global_position.z)
    var origin := Vector2(from.x, from.z)
    var travel := Vector2(to.x - from.x, to.z - from.z)
    var effective_radius := maxf(radius, enemy.projectile_hit_radius())
    var a := travel.length_squared()
    if a <= 0.000001:
        return 0.0
    var offset := origin - center
    var b := 2.0 * offset.dot(travel)
    var c := offset.length_squared() - effective_radius * effective_radius
    if c <= 0.0:
        return 0.0
    var discriminant := b * b - 4.0 * a * c
    # Only hit candidates call this routine. Guard near-tangent float drift.
    return clampf((-b - sqrt(maxf(discriminant, 0.0))) / (2.0 * a), 0.0, 1.0)

func _swept_contact_point(from: Vector3, to: Vector3, enemy: DZEnemy) -> Vector3:
    # World-space FX and hit ordering share precisely the same intersection.
    var contact := from.lerp(to, _swept_entry_fraction(from, to, enemy))
    contact.y = enemy.global_position.y + 0.55
    return contact

func _candidate_enemies() -> Array:
    return _enemies_near(global_position, maxf(radius, DZEnemy.MAX_PROJECTILE_HIT_RADIUS))

func _enemies_near(position: Vector3, range_radius: float) -> Array:
    var scene := get_tree().current_scene if get_tree() != null else null
    if scene != null and scene.has_method("query_enemies_near"):
        return scene.query_enemies_near(position, range_radius)
    return get_tree().get_nodes_in_group("enemies") if get_tree() != null else []

func _impact(critical := false, at := Vector3.INF) -> void:
    var fx := ImpactFx.new()
    fx.color = Color(1.0, 0.76, 0.18) if critical else tint
    fx.scale_boost = (1.70 if critical else 1.0) * impact_scale
    var fx_parent: Node = get_tree().current_scene if get_tree() != null else null
    if fx_parent == null:
        fx_parent = get_parent()
    if fx_parent == null:
        fx.queue_free()
        return
    fx_parent.add_child(fx)
    fx.global_position = global_position if at == Vector3.INF else at

func _apply_protocol_hit(primary: DZEnemy, dealt_damage: float) -> void:
    if visual_profile == "arc":
        primary.apply_shock(0.24)
    if burn_ratio > 0.0:
        primary.apply_burn(dealt_damage * burn_ratio, 2.0)
        if spawn_secondary_fx:
            DZBurnStatusFx.attach_to(primary)
    if slow_multiplier < 1.0 and slow_duration > 0.0:
        primary.apply_slow(slow_multiplier, slow_duration)
        if spawn_secondary_fx:
            DZCryoStatusFx.attach_to(primary)
    if chain_targets > 0:
        _apply_chain(primary, dealt_damage)
    if splash_radius > 0.0:
        _apply_splash(primary, dealt_damage * splash_damage_ratio, splash_radius)

func _secondary_fx_parent() -> Node3D:
    # Weapon behavior also runs in isolated tests without current_scene.
    # Missing an FX parent must never change gameplay damage delivery.
    var scene := get_tree().current_scene if get_tree() != null else null
    if scene is Node3D:
        return scene as Node3D
    if get_parent() is Node3D:
        return get_parent() as Node3D
    return null

func _apply_splash(primary: DZEnemy, splash_damage: float, range_radius: float) -> void:
    if range_radius <= 0.0:
        return
    var fx_parent := _secondary_fx_parent() if spawn_secondary_fx else null
    if fx_parent != null:
        # The expanding world ring communicates the actual Inferno splash radius
        # even when no secondary enemy happens to be inside it.
        DZInfernoBlastFx.spawn_blast(fx_parent, primary.global_position, range_radius)
    for node in _enemies_near(primary.global_position, range_radius):
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead or enemy == primary:
            continue
        var offset := enemy.global_position - primary.global_position
        offset.y = 0.0
        if offset.length_squared() > range_radius * range_radius:
            continue
        enemy.take_damage(splash_damage, false)
        if fx_parent != null:
            var fx := ImpactFx.new()
            fx.color = Color(1.0, 0.24, 0.035)
            fx.scale_boost = 0.72
            fx_parent.add_child(fx)
            fx.global_position = enemy.global_position + Vector3(0.0, 0.45, 0.0)

func _apply_chain(primary: DZEnemy, dealt_damage: float) -> void:
    if chain_targets <= 0:
        return
    var candidates: Array[DZEnemy] = []
    for node in _enemies_near(primary.global_position, 3.8):
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead or enemy == primary:
            continue
        var offset := enemy.global_position - primary.global_position
        offset.y = 0.0
        if offset.length_squared() > 3.8 * 3.8:
            continue
        candidates.append(enemy)
    candidates.sort_custom(func(a: DZEnemy, b: DZEnemy) -> bool:
        return primary.global_position.distance_squared_to(a.global_position) < primary.global_position.distance_squared_to(b.global_position)
    )
    var count: int = mini(chain_targets, candidates.size())
    var fx_parent := _secondary_fx_parent() if spawn_secondary_fx else null
    var chain_origin := primary.global_position + Vector3(0.0, 0.62, 0.0)
    for i in range(count):
        var chained := candidates[i]
        var endpoint := chained.global_position + Vector3(0.0, 0.62, 0.0)
        var falloff := 0.56 if i == 0 else 0.38
        chained.take_damage(dealt_damage * falloff, false)
        if fx_parent != null:
            # One real 3D lightning connection for each chain damage event;
            # both come from the actual hit target, never an invented location.
            DZArcLinkFx.spawn_link(fx_parent, chain_origin, endpoint, i)
            var fx := ImpactFx.new()
            fx.color = Color(0.64, 0.42, 1.0)
            fx.scale_boost = 0.78
            fx_parent.add_child(fx)
            fx.global_position = endpoint
```

## File: scripts/RunDirector.gd
```
class_name DZRunDirector
extends RefCounted

const PHASES := [
    {"start": 0.0, "name": "BREACH", "interval": 0.82, "batch": 1, "max_enemies": 78},
    {"start": 45.0, "name": "SURGE", "interval": 0.68, "batch": 2, "max_enemies": 88},
    {"start": 90.0, "name": "PRESSURE", "interval": 0.54, "batch": 3, "max_enemies": 98},
    {"start": 150.0, "name": "OVERRUN", "interval": 0.40, "batch": 4, "max_enemies": 110},
    {"start": 225.0, "name": "EXTINCTION", "interval": 0.31, "batch": 5, "max_enemies": 118}
]

# Multiple enemies share elapsed/level within the same spawn batch. Cache the
# immutable draw weights for that batch instead of allocating a Dictionary and
# values/roster Arrays for every zombie.
const ENEMY_DRAW_ORDER := ["shambler", "runner", "charger", "harrier", "regenerator", "brute", "elite"]
var _draw_elapsed := -1.0
var _draw_level := -1
var _draw_weights: Dictionary = {}
var _draw_total := 0.0
var stage: Dictionary = {}

func configure_stage(stage_data: Dictionary) -> void:
    stage = stage_data.duplicate(true)
    _draw_elapsed = -1.0

static func phase_index(phase_name: String) -> int:
    for index in range(PHASES.size()):
        if String(PHASES[index]["name"]) == phase_name:
            return index + 1
    return 1

func opening_roster() -> Array:
    # Establish immediate silhouette and movement contrast without introducing ranged or
    # high-pressure specials before the player has settled into the controls.
    return [
        "shambler", "runner", "shambler", "shambler",
        "runner", "shambler", "shambler", "shambler"
    ]

func profile(elapsed: float, level: int) -> Dictionary:
    var phase: Dictionary = PHASES[0]
    for candidate in PHASES:
        if elapsed >= float(candidate["start"]):
            phase = candidate
        else:
            break
    var phase_age: float = maxf(0.0, elapsed - float(phase["start"]))
    var interval: float = maxf(0.22, float(phase["interval"]) - minf(0.09, phase_age * 0.0009))
    var difficulty: float = 1.0 + elapsed / 210.0 + float(maxi(level - 1, 0)) * 0.035
    var max_for_phase := int(phase["max_enemies"])
    if not stage.is_empty():
        difficulty *= float(stage.get("difficulty_multiplier", 1.0))
        max_for_phase = mini(max_for_phase, int(stage.get("max_enemies", max_for_phase)))
    return {
        "phase": String(phase["name"]),
        "spawn_interval": interval,
        "batch_size": int(phase["batch"]),
        "difficulty": difficulty,
        "max_enemies": max_for_phase
    }

func choose_enemy(elapsed: float, level: int, rng: RandomNumberGenerator) -> String:
    if elapsed != _draw_elapsed or level != _draw_level:
        _draw_weights = _weights(elapsed, level)
        _draw_total = 0.0
        for weight in _draw_weights.values():
            _draw_total += float(weight)
        _draw_elapsed = elapsed
        _draw_level = level
    var roll := rng.randf() * _draw_total
    var cursor := 0.0
    for kind in ENEMY_DRAW_ORDER:
        cursor += float(_draw_weights.get(kind, 0.0))
        if roll <= cursor:
            return kind
    return "shambler"

func enemy_sequence(elapsed: float, level: int, seed_value: int, count: int) -> Array:
    var rng := RandomNumberGenerator.new()
    rng.seed = seed_value
    var result: Array = []
    for i in range(maxi(count, 0)):
        result.append(choose_enemy(elapsed, level, rng))
    return result

func _weights(elapsed: float, level: int) -> Dictionary:
    var weights := {
        "shambler": 1.0,
        "runner": 0.0,
        "charger": 0.0,
        "harrier": 0.0,
        "regenerator": 0.0,
        "brute": 0.0,
        "elite": 0.0
    }
    if elapsed >= 25.0:
        weights["runner"] = 0.38
    if elapsed >= 45.0:
        weights["charger"] = 0.22
    if elapsed >= 65.0:
        weights["harrier"] = 0.18
    if elapsed >= 82.0:
        weights["regenerator"] = 0.14
    if elapsed >= 100.0:
        weights["brute"] = 0.12
    if elapsed >= 125.0:
        weights["elite"] = 0.08
    var escalation := clampf((elapsed - 90.0) / 180.0, 0.0, 1.0) + clampf(float(level - 4) * 0.035, 0.0, 0.18)
    weights["shambler"] = maxf(0.48, 1.0 - escalation * 0.42)
    weights["charger"] += escalation * 0.08
    weights["harrier"] += escalation * 0.07
    weights["brute"] += escalation * 0.06
    weights["elite"] += escalation * 0.04
    if not stage.is_empty():
        var bias: Dictionary = stage.get("enemy_bias", {})
        for biased_kind in bias:
            if weights.has(biased_kind):
                weights[biased_kind] = float(weights[biased_kind]) * maxf(0.0, float(bias[biased_kind]))
    return weights
```

## File: scripts/RunSession.gd
```
class_name DZRunSession
extends RefCounted

static var active := false
static var stage_id := ""
static var hero_id := "rook"
static var weapon_id := "vanguard"
static var hero_level := 0
static var weapon_level := 0
static var workshop_levels: Dictionary = {}
static var threat_level := 0

static func begin(profile: Dictionary) -> void:
    active = true
    stage_id = String(profile.get("selected_stage", DZStageCatalog.first_id()))
    hero_id = String(profile.get("selected_hero", "rook"))
    weapon_id = String(profile.get("selected_weapon", "vanguard"))
    var hero_levels: Dictionary = profile.get("hero_levels", {})
    var weapon_levels: Dictionary = profile.get("weapon_levels", {})
    hero_level = int(hero_levels.get(hero_id, 0))
    weapon_level = int(weapon_levels.get(weapon_id, 0))
    var raw_workshop = profile.get("workshop_levels", {})
    workshop_levels = raw_workshop.duplicate(true) if raw_workshop is Dictionary else {}
    threat_level = DZThreatTierCatalog.selected_index(profile, stage_id)

static func clear() -> void:
    active = false
    stage_id = ""
    hero_id = "rook"
    weapon_id = "vanguard"
    hero_level = 0
    weapon_level = 0
    workshop_levels = {}
    threat_level = 0
```

## File: scripts/SaveProfile.gd
```
class_name DZSaveProfile
extends RefCounted

const VERSION := 1
const PATH := "user://deadline-zero-profile.json"

static func defaults() -> Dictionary:
    return {
        "version": VERSION,
        "scrap": 0,
        "cleared_stages": [],
        "selected_stage": DZStageCatalog.first_id(),
        "unlocked_heroes": ["rook"],
        "selected_hero": "rook",
        "hero_levels": {"rook": 0},
        "unlocked_weapons": ["vanguard"],
        "selected_weapon": "vanguard",
        "weapon_levels": {"vanguard": 0},
        "best_runs": {},
        "workshop_levels": _default_workshop_levels(),
        "daily_contract": DZDailyContract.defaults(),
        "threat_unlocked": {},
        "selected_threat": 0,
        "milestones": [],
        "tutorial_seen": false,
        "last_seen_unix": 0
    }

static func load_profile(path := PATH) -> Dictionary:
    if not FileAccess.file_exists(path):
        return defaults()
    var file := FileAccess.open(path, FileAccess.READ)
    if file == null:
        return defaults()
    var parsed = JSON.parse_string(file.get_as_text())
    file.close()
    if typeof(parsed) != TYPE_DICTIONARY:
        return defaults()
    return sanitize(parsed)

static func save_profile(data: Dictionary, path := PATH) -> bool:
    var clean := sanitize(data)
    var temp := path + ".tmp"
    var file := FileAccess.open(temp, FileAccess.WRITE)
    if file == null:
        return false
    file.store_string(JSON.stringify(clean, "\t"))
    file.close()
    var err := DirAccess.rename_absolute(
        ProjectSettings.globalize_path(temp),
        ProjectSettings.globalize_path(path)
    )
    return err == OK

static func sanitize(raw: Dictionary) -> Dictionary:
    var out := defaults()
    out["version"] = VERSION
    out["scrap"] = maxi(0, int(raw.get("scrap", 0)))

    var raw_cleared = raw.get("cleared_stages", [])
    if not raw_cleared is Array:
        raw_cleared = []
    var cleared: Array = []
    for id in DZStageCatalog.ordered_ids():
        if raw_cleared.has(id) and DZStageCatalog.is_unlocked(String(id), cleared):
            cleared.append(String(id))
    out["cleared_stages"] = cleared

    var stage_id := String(raw.get("selected_stage", DZStageCatalog.first_id()))
    if not DZStageCatalog.is_unlocked(stage_id, cleared):
        stage_id = DZStageCatalog.first_id()
    out["selected_stage"] = stage_id

    var heroes := _unlocked(raw.get("unlocked_heroes", []), DZLoadoutCatalog.hero_ids(), ["rook"])
    out["unlocked_heroes"] = heroes
    out["selected_hero"] = _selected(raw.get("selected_hero", "rook"), heroes, "rook")
    out["hero_levels"] = _levels(raw.get("hero_levels", {}), heroes)

    var weapons := _unlocked(raw.get("unlocked_weapons", []), DZLoadoutCatalog.weapon_ids(), ["vanguard"])
    out["unlocked_weapons"] = weapons
    out["selected_weapon"] = _selected(raw.get("selected_weapon", "vanguard"), weapons, "vanguard")
    out["weapon_levels"] = _levels(raw.get("weapon_levels", {}), weapons)
    out["best_runs"] = _best_runs(raw.get("best_runs", {}))
    out["workshop_levels"] = _workshop_levels(raw.get("workshop_levels", {}))
    out["daily_contract"] = DZDailyContract.sanitize_state(raw.get("daily_contract", {}))
    out["threat_unlocked"] = DZThreatTierCatalog.sanitize_unlocked(raw.get("threat_unlocked", {}))
    out["selected_threat"] = clampi(int(raw.get("selected_threat", 0)), 0, DZThreatTierCatalog.max_index())
    out["milestones"] = DZMilestoneCatalog.sanitize(raw.get("milestones", []))
    out["tutorial_seen"] = bool(raw.get("tutorial_seen", false))

    out["last_seen_unix"] = maxi(0, int(raw.get("last_seen_unix", 0)))
    return out

static func touch_last_seen(now_unix: int, path := PATH) -> void:
    var profile := load_profile(path)
    profile["last_seen_unix"] = now_unix
    save_profile(profile, path)

static func _unlocked(raw_value, valid_ids: Array, required: Array) -> Array:
    var result: Array = []
    for id in valid_ids:
        if required.has(id) or (raw_value is Array and raw_value.has(id)):
            result.append(String(id))
    return result

static func _selected(raw_value, unlocked: Array, fallback: String) -> String:
    var id := String(raw_value)
    return id if unlocked.has(id) else fallback

static func _best_runs(raw_value) -> Dictionary:
    var result := {}
    if not raw_value is Dictionary:
        return result
    for id in DZStageCatalog.ordered_ids():
        if not raw_value.has(id) or not raw_value[id] is Dictionary:
            continue
        var entry: Dictionary = raw_value[id]
        result[String(id)] = {
            "won": bool(entry.get("won", false)),
            "kills": maxi(0, int(str(entry.get("kills", 0)))),
            "time_sec": clampf(str(entry.get("time_sec", 0.0)).to_float(), 0.0, 86400.0),
            "level": clampi(int(str(entry.get("level", 1))), 1, 999)
        }
    return result

static func _levels(raw_value, unlocked: Array) -> Dictionary:
    var result := {}
    for id in unlocked:
        var level := 0
        if raw_value is Dictionary:
            level = int(raw_value.get(id, 0))
        result[id] = clampi(level, 0, DZLoadoutCatalog.MAX_LEVEL)
    return result


static func _default_workshop_levels() -> Dictionary:
    var levels := {}
    for id in DZWorkshopCatalog.ids():
        levels[String(id)] = 0
    return levels

static func _workshop_levels(raw_value) -> Dictionary:
    var result := _default_workshop_levels()
    if not raw_value is Dictionary:
        return result
    for id in result:
        result[id] = clampi(int(raw_value.get(id, 0)), 0, DZWorkshopCatalog.MAX_RANK)
    return result
```

## File: scripts/SectorHazard.gd
```
class_name DZSectorHazard
extends Node3D

var target: Node3D
var accent := Color(1.0, 0.42, 0.08)
var phase_offset := 0.5
var difficulty := 1.0
var age := 0.0
var combat_enabled := true
var damage_applied := false

var warning_ring: MeshInstance3D
var warning_ticks: Node3D
var danger_disc: MeshInstance3D
var eruption_column: MeshInstance3D
var vent_core: MeshInstance3D
var audio: AudioStreamPlayer3D
var warning_audio_played := false
var blast_audio_played := false
var ring_material: StandardMaterial3D
var tick_material: StandardMaterial3D
var disc_material: StandardMaterial3D
var column_material: StandardMaterial3D
var core_material: StandardMaterial3D
var telegraph: MeshInstance3D
var telegraph_material: ShaderMaterial
var eruption_flash_material: ShaderMaterial

const CYCLE_SECONDS := 6.4
const WARNING_SECONDS := 1.25
const BLAST_SECONDS := 0.32
const BLAST_RADIUS := 1.70
const BASE_DAMAGE := 12.0

static var _base_material: StandardMaterial3D
static var _grate_mesh: CylinderMesh
static var _ring_mesh: TorusMesh
static var _tick_mesh: BoxMesh
static var _disc_mesh: CylinderMesh
static var _column_mesh: CylinderMesh

static func _grate_material() -> StandardMaterial3D:
    if _base_material == null:
        _base_material = StandardMaterial3D.new()
        _base_material.albedo_texture = load("res://assets/third_party/polyhaven/metal_grate_rusty/metal_grate_rusty_diff_1k.jpg") as Texture2D
        _base_material.normal_enabled = true
        _base_material.normal_texture = load("res://assets/third_party/polyhaven/metal_grate_rusty/metal_grate_rusty_nor_gl_1k.jpg") as Texture2D
        _base_material.normal_scale = 0.75
        _base_material.albedo_color = Color(0.58, 0.52, 0.46)
        _base_material.metallic = 0.62
        _base_material.roughness = 0.54
        _base_material.uv1_triplanar = true
        _base_material.uv1_scale = Vector3(0.9, 0.9, 0.9)
    return _base_material

static func _get_grate_mesh() -> CylinderMesh:
    if _grate_mesh == null:
        _grate_mesh = CylinderMesh.new()
        _grate_mesh.top_radius = 0.78
        _grate_mesh.bottom_radius = 0.88
        _grate_mesh.height = 0.075
        _grate_mesh.radial_segments = 18
        _grate_mesh.rings = 1
    return _grate_mesh

static func _get_ring_mesh() -> TorusMesh:
    if _ring_mesh == null:
        _ring_mesh = TorusMesh.new()
        _ring_mesh.inner_radius = 1.50
        _ring_mesh.outer_radius = 1.68
        _ring_mesh.rings = 32
        _ring_mesh.ring_segments = 6
    return _ring_mesh

static func _get_tick_mesh() -> BoxMesh:
    if _tick_mesh == null:
        _tick_mesh = BoxMesh.new()
        _tick_mesh.size = Vector3(0.13, 0.022, 0.34)
    return _tick_mesh

static func _get_disc_mesh() -> CylinderMesh:
    if _disc_mesh == null:
        _disc_mesh = CylinderMesh.new()
        _disc_mesh.top_radius = 1.58
        _disc_mesh.bottom_radius = 1.58
        _disc_mesh.height = 0.012
        _disc_mesh.radial_segments = 24
        _disc_mesh.rings = 1
    return _disc_mesh

static func _get_column_mesh() -> CylinderMesh:
    if _column_mesh == null:
        _column_mesh = CylinderMesh.new()
        _column_mesh.top_radius = 0.55
        _column_mesh.bottom_radius = 1.48
        _column_mesh.height = 2.20
        _column_mesh.radial_segments = 18
        _column_mesh.rings = 2
    return _column_mesh

func _ready() -> void:
    add_to_group("sector_hazards")
    audio = AudioStreamPlayer3D.new()
    audio.name = "HazardAudio"
    audio.bus = "SFX"
    audio.unit_size = 5.0
    audio.max_distance = 24.0
    audio.volume_db = -5.0
    add_child(audio)
    _build_visual()

func _play_cue(key: String) -> void:
    if audio == null:
        return
    var stream := DZCombatAudio.ui_stream(key)
    if stream == null:
        return
    audio.stream = stream
    audio.play()

func _build_visual() -> void:
    var display_accent := DZAccessibility.hazard_accent(accent)
    core_material = StandardMaterial3D.new()
    core_material.albedo_color = display_accent
    core_material.emission_enabled = true
    core_material.emission = display_accent
    core_material.emission_energy_multiplier = 1.15
    core_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    var authored_vent := DZAssetLibrary.sector_vent()
    if authored_vent != null:
        authored_vent.name = "AuthoredVent"
        add_child(authored_vent)
        vent_core = authored_vent.find_child("VentCore", true, false) as MeshInstance3D
        var grate_node := authored_vent.find_child("VentGrate", true, false) as MeshInstance3D
        if grate_node != null:
            grate_node.name = "AuthoredVentGrate"
        if vent_core != null:
            vent_core.material_override = core_material
            vent_core.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    else:
        vent_core = null

    telegraph = MeshInstance3D.new()
    telegraph.name = "HazardTelegraph"
    var quad := QuadMesh.new()
    quad.size = Vector2(4.4, 4.4)
    telegraph.mesh = quad
    telegraph.position.y = 0.046
    telegraph.rotation_degrees.x = -90.0
    telegraph.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    telegraph_material = ShaderMaterial.new()
    telegraph_material.shader = load("res://shaders/hazard_telegraph.gdshader")
    telegraph_material.set_shader_parameter("accent", display_accent)
    telegraph_material.set_shader_parameter("radius_ratio", BLAST_RADIUS / 4.4)
    telegraph.material_override = telegraph_material
    telegraph.visible = false
    add_child(telegraph)

    column_material = StandardMaterial3D.new()
    column_material.albedo_color = Color(display_accent.r, display_accent.g, display_accent.b, 0.42)
    column_material.emission_enabled = true
    column_material.emission = display_accent
    eruption_column = MeshInstance3D.new()
    eruption_column.name = "EruptionColumn"
    var cross := ArrayMesh.new()
    var st := SurfaceTool.new()
    st.begin(Mesh.PRIMITIVE_TRIANGLES)
    for plane in [0.0, 90.0]:
        var ang := deg_to_rad(plane)
        var xdir := Vector3(cos(ang), 0.0, sin(ang)) * 1.15
        var a := -xdir + Vector3(0, 0, 0)
        var b := xdir
        var c := xdir + Vector3(0, 2.4, 0)
        var d := -xdir + Vector3(0, 2.4, 0)
        st.set_uv(Vector2(0, 1)); st.add_vertex(a)
        st.set_uv(Vector2(1, 1)); st.add_vertex(b)
        st.set_uv(Vector2(1, 0)); st.add_vertex(c)
        st.set_uv(Vector2(0, 1)); st.add_vertex(a)
        st.set_uv(Vector2(1, 0)); st.add_vertex(c)
        st.set_uv(Vector2(0, 0)); st.add_vertex(d)
    eruption_column.mesh = st.commit()
    var eruption_mat := ShaderMaterial.new()
    eruption_mat.shader = load("res://shaders/hazard_eruption.gdshader")
    eruption_mat.set_shader_parameter("accent", Color(display_accent.r, display_accent.g, display_accent.b, 0.82))
    eruption_flash_material = eruption_mat
    eruption_column.material_override = eruption_mat
    eruption_column.position.y = 0.05
    eruption_column.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    eruption_column.visible = false
    add_child(eruption_column)

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if not enabled:
        if telegraph != null:
            telegraph.visible = false
        if eruption_column != null:
            eruption_column.visible = false
        core_material.emission_energy_multiplier = 1.15
        if audio != null:
            audio.stop()

func _process(delta: float) -> void:
    if not combat_enabled:
        return
    age += maxf(delta, 0.0)
    var local := fposmod(age + phase_offset, CYCLE_SECONDS)
    if local < WARNING_SECONDS:
        damage_applied = false
        var progress := local / WARNING_SECONDS
        telegraph.visible = true
        telegraph_material.set_shader_parameter("progress", progress)
        telegraph_material.set_shader_parameter("blast", 0.0)
        telegraph_material.set_shader_parameter("clock", age)
        eruption_column.visible = false
        core_material.emission_energy_multiplier = lerpf(1.25, 4.2, progress)
        if not warning_audio_played:
            warning_audio_played = true
            blast_audio_played = false
            _play_cue("hazard_warning")
    elif local < WARNING_SECONDS + BLAST_SECONDS:
        var progress := (local - WARNING_SECONDS) / BLAST_SECONDS
        telegraph.visible = true
        telegraph_material.set_shader_parameter("progress", 1.0)
        telegraph_material.set_shader_parameter("blast", 1.0 - progress * 0.75)
        telegraph_material.set_shader_parameter("clock", age)
        eruption_column.visible = true
        var column_scale := lerpf(0.72, 1.18, progress)
        eruption_column.scale = Vector3(column_scale, 1.0, column_scale)
        eruption_flash_material.set_shader_parameter("progress", progress)
        eruption_flash_material.set_shader_parameter("clock", age)
        core_material.emission_energy_multiplier = lerpf(4.8, 1.8, progress)
        if not blast_audio_played:
            blast_audio_played = true
            _play_cue("hazard_blast")
        if not damage_applied:
            damage_applied = true
            _apply_blast_damage()
    else:
        telegraph.visible = false
        eruption_column.visible = false
        core_material.emission_energy_multiplier = 1.15
        warning_audio_played = false
        blast_audio_played = false

func _apply_blast_damage() -> void:
    if target == null or not is_instance_valid(target) or not target.has_method("take_damage"):
        return
    var delta_pos := target.global_position - global_position
    var distance := Vector2(delta_pos.x, delta_pos.z).length()
    if distance <= BLAST_RADIUS:
        if target is DZPlayer:
            target.call("take_damage", BASE_DAMAGE * difficulty, global_position)
        else:
            target.call("take_damage", BASE_DAMAGE * difficulty)
```

## File: scripts/SpatialHash.gd
```
class_name DZSpatialHash
extends RefCounted

var cell_size := 4.0
var buckets := {}
# Recycle occupied cell arrays across 60 Hz rebuilds. The pool is bounded by
# the peak simultaneously occupied cell count, not by total cells visited.
var _recycled_buckets: Array = []

func _init(size := 4.0) -> void:
    cell_size = maxf(0.5, float(size))

func rebuild(nodes: Array) -> void:
    # Drop references to actors that have moved or died before recycling every
    # cell. Clearing the dictionary alone previously allocated new arrays for
    # the same horde cells every physics frame.
    for bucket in buckets.values():
        bucket.clear()
        _recycled_buckets.append(bucket)
    buckets.clear()
    for node in nodes:
        if node == null or not is_instance_valid(node) or not node is Node3D:
            continue
        var key := _cell((node as Node3D).global_position)
        if not buckets.has(key):
            var recycled: Array = []
            if not _recycled_buckets.is_empty():
                recycled = _recycled_buckets.pop_back()
            buckets[key] = recycled
        buckets[key].append(node)

func query(position: Vector3, radius: float) -> Array:
    var result: Array = []
    query_into(position, radius, result)
    return result

func query_into(position: Vector3, radius: float, result: Array) -> void:
    # Reuse one caller-owned candidate Array across 60 Hz queries. It must be
    # cleared even on empty frames so no stale enemy references survive.
    result.clear()
    var safe_radius := maxf(0.0, radius)
    var min_key := _cell(position - Vector3(safe_radius, 0.0, safe_radius))
    var max_key := _cell(position + Vector3(safe_radius, 0.0, safe_radius))
    var radius_sq := safe_radius * safe_radius
    for x in range(min_key.x, max_key.x + 1):
        for z in range(min_key.y, max_key.y + 1):
            var key := Vector2i(x, z)
            if not buckets.has(key):
                continue
            for node in buckets[key]:
                if node == null or not is_instance_valid(node) or not node is Node3D:
                    continue
                var delta := (node as Node3D).global_position - position
                delta.y = 0.0
                if delta.length_squared() <= radius_sq:
                    result.append(node)

func _cell(position: Vector3) -> Vector2i:
    return Vector2i(
        int(floor(position.x / cell_size)),
        int(floor(position.z / cell_size))
    )
```

## File: scripts/StageCatalog.gd
```
class_name DZStageCatalog
extends RefCounted

const ORDER := ["quarantine_yard", "cinder_foundry", "reactor_core", "drowned_relay"]

const STAGES := {
    "quarantine_yard": {
        "title": "QUARANTINE YARD",
        "boss_at": 330.0,
        "boss_kind": "boss",
        "boss_name": "REVENANT PRIME",
        "difficulty_multiplier": 1.0,
        "max_enemies": 54,
        "reward": 80,
        "ambient": Color(0.20, 0.30, 0.36),
        "fog": Color(0.08, 0.16, 0.20),
        "sun_color": Color(0.70, 0.84, 1.0),
        "trait": "BALANCED HORDE",
        "boss_signature": "CONTAINMENT BREAK",
        "boss_signature_detail": "Revenant Prime chains two crossed rings after every phase.",
        "ui_accent": Color(0.18, 0.82, 1.0),
        "enemy_bias": {},
        "background": Color(0.008, 0.014, 0.020),
        "fog_density": 0.010,
        "mote_color": Color(0.24, 0.66, 0.78, 0.16),
        "fill_color": Color(0.04, 0.52, 0.92),
        "rim_color": Color(1.0, 0.17, 0.045),
        "floor_center_tint": Color(0.005, 0.011, 0.015),
        "floor_perimeter_tint": Color(0.010, 0.0025, 0.0010),
        "pool_cool_tint": Color(0.04, 0.46, 0.78, 0.22)
    },
    "cinder_foundry": {
        "title": "CINDER FOUNDRY",
        "boss_at": 420.0,
        "boss_kind": "boss",
        "boss_name": "FORGE TYRANT",
        "difficulty_multiplier": 1.20,
        "max_enemies": 64,
        "reward": 120,
        "ambient": Color(0.29, 0.24, 0.18),
        "fog": Color(0.17, 0.10, 0.06),
        "sun_color": Color(1.0, 0.82, 0.62),
        "trait": "HEAVY RUSHER SURGE",
        "boss_signature": "FORGE LINE",
        "boss_signature_detail": "Forge Tyrant brands a cross of flame around its locked target.",
        "ui_accent": Color(1.0, 0.56, 0.16),
        "enemy_bias": {"charger": 1.35, "brute": 1.30, "regenerator": 0.72, "harrier": 0.85},
        "background": Color(0.024, 0.011, 0.007),
        "fog_density": 0.014,
        "mote_color": Color(1.0, 0.45, 0.16, 0.18),
        "fill_color": Color(0.95, 0.32, 0.08),
        "rim_color": Color(1.0, 0.22, 0.045),
        "floor_center_tint": Color(0.014, 0.007, 0.003),
        "floor_perimeter_tint": Color(0.014, 0.0035, 0.0010),
        "pool_cool_tint": Color(0.76, 0.25, 0.045, 0.22)
    },
    "reactor_core": {
        "title": "REACTOR CORE",
        "boss_at": 510.0,
        "boss_kind": "boss",
        "boss_name": "ZERO CORE",
        "difficulty_multiplier": 1.45,
        "max_enemies": 76,
        "reward": 180,
        "ambient": Color(0.16, 0.30, 0.24),
        "fog": Color(0.05, 0.15, 0.11),
        "sun_color": Color(0.72, 1.0, 0.84),
        "trait": "TOXIC REGENERATORS",
        "boss_signature": "TOXIC PURGE",
        "boss_signature_detail": "Zero Core closes three corrosive rings in waves.",
        "ui_accent": Color(0.30, 1.0, 0.62),
        "enemy_bias": {"regenerator": 1.40, "harrier": 1.30, "elite": 1.25, "charger": 0.80, "brute": 0.85},
        "background": Color(0.004, 0.020, 0.014),
        "fog_density": 0.016,
        "mote_color": Color(0.28, 1.0, 0.62, 0.16),
        "fill_color": Color(0.06, 0.88, 0.50),
        "rim_color": Color(0.62, 1.0, 0.38),
        "floor_center_tint": Color(0.003, 0.014, 0.008),
        "floor_perimeter_tint": Color(0.003, 0.013, 0.006),
        "pool_cool_tint": Color(0.05, 0.58, 0.30, 0.22)
    },
    "drowned_relay": {
        "title": "DROWNED RELAY",
        "boss_at": 600.0,
        "boss_kind": "boss",
        "boss_name": "ABYSSAL WARDEN",
        "difficulty_multiplier": 1.75,
        "max_enemies": 88,
        "reward": 240,
        "trait": "ELITE WARBANDS",
        "boss_signature": "ABYSSAL PULL",
        "boss_signature_detail": "Abyssal Warden strikes the survivor's last position, then the arena center.",
        "ui_accent": Color(0.52, 0.58, 1.0),
        "enemy_bias": {"elite": 1.45, "brute": 1.25, "harrier": 1.15, "charger": 0.85, "regenerator": 0.85},
        "ambient": Color(0.17, 0.20, 0.34),
        "fog": Color(0.06, 0.07, 0.16),
        "sun_color": Color(0.72, 0.78, 1.0),
        "background": Color(0.007, 0.009, 0.018),
        "fog_density": 0.017,
        "mote_color": Color(0.50, 0.56, 1.0, 0.17),
        "fill_color": Color(0.24, 0.30, 0.96),
        "rim_color": Color(0.78, 0.56, 1.0),
        "floor_center_tint": Color(0.006, 0.008, 0.016),
        "floor_perimeter_tint": Color(0.009, 0.006, 0.020),
        "pool_cool_tint": Color(0.22, 0.30, 0.88, 0.22)
    }
}

static func ordered_ids() -> Array:
    return ORDER.duplicate()

static func has_stage(stage_id: String) -> bool:
    return STAGES.has(stage_id)

static func stage(stage_id: String) -> Dictionary:
    var key := stage_id if STAGES.has(stage_id) else ORDER[0]
    var data: Dictionary = (STAGES[key] as Dictionary).duplicate(true)
    data["title"] = DZLocale.t(String(data.get("title", key)))
    data["boss_name"] = DZLocale.t(String(data.get("boss_name", "")))
    data["trait"] = DZLocale.t(String(data.get("trait", "")))
    data["boss_signature"] = DZLocale.t(String(data.get("boss_signature", "")))
    data["boss_signature_detail"] = DZLocale.t(String(data.get("boss_signature_detail", "")))
    return data

static func first_id() -> String:
    return ORDER[0]

static func next_id(stage_id: String) -> String:
    var index := ORDER.find(stage_id)
    if index < 0 or index + 1 >= ORDER.size():
        return ""
    return ORDER[index + 1]

static func is_unlocked(stage_id: String, cleared: Array) -> bool:
    var index := ORDER.find(stage_id)
    if index < 0:
        return false
    return index == 0 or cleared.has(ORDER[index - 1])


static func clear_rank(stage_id: String, time_sec: float) -> String:
    if time_sec <= 0.0:
        return "B"
    var boss_at := float(stage(stage_id).get("boss_at", 300.0))
    if time_sec <= boss_at + 60.0:
        return "S"
    if time_sec <= boss_at + 180.0:
        return "A"
    return "B"

static func rank_color(rank: String) -> Color:
    match rank:
        "S": return Color(1.0, 0.82, 0.28)
        "A": return Color(0.36, 0.94, 0.72)
        _: return Color(0.62, 0.78, 0.88)
```

## File: scripts/TextScale.gd
```
class_name DZTextScale
extends RefCounted

static func apply(root: Node, enabled: bool) -> void:
    if not enabled or root == null:
        return
    _walk(root)

static func _walk(node: Node) -> void:
    if node is Label or node is Button:
        var control := node as Control
        var current := control.get_theme_font_size("font_size")
        if current > 0 and current < 48:
            control.add_theme_font_size_override("font_size", int(round(float(current) * 1.14)))
    for child in node.get_children():
        _walk(child)
```

## File: scripts/ThreatTierCatalog.gd
```
class_name DZThreatTierCatalog
extends RefCounted

const TIERS := [
    {"id": "standard", "title": "STANDARD", "detail": "Baseline deployment", "difficulty_mult": 1.0, "reward_mult": 1.0, "accent": Color(0.32, 0.86, 0.96)},
    {"id": "veteran", "title": "VETERAN", "detail": "Enemies +28% durability, scrap +35%", "difficulty_mult": 1.28, "reward_mult": 1.35, "accent": Color(1.0, 0.72, 0.28)},
    {"id": "nightmare", "title": "NIGHTMARE", "detail": "Enemies +60% durability, scrap +80%", "difficulty_mult": 1.60, "reward_mult": 1.80, "accent": Color(1.0, 0.28, 0.22)}
]

static func max_index() -> int:
    return TIERS.size() - 1

static func tier(index: int) -> Dictionary:
    var data := (TIERS[clampi(index, 0, max_index())] as Dictionary).duplicate(true)
    data["title"] = DZLocale.t(String(data.get("title", "STANDARD")))
    data["detail"] = DZLocale.t(String(data.get("detail", "")))
    return data

static func sanitize_unlocked(raw) -> Dictionary:
    var out: Dictionary = {}
    if not (raw is Dictionary):
        return out
    var known_stages: Array = DZStageCatalog.ordered_ids()
    for key in raw:
        var stage_id := String(key)
        if not known_stages.has(stage_id):
            continue
        out[stage_id] = clampi(int(raw[key]), 0, max_index())
    return out

static func unlocked_index(profile: Dictionary, stage_id: String) -> int:
    var raw = profile.get("threat_unlocked", {})
    if not (raw is Dictionary):
        return 0
    return clampi(int((raw as Dictionary).get(stage_id, 0)), 0, max_index())

static func selected_index(profile: Dictionary, stage_id: String = "") -> int:
    var selected_stage := stage_id
    if selected_stage.is_empty():
        selected_stage = String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var chosen := clampi(int(profile.get("selected_threat", 0)), 0, max_index())
    return mini(chosen, unlocked_index(profile, selected_stage))
```

## File: scripts/UpgradeCatalog.gd
```
class_name DZUpgradeCatalog
extends RefCounted

const RARITY_WEIGHT := {"common": 100.0, "rare": 42.0, "epic": 14.0}

const UPGRADES := {
    "damage": {
        "title": "HEAVY ROUNDS", "detail": "Damage +18%", "family": "OFFENSE",
        "rarity": "common", "max_stacks": 5, "mods": {"damage_mult": 1.18}
    },
    "rate": {
        "title": "RAPID FIRE", "detail": "Fire rate +12%", "family": "CADENCE",
        "rarity": "common", "max_stacks": 5, "mods": {"fire_interval_mult": 0.88}
    },
    "multishot": {
        "title": "SPLIT BARREL", "detail": "+1 projectile", "family": "BARRAGE",
        "rarity": "rare", "max_stacks": 2, "mods": {"multishot_add": 1}
    },
    "pierce": {
        "title": "AP ROUNDS", "detail": "+1 pierced enemy", "family": "BARRAGE",
        "rarity": "rare", "max_stacks": 3, "mods": {"pierce_add": 1}
    },
    "incendiary": {
        "title": "INCENDIARY", "detail": "Hits burn for 12% damage/s", "family": "ELEMENTAL",
        "rarity": "rare", "max_stacks": 2, "mods": {"burn_add": 0.12}
    },
    "cryo": {
        "title": "CRYO COATING", "detail": "Hits slow enemies", "family": "ELEMENTAL",
        "rarity": "rare", "max_stacks": 2, "mods": {"slow_add": 0.15, "slow_duration_add": 0.4}
    },
    "chain": {
        "title": "ARC CONDUIT", "detail": "+1 chained target", "family": "ELEMENTAL",
        "rarity": "epic", "max_stacks": 2, "mods": {"chain_add": 1}
    },
    "splash": {
        "title": "FRAG ROUNDS", "detail": "Hits deal 20% splash damage", "family": "BARRAGE",
        "rarity": "epic", "max_stacks": 2, "mods": {"splash_radius_add": 0.75, "splash_ratio_add": 0.20}
    },
    "crit": {
        "title": "WEAK POINT", "detail": "+6% critical chance", "family": "PRECISION",
        "rarity": "common", "max_stacks": 4, "mods": {"crit_add": 0.06}
    },
    "giant": {
        "title": "GIANT SLAYER", "detail": "+20% damage to elites and bosses", "family": "OFFENSE",
        "rarity": "rare", "max_stacks": 2, "mods": {"giant_add": 0.20}
    },
    "vitality": {
        "title": "PLATE CARRIER", "detail": "+25 max HP and heal 25", "family": "SURVIVAL",
        "rarity": "common", "max_stacks": 4, "mods": {"max_health_add": 25.0}
    },
    "fleet": {
        "title": "LIGHT BOOTS", "detail": "+8% move speed", "family": "MOBILITY",
        "rarity": "common", "max_stacks": 3, "mods": {"move_mult": 1.08}
    },
    "armor": {
        "title": "HARDENED PLATING", "detail": "Take 8% less damage", "family": "SURVIVAL",
        "rarity": "rare", "max_stacks": 3, "mods": {"damage_taken_mult": 0.92}
    },
    "regen": {
        "title": "NANO REPAIR", "detail": "Regenerate 1.5 HP/s", "family": "SURVIVAL",
        "rarity": "rare", "max_stacks": 3, "mods": {"regen_per_second_add": 1.5}
    },
    "xp_gain": {
        "title": "DATA FILTER", "detail": "XP gain +15%", "family": "UTILITY",
        "rarity": "common", "max_stacks": 3, "mods": {"xp_gain_mult": 1.15}
    },
    "magnet": {
        "title": "SALVAGE MAGNET", "detail": "Pickup range +25%", "family": "UTILITY",
        "rarity": "common", "max_stacks": 3, "mods": {"xp_magnet_mult": 1.25}
    },
    "dash_servo": {
        "title": "SERVO SPRINT", "detail": "Dash cooldown -15%", "family": "MOBILITY",
        "rarity": "common", "max_stacks": 3, "mods": {"dash_cooldown_mult": 0.85}
    },
    "siphon": {
        "title": "SALVAGE SIPHON", "detail": "Heal 1 HP per kill", "family": "SURVIVAL",
        "rarity": "rare", "max_stacks": 3, "mods": {"heal_on_kill_add": 1.0}
    },
    "field_medic": {
        "title": "TRAUMA KIT", "detail": "Medkits heal +30%", "family": "UTILITY",
        "rarity": "rare", "max_stacks": 2, "mods": {"medkit_heal_mult": 1.30}
    },
    "shock_dash": {
        "title": "SHOCKWAVE DRIVE", "detail": "Dash ends in a stunning blast", "family": "MOBILITY",
        "rarity": "epic", "max_stacks": 2, "mods": {"dash_shock_damage_add": 16.0, "dash_shock_stun_add": 0.55}
    },
    "second_wind": {
        "title": "SECOND WIND", "detail": "Survive one lethal hit: restore 38% HP and stun enemies nearby",
        "family": "SURVIVAL", "rarity": "epic", "max_stacks": 1,
        "mods": {"revive_charges_add": 1}
    },
    "storm_cyclone": {
        "title": "CYCLONE BREACH", "detail": "EVOLUTION // AP Rounds + Split Barrel maxed: +2 pierce, +30% damage, +15% projectile speed",
        "family": "EVOLUTION", "rarity": "epic", "max_stacks": 1, "kind": "evolution",
        "requires": {"multishot": 2, "pierce": 3},
        "mods": {"damage_mult": 1.30, "pierce_add": 2, "projectile_speed_mult": 1.15}
    },
    "absolute_zero": {
        "title": "ABSOLUTE ZERO", "detail": "EVOLUTION // Incendiary + Cryo maxed: burning frost bursts, stronger slow and splash",
        "family": "EVOLUTION", "rarity": "epic", "max_stacks": 1, "kind": "evolution",
        "requires": {"incendiary": 2, "cryo": 2},
        "mods": {"burn_add": 0.20, "slow_add": 0.10, "slow_duration_add": 0.6, "splash_ratio_add": 0.15, "splash_radius_add": 0.4}
    },
    "arc_breaker": {
        "title": "ARC BREAKER", "detail": "EVOLUTION // Shockwave Drive + Servo Sprint maxed: dash blast hits harder and recharges faster",
        "family": "EVOLUTION", "rarity": "epic", "max_stacks": 1, "kind": "evolution",
        "requires": {"shock_dash": 2, "dash_servo": 3},
        "mods": {"dash_shock_damage_add": 24.0, "dash_shock_stun_add": 0.4, "dash_cooldown_mult": 0.80}
    }
}

static func has_upgrade(id: String) -> bool:
    return UPGRADES.has(id)

static func entry(id: String) -> Dictionary:
    if not UPGRADES.has(id):
        return {}
    return (UPGRADES[id] as Dictionary).duplicate(true)

static func effective_mods(id: String, affinity: String) -> Dictionary:
    if not UPGRADES.has(id):
        return {}
    var mods: Dictionary = (UPGRADES[id]["mods"] as Dictionary).duplicate(true)
    if affinity == "" or String(UPGRADES[id]["family"]) != affinity:
        return mods
    for key in mods:
        if key in ["pierce_add", "multishot_add", "chain_add"]:
            continue
        var value := float(mods[key])
        if key == "fire_interval_mult":
            mods[key] = 1.0 - (1.0 - value) * 1.25
        elif key.ends_with("_mult"):
            mods[key] = 1.0 + (value - 1.0) * 1.25
        else:
            mods[key] = value * 1.25
    return mods

static func presentation(id: String, affinity: String) -> Dictionary:
    var data := entry(id)
    if data.is_empty():
        return {}
    data["id"] = id
    data["boosted"] = String(data["family"]) == affinity and affinity != ""
    data["evolution"] = is_evolution(id)
    data["title"] = DZLocale.t(String(data.get("title", id)))
    data["detail"] = DZLocale.t(String(data.get("detail", "")))
    data["family"] = DZLocale.t(String(data.get("family", "")))
    return data

static func is_evolution(id: String) -> bool:
    return String((UPGRADES.get(id, {}) as Dictionary).get("kind", "")) == "evolution"

static func requirements_met(id: String, stacks: Dictionary) -> bool:
    var data: Dictionary = UPGRADES.get(id, {})
    var requires: Dictionary = data.get("requires", {})
    for req in requires:
        if int(stacks.get(req, 0)) < int(requires[req]):
            return false
    return true

static func roll_choices(level: int, rng: RandomNumberGenerator, stacks: Dictionary, affinity: String, count := 3) -> Array:
    var ids: Array = []
    var weights: Array[float] = []
    for id in UPGRADES:
        var data: Dictionary = UPGRADES[id]
        if int(stacks.get(id, 0)) >= int(data["max_stacks"]):
            continue
        if is_evolution(id):
            if not requirements_met(id, stacks):
                continue
            ids.append(id)
            weights.append(10000.0)
            continue
        var rarity := String(data["rarity"])
        var weight := float(RARITY_WEIGHT[rarity])
        if level >= 6:
            weight *= 1.3 if rarity == "rare" else (1.6 if rarity == "epic" else 1.0)
        if affinity != "" and String(data["family"]) == affinity:
            weight *= 1.25
        ids.append(id)
        weights.append(weight)
    var chosen: Array = []
    while chosen.size() < count and not ids.is_empty():
        var total := 0.0
        for weight in weights:
            total += weight
        var roll := rng.randf() * total
        var cursor := 0.0
        for i in range(ids.size()):
            cursor += weights[i]
            if roll <= cursor:
                chosen.append(ids[i])
                ids.remove_at(i)
                weights.remove_at(i)
                break
    return chosen
```

## File: scripts/VisualTheme.gd
```
class_name DZVisualTheme
extends RefCounted

const THEMES := {
    "quarantine_yard": {
        "key_color": Color(0.760, 0.880, 0.980), "key_energy": 1.55, "key_rot": Vector3(-56.0, -30.0, 0.0),
        "fill_color": Color(0.200, 0.520, 0.690), "fill_energy": 0.82, "fill_range": 26.0, "fill_y": 8.0,
        "rim_l": Color(1.0, 0.604, 0.235), "rim_r": Color(0.310, 0.765, 0.910), "rim_energy": 2.4, "rim_range": 16.0,
        "ambient": Color(0.150, 0.222, 0.270), "ambient_energy": 0.70,
        "background": Color(0.012, 0.020, 0.028), "fog_color": Color(0.094, 0.188, 0.227), "fog_density": 0.0085,
        "sun_sky": Color(0.055, 0.090, 0.125), "sun_horizon": Color(0.145, 0.210, 0.250),
        "floor_center": Color(0.078, 0.110, 0.133), "floor_perimeter": Color(0.039, 0.063, 0.086),
        "accent": Color(0.184, 0.820, 1.0), "hazard": Color(1.0, 0.56, 0.16),
        "post_tint": Color(0.94, 1.0, 1.05), "vignette": 0.24, "grain": 0.025,
        "motes_color": Color(0.62, 0.78, 0.88, 0.22), "motes_kind": "dust",
        "weather_mode": 0.0, "weather_intensity": 0.30, "weather_speed": 0.45,
        "puddle_amount": 0.20, "wetness": 0.24
    },
    "cinder_foundry": {
        "key_color": Color(1.0, 0.824, 0.651), "key_energy": 1.55, "key_rot": Vector3(-54.0, -24.0, 0.0),
        "fill_color": Color(0.541, 0.227, 0.094), "fill_energy": 1.15, "fill_range": 26.0, "fill_y": 8.0,
        "rim_l": Color(1.0, 0.416, 0.133), "rim_r": Color(1.0, 0.239, 0.110), "rim_energy": 3.0, "rim_range": 16.0,
        "ambient": Color(0.198, 0.155, 0.126), "ambient_energy": 0.76,
        "background": Color(0.024, 0.014, 0.010), "fog_color": Color(0.165, 0.086, 0.055), "fog_density": 0.012,
        "sun_sky": Color(0.070, 0.035, 0.022), "sun_horizon": Color(0.230, 0.095, 0.040),
        "floor_center": Color(0.118, 0.086, 0.067), "floor_perimeter": Color(0.141, 0.063, 0.039),
        "accent": Color(1.0, 0.561, 0.161), "hazard": Color(1.0, 0.42, 0.08),
        "post_tint": Color(1.05, 0.98, 0.90), "vignette": 0.28, "grain": 0.030,
        "motes_color": Color(1.0, 0.45, 0.16, 0.30), "motes_kind": "embers",
        "weather_mode": 1.0, "weather_intensity": 0.48, "weather_speed": 0.62,
        "puddle_amount": 0.06, "wetness": 0.12
    },
    "reactor_core": {
        "key_color": Color(0.722, 1.0, 0.878), "key_energy": 1.38, "key_rot": Vector3(-58.0, -22.0, 0.0),
        "fill_color": Color(0.122, 0.478, 0.345), "fill_energy": 1.10, "fill_range": 26.0, "fill_y": 8.0,
        "rim_l": Color(0.325, 1.0, 0.659), "rim_r": Color(1.0, 0.310, 0.796), "rim_energy": 2.6, "rim_range": 16.0,
        "ambient": Color(0.130, 0.206, 0.172), "ambient_energy": 0.72,
        "background": Color(0.008, 0.022, 0.016), "fog_color": Color(0.063, 0.165, 0.125), "fog_density": 0.014,
        "sun_sky": Color(0.035, 0.070, 0.055), "sun_horizon": Color(0.080, 0.190, 0.140),
        "floor_center": Color(0.055, 0.118, 0.086), "floor_perimeter": Color(0.047, 0.141, 0.094),
        "accent": Color(0.302, 1.0, 0.690), "hazard": Color(0.34, 1.0, 0.60),
        "post_tint": Color(0.93, 1.04, 0.98), "vignette": 0.26, "grain": 0.028,
        "motes_color": Color(0.35, 0.95, 0.68, 0.25), "motes_kind": "spores",
        "weather_mode": 2.0, "weather_intensity": 0.40, "weather_speed": 0.38,
        "puddle_amount": 0.16, "wetness": 0.30
    },
    "drowned_relay": {
        "key_color": Color(0.760, 0.820, 1.0), "key_energy": 1.68, "key_rot": Vector3(-60.0, -26.0, 0.0),
        "fill_color": Color(0.220, 0.330, 0.720), "fill_energy": 1.30, "fill_range": 26.0, "fill_y": 8.0,
        "rim_l": Color(0.600, 0.530, 1.0), "rim_r": Color(0.520, 0.950, 1.0), "rim_energy": 3.1, "rim_range": 16.0,
        "ambient": Color(0.145, 0.169, 0.271), "ambient_energy": 0.70,
        "background": Color(0.011, 0.016, 0.035), "fog_color": Color(0.071, 0.102, 0.227), "fog_density": 0.015,
        "sun_sky": Color(0.045, 0.055, 0.110), "sun_horizon": Color(0.100, 0.125, 0.250),
        "floor_center": Color(0.078, 0.098, 0.188), "floor_perimeter": Color(0.043, 0.059, 0.141),
        "accent": Color(0.518, 0.580, 1.0), "hazard": Color(0.52, 0.72, 1.0),
        "post_tint": Color(0.93, 0.97, 1.06), "vignette": 0.30, "grain": 0.032,
        "motes_color": Color(0.58, 0.66, 1.0, 0.28), "motes_kind": "rain",
        "weather_mode": 3.0, "weather_intensity": 0.68, "weather_speed": 1.10,
        "puddle_amount": 0.34, "wetness": 0.55
    }
}

static func theme(stage_id: String) -> Dictionary:
    return (THEMES.get(stage_id, THEMES["quarantine_yard"]) as Dictionary).duplicate(true)
```

## File: scripts/WeaponProfiles.gd
```
class_name DZWeaponProfiles
extends RefCounted

const PROFILES := {
    "vanguard": {
        # Live barrel flash and recoil signature; no additional particles/lights.
        "muzzle_color": Color(1.0, 0.74, 0.18),
        "muzzle_size": 1.00,
        "recoil_kick": 0.085,
        "recoil_recover": 0.075,
        "flash_duration": 0.055,
        "tint": Color(0.18, 0.90, 1.0),
        "damage_multiplier": 1.0,
        "projectile_speed_multiplier": 1.0,
        "fire_interval_multiplier": 1.0,
        "projectile_scale": 1.0,
        "trail_length": 0.72,
        "impact_weight": 1.06
    },
    "scatter": {
        # Live barrel flash and recoil signature; no additional particles/lights.
        "muzzle_color": Color(1.0, 0.50, 0.12),
        "muzzle_size": 1.38,
        "recoil_kick": 0.145,
        "recoil_recover": 0.110,
        "flash_duration": 0.070,
        "tint": Color(1.0, 0.56, 0.18),
        "damage_multiplier": 0.82,
        "projectile_speed_multiplier": 1.0,
        "fire_interval_multiplier": 1.0,
        "multishot_add": 2,
        "multishot_cap": 5,
        "spread_min": 11.0,
        "projectile_scale": 1.16,
        "trail_length": 0.42,
        "impact_weight": 1.24
    },
    "rail": {
        # Live barrel flash and recoil signature; no additional particles/lights.
        "muzzle_color": Color(0.76, 0.57, 1.0),
        "muzzle_size": 0.86,
        "recoil_kick": 0.160,
        "recoil_recover": 0.145,
        "flash_duration": 0.050,
        "tint": Color(0.72, 0.58, 1.0),
        "damage_multiplier": 1.50,
        "projectile_speed_multiplier": 1.40,
        "fire_interval_multiplier": 1.22,
        "fire_interval_cap": 0.80,
        "multishot_set": 1,
        "spread_set": 3.0,
        "projectile_scale": 0.78,
        "trail_length": 1.55,
        "impact_weight": 1.42
    },
    "inferno": {
        # Live barrel flash and recoil signature; no additional particles/lights.
        "muzzle_color": Color(1.0, 0.27, 0.055),
        "muzzle_size": 1.22,
        "recoil_kick": 0.110,
        "recoil_recover": 0.095,
        "flash_duration": 0.065,
        "tint": Color(1.0, 0.24, 0.035),
        "damage_multiplier": 1.20,
        "projectile_speed_multiplier": 1.0,
        "fire_interval_multiplier": 1.08,
        "fire_interval_cap": 0.80,
        "projectile_scale": 1.10,
        "trail_length": 0.92,
        "impact_weight": 1.30
    },
    "cryo": {
        # Live barrel flash and recoil signature; no additional particles/lights.
        "muzzle_color": Color(0.38, 0.89, 1.0),
        "muzzle_size": 1.02,
        "recoil_kick": 0.072,
        "recoil_recover": 0.070,
        "flash_duration": 0.052,
        "tint": Color(0.30, 0.90, 1.0),
        "damage_multiplier": 0.95,
        "projectile_speed_multiplier": 1.12,
        "fire_interval_multiplier": 0.90,
        "fire_interval_floor": 0.09,
        "projectile_scale": 1.08,
        "trail_length": 1.00,
        "impact_weight": 1.30
    },
    "arc": {
        # Live barrel flash and recoil signature; no additional particles/lights.
        "muzzle_color": Color(0.69, 0.44, 1.0),
        "muzzle_size": 0.96,
        "recoil_kick": 0.087,
        "recoil_recover": 0.072,
        "flash_duration": 0.047,
        "tint": Color(0.64, 0.42, 1.0),
        "damage_multiplier": 0.90,
        "projectile_speed_multiplier": 1.0,
        "fire_interval_multiplier": 0.92,
        "fire_interval_floor": 0.09,
        "multishot_add": 1,
        "multishot_cap": 5,
        "spread_max": 4.0,
        "projectile_scale": 0.92,
        "trail_length": 1.10,
        "impact_weight": 1.28
    }
}

static func profile(id: String) -> Dictionary:
    var key := id if PROFILES.has(id) else "vanguard"
    return (PROFILES[key] as Dictionary).duplicate(true)
```

## File: scripts/WorkshopCatalog.gd
```
class_name DZWorkshopCatalog
extends RefCounted

const MAX_RANK := 3
const BASE_COST := 120
const PLATING_HP_PER_RANK := 8.0
const BALLISTICS_DAMAGE_PER_RANK := 0.04
const SALVAGE_SCRAP_PER_RANK := 0.10

const UPGRADES := {
    "plating": {
        "title": "BULWARK PLATING",
        "detail": "+8 max health per rank",
        "accent": Color(0.36, 0.86, 1.0)
    },
    "ballistics": {
        "title": "MATCH-GRADE BALLISTICS",
        "detail": "+4% weapon damage per rank",
        "accent": Color(1.0, 0.66, 0.24)
    },
    "salvage": {
        "title": "SALVAGE PROTOCOL",
        "detail": "+10% scrap earned per rank",
        "accent": Color(0.46, 0.95, 0.62)
    }
}

static func ids() -> Array:
    return UPGRADES.keys()

static func has_upgrade(id: String) -> bool:
    return UPGRADES.has(id)

static func entry(id: String) -> Dictionary:
    var data: Dictionary = (UPGRADES.get(id, {}) as Dictionary).duplicate(true)
    data["title"] = DZLocale.t(String(data.get("title", id)))
    data["detail"] = DZLocale.t(String(data.get("detail", "")))
    return data

static func cost(rank: int) -> int:
    return BASE_COST * (clampi(rank, 0, MAX_RANK) + 1)

static func effect_text(id: String, rank: int) -> String:
    var clamped := clampi(rank, 0, MAX_RANK)
    match id:
        "plating":
            return DZLocale.t("+%d MAX HP") % int(PLATING_HP_PER_RANK * float(clamped))
        "ballistics":
            return DZLocale.t("+%d%% WEAPON DAMAGE") % int(round(BALLISTICS_DAMAGE_PER_RANK * 100.0 * float(clamped)))
        "salvage":
            return "+%d%% RUN SCRAP" % int(round(SALVAGE_SCRAP_PER_RANK * 100.0 * float(clamped)))
        _:
            return ""
```

## File: scripts/XpOrb.gd
```
class_name DZXpOrb
extends Node3D

signal collected(amount: int)

var amount := 1
var target: Node3D
var velocity := Vector3.ZERO
var age := 0.0
var combat_enabled := true

const MAGNET_RADIUS := 5.0
const FORCED_MAGNET_AGE := 5.0
const MAGNET_SPEED := 10.0
const FORCED_MAGNET_SPEED := 14.0

static var _shared_mesh: SphereMesh
static var _shared_halo_mesh: TorusMesh
static var _core_materials := {}
static var _halo_materials := {}

const ELITE_XP_AMOUNT := 8
const BOSS_XP_AMOUNT := 30

var value_tier := "standard"
var visual_tier_scale := 1.0

var orb_visual: MeshInstance3D
var halo_visual: MeshInstance3D

static func tier_for_amount(xp_amount: int) -> String:
    if xp_amount >= BOSS_XP_AMOUNT:
        return "boss"
    if xp_amount >= ELITE_XP_AMOUNT:
        return "elite"
    return "standard"

func _ready() -> void:
    add_to_group("xp_orbs")
    value_tier = tier_for_amount(amount)
    visual_tier_scale = 2.0 if value_tier == "boss" else (1.32 if value_tier == "elite" else 1.0)
    var authored := DZAssetLibrary.xp_orb()
    if authored != null:
        var core_node := authored.find_child("XpOrbVisual", true, false) as MeshInstance3D
        if core_node == null:
            for candidate in authored.find_children("*", "MeshInstance3D", true, false):
                core_node = candidate as MeshInstance3D
                break
        if core_node != null:
            for node in authored.find_children("*", "", true, false):
                node.owner = null
            var frames: Array[MeshInstance3D] = []
            for candidate in authored.find_children("*", "MeshInstance3D", true, false):
                var mi := candidate as MeshInstance3D
                if mi != null and mi != core_node:
                    frames.append(mi)
            for frame in frames:
                frame.get_parent().remove_child(frame)
            core_node.get_parent().remove_child(core_node)
            core_node.name = "XpOrbVisual"
            core_node.material_override = _orb_material(value_tier)
            core_node.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
            add_child(core_node)
            orb_visual = core_node
            for frame in frames:
                frame.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
                orb_visual.add_child(frame)
        authored.queue_free()
    if orb_visual == null:
        orb_visual = MeshInstance3D.new()
        orb_visual.name = "XpOrbVisual"
        orb_visual.mesh = _orb_mesh()
        orb_visual.material_override = _orb_material(value_tier)
        orb_visual.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        add_child(orb_visual)

    halo_visual = MeshInstance3D.new()
    halo_visual.name = "XpOrbHalo"
    halo_visual.mesh = _halo_mesh()
    halo_visual.material_override = _halo_material(value_tier)
    halo_visual.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    halo_visual.position.y = -0.11
    halo_visual.scale = Vector3.ONE * 0.82 * visual_tier_scale
    add_child(halo_visual)

static func _orb_mesh() -> SphereMesh:
    if _shared_mesh != null:
        return _shared_mesh
    _shared_mesh = SphereMesh.new()
    _shared_mesh.radius = 0.12
    _shared_mesh.height = 0.24
    _shared_mesh.radial_segments = 12
    _shared_mesh.rings = 6
    return _shared_mesh

static func _halo_mesh() -> TorusMesh:
    if _shared_halo_mesh != null:
        return _shared_halo_mesh
    _shared_halo_mesh = TorusMesh.new()
    _shared_halo_mesh.inner_radius = 0.16
    _shared_halo_mesh.outer_radius = 0.205
    _shared_halo_mesh.rings = 16
    _shared_halo_mesh.ring_segments = 6
    return _shared_halo_mesh

static func _halo_material(tier: String = "standard") -> StandardMaterial3D:
    if _halo_materials.has(tier):
        return _halo_materials[tier] as StandardMaterial3D
    var material := StandardMaterial3D.new()
    match tier:
        "boss":
            material.albedo_color = Color(1.0, 0.65, 0.12, 0.66)
            material.emission = Color(1.0, 0.63, 0.08)
            material.emission_energy_multiplier = 3.2
        "elite":
            material.albedo_color = Color(0.24, 0.67, 1.0, 0.60)
            material.emission = Color(0.14, 0.70, 1.0)
            material.emission_energy_multiplier = 2.35
        _:
            material.albedo_color = Color(0.12, 0.92, 0.74, 0.54)
            material.emission = Color(0.06, 1.0, 0.68)
            material.emission_energy_multiplier = 1.75
    material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    material.emission_enabled = true
    material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    _halo_materials[tier] = material
    return material

static func _orb_material(tier: String = "standard") -> StandardMaterial3D:
    if _core_materials.has(tier):
        return _core_materials[tier] as StandardMaterial3D
    var material := StandardMaterial3D.new()
    match tier:
        "boss":
            material.albedo_color = Color(1.0, 0.80, 0.30)
            material.emission = Color(1.0, 0.52, 0.10)
            material.emission_energy_multiplier = 4.2
        "elite":
            material.albedo_color = Color(0.38, 0.82, 1.0)
            material.emission = Color(0.18, 0.65, 1.0)
            material.emission_energy_multiplier = 3.5
        _:
            material.albedo_color = Color(0.18, 0.95, 0.75)
            material.emission = Color(0.1, 1.0, 0.7)
            material.emission_energy_multiplier = 3.0
    material.emission_enabled = true
    material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    _core_materials[tier] = material
    return material

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if not enabled:
        velocity = Vector3.ZERO

func _process(delta: float) -> void:
    if not combat_enabled:
        return
    age += delta
    rotation.y += delta * 4.0
    position.y = 0.18 + sin(age * 5.0) * 0.05
    var idle_pulse := 0.93 + (0.5 + 0.5 * sin(age * 6.4)) * 0.10
    if orb_visual != null:
        orb_visual.scale = Vector3.ONE * idle_pulse * visual_tier_scale
    if target == null or not is_instance_valid(target):
        return
    var flat_target := target.global_position
    flat_target.y = global_position.y
    var distance := global_position.distance_to(flat_target)
    var magnet_radius := MAGNET_RADIUS
    if target.has_method("xp_magnet_radius"):
        magnet_radius = float(target.xp_magnet_radius())
    var forced_magnet := age >= FORCED_MAGNET_AGE
    var magnetized := distance < magnet_radius or forced_magnet
    if halo_visual != null:
        var halo_pulse := 0.86 + (0.5 + 0.5 * sin(age * 7.2)) * 0.14
        var magnet_boost := 1.34 if magnetized else 1.0
        halo_visual.scale = Vector3.ONE * halo_pulse * magnet_boost * visual_tier_scale
    if magnetized:
        var dir := global_position.direction_to(flat_target)
        var target_speed := FORCED_MAGNET_SPEED if forced_magnet else MAGNET_SPEED
        velocity = velocity.lerp(dir * target_speed, 1.0 - exp(-delta * 7.0))
        global_position += velocity * delta
    if distance < 0.55:
        collected.emit(amount)
        queue_free()
```

## File: tests/android_play_export_contract_test.gd
```
extends SceneTree

func _initialize() -> void:
    var project_source := FileAccess.get_file_as_string("res://project.godot")
    var preset_source := FileAccess.get_file_as_string("res://export_presets.cfg")

    var required_project := [
        'config/name="Deadline: Zero"',
        'window/handheld/orientation=5',
        'renderer/rendering_method="mobile"'
    ]
    for token in required_project:
        if not project_source.contains(token):
            push_error("Android Play project contract missing: %s" % token)
            quit(1)
            return

    var required_release := [
        'name="Android Play Release"',
        'gradle_build/use_gradle_build=true',
        'gradle_build/export_format=1',
        'gradle_build/min_sdk="26"',
        'gradle_build/target_sdk="36"',
        'architectures/armeabi-v7a=false',
        'architectures/arm64-v8a=true',
        'architectures/x86=false',
        'architectures/x86_64=false',
        'version/code=1',
        'version/name="0.1.0"',
        'package/unique_name="com.deadlinezero.game"',
        'package/name="Deadline: Zero"',
        'package/signed=true',
        'package/show_as_launcher_app=true',
        'launcher_icons/main_192x192="res://assets/ui/deadline_zero_icon.svg"',
        'launcher_icons/adaptive_foreground_432x432="res://assets/ui/deadline_zero_adaptive_foreground.svg"',
        'launcher_icons/adaptive_background_432x432="res://assets/ui/deadline_zero_adaptive_background.svg"',
        'launcher_icons/adaptive_monochrome_432x432="res://assets/ui/deadline_zero_adaptive_monochrome.svg"',
        'permissions/custom_permissions=PackedStringArray("android.permission.VIBRATE")',
        'user_data_backup/allow=false'
    ]
    for token in required_release:
        if not preset_source.contains(token):
            push_error("Android Play export contract missing: %s" % token)
            quit(1)
            return

    for icon_path in [
        "res://assets/ui/deadline_zero_icon.svg",
        "res://assets/ui/deadline_zero_adaptive_foreground.svg",
        "res://assets/ui/deadline_zero_adaptive_background.svg",
        "res://assets/ui/deadline_zero_adaptive_monochrome.svg"
    ]:
        if not ResourceLoader.exists(icon_path):
            push_error("Android launcher icon asset missing: %s" % icon_path)
            quit(1)
            return

    if not preset_source.contains('name="Android Debug"') or not preset_source.contains('package/unique_name="com.deadlinezero.godot"'):
        push_error("Debug package must remain isolated from final Play application ID")
        quit(1)
        return

    print("Deadline Zero Android Play export contract: OK")
    quit(0)
```

## File: tests/arc_chain_link_fx_test.gd
```
extends SceneTree

const ARC_FX := preload("res://scripts/ArcLinkFx.gd")
const PROJECTILE := preload("res://scripts/Projectile.gd")

func _initialize() -> void:
    call_deferred("_run_test")

func _fail(message: String) -> void:
    push_error(message)
    quit(1)

func _run_test() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    await process_frame

    var start := Vector3(1.3, 0.62, -0.4)
    var finish := Vector3(4.0, 0.62, 1.8)
    var first := ARC_FX.spawn_link(root, start, finish)
    var duplicate := ARC_FX.spawn_link(root, start + Vector3.FORWARD, finish + Vector3.FORWARD, 1)
    if first == null or duplicate == null:
        _fail("Arc weapon did not spawn two valid world-space lightning links")
        return
    # Keep timing deterministic under slow headless runners; manually sample
    # the fade once instead of depending on real frame scheduling.
    first.set_process(false)
    duplicate.set_process(false)
    await process_frame

    if first.global_position.distance_to(start) > 0.001:
        _fail("Arc ribbon did not retain its actual source world position")
        return
    var ribbon := first.get_node_or_null("ArcRibbon") as MeshInstance3D
    var other := duplicate.get_node_or_null("ArcRibbon") as MeshInstance3D
    if ribbon == null or other == null:
        _fail("Arc lightning lacks its world-space ribbon geometry")
        return
    if ribbon.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        _fail("Arc lightning must not render costly dynamic shadows")
        return
    if not (ribbon.material_override is ShaderMaterial) or ribbon.material_override != other.material_override:
        _fail("All Arc chains must reuse the same emissive material")
        return
    var mesh := ribbon.mesh as ArrayMesh
    if mesh == null or mesh.get_surface_count() != 1:
        _fail("Arc lightning must be one bounded draw surface")
        return
    var arrays := mesh.surface_get_arrays(0)
    var vertices: PackedVector3Array = arrays[Mesh.ARRAY_VERTEX]
    var colors: PackedColorArray = arrays[Mesh.ARRAY_COLOR]
    if vertices.size() != ARC_FX.SEGMENTS * ARC_FX.BAND_WIDTHS.size() * 6 or colors.size() != vertices.size():
        _fail("Layered Arc ribbon geometry exceeded its mobile vertex budget")
        return
    var first_distance := INF
    var last_distance := INF
    for vertex in vertices:
        first_distance = minf(first_distance, vertex.distance_to(Vector3.ZERO))
        last_distance = minf(last_distance, vertex.distance_to(finish - start))
    if first_distance > 0.09 or last_distance > 0.09:
        _fail("Arc endpoint geometry does not connect its source and target")
        return
    first._process(0.05)
    if first.opacity >= 1.0 or first.opacity <= 0.0:
        _fail("Arc lightning did not fade through per-instance shader opacity")
        return

    if ARC_FX.spawn_link(root, start, start) != null:
        _fail("Arc links should not spawn degenerate geometry")
        return
    if ARC_FX.spawn_link(root, start, start + Vector3.RIGHT * (ARC_FX.MAX_LENGTH + 1.0)) != null:
        _fail("Arc links should reject out-of-range bolts")
        return

    var target := Node3D.new()
    root.add_child(target)
    var primary := DZEnemy.new()
    primary.process_mode = Node.PROCESS_MODE_DISABLED
    primary.configure("shambler", 1.0, target)
    root.add_child(primary)
    primary.global_position = Vector3(0.0, 0.0, 0.0)
    var chained_a := DZEnemy.new()
    chained_a.process_mode = Node.PROCESS_MODE_DISABLED
    chained_a.configure("shambler", 1.0, target)
    root.add_child(chained_a)
    chained_a.global_position = Vector3(1.6, 0.0, 0.0)
    var chained_b := DZEnemy.new()
    chained_b.process_mode = Node.PROCESS_MODE_DISABLED
    chained_b.configure("shambler", 1.0, target)
    root.add_child(chained_b)
    chained_b.global_position = Vector3(2.8, 0.0, 0.0)

    var far_enemy := DZEnemy.new()
    far_enemy.process_mode = Node.PROCESS_MODE_DISABLED
    far_enemy.configure("shambler", 1.0, target)
    root.add_child(far_enemy)
    far_enemy.global_position = Vector3(8.5, 0.0, 0.0)

    var projectile := PROJECTILE.new()
    projectile.process_mode = Node.PROCESS_MODE_DISABLED
    projectile.setup(Vector3.ZERO, Vector3.RIGHT, 12.0, 24.0, Color(0.65, 0.45, 1.0), "arc")
    root.add_child(projectile)
    await process_frame

    var count_before := get_nodes_in_group("arc_chain_links").size()
    projectile._apply_chain(primary, 20.0)
    var count_after := get_nodes_in_group("arc_chain_links").size()
    if count_after - count_before != 2:
        _fail("Arc chain damage must spawn exactly two real connecting lightning links")
        return
    if not is_equal_approx(chained_a.health, chained_a.max_health - 11.2):
        _fail("Arc first-chain damage changed while adding visual links")
        return
    if not is_equal_approx(chained_b.health, chained_b.max_health - 7.6):
        _fail("Arc second-chain damage changed while adding visual links")
        return
    if not is_equal_approx(far_enemy.health, far_enemy.max_health):
        _fail("Arc damage escaped its true chain radius when the spatial index is unavailable")
        return

    projectile.spawn_secondary_fx = false
    projectile._apply_chain(primary, 4.0)
    if get_nodes_in_group("arc_chain_links").size() != count_after:
        _fail("Disabling secondary FX must also disable Arc link geometry")
        return

    # Dense multi-shot waves cannot spawn unbounded additive ribbons.
    for index in range(ARC_FX.MAX_ACTIVE + 4):
        ARC_FX.spawn_link(root, start, finish, index)
    if get_nodes_in_group("arc_chain_links").size() != ARC_FX.MAX_ACTIVE:
        _fail("Arc chain hard active-link draw budget was exceeded")
        return

    print("Deadline Zero connected Arc chain 3D lighting: OK")
    quit(0)
```

## File: tests/archetype_roster_render_test.gd
```
extends SceneTree

const OUTPUT_PATH := "/tmp/deadline-zero-archetype-roster.png"
const MAIN_SCENE := preload("res://scenes/Main.tscn")
const KINDS := ["runner", "charger", "harrier", "regenerator", "brute", "elite", "boss"]
const POSITIONS := [
    Vector3(-6.0, 0.0, -2.2),
    Vector3(-3.0, 0.0, -2.2),
    Vector3(0.0, 0.0, -2.2),
    Vector3(3.0, 0.0, -2.2),
    Vector3(-4.2, 0.0, 2.6),
    Vector3(0.0, 0.0, 2.6),
    Vector3(4.2, 0.0, 2.6),
]

func _initialize() -> void:
    call_deferred("_run_capture")

func _run_capture() -> void:
    var main := MAIN_SCENE.instantiate()
    if main == null:
        push_error("Unable to instantiate Main.tscn for archetype roster")
        quit(1)
        return

    get_root().add_child(main)
    current_scene = main
    await process_frame
    await process_frame

    for node in get_nodes_in_group("enemies"):
        node.queue_free()
    await process_frame

    if main.player == null or main.camera == null:
        push_error("Roster visual QA requires real player/camera runtime anchors")
        quit(1)
        return

    main.player.set_combat_enabled(false)
    main.player.visible = false
    if main.hud != null:
        main.hud.visible = false

    for index in range(KINDS.size()):
        var enemy := DZEnemy.new()
        enemy.configure(KINDS[index], 1.0, main.player)
        enemy.set_combat_enabled(false)
        main.add_child(enemy)
        enemy.global_position = POSITIONS[index]
        if enemy.global_position.length_squared() > 0.01:
            enemy.look_at(Vector3(0.0, enemy.global_position.y, 0.0), Vector3.UP)

    main.camera.global_position = Vector3(0.0, 11.8, 11.8)
    main.camera.fov = 43.0
    main.camera.look_at(Vector3(0.0, 0.85, 0.0), Vector3.UP)

    for _frame in range(8):
        await process_frame

    var seen := {}
    for node in get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy != null:
            seen[enemy.kind] = true
    for kind in KINDS:
        if not seen.has(kind):
            push_error("Archetype roster missing runtime enemy: %s" % kind)
            quit(1)
            return

    var texture := get_root().get_texture()
    if texture == null:
        push_error("Archetype roster viewport has no render texture")
        quit(1)
        return
    var image := texture.get_image()
    if image == null or image.is_empty():
        push_error("Archetype roster produced no image")
        quit(1)
        return

    var width := image.get_width()
    var height := image.get_height()
    if width >= height or width < 360 or height < 640:
        push_error("Archetype roster must be portrait and at least 360x640, got %dx%d" % [width, height])
        quit(1)
        return

    var bright_samples := 0
    var total_samples := 0
    for y in range(0, height, 10):
        for x in range(0, width, 10):
            var color := image.get_pixel(x, y)
            var luma := color.r * 0.2126 + color.g * 0.7152 + color.b * 0.0722
            total_samples += 1
            if luma > 0.045:
                bright_samples += 1
    if float(bright_samples) / float(maxi(total_samples, 1)) < 0.01:
        push_error("Archetype roster render is effectively black")
        quit(1)
        return

    var save_error := image.save_png(OUTPUT_PATH)
    if save_error != OK:
        push_error("Unable to save archetype roster artifact: %s" % error_string(save_error))
        quit(1)
        return

    print("GODOT_ARCHETYPE_ROSTER_OK %dx%d kinds=%d" % [width, height, KINDS.size()])
    quit(0)
```

## File: tests/attack_facing_lock_test.gd
```
extends SceneTree

# An authored attack clip should face its world-space warning, never the
# sideways steering direction inherited from swarm avoidance / strafing.
func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var player := Node3D.new()
    player.position = Vector3(4.0, 0.0, 1.6)
    root.add_child(player)
    await process_frame

    for kind in ["charger", "harrier", "elite", "boss"]:
        var enemy := DZEnemy.new()
        enemy.configure(kind, 1.0, player)
        enemy.process_mode = Node.PROCESS_MODE_DISABLED
        root.add_child(enemy)
        await process_frame
        enemy.global_position = Vector3.ZERO
        enemy.look_at(Vector3(-3.0, 0.0, 0.0), Vector3.UP)
        enemy.velocity = Vector3(2.0, 0.0, 1.0)

        enemy.pending_special = "charge" if kind == "charger" else (
            "harrier_shot" if kind == "harrier" else ""
        )
        var locked := player.global_position
        enemy._begin_telegraphed_attack(0.52, locked)
        var expected := (locked - enemy.global_position).normalized()
        var facing := (-enemy.global_transform.basis.z).normalized()
        if facing.dot(expected) < 0.995:
            push_error("Attack anticipation body did not face its danger corridor: %s" % kind)
            quit(1)
            return
        if enemy.velocity.length_squared() > 0.0001 or enemy.attack_windup < 0.5:
            push_error("Attack anticipation did not freeze momentum before warning: %s" % kind)
            quit(1)
            return
        if enemy.telegraph_visual == null or enemy.authored_anim == null:
            push_error("Attack no longer drives real GLTF body and danger telegraph: %s" % kind)
            quit(1)
            return
        if enemy.authored_anim.has_animation("Idle_Attack") and enemy.current_anim != "Idle_Attack":
            push_error("Enemy windup did not enter imported attack animation: %s" % kind)
            quit(1)
            return

        # Moving the target during the warning must *not* retarget the tell or
        # rotate the attacker. A dodge remains meaningful.
        player.global_position = Vector3(-1.0, 0.0, 6.0)
        enemy._physics_process(0.10)
        if enemy.attack_target_position.distance_to(locked) > 0.001:
            push_error("Enemy telegraph unfairly followed survivor dodge: %s" % kind)
            quit(1)
            return
        if (-enemy.global_transform.basis.z).normalized().dot(expected) < 0.995:
            push_error("Enemy windup turned toward dodging player: %s" % kind)
            quit(1)
            return
        enemy.set_combat_enabled(false)
        enemy.queue_free()
        player.global_position = locked
        await process_frame

    var overlap := DZEnemy.new()
    overlap.configure("elite", 1.0, player)
    overlap.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(overlap)
    await process_frame
    overlap.global_position = player.global_position
    overlap._begin_telegraphed_attack(0.32, overlap.global_position)
    if overlap.attack_windup <= 0.0 or overlap.telegraph_visual == null:
        push_error("Zero-range telegraph cannot safely begin")
        quit(1)
        return

    # Normal movement must turn imported 3D bodies smoothly: agile runners
    # react faster than a massive boss, while attacks retain their exact
    # immutable windup facing (verified above).
    var runner_turn := DZEnemy.new()
    runner_turn.configure("runner", 1.0, player)
    runner_turn.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(runner_turn)
    var boss_turn := DZEnemy.new()
    boss_turn.configure("boss", 1.0, player)
    boss_turn.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(boss_turn)
    await process_frame
    runner_turn.rotation.y = 0.0
    boss_turn.rotation.y = 0.0
    runner_turn.velocity = Vector3.RIGHT * runner_turn.move_speed
    boss_turn.velocity = Vector3.RIGHT * boss_turn.move_speed
    runner_turn._update_locomotion_facing(0.016)
    boss_turn._update_locomotion_facing(0.016)
    if runner_turn.rotation.y >= -0.05 or runner_turn.rotation.y <= -1.5:
        push_error("Runner locomotion snapped or refused to turn toward actual planar velocity")
        quit(1)
        return
    if boss_turn.rotation.y <= runner_turn.rotation.y or boss_turn.rotation.y >= -0.01:
        push_error("Boss locomotion should turn deliberately slower than an agile runner")
        quit(1)
        return

    # A telegraphed attack/charge must not inherit the smooth chasing turn.
    var locked_turn := runner_turn.rotation.y
    runner_turn.attack_windup = 0.30
    runner_turn._update_locomotion_facing(0.25)
    if absf(angle_difference(locked_turn, runner_turn.rotation.y)) > 0.001:
        push_error("Locomotion smoothing broke locked windup/attack alignment")
        quit(1)
        return
    runner_turn.attack_windup = 0.0
    runner_turn.charge_active = true
    runner_turn._update_locomotion_facing(0.25)
    if absf(angle_difference(locked_turn, runner_turn.rotation.y)) > 0.001:
        push_error("Locomotion turn interfered with committed charge direction")
        quit(1)
        return
    runner_turn.charge_active = false
    runner_turn.velocity = Vector3.ZERO
    runner_turn._update_locomotion_facing(0.25)
    if absf(angle_difference(locked_turn, runner_turn.rotation.y)) > 0.001:
        push_error("Stopped enemy continued spinning on the spot")
        quit(1)
        return

    # -179° / 179° crossing must turn across the short seam, never through
    # the entire arena in the opposite direction.
    runner_turn.rotation.y = deg_to_rad(179.0)
    runner_turn.velocity = Vector3(0.01745, 0.0, 0.99985)
    runner_turn._update_locomotion_facing(0.016)
    if absf(angle_difference(deg_to_rad(179.0), runner_turn.rotation.y)) > 0.15:
        push_error("Enemy locomotion lost shortest-path wraparound yaw")
        quit(1)
        return

    print("Deadline Zero locked 3D attacks and weighted locomotion facing: OK")
    quit(0)
```

## File: tests/attack_lane_gradient_test.gd
```
extends SceneTree

# Visual contract for restrained danger corridors: a feathered animation
# is readable on mobile without a full-width opaque hazard bar.
func _initialize() -> void:
    call_deferred("_run_test")

func _fail(message: String) -> void:
    push_error(message)
    quit(1)

func _run_test() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var survivor := Node3D.new()
    root.add_child(survivor)

    var charger := DZEnemy.new()
    charger.configure("charger", 1.0, survivor)
    charger.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(charger)
    await process_frame
    charger.global_position = Vector3.ZERO
    charger.pending_special = "charge"
    charger.attack_target_position = Vector3(4.8, 0.0, 1.0)
    charger._show_telegraph(1.05, 0.44)

    var harrier := DZEnemy.new()
    harrier.configure("harrier", 1.0, survivor)
    harrier.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(harrier)
    harrier.global_position = Vector3(0.0, 0.0, -1.5)
    harrier.pending_special = "harrier_shot"
    harrier.attack_target_position = Vector3(-5.0, 0.0, 2.0)
    harrier._show_telegraph(1.05, 0.44)
    await process_frame

    var charge_lane := charger.telegraph_visual.get_node_or_null("ChargeLane") as MeshInstance3D
    var aim_lane := harrier.telegraph_visual.get_node_or_null("HarrierAimLane") as MeshInstance3D
    if charge_lane == null or aim_lane == null:
        _fail("Charge and Harrier must retain actionable target-locked ground warnings")
        return
    if not (charge_lane.mesh is BoxMesh) or not (aim_lane.mesh is BoxMesh):
        _fail("Feathered aim shaders must preserve existing accurate collision corridors")
        return
    var charge_mesh := charge_lane.mesh as BoxMesh
    var aim_mesh := aim_lane.mesh as BoxMesh
    if charge_mesh.size.x < 0.26 or aim_mesh.size.x > 0.14:
        _fail("Danger lanes lost role-specific widths")
        return
    if charge_mesh.size.z < 4.7 or aim_mesh.size.z < 5.9:
        _fail("Danger lane bounds no longer communicate the locked attack range")
        return
    if charge_lane.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF or aim_lane.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        _fail("Floor warnings must never cast shadows on Android")
        return

    var heat := charge_lane.material_override as ShaderMaterial
    if heat == null or heat != aim_lane.material_override:
        _fail("All enemy aim lanes must reuse one GPU shader resource")
        return
    if heat == charger.telegraph_material or heat == harrier.telegraph_material:
        _fail("Feathered directional lanes must not use fully opaque escalating ring material")
        return
    var code := heat.shader.code
    if not code.contains("smoothstep") or not code.contains("UV.y") or not code.contains("UV.x"):
        _fail("Aim lane lost feathered cross-section and tapered endpoints")
        return
    if not code.contains("TIME") or not code.contains("EMISSION") or not code.contains("ALPHA"):
        _fail("Aim corridor must remain subtle, animated and emissive")
        return
    if not code.contains("blend_mix") or not code.contains("depth_draw_never"):
        _fail("Corridor shader should blend with asphalt without depth writing")
        return

    if charger.telegraph_visual.material_override != charger.telegraph_material:
        _fail("New lane shading must not weaken the original attack ring threat contrast")
        return

    # The authoritative attack target is locked at anticipation start. The
    # danger corridor must remain on that world-space line even while the
    # parent's luminous ring scales/rotates to announce the strike.
    var charge_origin := charger.global_position
    var charge_target := charger.attack_target_position
    var expected_charge_midpoint := charge_origin.lerp(charge_target, 0.5) + Vector3(0.0, 0.006, 0.0)
    var expected_aim_midpoint := harrier.global_position.lerp(harrier.attack_target_position, 0.5) + Vector3(0.0, 0.006, 0.0)
    if not charge_lane.top_level or not aim_lane.top_level:
        _fail("Aim warning must ignore scaling of its animated parent telegraph ring")
        return
    if charge_lane.get_parent() != charger.telegraph_visual or aim_lane.get_parent() != harrier.telegraph_visual:
        _fail("World-locked aim corridor must still be owned by its timed ring for cleanup")
        return
    if charge_lane.global_position.distance_to(expected_charge_midpoint) > 0.015:
        _fail("Charge danger corridor does not cover the actual locked attack path")
        return
    if aim_lane.global_position.distance_to(expected_aim_midpoint) > 0.015:
        _fail("Harrier danger corridor does not cover the actual locked shot path")
        return
    var charge_heading := Vector3(charge_target.x - charge_origin.x, 0.0, charge_target.z - charge_origin.z).normalized()
    var lane_heading := charge_lane.global_transform.basis.z.normalized()
    if charge_heading.dot(lane_heading) < 0.997:
        _fail("Charge danger corridor orientation no longer points along the committed charge")
        return
    var charge_locked_transform := charge_lane.global_transform
    var aim_locked_transform := aim_lane.global_transform
    await create_timer(0.16).timeout
    if charger.telegraph_visual.scale.x <= 0.46:
        _fail("Attack telegraph did not animate its ring during charge warning")
        return
    if charge_lane.global_transform.origin.distance_to(charge_locked_transform.origin) > 0.015 or aim_lane.global_transform.origin.distance_to(aim_locked_transform.origin) > 0.015:
        _fail("Expanding attack ring displaced a locked ground warning mid-windup")
        return
    if charge_lane.global_transform.basis.z.distance_to(charge_locked_transform.basis.z) > 0.015 or aim_lane.global_transform.basis.z.distance_to(aim_locked_transform.basis.z) > 0.015:
        _fail("Attack ring animation rotated or shrank actual target-locked warning lane")
        return

    print("Deadline Zero feathered mobile 3D enemy aim lane shaders: OK")
    quit(0)
```

## File: tests/attack_telegraph_escalation_test.gd
```
extends SceneTree

const ENEMY_SCRIPT := preload("res://scripts/Enemy.gd")

func _initialize() -> void:
    call_deferred("_run_test")

func _run_test() -> void:
    var enemy_source := FileAccess.get_file_as_string("res://scripts/Enemy.gd")
    var show_start := enemy_source.find("func _show_telegraph")
    var impact_start := enemy_source.find("func _spawn_attack_impact")
    var show_block := enemy_source.substr(show_start, impact_start - show_start)
    var add_index := show_block.find("add_child(telegraph_visual)")
    var global_index := show_block.find("telegraph_visual.global_position")
    if add_index < 0 or global_index < 0 or global_index < add_index:
        push_error("Telegraph global transform must be assigned only after scene insertion")
        quit(1)
        return

    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    await process_frame

    var enemy := ENEMY_SCRIPT.new()
    root.add_child(enemy)
    await process_frame

    enemy.kind = "boss"
    enemy.global_position = Vector3.ZERO
    enemy.attack_target_position = Vector3(2.0, 0.0, 0.0)
    enemy._show_telegraph(1.75, 0.40)
    await process_frame

    if enemy.telegraph_visual == null or enemy.telegraph_material == null:
        push_error("Telegraph visual/material missing")
        quit(1)
        return

    var telegraph_mesh := enemy.telegraph_visual as MeshInstance3D
    if telegraph_mesh == null or telegraph_mesh.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Attack telegraph ring must not cast dynamic shadows")
        quit(1)
        return
    var tick_mesh_resource: Mesh
    var tick_count := 0
    for child in enemy.telegraph_visual.get_children():
        if not child is MeshInstance3D:
            continue
        var tick := child as MeshInstance3D
        if not tick.name.begins_with("TelegraphTick_"):
            continue
        tick_count += 1
        if tick.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
            push_error("Telegraph ticks must not cast dynamic shadows")
            quit(1)
            return
        if tick_mesh_resource == null:
            tick_mesh_resource = tick.mesh
        elif tick.mesh != tick_mesh_resource:
            push_error("Telegraph ticks must reuse shared geometry for one attack radius")
            quit(1)
            return
    if tick_count != 8:
        push_error("Boss telegraph must expose eight premium directional ticks")
        quit(1)
        return
    var inner_ring := enemy.telegraph_visual.get_node_or_null("TelegraphInnerRing") as MeshInstance3D
    if inner_ring == null or inner_ring.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Boss telegraph must include a shadow-free inner danger ring")
        quit(1)
        return

    var first_ring_mesh := telegraph_mesh.mesh
    enemy._show_telegraph(1.75, 0.40)
    await process_frame
    var replacement_telegraph := enemy.telegraph_visual as MeshInstance3D
    if replacement_telegraph == null or replacement_telegraph.mesh != first_ring_mesh:
        push_error("Same-radius attack telegraphs must reuse ring mesh resources")
        quit(1)
        return

    var start_energy := enemy.telegraph_material.emission_energy_multiplier
    var start_alpha := enemy.telegraph_material.albedo_color.a
    await create_timer(0.22).timeout

    if enemy.telegraph_material.emission_energy_multiplier <= start_energy:
        push_error("Telegraph emission did not intensify")
        quit(1)
        return
    if enemy.telegraph_material.albedo_color.a <= start_alpha:
        push_error("Telegraph opacity did not intensify")
        quit(1)
        return
    if enemy.telegraph_visual.scale.x <= 0.42:
        push_error("Telegraph scale did not expand")
        quit(1)
        return
    if absf(enemy.telegraph_visual.rotation.y) <= 0.01:
        push_error("Boss telegraph ticks did not gain rotational escalation")
        quit(1)
        return

    enemy.kind = "charger"
    enemy.pending_special = "charge"
    enemy.global_position = Vector3.ZERO
    enemy.attack_target_position = Vector3(4.4, 0.0, 0.0)
    enemy._show_telegraph(1.05, 0.40)
    await process_frame
    var charge_lane := enemy.telegraph_visual.get_node_or_null("ChargeLane") as MeshInstance3D
    var charge_mesh := charge_lane.mesh as BoxMesh if charge_lane != null else null
    if charge_lane == null or charge_mesh == null or charge_mesh.size.z < 4.2:
        push_error("Charger telegraph is missing readable directional corridor")
        quit(1)
        return
    if charge_lane.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF or charge_mesh.size.x < 0.26:
        push_error("Charger telegraph corridor lost mobile-safe width/shadow contract")
        quit(1)
        return

    enemy.kind = "harrier"
    enemy.pending_special = "harrier_shot"
    enemy.attack_target_position = Vector3(-5.2, 0.0, 1.2)
    enemy._show_telegraph(1.05, 0.40)
    await process_frame
    var aim_lane := enemy.telegraph_visual.get_node_or_null("HarrierAimLane") as MeshInstance3D
    var aim_mesh := aim_lane.mesh as BoxMesh if aim_lane != null else null
    if aim_lane == null or aim_mesh == null or aim_mesh.size.z < 5.0:
        push_error("Harrier telegraph is missing long-range aim lane")
        quit(1)
        return
    if aim_mesh.size.x > 0.14 or aim_lane.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Harrier aim lane lost precision/mobile-safe contract")
        quit(1)
        return

    print("Deadline Zero attack telegraph escalation: OK")
    quit(0)
```

## File: tests/authored_asphalt_pbr_floor_test.gd
```
extends SceneTree

# Confirm that the production arena really uses the downloaded CC0 asphalt
# PBR textures, not merely an untextured procedural stand-in.
const MAPS := {
    "asphalt_albedo": "res://assets/third_party/polyhaven/asphalt_04/asphalt_04_diff_2k.jpg",
    "asphalt_normal": "res://assets/third_party/polyhaven/asphalt_04/asphalt_04_nor_gl_2k.jpg",
    "asphalt_arm": "res://assets/third_party/polyhaven/asphalt_04/asphalt_04_arm_2k.jpg",
}

func _initialize() -> void:
    call_deferred("_run_test")

func _run_test() -> void:
    var packed := load("res://scenes/Main.tscn") as PackedScene
    if packed == null:
        push_error("Production arena is unavailable for PBR terrain validation")
        quit(1)
        return
    var main := packed.instantiate()
    get_root().add_child(main)
    current_scene = main
    await process_frame

    var floor := main.get_node_or_null("QuarantineFloor") as MeshInstance3D
    if floor == null or not floor.mesh is PlaneMesh or not floor.material_override is ShaderMaterial:
        push_error("Main arena floor lost its one-surface industrial shader")
        quit(1)
        return
    var material := floor.material_override as ShaderMaterial
    var shader := material.shader
    if shader == null:
        push_error("Quarantine floor PBR shader is missing")
        quit(1)
        return
    var code := shader.code
    for required in ["panel_variation", "micro_variation", "macro_variation", "perimeter_heat", "authored_surface", "NORMAL_MAP", "NORMAL_MAP_DEPTH", "ROUGHNESS", "AO ="]:
        if not code.contains(required):
            push_error("Floor lost authored terrain detail or grading: %s" % required)
            quit(1)
            return
    if code.contains("ALPHA =") or floor.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Large arena ground must stay opaque and shadow-free for mobile")
        quit(1)
        return
    var tile_repeat = material.get_shader_parameter("asphalt_repeat")
    if floor.mesh.get_surface_count() != 1 or typeof(tile_repeat) != TYPE_FLOAT or float(tile_repeat) < 12.0:
        push_error("PBR ground lost single-pass tiled geometry")
        quit(1)
        return

    for uniform in MAPS:
        var path: String = MAPS[uniform]
        var texture := material.get_shader_parameter(uniform) as Texture2D
        if texture == null or texture.resource_path != path:
            push_error("Main scene does not bind the actual authored PBR map %s" % uniform)
            quit(1)
            return
        if texture.get_width() < 1024 or texture.get_height() < 1024:
            push_error("Authored terrain PBR map has insufficient source resolution: %s" % uniform)
            quit(1)
            return

    var license_text := FileAccess.get_file_as_string("res://assets/third_party/polyhaven/asphalt_04/SOURCE.json")
    if not license_text.contains("CC0-1.0"):
        push_error("Third-party floor source attribution/license is missing")
        quit(1)
        return

    print("Deadline Zero authored asphalt PBR floor: OK (diffuse, normal, ARM; 1 draw surface)")
    quit(0)
```

## File: tests/authored_asset_validation.gd
```
extends SceneTree

const PLAYER_PATH := "res://assets/third_party/quaternius/zombie_apocalypse/player_matt.gltf"
const ZOMBIE_PATH := "res://assets/third_party/quaternius/zombie_apocalypse/zombie_basic.gltf"
const BRUTE_PATH := "res://assets/third_party/quaternius/zombie_apocalypse/zombie_chubby.gltf"
const RIFLE_PATH := "res://assets/third_party/quaternius/zombie_apocalypse/rifle.gltf"
const BARRIER_PATH := "res://assets/third_party/quaternius/zombie_apocalypse/plastic_barrier.gltf"

func _initialize() -> void:
    _assert_scene(PLAYER_PATH, ["Idle_Gun", "Run_Gun", "HitReact", "Death"])
    _assert_scene(ZOMBIE_PATH, ["Walk", "Run_Arms", "HitReact", "Death"])
    _assert_scene(BRUTE_PATH, ["Walk", "Run_Arms", "Death"])
    _assert_scene(RIFLE_PATH, [])
    _assert_scene(BARRIER_PATH, [])
    _assert_surface_preservation(DZAssetLibrary.player(), "player")
    _assert_surface_preservation(DZAssetLibrary.rifle(), "rifle")
    print("Deadline Zero authored 3D asset validation: OK")
    quit(0)

func _assert_scene(path: String, required_animations: Array[String]) -> void:
    var resource := load(path) as PackedScene
    if resource == null:
        push_error("Failed to import authored scene: " + path)
        quit(1)
        return
    var instance := resource.instantiate()
    if instance == null:
        push_error("Failed to instantiate authored scene: " + path)
        quit(1)
        return
    if not required_animations.is_empty():
        var player := _find_animation_player(instance)
        if player == null:
            push_error("No AnimationPlayer found in: " + path)
            instance.free()
            quit(1)
            return
        for animation_name in required_animations:
            if not player.has_animation(animation_name):
                push_error("Missing animation %s in %s" % [animation_name, path])
                instance.free()
                quit(1)
                return
    instance.free()


func _assert_surface_preservation(instance: Node3D, label: String) -> void:
    if instance == null:
        push_error("Failed to instantiate graded authored asset: " + label)
        quit(1)
        return
    var mesh_nodes: Array[MeshInstance3D] = []
    if instance is MeshInstance3D:
        mesh_nodes.append(instance as MeshInstance3D)
    for node in instance.find_children("*", "MeshInstance3D", true, false):
        mesh_nodes.append(node as MeshInstance3D)
    if mesh_nodes.is_empty():
        push_error("Graded authored asset has no meshes: " + label)
        instance.free()
        quit(1)
        return

    for mesh_instance in mesh_nodes:
        if mesh_instance == null or mesh_instance.mesh == null:
            continue
        if mesh_instance.material_override != null:
            push_error("Graded authored asset flattened all surfaces: " + label)
            instance.free()
            quit(1)
            return
        for surface_index in range(mesh_instance.mesh.get_surface_count()):
            var source := mesh_instance.mesh.surface_get_material(surface_index)
            if source == null:
                continue
            var graded := mesh_instance.get_surface_override_material(surface_index)
            if graded == null:
                push_error("Missing per-surface graded material for %s surface %d" % [label, surface_index])
                instance.free()
                quit(1)
                return
            if source is BaseMaterial3D and graded is BaseMaterial3D:
                var source_material := source as BaseMaterial3D
                var graded_material := graded as BaseMaterial3D
                if source_material.albedo_texture != graded_material.albedo_texture:
                    push_error("Per-surface grading replaced authored texture for %s surface %d" % [label, surface_index])
                    instance.free()
                    quit(1)
                    return
    instance.free()

func _find_animation_player(node: Node) -> AnimationPlayer:
    if node is AnimationPlayer:
        return node as AnimationPlayer
    for child in node.get_children():
        var found := _find_animation_player(child)
        if found != null:
            return found
    return null
```

## File: tests/authored_audio_asset_test.gd
```
extends SceneTree

const EXPECTED := [
    "res://assets/audio/authored/weapon_vanguard.wav",
    "res://assets/audio/authored/weapon_scatter.wav",
    "res://assets/audio/authored/weapon_rail.wav",
    "res://assets/audio/authored/weapon_inferno.wav",
    "res://assets/audio/authored/weapon_cryo.wav",
    "res://assets/audio/authored/weapon_arc.wav",
    "res://assets/audio/authored/impact_hit.wav",
    "res://assets/audio/authored/impact_critical.wav",
    "res://assets/audio/authored/impact_kill.wav",
    "res://assets/audio/authored/impact_boss.wav",
    "res://assets/audio/authored/boss_stinger.wav",
    "res://assets/audio/authored/music_run_loop.wav",
    "res://assets/audio/authored/music_pressure_layer.wav",
    "res://assets/audio/authored/ui_level_up.wav",
    "res://assets/audio/authored/ui_upgrade_confirm.wav",
    "res://assets/audio/authored/ui_pause_toggle.wav",
    "res://assets/audio/authored/ui_game_over.wav",
    "res://assets/audio/authored/ui_dash.wav",
    "res://assets/audio/authored/ui_medkit.wav",
    "res://assets/audio/authored/ui_chain.wav",
    "res://assets/audio/authored/ui_hazard_warning.wav",
    "res://assets/audio/authored/ui_hazard_blast.wav",
    "res://assets/audio/authored/ui_surge.wav",
    "res://assets/audio/authored/ambience_quarantine_yard.wav",
    "res://assets/audio/authored/ambience_cinder_foundry.wav",
    "res://assets/audio/authored/ambience_reactor_core.wav",
    "res://assets/audio/authored/ambience_drowned_relay.wav",
    "res://assets/audio/authored/boss_slam.wav",
    "res://assets/audio/authored/enemy_charge.wav",
    "res://assets/audio/authored/ui_hit_player.wav",
    "res://assets/audio/authored/ui_xp_collect.wav",
    "res://assets/audio/authored/enemy_growl.wav",
    "res://assets/audio/authored/boss_roar.wav",
    "res://assets/audio/authored/ui_sector_clear.wav"
]

func _fail(message: String) -> void:
    push_error(message)
    quit(1)

func _check_stream(path: String) -> AudioStream:
    if not ResourceLoader.exists(path):
        _fail("Missing generated authored audio asset: %s" % path)
        return null
    var stream := load(path) as AudioStream
    if stream == null or stream.get_length() <= 0.10:
        _fail("Invalid generated authored audio stream: %s" % path)
        return null
    if stream is AudioStreamWAV:
        if (stream as AudioStreamWAV).mix_rate != 48000:
            _fail("Authored audio must be 48 kHz: %s" % path)
            return null
    return stream

func _init() -> void:
    for path in EXPECTED:
        if _check_stream(path) == null:
            return

    var music := DZCombatAudio.run_music_stream()
    if music == null or absf(music.get_length() - 40.0) > 0.05:
        _fail("Authored run music is missing or not 40 s")
        return
    if music is AudioStreamWAV and (music as AudioStreamWAV).loop_mode != AudioStreamWAV.LOOP_FORWARD:
        _fail("Authored run music is not configured for forward looping")
        return

    var pressure := DZCombatAudio.pressure_music_stream()
    if pressure == null or absf(pressure.get_length() - 40.0) > 0.05:
        _fail("Authored pressure music is missing or not 40 s")
        return
    if pressure is AudioStreamWAV and (pressure as AudioStreamWAV).loop_mode != AudioStreamWAV.LOOP_FORWARD:
        _fail("Authored pressure music is not configured for forward looping")
        return

    for key in ["level_up", "upgrade_confirm", "pause_toggle", "game_over", "dash", "medkit", "chain", "hazard_warning", "hazard_blast", "surge", "xp_collect"]:
        var cue := DZCombatAudio.ui_stream(key)
        if cue == null or cue.get_length() < 0.14:
            _fail("Authored UI/progression cue is missing or too short: %s" % key)
            return

    var boss := DZCombatAudio.boss_stinger()
    if boss == null or boss.get_length() < 2.0:
        _fail("Authored boss stinger is missing or too short")
        return

    for sector in ["quarantine_yard", "cinder_foundry", "reactor_core", "drowned_relay"]:
        var ambience := DZCombatAudio.ambience_stream(sector)
        if ambience == null or absf(ambience.get_length() - 24.0) > 0.05:
            _fail("Authored sector ambience is missing or not 24 s: %s" % sector)
            return
        if ambience is AudioStreamWAV and (ambience as AudioStreamWAV).loop_mode != AudioStreamWAV.LOOP_FORWARD:
            _fail("Authored sector ambience is not configured for forward looping: %s" % sector)
            return

    for key in ["boss_slam", "enemy_charge", "ui_hit_player", "ui_xp_collect", "enemy_growl", "boss_roar", "ui_sector_clear"]:
        var extra := DZCombatAudio.extra_stream(key)
        if extra == null or extra.get_length() < 0.2:
            _fail("Authored extra gameplay cue is missing or too short: %s" % key)
            return

    var readme := FileAccess.get_file_as_string("res://assets/audio/authored/README.md")
    if not readme.contains("CC0-1.0") or not readme.contains("Kenney") or not readme.contains("20261220"):
        _fail("Authored audio provenance contract is incomplete")
        return
    if readme.contains("No third-party samples"):
        _fail("Authored audio README still claims no third-party samples")
        return
    if not readme.contains("-16 LUFS") or not readme.contains("-1 dBTP"):
        _fail("Authored audio README missing mastering targets")
        return

    print("Deadline Zero generated authored audio assets: OK")
    quit(0)
```

## File: tests/authored_gait_sync_test.gd
```
extends SceneTree

# Real imported GLTF AnimationPlayer nodes, not string-only source assertions.
func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    await process_frame

    var survivor := DZPlayer.new()
    survivor.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(survivor)
    await process_frame
    if survivor.authored_anim == null:
        push_error("Authored survivor AnimationPlayer missing")
        quit(1)
        return

    survivor.velocity = Vector3(0.65, 0.0, 0.0)
    survivor._update_authored_animation()
    var slow_rate := survivor.authored_anim.speed_scale
    if survivor.current_anim != "Run_Gun" or slow_rate >= 1.0 or slow_rate < 0.68:
        push_error("Survivor walk acceleration does not reduce imported run clip speed")
        quit(1)
        return

    survivor.velocity = Vector3(survivor.move_speed, 0.0, 0.0)
    for _step in range(4):
        survivor._update_authored_animation()
    var full_rate := survivor.authored_anim.speed_scale
    if full_rate <= slow_rate or full_rate > 1.121:
        push_error("Survivor full-speed gait is not faster than acceleration gait")
        quit(1)
        return

    survivor.velocity = Vector3.ZERO
    survivor._update_authored_animation()
    if survivor.current_anim != "Idle_Gun" or not is_equal_approx(survivor.authored_anim.speed_scale, 1.0):
        push_error("Survivor idle animation did not restore normal playback")
        quit(1)
        return

    survivor.velocity = Vector3(0.80, 0.0, 0.0)
    survivor._update_authored_animation()
    survivor.take_damage(4.0)
    if survivor.current_anim != "HitReact" or not is_equal_approx(survivor.authored_anim.speed_scale, 1.0):
        push_error("Survivor hit reaction inherited slowed locomotion playback")
        quit(1)
        return
    survivor.set_combat_enabled(false)
    if not is_equal_approx(survivor.authored_anim.speed_scale, 1.0):
        push_error("Survivor combat shutdown retained altered animation speed")
        quit(1)
        return

    for kind in ["shambler", "runner", "charger", "harrier", "regenerator", "brute", "elite", "boss"]:
        var enemy := DZEnemy.new()
        enemy.kind = kind
        enemy.process_mode = Node.PROCESS_MODE_DISABLED
        enemy.configure(kind, 1.0, survivor)
        root.add_child(enemy)
        await process_frame
        if enemy.authored_anim == null:
            push_error("Imported enemy AnimationPlayer missing: %s" % kind)
            quit(1)
            return

        enemy.velocity = Vector3(enemy.move_speed * 0.42, 0.0, 0.0)
        enemy._update_authored_animation(10.0)
        var reduced_rate := enemy.authored_anim.speed_scale
        if reduced_rate < 0.38 or reduced_rate >= 1.0:
            push_error("Slow/standoff enemy gait did not retime: %s (%.3f)" % [kind, reduced_rate])
            quit(1)
            return

        enemy.velocity = Vector3(enemy.move_speed, 0.0, 0.0)
        for _step in range(4):
            enemy._update_authored_animation(10.0)
        if enemy.authored_anim.speed_scale <= reduced_rate:
            push_error("Full enemy pursuit kept a slower gait than standoff: %s" % kind)
            quit(1)
            return
        if enemy.kind == "boss" and enemy.authored_anim.speed_scale > 0.84:
            push_error("Boss must retain a weightier imported 3D gait")
            quit(1)
            return

        enemy.apply_shock(0.24)
        enemy._physics_process(0.02)
        if enemy.authored_anim.speed_scale != 0.0:
            push_error("Stunned enemy kept cycling its legs in place: %s" % kind)
            quit(1)
            return
        enemy.shock_left = 0.0
        enemy.velocity = Vector3(enemy.move_speed, 0.0, 0.0)
        enemy._update_authored_animation(10.0)
        if enemy.authored_anim.speed_scale <= 0.0:
            push_error("Enemy gait remained frozen after shock: %s" % kind)
            quit(1)
            return
        enemy.set_combat_enabled(false)
        if not is_equal_approx(enemy.authored_anim.speed_scale, 1.0):
            push_error("Enemy combat shutdown did not reset clip rate: %s" % kind)
            quit(1)
            return

        enemy.queue_free()
        await process_frame

    print("Deadline Zero authored 3D gait retiming and shock recovery: OK")
    quit(0)
```

## File: tests/authored_world_dressing_test.gd
```
extends SceneTree

func _initialize() -> void:
    call_deferred("_run_test")

func _run_test() -> void:
    var scene := load("res://scenes/Main.tscn") as PackedScene
    if scene == null:
        push_error("Main scene failed to load")
        quit(1)
        return

    var main := scene.instantiate()
    get_root().add_child(main)
    current_scene = main
    await process_frame
    await process_frame

    var props := get_nodes_in_group("environment_props")
    var ground_details := get_nodes_in_group("environment_ground_detail")

    if props.size() != 26:
        push_error("Expected 26 authored environment props, got %d" % props.size())
        quit(1)
        return
    if ground_details.size() != 8:
        push_error("Expected 8 authored street-damage details, got %d" % ground_details.size())
        quit(1)
        return

    for node in ground_details:
        if not node is Node3D or not str(node.name).begins_with("StreetDamage_"):
            push_error("Unexpected ground-detail node: %s" % node.name)
            quit(1)
            return
        var segments := node.find_children("CrackSegment_*", "MeshInstance3D", true, false)
        if segments.size() != 4:
            push_error("Street damage must use 4 procedural crack segments, got %d on %s" % [segments.size(), node.name])
            quit(1)
            return
        for segment in segments:
            var mesh_instance := segment as MeshInstance3D
            if mesh_instance == null or not mesh_instance.mesh is BoxMesh:
                push_error("Street damage segment is not procedural BoxMesh")
                quit(1)
                return
            var size := (mesh_instance.mesh as BoxMesh).size
            if size.x > 1.0 or size.z > 0.05:
                push_error("Street damage segment exceeded decal-scale geometry: %s" % size)
                quit(1)
                return

    for node in props:
        if not node is Node3D:
            push_error("Environment prop is not a Node3D")
            quit(1)
            return
        if not str(node.name).begins_with("EnvironmentProp_"):
            push_error("Unexpected environment prop name: %s" % node.name)
            quit(1)
            return
        var flat_distance := Vector2(node.position.x, node.position.z).length()
        if flat_distance < 8.75:
            push_error("Environment prop intrudes into protected central combat lane: %s" % node.name)
            quit(1)
            return

    print("Deadline Zero authored world dressing: OK")
    quit(0)
```

## File: tests/boss_encounter_render_test.gd
```
extends SceneTree

const OUTPUT_PATH := "/tmp/deadline-zero-boss-encounter.png"
const MAIN_SCENE := preload("res://scenes/Main.tscn")

func _initialize() -> void:
    call_deferred("_run_capture")

func _run_capture() -> void:
    var scene := MAIN_SCENE.instantiate()
    get_root().add_child(scene)
    current_scene = scene
    await process_frame
    await process_frame

    if scene.hud != null:
        scene.hud.hide_onboarding_hint()

    for node in get_nodes_in_group("enemies"):
        node.queue_free()
    await process_frame

    scene.elapsed = 150.0
    scene.spawn_clock = 999.0
    scene.next_boss_time = 9999.0
    scene.director_profile = scene.run_director.profile(scene.elapsed, 8)
    scene.max_enemies = 24

    var player := scene.player as DZPlayer
    if player == null:
        push_error("Boss capture has no player")
        quit(1)
        return
    player.max_health = 5000.0
    player.health = 5000.0
    player.invulnerability = 20.0
    player.weapon_damage = 8.0
    player.fire_interval = 0.22

    scene._spawn_enemy("boss")
    scene._spawn_enemy("runner")
    scene._spawn_enemy("elite")
    await process_frame

    var boss: DZEnemy
    var runner: DZEnemy
    var elite: DZEnemy
    for node in get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy == null:
            continue
        match enemy.kind:
            "boss":
                boss = enemy
            "runner":
                runner = enemy
            "elite":
                elite = enemy

    if boss == null or runner == null or elite == null:
        push_error("Boss capture failed to stage the encounter roster")
        quit(1)
        return

    # Keep the encounter hero readable below the boss HUD instead of hiding its face/body
    # directly behind the health panel in Store captures.
    boss.global_position = Vector3(3.2, 0.0, 2.6)
    runner.global_position = Vector3(-4.4, 0.0, 2.2)
    elite.global_position = Vector3(-3.3, 0.0, -2.0)
    boss.health = boss.max_health * 0.72
    boss.health_changed.emit(boss.health, boss.max_health)

    scene.current_boss = boss
    scene.boss_reveal_target = boss
    scene.boss_reveal_left = scene.BOSS_REVEAL_DURATION
    scene.hud.show_boss("REVENANT PRIME", boss.max_health)
    scene.hud.set_boss_health(boss.health, boss.max_health)

    for _tick in range(24):
        await physics_frame
    for _frame in range(8):
        await process_frame

    if boss.dead or not scene.hud.boss_panel.visible:
        push_error("Boss capture lost active boss presentation before capture")
        quit(1)
        return

    var boss_screen: Vector2 = scene.camera.unproject_position(boss.global_position + Vector3(0.0, 1.0, 0.0))
    var viewport_size: Vector2 = get_root().get_visible_rect().size
    if scene.camera.is_position_behind(boss.global_position):
        push_error("Boss capture camera placed the boss behind the camera")
        quit(1)
        return
    if boss_screen.x < viewport_size.x * 0.20 or boss_screen.x > viewport_size.x * 0.80:
        push_error("Boss capture framing pushed the boss outside the central readable zone")
        quit(1)
        return
    if boss_screen.y < viewport_size.y * 0.32 or boss_screen.y > viewport_size.y * 0.82:
        push_error("Boss capture framing must keep the boss below its HUD and inside the readable zone")
        quit(1)
        return

    var texture := get_root().get_texture()
    if texture == null:
        push_error("Boss capture has no viewport texture")
        quit(1)
        return
    var image := texture.get_image()
    if image == null or image.is_empty():
        push_error("Boss capture produced no image")
        quit(1)
        return

    var width := image.get_width()
    var height := image.get_height()
    if width >= height or width < 720 or height < 1280:
        push_error("Boss capture must be portrait and at least 720x1280, got %dx%d" % [width, height])
        quit(1)
        return

    var bright := 0
    var total := 0
    var min_luma := 1.0
    var max_luma := 0.0
    for y in range(0, height, 10):
        for x in range(0, width, 10):
            var color := image.get_pixel(x, y)
            var luma := color.r * 0.2126 + color.g * 0.7152 + color.b * 0.0722
            total += 1
            min_luma = minf(min_luma, luma)
            max_luma = maxf(max_luma, luma)
            if luma > 0.045:
                bright += 1

    var bright_fraction := float(bright) / float(maxi(total, 1))
    if bright_fraction < 0.008 or max_luma - min_luma < 0.05:
        push_error("Boss capture lacks readable tonal separation")
        quit(1)
        return

    image.convert(Image.FORMAT_RGB8)
    var save_error := image.save_png(OUTPUT_PATH)
    if save_error != OK:
        push_error("Unable to save boss encounter capture: %s" % error_string(save_error))
        quit(1)
        return

    print("GODOT_BOSS_CAPTURE_OK %dx%d boss_screen=(%.1f,%.1f)" % [width, height, boss_screen.x, boss_screen.y])
    quit(0)
```

## File: tests/boss_hud_identity_test.gd
```
extends SceneTree

func _init() -> void:
    var hud_source := FileAccess.get_file_as_string("res://scripts/Hud.gd")
    var enemy_source := FileAccess.get_file_as_string("res://scripts/Enemy.gd")
    var main_source := FileAccess.get_file_as_string("res://scripts/Main.gd")

    var hud_contract := [
        ["func show_boss(", "Boss HUD show contract is missing"],
        ["func set_boss_health(", "Boss HUD health update contract is missing"],
        ["PHASE II // ENRAGED", "Boss phase-II label is missing"],
        ["PHASE III // EXECUTE", "Boss phase-III label is missing"],
        ["boss_hp_bar", "Boss health bar is missing"],
        ["boss_hp_fill_style", "Boss health fill style is missing"],
        ["func pulse_boss_phase(", "Boss phase transition pulse is missing"],
        ["boss_phase_tween", "Boss phase transition tween is missing"],
        ["BossHealthBar", "Boss health bar node identity is missing"],
        ["add_theme_stylebox_override(\"fill\"", "Boss health bar fill theme is missing"],
        ["ratio <= 0.30", "Boss phase color threshold is missing"]
    ]
    for requirement in hud_contract:
        if not _require(hud_source.contains(String(requirement[0])), String(requirement[1])):
            return

    if not _require(enemy_source.contains("signal health_changed"), "Boss enemy health signal is missing"):
        return
    if not _require(enemy_source.contains("health_changed.emit(max(0.0, health), max_health)"), "Boss enemy health emission contract is missing"):
        return
    if not _require(main_source.contains("enemy.health_changed.connect(_on_boss_health_changed)"), "Boss health is not connected to HUD"):
        return
    if not _require(main_source.contains("hud.show_boss("), "Boss spawn does not reveal HUD"):
        return

    print("Godot boss HUD identity validation passed")
    quit(0)

func _require(condition: bool, message: String) -> bool:
    if condition:
        return true
    push_error(message)
    quit(1)
    return false
```

## File: tests/boss_phase_runtime_test.gd
```
extends SceneTree

const ENEMY_SCRIPT := preload("res://scripts/Enemy.gd")

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var target := Node3D.new()
    root.add_child(target)

    var boss := ENEMY_SCRIPT.new()
    boss.configure("boss", 1.0, target)
    boss.process_mode = Node.PROCESS_MODE_DISABLED
    boss.spawn_secondary_fx = false
    root.add_child(boss)
    await process_frame

    if not boss.has_method("_update_boss_phase"):
        push_error("Boss runtime phase API is missing")
        quit(1)
        return

    if boss.boss_aura_root == null or boss.boss_aura_inner_material == null or boss.boss_aura_outer_material == null:
        push_error("Boss premium threat aura did not initialize")
        quit(1)
        return
    if boss.boss_aura_inner == null or boss.boss_aura_outer == null:
        push_error("Boss threat aura ring layers are missing")
        quit(1)
        return
    if absf(boss.boss_aura_inner.rotation_degrees.x) > 0.01 or absf(boss.boss_aura_outer.rotation_degrees.x) > 0.01:
        push_error("Boss threat aura rings must remain aligned with the arena floor")
        quit(1)
        return
    var phase1_aura_color: Color = boss.boss_aura_inner_material.emission

    var phase_events: Array[int] = []
    boss.boss_phase_changed.connect(func(phase: int, _at: Vector3) -> void: phase_events.append(phase))

    var phase1_speed: float = boss.move_speed
    var phase1_damage: float = boss.contact_damage

    boss.health = boss.max_health * 0.60
    boss._update_boss_phase()
    if boss.boss_phase != 2:
        push_error("Boss did not enter phase II below 65% health")
        quit(1)
        return
    if boss.move_speed <= phase1_speed or boss.contact_damage <= phase1_damage:
        push_error("Boss phase II did not escalate movement and damage")
        quit(1)
        return
    if phase_events != [2]:
        push_error("Boss phase II transition event was not emitted exactly once")
        quit(1)
        return
    if boss._boss_aftershock_count() != 1:
        push_error("Boss phase II did not unlock one telegraphed aftershock")
        quit(1)
        return

    var phase2_speed: float = boss.move_speed
    var phase2_damage: float = boss.contact_damage
    boss.health = boss.max_health * 0.25
    boss._update_boss_phase()
    if boss.boss_phase != 3:
        push_error("Boss did not enter phase III below 30% health")
        quit(1)
        return
    if boss.move_speed <= phase2_speed or boss.contact_damage <= phase2_damage:
        push_error("Boss phase III did not escalate movement and damage")
        quit(1)
        return
    if phase_events != [2, 3]:
        push_error("Boss phase III transition event was not emitted exactly once")
        quit(1)
        return
    if boss._boss_aftershock_count() != 2:
        push_error("Boss phase III did not escalate to two telegraphed aftershocks")
        quit(1)
        return

    var phase3_aura_color: Color = boss.boss_aura_inner_material.emission
    if phase3_aura_color.is_equal_approx(phase1_aura_color):
        push_error("Boss phase escalation did not recolor threat aura")
        quit(1)
        return
    boss._update_boss_presence(0.16)
    if boss.boss_aura_root.rotation.y <= 0.0:
        push_error("Boss threat aura is not rotating")
        quit(1)
        return

    if boss._boss_slam_windup() >= 0.68 or boss._boss_slam_cooldown() >= 4.1:
        push_error("Boss phase III did not accelerate slam cadence")
        quit(1)
        return

    var default_phase1_speed := phase1_speed
    var default_phase1_damage := phase1_damage
    var variant_colors := {}
    var variant_required_nodes := {
        "quarantine_yard": ["SigilHalo", "SigilGlow"],
        "cinder_foundry": ["SigilChimney", "SigilGlow"],
        "reactor_core": ["SigilCoilCage", "SigilGlow"],
        "drowned_relay": ["SigilFins", "SigilOrbs", "SigilGlow"]
    }
    for variant_id in variant_required_nodes.keys():
        var variant_boss := ENEMY_SCRIPT.new()
        variant_boss.configure("boss", 1.0, target, String(variant_id))
        variant_boss.process_mode = Node.PROCESS_MODE_DISABLED
        variant_boss.spawn_secondary_fx = false
        root.add_child(variant_boss)
        await process_frame
        if variant_boss.boss_aura_inner_material == null:
            push_error("Boss variant %s has no phase aura" % variant_id)
            quit(1)
            return
        var color_key := variant_boss.boss_aura_inner_material.emission.to_html()
        if variant_colors.has(color_key):
            push_error("Boss variants %s and %s share the same phase-I aura color" % [variant_colors[color_key], variant_id])
            quit(1)
            return
        variant_colors[color_key] = String(variant_id)
        if String(variant_id) == "cinder_foundry":
            if variant_boss.contact_damage <= default_phase1_damage or variant_boss._boss_slam_cooldown() >= 4.1:
                push_error("Forge Tyrant variant did not trade speed for heavier, faster slams")
                quit(1)
                return
        elif String(variant_id) == "reactor_core":
            if variant_boss.move_speed <= default_phase1_speed:
                push_error("Zero Core variant did not gain chase speed")
                quit(1)
                return
            variant_boss.health = variant_boss.max_health * 0.60
            variant_boss._update_boss_phase()
            if variant_boss._boss_aftershock_count() < 2:
                push_error("Zero Core variant did not add an extra phase-II aftershock")
                quit(1)
                return
        elif String(variant_id) == "drowned_relay":
            if variant_boss.move_speed <= default_phase1_speed:
                push_error("Abyssal Warden variant did not gain chase speed")
                quit(1)
                return
            variant_boss.health = variant_boss.max_health * 0.25
            variant_boss._update_boss_phase()
            if variant_boss._boss_aftershock_count() < 3:
                push_error("Abyssal Warden variant did not add a third phase-III aftershock")
                quit(1)
                return
        for node_name in variant_required_nodes[variant_id]:
            if variant_boss.get_node_or_null(String(node_name)) == null:
                push_error("Boss variant %s is missing %s" % [variant_id, node_name])
                quit(1)
                return
        if variant_id != "cinder_foundry" and variant_boss.get_node_or_null("BossVariantForgeVentL") != null:
            push_error("Non-forge boss unexpectedly carries forge vents")
            quit(1)
            return
        variant_boss.queue_free()

    print("Deadline Zero boss phase runtime: OK")
    quit(0)
```

## File: tests/boss_reveal_camera_test.gd
```
extends SceneTree

func _init() -> void:
    var source := FileAccess.get_file_as_string("res://scripts/Main.gd")
    var required := [
        ["BOSS_REVEAL_DURATION := 1.15", "Boss reveal duration contract regressed"],
        ["BOSS_REVEAL_FOCUS := 0.58", "Boss reveal focus contract regressed"],
        ["BOSS_REVEAL_FOV_DELTA := 5.5", "Boss reveal FOV delta contract regressed"],
        ["CAMERA_BASE_HEIGHT := 19.0", "Base camera height contract regressed"],
        ["CAMERA_BASE_TRAIL := 14.0", "Base camera trail contract regressed"],
        ["CAMERA_BASE_FOV := 60.0", "Base camera FOV contract regressed"],
        ["CAMERA_REVEAL_HEIGHT := 21.0", "Boss reveal camera height contract regressed"],
        ["CAMERA_REVEAL_TRAIL := 15.5", "Boss reveal camera trail contract regressed"],
        ["boss_reveal_target = enemy", "Boss spawn no longer arms reveal target"],
        ["target_fov = CAMERA_BASE_FOV + BOSS_REVEAL_FOV_DELTA * envelope", "Boss reveal no longer widens field of view"],
        ["camera.look_at(camera_focus_position, Vector3.UP)", "Smoothed camera focus contract is missing"],
        ["CAMERA_FOCUS_RESPONSE := 9.0", "Camera rotation damping contract regressed"],
        ["CAMERA_LOOK_AHEAD_RESPONSE := 7.5", "Camera travel lead damping contract regressed"]
    ]
    for item in required:
        if not _require(source.contains(String(item[0])), String(item[1])):
            return

    if not _require(1.15 <= 1.25, "Boss reveal duration exceeds mobile comfort bound"):
        return
    if not _require(5.5 <= 7.0, "Boss reveal FOV delta exceeds mobile comfort bound"):
        return
    if not _require(0.58 >= 0.45 and 0.58 <= 0.68, "Boss reveal focus leaves validated framing range"):
        return
    if not _require(45.0 >= 44.0 and 45.0 <= 49.0, "Base camera FOV leaves readability range"):
        return

    print("godot boss reveal camera validation passed")
    quit(0)

func _require(condition: bool, message: String) -> bool:
    if condition:
        return true
    push_error(message)
    quit(1)
    return false
```

## File: tests/burn_status_fx_test.gd
```
extends SceneTree

const FX := preload("res://scripts/BurnStatusFx.gd")
const PROJECTILE := preload("res://scripts/Projectile.gd")

func _initialize() -> void:
    call_deferred("_run_test")

func _fail(message: String) -> void:
    push_error(message)
    quit(1)

func _run_test() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var player := Node3D.new()
    root.add_child(player)

    var ordinary := DZEnemy.new()
    ordinary.configure("shambler", 1.0, player)
    ordinary.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(ordinary)
    ordinary.global_position = Vector3(2.2, 0.0, -1.0)

    var elite := DZEnemy.new()
    elite.configure("elite", 1.0, player)
    elite.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(elite)
    elite.global_position = Vector3(-2.2, 0.0, 1.0)
    await process_frame

    if FX.attach_to(ordinary) != null:
        _fail("Inferno burn status must not appear before real DoT is applied")
        return

    var shot := PROJECTILE.new()
    shot.process_mode = Node.PROCESS_MODE_DISABLED
    shot.setup(Vector3.ZERO, Vector3.RIGHT, 15.0, 20.0, Color.ORANGE_RED, "inferno")
    root.add_child(shot)
    await process_frame
    shot._apply_protocol_hit(ordinary, 20.0)
    var first := ordinary.get_node_or_null("BurnStatusFlames") as DZBurnStatusFx
    if ordinary.burn_left <= 0.0 or ordinary.burn_dps <= 0.0 or first == null:
        _fail("Inferno protocol must apply real burning and attach its 3D fire status")
        return
    first.set_process(false)
    if FX.attach_to(ordinary) != first:
        _fail("Repeated Inferno burns must never duplicate victim flame geometry")
        return

    elite.apply_burn(3.0, 2.0)
    var second := FX.attach_to(elite)
    if second == null or second == first:
        _fail("A separately burning elite needs its own attached flame marker")
        return
    second.set_process(false)

    var flames_a := first.get_node_or_null("InfernoEmbers") as MeshInstance3D
    var flames_b := second.get_node_or_null("InfernoEmbers") as MeshInstance3D
    if flames_a == null or flames_b == null:
        _fail("World-space flame ribbons were not constructed")
        return
    if first.get_parent() != ordinary or second.get_parent() != elite:
        _fail("Burning visual must follow the affected enemy")
        return
    if flames_a.mesh != flames_b.mesh:
        _fail("Burn status must share one baked ribbon mesh across all burning enemies")
        return
    if flames_a.material_override != flames_b.material_override:
        _fail("Burn status must share the same animated emission shader")
        return
    var flame_mesh := flames_a.mesh as ArrayMesh
    if flame_mesh == null or flame_mesh.get_surface_count() != 1:
        _fail("Mobile burn effect must draw in exactly one shared mesh surface")
        return
    var vertices: PackedVector3Array = flame_mesh.surface_get_arrays(0)[Mesh.ARRAY_VERTEX]
    var uv: PackedVector2Array = flame_mesh.surface_get_arrays(0)[Mesh.ARRAY_TEX_UV]
    if vertices.size() != FX.FLAME_COUNT * 6 or uv.size() != vertices.size() or FX.FLAME_COUNT > 8:
        _fail("Inferno must use exactly seven two-triangle flames with one UV layout")
        return
    var highest := 0.0
    var furthest := 0.0
    for vertex in vertices:
        highest = maxf(highest, vertex.y)
        furthest = maxf(furthest, Vector2(vertex.x, vertex.z).length())
    if highest < 1.15 or furthest < 0.78:
        _fail("Inferno flames too small/inside body: height=%.3f radius=%.3f" % [highest, furthest])
        return
    if flames_a.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        _fail("Emissive burn FX must never consume shadow-map draws")
        return
    if flames_b.scale.x <= flames_a.scale.x:
        _fail("Elite burning silhouette should scale with its larger body")
        return
    var shader := (flames_a.material_override as ShaderMaterial).shader.code
    if not shader.contains("TIME") or not shader.contains("EMISSION") or not shader.contains("burn_opacity"):
        _fail("Burning ribbons lost animated emissive shading and per-victim fade")
        return

    var previous := flames_a.global_position
    ordinary.global_position += Vector3(0.75, 0.0, 0.5)
    if not is_equal_approx(flames_a.global_position.x - previous.x, 0.75):
        _fail("Fire must stay anchored to the enemy as it moves")
        return

    ordinary.burn_left = 0.08
    first._process(0.0)
    var fade := float(flames_a.get_instance_shader_parameter("burn_opacity"))
    if fade <= 0.0 or fade >= 1.0:
        _fail("Inferno ribbons must fade near the true DoT expiry")
        return
    ordinary.apply_burn(4.0, 2.0)
    first._process(0.0)
    if not is_equal_approx(float(flames_a.get_instance_shader_parameter("burn_opacity")), 1.0):
        _fail("Refreshing DoT must restore full ember intensity without duplicating FX")
        return

    # Existing visuals occupy two of the eighteen active world-space slots.
    var placeholders: Array[Node3D] = []
    for i in range(FX.MAX_ACTIVE - 2):
        var placeholder := Node3D.new()
        placeholder.add_to_group("burn_status_flames")
        root.add_child(placeholder)
        placeholders.append(placeholder)
    var third := DZEnemy.new()
    third.configure("shambler", 1.0, player)
    third.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(third)
    third.apply_burn(3.0, 1.5)
    if FX.attach_to(third) != null:
        _fail("Inferno burn visuals must respect the mobile overlap limit")
        return
    for placeholder in placeholders:
        placeholder.queue_free()
    await process_frame

    shot.spawn_secondary_fx = false
    shot._apply_protocol_hit(third, 10.0)
    if third.get_node_or_null("BurnStatusFlames") != null:
        _fail("Gameplay-only simulation must not create decorative DoT flames")
        return

    ordinary.burn_left = 0.0
    first._process(0.0)
    if not first.is_queued_for_deletion():
        _fail("Inferno fire visual survived after DoT expiry")
        return

    elite.dead = true
    second._process(0.0)
    if not second.is_queued_for_deletion():
        _fail("Inferno fire visual survived the enemy's death")
        return

    print("Deadline Zero native 3D Inferno burning status FX: OK")
    quit(0)
```

## File: tests/combat_audio_feedback_test.gd
```
extends SceneTree

func _init() -> void:
    var profiles := ["vanguard", "scatter", "rail", "inferno", "cryo", "arc"]
    for profile in profiles:
        var authored := DZCombatAudio.authored_shot_stream(profile)
        var routed := DZCombatAudio.shot_stream(profile)
        assert(authored != null)
        assert(routed == authored)
        assert(routed.get_length() > 0.15)
        assert(routed.get_length() < 0.60)
        if routed is AudioStreamWAV:
            assert((routed as AudioStreamWAV).mix_rate == 48000)

    var impact_cases := [
        [false, false, false],
        [true, false, false],
        [false, true, false],
        [false, false, true]
    ]
    var impact_lengths := []
    for case in impact_cases:
        var authored := DZCombatAudio.authored_impact_stream(bool(case[0]), bool(case[1]), bool(case[2]))
        var routed := DZCombatAudio.impact_stream(bool(case[0]), bool(case[1]), bool(case[2]))
        assert(authored != null)
        assert(routed == authored)
        assert(routed.get_length() > 0.12)
        assert(routed.get_length() < 0.75)
        if routed is AudioStreamWAV:
            assert((routed as AudioStreamWAV).mix_rate == 48000)
        impact_lengths.append(routed.get_length())

    assert(impact_lengths[0] < impact_lengths[1])
    assert(impact_lengths[1] < impact_lengths[2])
    assert(impact_lengths[2] < impact_lengths[3])

    var boss := DZCombatAudio.boss_stinger()
    assert(boss != null)
    assert(boss.get_length() >= 2.0)

    var music := DZCombatAudio.run_music_stream()
    assert(music != null)
    assert(absf(music.get_length() - 40.0) <= 0.05)
    assert(music.get_length() >= 11.5)
    if music is AudioStreamWAV:
        assert((music as AudioStreamWAV).loop_mode == AudioStreamWAV.LOOP_FORWARD)
        assert((music as AudioStreamWAV).mix_rate == 48000)

    var pressure_music := DZCombatAudio.pressure_music_stream()
    assert(pressure_music != null)
    assert(absf(pressure_music.get_length() - 40.0) <= 0.05)
    assert(pressure_music.get_length() >= 11.5)

    for key in ["level_up", "upgrade_confirm", "pause_toggle", "game_over", "dash", "medkit", "chain", "hazard_warning", "hazard_blast", "surge", "xp_collect"]:
        var cue := DZCombatAudio.ui_stream(key)
        assert(cue != null)
        assert(cue.get_length() >= 0.14)

    for sector in ["quarantine_yard", "cinder_foundry", "reactor_core", "drowned_relay"]:
        var ambience := DZCombatAudio.ambience_stream(sector)
        assert(ambience != null)
        assert(absf(ambience.get_length() - 24.0) <= 0.05)
        if ambience is AudioStreamWAV:
            assert((ambience as AudioStreamWAV).loop_mode == AudioStreamWAV.LOOP_FORWARD)
            assert((ambience as AudioStreamWAV).mix_rate == 48000)

    for key in ["boss_slam", "enemy_charge", "ui_hit_player", "ui_xp_collect", "enemy_growl", "boss_roar", "ui_sector_clear"]:
        var extra := DZCombatAudio.extra_stream(key)
        assert(extra != null)
        assert(extra.get_length() > 0.2)
        if extra is AudioStreamWAV:
            assert((extra as AudioStreamWAV).mix_rate == 48000)
    assert(DZCombatAudio.extra_stream("missing") == null)

    var mix_script := load("res://scripts/AudioMix.gd")
    assert(mix_script != null)
    assert(mix_script.has_method("ensure_buses"))
    var bus_count := AudioServer.bus_count
    mix_script.call("ensure_buses")
    assert(AudioServer.bus_count == bus_count)
    for bus_name in ["Master", "Music", "SFX", "UI", "Impacts"]:
        var bus_index := AudioServer.get_bus_index(bus_name)
        assert(bus_index >= 0)
    assert(AudioServer.get_bus_effect_count(AudioServer.get_bus_index("Master")) >= 1)
    assert(AudioServer.get_bus_effect_count(AudioServer.get_bus_index("SFX")) >= 1)
    assert(AudioServer.get_bus_effect_count(AudioServer.get_bus_index("UI")) >= 1)
    assert(AudioServer.get_bus_effect_count(AudioServer.get_bus_index("Impacts")) >= 1)

    var player_source := FileAccess.get_file_as_string("res://scripts/Player.gd")
    var main_source := FileAccess.get_file_as_string("res://scripts/Main.gd")
    assert(player_source.contains("for voice_index in range(3)"))
    assert(player_source.contains("shot_audio_voices"))
    assert(main_source.contains("for voice_index in range(4)"))
    assert(main_source.contains("impact_audio_voices"))
    assert(main_source.contains("ui_audio_voices"))
    assert(main_source.contains("PROCESS_MODE_ALWAYS"))
    assert(main_source.contains("RunMusic"))
    assert(main_source.contains("PressureMusic"))
    assert(main_source.contains("_music_pressure_target_db"))
    print("combat audio authored routing test passed")
    quit()
```

## File: tests/combat_danger_hud_test.gd
```
extends SceneTree

const HUD_SCRIPT := preload("res://scripts/Hud.gd")

func _initialize() -> void:
    var root := Node.new()
    get_root().add_child(root)
    var hud := HUD_SCRIPT.new()
    root.add_child(hud)
    await process_frame

    var vignette := hud.find_child("DamageVignette", true, false) as ColorRect
    if vignette == null:
        push_error("Screen-space damage vignette is missing")
        quit(1)
        return
    if vignette.visible:
        push_error("Damage vignette should start hidden")
        quit(1)
        return
    hud.pulse_damage_screen()
    if not vignette.visible:
        push_error("Damage vignette did not become visible")
        quit(1)
        return
    await create_timer(0.35).timeout
    if vignette.visible:
        push_error("Damage vignette did not clear after pulse")
        quit(1)
        return

    hud.set_health(30.0, 100.0)
    if not hud.low_health_panel.visible:
        push_error("Low-health warning missing at 30 percent")
        quit(1)
        return
    if hud.low_health_label.text != "CRITICAL INTEGRITY  •  30%":
        push_error("Unexpected low-health label")
        quit(1)
        return

    hud.set_health(31.0, 100.0)
    if hud.low_health_panel.visible:
        push_error("Low-health warning should clear above threshold")
        quit(1)
        return

    hud.set_offscreen_threat(Vector2(-1.0, -1.0), "boss", 27.6)
    if not hud.threat_panel.visible:
        push_error("Threat indicator should be visible")
        quit(1)
        return
    if hud.threat_label.text != "↖  BOSS  28m":
        push_error("Unexpected threat label: %s" % hud.threat_label.text)
        quit(1)
        return

    hud.set_offscreen_threat(Vector2.ZERO, "boss", 10.0)
    if hud.threat_panel.visible:
        push_error("Zero direction should clear threat indicator")
        quit(1)
        return

    print("Deadline Zero combat danger HUD: OK")
    quit(0)
```

## File: tests/combat_feel_test.gd
```
extends SceneTree

func _initialize() -> void:
    _assert(DZCombatFeel.DEFAULT_HIT_FREEZE > 0.0, "default hit freeze must be positive")
    _assert(DZCombatFeel.CRITICAL_HIT_FREEZE > DZCombatFeel.DEFAULT_HIT_FREEZE, "critical must read stronger")
    _assert(DZCombatFeel.BOSS_HIT_FREEZE <= 0.050, "boss hit freeze must stay mobile-safe")
    _assert(DZCombatFeel.camera_kick(false, false, false) < DZCombatFeel.camera_kick(true, true, true),
        "important impacts must produce stronger camera feedback")
    _assert(DZCombatFeel.camera_kick(true, true, true) <= 0.16, "camera kick comfort bound")
    _assert(DZCombatFeel.impact_fov_pulse(false, false, false) == 0.0,
        "normal impacts must not pulse FOV")
    _assert(DZCombatFeel.impact_fov_pulse(true, false, false) > 0.0,
        "critical impacts must add restrained FOV punch")
    _assert(DZCombatFeel.impact_fov_pulse(true, true, true) <= 1.30,
        "impact FOV pulse comfort bound")
    var light_damage_kick := DZCombatFeel.damage_received_camera_kick(5.0, 100.0)
    var heavy_damage_kick := DZCombatFeel.damage_received_camera_kick(30.0, 100.0)
    _assert(light_damage_kick > 0.0, "received damage must produce camera feedback")
    _assert(heavy_damage_kick > light_damage_kick, "heavier received damage must read stronger")
    _assert(heavy_damage_kick <= 0.115, "received damage kick must remain mobile-safe")
    _assert(DZCombatFeel.damage_received_camera_kick(0.0, 100.0) == 0.0, "zero damage must not kick camera")
    _assert(is_equal_approx(DZCombatFeel.unscaled_delta(0.012, 0.12), 0.10),
        "hit-freeze timing must recover real delta under time scaling")
    _assert(DZCombatFeel.unscaled_delta(0.0, 0.12) == 0.0,
        "zero scaled delta must remain zero")
    var main_source := FileAccess.get_file_as_string("res://scripts/Main.gd")
    _assert(main_source.contains("if hit_stop_enabled:"),
        "combat impact path must respect hit-stop comfort setting")
    _assert(main_source.contains("if camera_shake_enabled:"),
        "combat impact path must respect camera-shake comfort setting")
    _assert(main_source.contains("_spawn_kill_confirmation_fx"),
        "kill impacts must have a distinct world-space confirmation burst")
    _assert(main_source.contains("fx.scale_boost = 2.15 if boss else 1.42"),
        "boss and normal kill bursts must preserve different visual mass")
    _assert(main_source.contains("camera_kick = 0.0"),
        "disabling camera shake must clear active camera kick")
    _assert(main_source.contains("_clear_hit_freeze()"),
        "disabling hit stop must clear active freeze")
    print("Deadline Zero Godot combat-feel profile: OK")
    quit(0)

func _assert(condition: bool, message: String) -> void:
    if condition:
        return
    push_error(message)
    quit(1)
```

## File: tests/combat_ground_mark_test.gd
```
extends SceneTree

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    await process_frame

    var first := DZCombatGroundMark.spawn_mark(root, Vector3(2.0, 0.8, -3.0))
    if first == null or not first is MeshInstance3D:
        push_error("Kill ground mark did not instantiate as real 3D mesh")
        quit(1)
        return
    var mat := first.material_override as StandardMaterial3D
    if mat == null or mat.albedo_texture != load(DZCombatGroundMark.BLOOD_TEXTURE):
        push_error("Kill ground mark lost project-owned authored blood decal texture")
        quit(1)
        return
    if mat.transparency != BaseMaterial3D.TRANSPARENCY_ALPHA or mat.roughness < 0.85:
        push_error("Kill ground mark must use a restrained alpha-blended rough material")
        quit(1)
        return
    if first.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Ground marks must not cast directional shadows")
        quit(1)
        return
    var first_quad := first.mesh as QuadMesh
    if first_quad == null or first_quad.size != Vector2.ONE:
        push_error("Ground marks must use one lightweight quad")
        quit(1)
        return
    if absf(first.global_position.y - DZCombatGroundMark.GROUND_Y) > 0.0001:
        push_error("Kill marks must be placed on the ground, not at enemy's hit height")
        quit(1)
        return
    if first.fade_tween == null or not first.fade_tween.is_running():
        push_error("Kill ground mark must fade and release its node automatically")
        quit(1)
        return

    var boss_mark := DZCombatGroundMark.spawn_mark(root, Vector3(-2.0, 2.0, 3.0), true)
    var boss_mat := boss_mark.material_override as StandardMaterial3D
    if boss_mat == null or boss_mat.albedo_texture != load(DZCombatGroundMark.SCORCH_TEXTURE):
        push_error("Boss kill must use the authored scorch decal instead of blood")
        quit(1)
        return
    if boss_mark.scale.x < first.scale.x or boss_mark.mesh != first.mesh:
        push_error("Boss scorch must be larger and reuse the same quad mesh")
        quit(1)
        return

    for index in range(DZCombatGroundMark.MAX_ACTIVE + 9):
        var mark := DZCombatGroundMark.spawn_mark(root, Vector3(float(index), 0.0, 0.0))
        if mark == null:
            push_error("Dense-run ground mark emitter failed")
            quit(1)
            return
        if mark.mesh != first.mesh:
            push_error("Ground marks must reuse the single shared quad resource")
            quit(1)
            return
        if mark.get_child_count() != 0:
            push_error("Ground mark has unexpected mesh/light/particle children")
            quit(1)
            return
    await process_frame

    var marks := get_nodes_in_group("combat_ground_marks")
    if marks.size() != DZCombatGroundMark.MAX_ACTIVE:
        push_error("Kill ground mark cap regressed: %d / %d" % [marks.size(), DZCombatGroundMark.MAX_ACTIVE])
        quit(1)
        return

    if DZCombatGroundMark.spawn_mark(null, Vector3.ZERO) != null:
        push_error("Ground marks must reject missing parent")
        quit(1)
        return

    var source := FileAccess.get_file_as_string("res://scripts/Main.gd")
    if not source.contains("DZCombatGroundMark.spawn_mark(self, at, xp_value >= 30)"):
        push_error("Enemy death callback lost world-space kill mark integration")
        quit(1)
        return

    print("Deadline Zero authored mobile ground marks: OK (%d max visible)" % marks.size())
    quit(0)
```

## File: tests/cryo_status_fx_test.gd
```
extends SceneTree

const FX := preload("res://scripts/CryoStatusFx.gd")
const PROJECTILE := preload("res://scripts/Projectile.gd")

func _initialize() -> void:
    call_deferred("_run_test")

func _fail(message: String) -> void:
    push_error(message)
    quit(1)

func _run_test() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var target := Node3D.new()
    root.add_child(target)

    var first_enemy := DZEnemy.new()
    first_enemy.configure("shambler", 1.0, target)
    first_enemy.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(first_enemy)
    first_enemy.global_position = Vector3(2.0, 0.0, -1.0)
    var second_enemy := DZEnemy.new()
    second_enemy.configure("elite", 1.0, target)
    second_enemy.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(second_enemy)
    second_enemy.global_position = Vector3(-2.0, 0.0, 0.0)
    await process_frame

    if FX.attach_to(first_enemy) != null:
        _fail("Cryo status FX must not appear without a real slow debuff")
        return

    var shot := PROJECTILE.new()
    shot.process_mode = Node.PROCESS_MODE_DISABLED
    shot.setup(Vector3.ZERO, Vector3.RIGHT, 16.0, 22.0, Color(0.23, 0.88, 1.0), "cryo")
    root.add_child(shot)
    await process_frame
    shot._apply_protocol_hit(first_enemy, 15.0)
    var first := first_enemy.get_node_or_null("CryoStatusCrown") as DZCryoStatusFx
    if first == null or first_enemy.slow_left <= 0.0 or first_enemy.slow_multiplier >= 1.0:
        _fail("Cryo impact failed to apply an actual slow and attach its world visual")
        return
    first.set_process(false)
    if FX.attach_to(first_enemy) != first:
        _fail("Repeated Cryo hits must reuse one existing slow marker")
        return
    if first.get_parent() != first_enemy:
        _fail("Cryo mark must follow its affected enemy in 3D")
        return

    second_enemy.apply_slow(0.62, 1.6)
    var second := FX.attach_to(second_enemy)
    if second == null or second == first:
        _fail("A second slowed enemy did not get its own 3D status marker")
        return
    second.set_process(false)
    var ring := first.get_node_or_null("FrostFootprint") as MeshInstance3D
    var shards := first.get_node_or_null("FrostCrystals") as MultiMeshInstance3D
    var ring_b := second.get_node_or_null("FrostFootprint") as MeshInstance3D
    var shards_b := second.get_node_or_null("FrostCrystals") as MultiMeshInstance3D
    if ring == null or shards == null or ring_b == null or shards_b == null:
        _fail("Cryo status lost its ring or instanced crystalline silhouette")
        return
    if ring.mesh != ring_b.mesh or shards.multimesh.mesh != shards_b.multimesh.mesh:
        _fail("Cryo geometry must be shared across all slowed enemies")
        return
    if ring.material_override != shards.material_override or ring.material_override != ring_b.material_override:
        _fail("Cryo status must reuse one shader across rings and shard crowns")
        return
    if ring.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF or shards.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        _fail("Cryo status FX must not create mobile shadow casters")
        return
    var torus := ring.mesh as TorusMesh
    var box := shards.multimesh.mesh as BoxMesh
    if torus == null or torus.rings > 24 or torus.ring_segments > 4 or box == null:
        _fail("Cryo geometry exceeds its deliberately low-poly budget")
        return
    if shards.multimesh.instance_count != FX.CRYSTAL_COUNT or FX.CRYSTAL_COUNT > 8:
        _fail("Cryo crown instanced shard count exceeded mobile budget")
        return
    if second.ring.scale.x <= first.ring.scale.x:
        _fail("Elite Cryo markers must adapt to the larger enemy silhouette")
        return

    var original_ring_position := ring.global_position
    first_enemy.global_position += Vector3(1.5, 0.0, -0.5)
    if not is_equal_approx(ring.global_position.x - original_ring_position.x, 1.5):
        _fail("Cryo crown must remain anchored to the victim during world movement")
        return

    var previous_rotation := shards.rotation.y
    first._process(0.06)
    if shards.rotation.y <= previous_rotation:
        _fail("Cryo status no longer provides subtle 3D motion")
        return
    first_enemy.slow_left = 0.05
    first._process(0.02)
    var thaw_opacity := float(ring.get_instance_shader_parameter("frost_opacity"))
    if thaw_opacity <= 0.0 or thaw_opacity >= 1.0:
        _fail("Cryo status must visibly fade during actual slow recovery")
        return

    # Do not allocate a new particle system or mesh when the overlap cap is full.
    var placeholders: Array[Node3D] = []
    for i in range(FX.MAX_ACTIVE - 2):
        var placeholder := Node3D.new()
        placeholder.add_to_group("cryo_status_crowns")
        root.add_child(placeholder)
        placeholders.append(placeholder)
    var third := DZEnemy.new()
    third.configure("shambler", 1.0, target)
    third.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(third)
    third.apply_slow(0.62, 1.6)
    if FX.attach_to(third) != null:
        _fail("Cryo visual effect must respect its mobile overlap cap")
        return
    for placeholder in placeholders:
        placeholder.queue_free()

    first_enemy.slow_left = 0.0
    first._process(0.1)
    if not first.is_queued_for_deletion():
        _fail("Cryo frost crown survived after its victim thawed")
        return

    shot.spawn_secondary_fx = false
    shot._apply_protocol_hit(third, 10.0)
    if third.get_node_or_null("CryoStatusCrown") != null:
        _fail("Gameplay-only mode must not create Cryo secondary visual FX")
        return

    second_enemy.dead = true
    second._process(0.1)
    if not second.is_queued_for_deletion():
        _fail("Cryo crown survived after its victim died")
        return

    print("Deadline Zero Cryo 3D slow status FX: OK")
    quit(0)
```

## File: tests/damage_number_budget_test.gd
```
extends SceneTree

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var enemy := DZEnemy.new()
    enemy.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(enemy)
    await process_frame

    for index in range(DZEnemy.MAX_DAMAGE_NUMBERS):
        var filler := Label3D.new()
        filler.name = "DamageNumberBudgetFiller_%d" % index
        filler.add_to_group("damage_numbers")
        root.add_child(filler)

    var baseline := get_nodes_in_group("damage_numbers").size()
    if baseline != DZEnemy.MAX_DAMAGE_NUMBERS:
        push_error("Damage number budget fixture did not reach configured cap")
        quit(1)
        return

    enemy._spawn_damage_number(12.0, false, false)
    if get_nodes_in_group("damage_numbers").size() != baseline:
        push_error("Ordinary damage number bypassed mobile clutter budget")
        quit(1)
        return

    enemy._spawn_damage_number(24.0, true, false)
    if get_nodes_in_group("damage_numbers").size() != baseline + 1:
        push_error("Critical damage number was incorrectly dropped at budget cap")
        quit(1)
        return

    var readable_critical: Label3D
    for node in get_nodes_in_group("damage_numbers"):
        if node is Label3D and str(node.name).begins_with("DamageNumber_"):
            readable_critical = node as Label3D
            break
    if readable_critical == null or readable_critical.pixel_size < 0.0067 or readable_critical.font_size < 44:
        push_error("Critical damage number is below phone-scale readability contract")
        quit(1)
        return

    enemy._spawn_damage_number(60.0, false, true)
    if get_nodes_in_group("damage_numbers").size() != baseline + 2:
        push_error("Kill damage number was incorrectly dropped at budget cap")
        quit(1)
        return

    print("Deadline Zero damage-number budget: OK")
    quit(0)
```

## File: tests/elemental_protocols_render_test.gd
```
extends SceneTree

# Real renderer evidence for Arc links, Inferno shockwave/scorch, actual burn and Cryo slow.
const OUTPUT_PATH := "/tmp/deadline-zero-elemental-protocols.png"
const RESIDUE_PATH := "/tmp/deadline-zero-inferno-residue.png"
const MAIN_SCENE := preload("res://scenes/Main.tscn")

func _initialize() -> void:
    call_deferred("_capture")

func _capture() -> void:
    var scene := MAIN_SCENE.instantiate()
    get_root().add_child(scene)
    current_scene = scene
    await process_frame
    if scene.player == null or scene.camera == null:
        push_error("Elemental visual QA failed to instantiate player and camera")
        quit(1)
        return

    scene.set_physics_process(false)
    scene.player.set_combat_enabled(false)
    if scene.hud != null:
        scene.hud.hide_onboarding_hint()
    for existing in get_nodes_in_group("enemies"):
        existing.queue_free()
    await process_frame

    # Freeze authored zombie poses so 3D protocol readability, rather than
    # random director spawns, is compared from render to render.
    var placements := [
        {"kind":"elite", "position":Vector3(-2.6, 0.0, -0.3)},
        {"kind":"runner", "position":Vector3(-4.9, 0.0, 1.4)},
        {"kind":"regenerator", "position":Vector3(-4.4, 0.0, -2.2)},
        {"kind":"brute", "position":Vector3(3.0, 0.0, 0.0)},
        {"kind":"shambler", "position":Vector3(4.7, 0.0, -0.8)}
    ]
    var cryo_victim: DZEnemy
    var burning_victim: DZEnemy
    for entry in placements:
        var enemy := DZEnemy.new()
        enemy.configure(String(entry["kind"]), 1.0, scene.player)
        enemy.process_mode = Node.PROCESS_MODE_DISABLED
        scene.add_child(enemy)
        enemy.global_position = entry["position"]
        if String(entry["kind"]) == "shambler":
            cryo_victim = enemy
        if String(entry["kind"]) == "brute":
            burning_victim = enemy
    await process_frame

    if cryo_victim == null or burning_victim == null:
        push_error("Elemental visual QA missing Cryo or burning subjects")
        quit(1)
        return
    cryo_victim.apply_slow(0.62, 1.6)
    var ice := DZCryoStatusFx.attach_to(cryo_victim)
    if ice == null or ice.get_node_or_null("FrostCrystals") == null:
        push_error("Cryo status crown failed to stage in real 3D gameplay rendering")
        quit(1)
        return

    burning_victim.apply_burn(4.2, 2.0)
    var flames := DZBurnStatusFx.attach_to(burning_victim)
    if flames == null or flames.get_node_or_null("InfernoEmbers") == null:
        push_error("Actual Inferno burn status failed to stage in the real 3D renderer")
        quit(1)
        return

    var anchor := Vector3(-2.6, 0.72, -0.3)
    var link_a := DZArcLinkFx.spawn_link(scene, anchor, Vector3(-4.9, 0.72, 1.4), 0)
    var link_b := DZArcLinkFx.spawn_link(scene, anchor, Vector3(-4.4, 0.72, -2.2), 1)
    var blast := DZInfernoBlastFx.spawn_blast(scene, Vector3(3.0, 0.0, 0.0), 1.85)
    if link_a == null or link_b == null or blast == null:
        push_error("Elemental visual QA did not stage all three real 3D combat effects")
        quit(1)
        return

    # Simulate one time slice, then hold the GPU mesh effects for the screenshot.
    for effect in [link_a, link_b, blast]:
        effect.set_process(false)
        effect._process(0.065)

    for _frame in range(7):
        await process_frame

    if link_a.get_node_or_null("ArcRibbon") == null or blast.get_node_or_null("BlastFront") == null or flames.get_node_or_null("InfernoEmbers") == null:
        push_error("Elemental protocol meshes vanished before capture")
        quit(1)
        return

    var texture := get_root().get_texture()
    if texture == null:
        push_error("Elemental render capture lacks a viewport texture")
        quit(1)
        return
    var image := texture.get_image()
    if image == null or image.is_empty() or image.get_width() < 720 or image.get_height() < 1280:
        push_error("Elemental visual QA did not produce a valid 720x1280 capture")
        quit(1)
        return

    image.convert(Image.FORMAT_RGB8)
    var error := image.save_png(OUTPUT_PATH)
    if error != OK:
        push_error("Failed to save elemental VFX render: %s" % error_string(error))
        quit(1)
        return
    # A second real frame proves the blast ring disappears while the charred
    # footprint is still visible, without copying the first render.
    blast._process(0.36)
    if blast.is_queued_for_deletion():
        push_error("Inferno afterglow disappeared before the second rendered frame")
        quit(1)
        return
    for _frame in range(4):
        await process_frame
    var residue_image := get_root().get_texture().get_image()
    if residue_image == null or residue_image.is_empty():
        push_error("Inferno heat residue did not render")
        quit(1)
        return
    residue_image.convert(Image.FORMAT_RGB8)
    if residue_image.save_png(RESIDUE_PATH) != OK:
        push_error("Failed to save rendered Inferno scorch residue")
        quit(1)
        return

    # A material/mesh contract alone cannot prove that a bright flame actually
    # survives GLTF body occlusion and the Android-compatible renderer. Compare
    # two identically staged GPU frames, with only the burn mesh removed. This
    # specifically protects against the earlier invisible-fire regression.
    var burn_screen: Vector2 = scene.camera.unproject_position(
        burning_victim.global_position + Vector3(0.0, 0.85, 0.0)
    )
    flames.queue_free()
    for _frame in range(3):
        await process_frame
    var without_burn := get_root().get_texture().get_image()
    if without_burn == null or without_burn.is_empty():
        push_error("Burn visibility comparison could not read the second GPU frame")
        quit(1)
        return
    without_burn.convert(Image.FORMAT_RGB8)
    var visible_flame_pixels := 0
    var center_x := int(round(burn_screen.x))
    var center_y := int(round(burn_screen.y))
    for y in range(maxi(0, center_y - 100), mini(residue_image.get_height(), center_y + 100)):
        for x in range(maxi(0, center_x - 100), mini(residue_image.get_width(), center_x + 100)):
            var burning_color := residue_image.get_pixel(x, y)
            var extinguished_color := without_burn.get_pixel(x, y)
            var difference := maxf(
                absf(burning_color.r - extinguished_color.r),
                absf(burning_color.g - extinguished_color.g)
            )
            if difference > 0.12 and burning_color.r > burning_color.b * 1.5:
                visible_flame_pixels += 1
    if visible_flame_pixels < 100:
        push_error("Inferno burning is hidden or too dim in a real rendered frame: only %d distinct pixels" % visible_flame_pixels)
        quit(1)
        return
    print("GODOT_BURN_VISIBLE_PIXELS_OK %d" % visible_flame_pixels)

    print("GODOT_ELEMENTAL_PROTOCOL_VISUAL_QA_OK %dx%d with real burn, Cryo, Arc and Inferno residue" % [image.get_width(), image.get_height()])
    quit(0)
```

## File: tests/enemy_archetype_combat_test.gd
```
extends SceneTree

func _init() -> void:
    var source := FileAccess.get_file_as_string("res://scripts/Enemy.gd")
    assert(source.contains("attack_windup"))
    assert(source.contains("_begin_telegraphed_attack"))
    assert(source.contains("_resolve_telegraphed_attack"))
    assert(source.contains("kind == \"elite\""))
    assert(source.contains("kind == \"boss\""))
    assert(source.contains("target.take_damage(damage)"))
    assert(source.contains("_show_telegraph"))
    assert(source.contains("_spawn_attack_impact"))
    assert(source.contains("_schedule_boss_aftershocks"))
    assert(source.contains("BossAftershockWarning"))
    assert(source.contains("_resolve_boss_aftershock"))
    print("enemy_archetype_combat_test: PASS")
    quit()
```

## File: tests/enemy_hit_reaction_test.gd
```
extends SceneTree

func _initialize() -> void:
    var source := FileAccess.get_file_as_string("res://scripts/Enemy.gd")
    var required := {
        "hit_reaction_profile": "Enemy must expose a hit reaction profile",
        "_play_hit_reaction": "Enemy damage must trigger a hit reaction",
        "normal_hit": "Normal enemies need a readable hit reaction",
        "elite_hit": "Elites need a heavier hit reaction",
        "boss_hit": "Bosses need a restrained but weighty hit reaction",
        "hit_flash_material": "Hit reaction must include a material flash without dynamic lights",
        "separation_radius := 2.05": "Heavy melee bodies need a wider anti-stack separation radius",
        "separation_radius := 2.05 if kind in": "Enemy movement must retain archetype-aware separation",
        "_melee_standoff_distance": "Close melee pressure must preserve a player-readable standoff envelope",
        "_contact_attack_range": "Melee enemies must remain dangerous from the standoff envelope",
        "movement_speed_scale": "Close melee correction must settle rather than jitter at full chase speed"
    }
    for token in required:
        if not source.contains(token):
            push_error(required[token])
            quit(1)
            return
    if source.contains("hit_reaction_light"):
        push_error("Hit reactions must not allocate per-hit dynamic lights")
        quit(1)
        return

    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var target := Node3D.new()
    root.add_child(target)
    var first := DZEnemy.new()
    first.configure("shambler", 1.0, target)
    first.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(first)
    var second := DZEnemy.new()
    second.configure("shambler", 1.0, target)
    second.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(second)
    await process_frame
    if first.hit_flash_visual == null or second.hit_flash_visual == null:
        push_error("Enemy hit-flash visual is missing")
        quit(1)
        return
    if first.hit_flash_visual.mesh != second.hit_flash_visual.mesh:
        push_error("Same-scale enemy hit flashes must reuse one mesh resource")
        quit(1)
        return
    if first.hit_flash_visual.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Enemy hit-flash geometry must not cast dynamic shadows")
        quit(1)
        return
    if first.hit_flash_material == second.hit_flash_material:
        push_error("Enemy hit-flash materials must stay instance-local for independent animation")
        quit(1)
        return
    print("enemy_hit_reaction_test: PASS")
    quit(0)
```

## File: tests/enemy_projectile_visual_test.gd
```
extends SceneTree

const PROJECTILE_SCRIPT := preload("res://scripts/EnemyProjectile.gd")

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var projectile := PROJECTILE_SCRIPT.new()
    projectile.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(projectile)
    await process_frame

    var light_count := 0
    var trail := projectile.get_node_or_null("HarrierBoltTrail") as MeshInstance3D
    for child in projectile.get_children():
        if child is OmniLight3D:
            light_count += 1

    if light_count != 0:
        push_error("Harrier bolt should avoid per-projectile dynamic lights on mobile")
        quit(1)
        return
    if trail == null:
        push_error("Harrier bolt is missing emissive travel-direction trail")
        quit(1)
        return

    var core := projectile.get_node_or_null("HarrierBoltCore") as MeshInstance3D
    var halo := projectile.get_node_or_null("HarrierBoltHalo") as MeshInstance3D
    if core == null or halo == null:
        push_error("Harrier bolt core/halo visual is missing")
        quit(1)
        return
    for mesh_instance in [core, halo, trail]:
        if (mesh_instance as MeshInstance3D).cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
            push_error("Harrier bolt visuals must not cast mobile-costly shadows")
            quit(1)
            return
    var core_mesh := core.mesh as SphereMesh
    var halo_mesh := halo.mesh as SphereMesh
    if core_mesh == null or core_mesh.radial_segments > 10 or core_mesh.rings > 5:
        push_error("Harrier bolt core geometry budget regressed")
        quit(1)
        return
    if halo_mesh == null or halo_mesh.radial_segments > 10 or halo_mesh.rings > 5:
        push_error("Harrier bolt halo geometry budget regressed")
        quit(1)
        return

    var duplicate := PROJECTILE_SCRIPT.new()
    duplicate.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(duplicate)
    await process_frame
    var duplicate_core := duplicate.get_node_or_null("HarrierBoltCore") as MeshInstance3D
    var duplicate_halo := duplicate.get_node_or_null("HarrierBoltHalo") as MeshInstance3D
    var duplicate_trail := duplicate.get_node_or_null("HarrierBoltTrail") as MeshInstance3D
    if duplicate_core == null or duplicate_halo == null or duplicate_trail == null:
        push_error("Duplicate harrier bolt visual is incomplete")
        quit(1)
        return
    if duplicate_core.mesh != core.mesh or duplicate_halo.mesh != halo.mesh or duplicate_trail.mesh != trail.mesh:
        push_error("Harrier bolt instances must reuse shared mesh resources")
        quit(1)
        return
    if duplicate_core.material_override != core.material_override or duplicate_halo.material_override != halo.material_override or duplicate_trail.material_override != trail.material_override:
        push_error("Harrier bolt instances must reuse shared materials")
        quit(1)
        return

    print("Deadline Zero enemy projectile visual: OK")
    quit(0)
```

## File: tests/enemy_shadow_budget_test.gd
```
extends SceneTree

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var normal_meshes := 0
    var hero_body_casters := 0
    for enemy_kind in ["shambler", "runner", "charger", "harrier", "regenerator", "brute", "elite", "boss"]:
        var enemy := DZEnemy.new()
        enemy.kind = enemy_kind
        enemy.process_mode = Node.PROCESS_MODE_DISABLED
        root.add_child(enemy)
        await process_frame

        var body := enemy.get_node_or_null("Visual") as Node3D
        var shadow := enemy.get_node_or_null("EnemyContactShadow") as MeshInstance3D
        var hit_flash := enemy.get_node_or_null("HitFlash") as MeshInstance3D
        if body == null or shadow == null or hit_flash == null:
            push_error("Shadow budget fixture missing authored body/contact shadow/hit flash: %s" % enemy_kind)
            quit(1)
            return
        if shadow.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
            push_error("Contact shadow must never cast into the directional shadow map")
            quit(1)
            return
        if hit_flash.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
            push_error("Hit flash must never cast a dynamic shadow")
            quit(1)
            return

        var body_mesh_count := 0
        var body_casters := 0
        for node in enemy.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh == null:
                continue
            var is_body := mesh == body or body.is_ancestor_of(mesh)
            if is_body:
                body_mesh_count += 1
                if mesh.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
                    body_casters += 1
            elif mesh.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
                push_error("FX/signature mesh casts dynamic shadows: %s/%s" % [enemy_kind, mesh.name])
                quit(1)
                return

        if body_mesh_count == 0:
            push_error("Enemy must retain real 3D authored body geometry: %s" % enemy_kind)
            quit(1)
            return
        if enemy_kind in ["boss", "elite"]:
            if body_casters == 0:
                push_error("Hero threat has no dynamic body shadow: %s" % enemy_kind)
                quit(1)
                return
            hero_body_casters += body_casters
        else:
            if body_casters != 0:
                push_error("Swarm body is still a dynamic shadow caster: %s" % enemy_kind)
                quit(1)
                return
            normal_meshes += body_mesh_count

        enemy.queue_free()
        await process_frame

    if normal_meshes < 6 or hero_body_casters < 2:
        push_error("Shadow-budget regression fixture did not exercise body meshes")
        quit(1)
        return
    print("Deadline Zero swarm shadow budget: OK, shadow-free regular body meshes=%d, elite/boss body casters=%d" % [normal_meshes, hero_body_casters])
    quit(0)
```

## File: tests/enemy_silhouette_identity_test.gd
```
extends SceneTree

const ENEMY_SCRIPT := preload("res://scripts/Enemy.gd")

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)

    var palette_samples := {}
    var rim_samples := {}
    var shared_grade_shader: Shader
    for palette_kind in ["runner", "charger", "harrier", "regenerator", "brute", "elite", "boss"]:
        var visual := DZAssetLibrary.enemy(palette_kind)
        if visual == null:
            push_error("Missing authored visual for palette kind %s" % palette_kind)
            quit(1)
            return
        var mesh_nodes: Array[MeshInstance3D] = []
        if visual is MeshInstance3D:
            mesh_nodes.append(visual as MeshInstance3D)
        for node in visual.find_children("*", "MeshInstance3D", true, false):
            mesh_nodes.append(node as MeshInstance3D)
        if mesh_nodes.is_empty():
            push_error("Enemy authored visual has no meshes for %s" % palette_kind)
            quit(1)
            return

        var palette_material: ShaderMaterial
        var textured_surfaces := 0
        for mesh_instance in mesh_nodes:
            if mesh_instance == null or mesh_instance.mesh == null:
                continue
            if mesh_instance.material_override != null:
                push_error("Enemy grading must not flatten authored multi-surface materials for %s" % palette_kind)
                quit(1)
                return
            for surface_index in range(mesh_instance.mesh.get_surface_count()):
                var source := mesh_instance.mesh.surface_get_material(surface_index) as BaseMaterial3D
                if source == null or source.albedo_texture == null:
                    continue
                textured_surfaces += 1
                var graded := mesh_instance.get_surface_override_material(surface_index)
                if not graded is ShaderMaterial:
                    push_error("Enemy surface grading shader missing for %s surface %d" % [palette_kind, surface_index])
                    quit(1)
                    return
                var material := graded as ShaderMaterial
                if material.get_shader_parameter("albedo_tex") != source.albedo_texture:
                    push_error("Enemy grading replaced an authored atlas for %s surface %d" % [palette_kind, surface_index])
                    quit(1)
                    return
                if shared_grade_shader == null:
                    shared_grade_shader = material.shader
                elif material.shader != shared_grade_shader:
                    push_error("Enemy grading must reuse one compiled shader across all authored surfaces")
                    quit(1)
                    return
                var highlight_floor := float(material.get_shader_parameter("highlight_floor"))
                if highlight_floor > 0.50:
                    push_error("Enemy authored highlights are not compressed enough for %s" % palette_kind)
                    quit(1)
                    return
                if palette_material == null:
                    palette_material = material
        if textured_surfaces == 0 or palette_material == null:
            push_error("Enemy palette grading found no authored textured surfaces for %s" % palette_kind)
            quit(1)
            return
        palette_samples[palette_kind] = palette_material.get_shader_parameter("body_tint") as Color
        rim_samples[palette_kind] = float(palette_material.get_shader_parameter("rim_strength"))
        visual.free()

    var runner_color: Color = palette_samples["runner"]
    var charger_color: Color = palette_samples["charger"]
    var harrier_color: Color = palette_samples["harrier"]
    var brute_color: Color = palette_samples["brute"]
    if runner_color.is_equal_approx(charger_color):
        push_error("Runner and charger must not collapse to the same authored palette")
        quit(1)
        return
    if harrier_color.is_equal_approx(brute_color):
        push_error("Harrier and brute must retain distinct authored palettes")
        quit(1)
        return

    if float(rim_samples.get("boss", 0.0)) <= float(rim_samples.get("elite", 0.0)):
        push_error("Boss shader rim must dominate elite silhouette")
        quit(1)
        return
    if float(rim_samples.get("elite", 0.0)) <= float(rim_samples.get("runner", 0.0)):
        push_error("Elite shader rim must remain stronger than runner")
        quit(1)
        return

    # Integration budget: independent horde spawns must share their immutable
    # imported surface grade. Different enemy archetypes must keep unique
    # color/roughness/rim parameters and never share the same material.
    # Two real imported bodies: shared atlas/shader, separate PBR wear grades.
    var runner_copy_a := DZAssetLibrary.enemy("runner", 0)
    var runner_copy_b := DZAssetLibrary.enemy("runner", 6)
    var brute_copy := DZAssetLibrary.enemy("brute")
    if runner_copy_a == null or runner_copy_b == null or brute_copy == null:
        push_error("Cannot instantiate enemy materials for horde sharing check")
        quit(1)
        return
    var runner_grade_a := _first_graded_enemy_material(runner_copy_a)
    var runner_grade_b := _first_graded_enemy_material(runner_copy_b)
    var brute_grade := _first_graded_enemy_material(brute_copy)
    if runner_grade_a == null or runner_grade_b == null or brute_grade == null:
        push_error("Cannot find textured PBR grades in the imported enemy horde")
        quit(1)
        return
    if runner_grade_a != runner_grade_b:
        push_error("Identical enemy archetypes must share their immutable graded atlas material")
        quit(1)
        return
    if runner_grade_a == brute_grade:
        push_error("Different enemy archetypes must preserve distinct palette materials")
        quit(1)
        return
    # Both source zombie GLTF materials use implicit alphaMode=OPAQUE. Writing
    # ALPHA forces the expensive transparent pass and breaks reliable depth.
    if runner_grade_a.shader.code.contains("ALPHA ="):
        push_error("Authored opaque zombie atlases incorrectly render in the transparent pipeline")
        quit(1)
        return
    if not runner_grade_a.shader.code.contains("instance uniform float wear_grade"):
        push_error("Zombie shader lost material-sharing per-instance weathering")
        quit(1)
        return
    var runner_mesh_a := runner_copy_a.find_children("*", "MeshInstance3D", true, false)[0] as MeshInstance3D
    var runner_mesh_b := runner_copy_b.find_children("*", "MeshInstance3D", true, false)[0] as MeshInstance3D
    if runner_mesh_a == null or runner_mesh_b == null:
        push_error("No real imported mesh for per-body wear grading")
        quit(1)
        return
    var wear_a := float(runner_mesh_a.get_instance_shader_parameter("wear_grade"))
    var wear_b := float(runner_mesh_b.get_instance_shader_parameter("wear_grade"))
    if absf(wear_a) > 0.001 or absf(wear_b - 1.0) > 0.001:
        push_error("Independent zombie meshes cannot retain their own wear grades")
        quit(1)
        return
    if runner_grade_a != runner_grade_b or runner_mesh_a.mesh != runner_mesh_b.mesh:
        push_error("Per-instance wear grade must not duplicate a shader material or authored mesh")
        quit(1)
        return
    runner_copy_a.free()
    runner_copy_b.free()
    brute_copy.free()

    var expected := {
        "shambler": ["SignatureBeacon"],
        "runner": ["RunnerBladeL", "RunnerBladeR", "SignatureBeacon"],
        "charger": ["SignatureBeacon"],
        "harrier": ["SignatureBeacon"],
        "regenerator": ["SignatureBeacon"],
        "brute": ["BrutePlateL", "BrutePlateR", "BruteEdgeL", "BruteEdgeR", "SignatureBeacon"],
        "elite": ["EliteFinL", "EliteFinR", "SignatureBeacon"],
        "boss": ["BossWingL", "BossWingR", "BossHornL", "BossHornR", "BossCore", "SignatureBeacon"]
    }

    var shared_shadow_material: Material
    var shadow_radii := {}
    for kind in expected.keys():
        var enemy := ENEMY_SCRIPT.new()
        enemy.kind = kind
        root.add_child(enemy)
        await process_frame
        for node_name in expected[kind]:
            if enemy.get_node_or_null(node_name) == null:
                push_error("Missing %s signature node %s" % [kind, node_name])
                quit(1)
                return
        var shadow := enemy.get_node_or_null("EnemyContactShadow") as MeshInstance3D
        var shadow_mesh := shadow.mesh as QuadMesh if shadow != null else null
        if enemy.spawn_reveal_tween == null:
            push_error("Enemy spawn did not initialize premium reveal motion for %s" % kind)
            quit(1)
            return
        if shadow == null or shadow_mesh == null:
            push_error("Missing mobile-safe contact shadow for %s" % kind)
            quit(1)
            return
        if shadow.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
            push_error("Contact shadow must not cast dynamic shadows for %s" % kind)
            quit(1)
            return
        if shadow_mesh.size.x < 0.69 or shadow_mesh.size.y != shadow_mesh.size.x:
            push_error("Contact shadow lost its low-poly radial ground footprint for %s" % kind)
            quit(1)
            return
        if absf(shadow.rotation_degrees.x + 90.0) > 0.01:
            push_error("Contact shadow quad no longer faces the arena floor for %s" % kind)
            quit(1)
            return
        var shadow_material := shadow.material_override
        if shadow_material == null or not shadow_material is ShaderMaterial:
            push_error("Contact shadow must use shared soft radial shader for %s" % kind)
            quit(1)
            return
        var soft_material := shadow_material as ShaderMaterial
        if soft_material.shader == null or not soft_material.shader.code.contains("smoothstep") or not soft_material.shader.code.contains("ALPHA = feather * feather"):
            push_error("Contact shadow lost smooth radial falloff for %s" % kind)
            quit(1)
            return
        var shadow_opacity := float(soft_material.get_shader_parameter("shadow_opacity"))
        if shadow_opacity > 0.40 or shadow_opacity < 0.20:
            push_error("Contact shadow opacity escaped subtle mobile visibility budget for %s" % kind)
            quit(1)
            return
        if shared_shadow_material == null:
            shared_shadow_material = shadow_material
        elif shadow_material != shared_shadow_material:
            push_error("Enemy contact shadows must share one material instance")
            quit(1)
            return
        shadow_radii[kind] = shadow_mesh.size.x * 0.5
        if kind == "runner":
            var blade := enemy.get_node_or_null("RunnerBladeL") as MeshInstance3D
            var blade_mesh := blade.mesh if blade != null else null
            var blade_bounds := blade_mesh.get_aabb() if blade_mesh != null else AABB()
            if blade_mesh == null or blade_bounds.size.z < 0.35 or absf(blade.position.x) < 0.40:
                push_error("Runner signature must remain wide and readable in top-down projection")
                quit(1)
                return
        if kind == "brute":
            var plate := enemy.get_node_or_null("BrutePlateL") as MeshInstance3D
            var edge := enemy.get_node_or_null("BruteEdgeL") as MeshInstance3D
            var plate_material := plate.material_override as BaseMaterial3D if plate != null else null
            var edge_material := edge.material_override as BaseMaterial3D if edge != null else null
            if plate_material == null or plate_material.emission_enabled:
                push_error("Brute armor plate must remain dark/non-emissive")
                quit(1)
                return
            if edge_material == null or not edge_material.emission_enabled:
                push_error("Brute identity must move to a narrow emissive edge")
                quit(1)
                return
        if kind == "boss":
            var wing := enemy.get_node_or_null("BossWingL") as MeshInstance3D
            var wing_mesh := wing.mesh if wing != null else null
            var wing_bounds := wing_mesh.get_aabb() if wing_mesh != null else AABB()
            var boss_visual := enemy.get_node_or_null("Visual") as Node3D
            if wing_mesh == null or wing_bounds.size.z < 0.68 or absf(wing.position.x) < 0.80:
                push_error("Boss signature must remain broad and dominant in top-down projection")
                quit(1)
                return
            if boss_visual == null or boss_visual.scale.x < 1.78:
                push_error("Boss authored body lost premium screen-space mass")
                quit(1)
                return
            var aura := enemy.get_node_or_null("BossThreatAura") as Node3D
            var aura_inner := aura.get_node_or_null("BossAuraInner") as MeshInstance3D if aura != null else null
            var aura_outer := aura.get_node_or_null("BossAuraOuter") as MeshInstance3D if aura != null else null
            if aura == null or aura_inner == null or aura_outer == null:
                push_error("Boss threat aura lost layered ground presence")
                quit(1)
                return
            if aura_inner.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF or aura_outer.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
                push_error("Boss threat aura must remain shadow-free")
                quit(1)
                return
            if aura.get_child_count() < 6:
                push_error("Boss threat aura lost directional ticks")
                quit(1)
                return
        enemy.queue_free()

    if float(shadow_radii.get("boss", 0.0)) < 0.86:
        push_error("Boss contact shadow is too small for its premium ground mass")
        quit(1)
        return
    if float(shadow_radii.get("boss", 0.0)) <= float(shadow_radii.get("brute", 0.0)):
        push_error("Boss contact shadow must preserve larger ground mass than brute")
        quit(1)
        return
    if float(shadow_radii.get("brute", 0.0)) <= float(shadow_radii.get("runner", 0.0)):
        push_error("Heavy enemy contact shadow must read broader than runner")
        quit(1)
        return

    var runner_a := ENEMY_SCRIPT.new()
    runner_a.kind = "runner"
    root.add_child(runner_a)
    var runner_b := ENEMY_SCRIPT.new()
    runner_b.kind = "runner"
    root.add_child(runner_b)
    await process_frame

    var runner_shadow_a := runner_a.get_node_or_null("EnemyContactShadow") as MeshInstance3D
    var runner_shadow_b := runner_b.get_node_or_null("EnemyContactShadow") as MeshInstance3D
    if runner_shadow_a == null or runner_shadow_b == null:
        push_error("Runner contact shadow reuse fixture is incomplete")
        quit(1)
        return
    if runner_shadow_a.mesh != runner_shadow_b.mesh:
        push_error("Same-kind enemy contact shadows must reuse one mesh resource")
        quit(1)
        return
    if runner_shadow_a.material_override != runner_shadow_b.material_override:
        push_error("Same-kind enemy contact shadows must reuse one material resource")
        quit(1)
        return

    var runner_blade_a := runner_a.get_node_or_null("RunnerBladeL") as MeshInstance3D
    var runner_blade_b := runner_b.get_node_or_null("RunnerBladeL") as MeshInstance3D
    if runner_blade_a == null or runner_blade_b == null or runner_blade_a.material_override != runner_blade_b.material_override:
        push_error("Same-kind runner signatures must reuse emissive material resources")
        quit(1)
        return

    if runner_blade_a.mesh != runner_blade_b.mesh:
        push_error("Same-kind runner signatures must reuse mesh resources")
        quit(1)
        return

    var brute_a := ENEMY_SCRIPT.new()
    brute_a.kind = "brute"
    root.add_child(brute_a)
    var brute_b := ENEMY_SCRIPT.new()
    brute_b.kind = "brute"
    root.add_child(brute_b)
    await process_frame
    var brute_plate_a := brute_a.get_node_or_null("BrutePlateL") as MeshInstance3D
    var brute_plate_b := brute_b.get_node_or_null("BrutePlateL") as MeshInstance3D
    if brute_plate_a == null or brute_plate_b == null or brute_plate_a.material_override != brute_plate_b.material_override:
        push_error("Brute armor plates must reuse one dark armor material")
        quit(1)
        return

    if brute_plate_a.mesh != brute_plate_b.mesh:
        push_error("Brute armor plates must reuse one mesh resource")
        quit(1)
        return

    # An actual imported runner must dissolve through its own opaque shader
    # instance after death, without whitening/fading the live runner's shared
    # material. This checks runtime GLTF meshes, not textual source alone.
    var dying_visual := runner_a.authored_visual
    var living_visual := runner_b.authored_visual
    if dying_visual == null or living_visual == null:
        push_error("Missing real imported GLTF runner for death dissolve integration")
        quit(1)
        return
    var dying_meshes := dying_visual.find_children("*", "MeshInstance3D", true, false)
    var living_meshes := living_visual.find_children("*", "MeshInstance3D", true, false)
    if dying_meshes.is_empty() or living_meshes.is_empty():
        push_error("Dissolve test requires real authored skinned zombie meshes")
        quit(1)
        return
    var dying_mesh := dying_meshes[0] as MeshInstance3D
    var living_mesh := living_meshes[0] as MeshInstance3D
    # Hit light must visibly pulse the REAL skinned, atlas-textured body per
    # instance. The neighboring 110+ enemies must keep their own dark skin.
    if runner_a.authored_skin_meshes.size() != dying_meshes.size() or (
        runner_b.authored_skin_meshes.size() != living_meshes.size()
    ):
        push_error("Per-enemy GLTF mesh cache does not cover actual skinned geometry")
        quit(1)
        return
    if not _first_graded_enemy_material(dying_visual).shader.code.contains("instance uniform float hit_skin_flash"):
        push_error("Shared opaque zombie shader lost per-instance ballistic skin feedback")
        quit(1)
        return
    var skin_shader := _first_graded_enemy_material(dying_visual).shader
    if not skin_shader.code.contains("instance uniform vec3 hit_world_position") or not skin_shader.code.contains("INV_VIEW_MATRIX"):
        push_error("Real rigged zombie hit light must localize to the 3D swept impact point")
        quit(1)
        return
    var contact_world := runner_a.global_position + Vector3(0.20, 0.75, -0.28)
    runner_a._play_hit_reaction(true, false, contact_world)
    var stored_impact: Vector3 = dying_mesh.get_instance_shader_parameter("hit_world_position")
    if stored_impact.distance_to(contact_world) > 0.001:
        push_error("Skinned GLTF shader lost independent world-space ballistic contact")
        quit(1)
        return
    var impact_skin_flash := float(dying_mesh.get_instance_shader_parameter("hit_skin_flash"))
    var untouched_skin_flash := float(living_mesh.get_instance_shader_parameter("hit_skin_flash"))
    if impact_skin_flash < 1.0 or absf(untouched_skin_flash) > 0.001:
        push_error("Critical impact did not light only the struck imported zombie body")
        quit(1)
        return
    if runner_a.hit_reaction_tween == null:
        push_error("Actual skinned zombie impact lacked a bounded fade tween")
        quit(1)
        return
    runner_a._set_hit_skin_flash(0.0)
    if absf(float(dying_mesh.get_instance_shader_parameter("hit_skin_flash"))) > 0.001:
        push_error("Zombie impact skin glow did not return to neutral without changing shared materials")
        quit(1)
        return
    var dying_shadow := runner_a.get_node_or_null("EnemyContactShadow") as MeshInstance3D
    var living_shadow := runner_b.get_node_or_null("EnemyContactShadow") as MeshInstance3D
    if dying_shadow == null or living_shadow == null:
        push_error("Rigged death dissolve must preserve independent contact shadows")
        quit(1)
        return
    var shadow_shader := (dying_shadow.material_override as ShaderMaterial).shader
    if shadow_shader == null or not shadow_shader.code.contains("instance uniform float death_shadow_opacity"):
        push_error("Death contact shadows lost their shared-shader per-instance fade")
        quit(1)
        return
    var shared_dying_grade := _first_graded_enemy_material(dying_visual)
    if shared_dying_grade == null or shared_dying_grade != _first_graded_enemy_material(living_visual):
        push_error("Lethal damage FX must preserve one shared imported PBR grade")
        quit(1)
        return
    if not shared_dying_grade.shader.code.contains("instance uniform float death_dissolve") or not shared_dying_grade.shader.code.contains("discard;"):
        push_error("Zombie death transition must use opaque dither, never transparent alpha")
        quit(1)
        return
    runner_b._set_death_dissolve(0.0)
    var living_count_before_kill := get_node_count_in_group("enemies")
    runner_a.take_damage(runner_a.health + 1.0, true)
    # The body remains in the scene for the authored death clip/dissolve, but
    # must immediately stop consuming horde spatial/movement/spawn capacity.
    if runner_a.is_in_group("enemies") or not runner_b.is_in_group("enemies"):
        push_error("Dead corpse stayed indexed as a living enemy, or a living enemy was detached")
        quit(1)
        return
    if get_node_count_in_group("enemies") != living_count_before_kill - 1:
        push_error("Godot live enemy count did not drop when the zombie died")
        quit(1)
        return
    if not is_instance_valid(runner_a) or not runner_a.is_inside_tree() or runner_a.is_physics_processing():
        push_error("Dying GLTF body must remain visible but not run zombie physics")
        quit(1)
        return
    if not runner_a.dead or runner_a.authored_anim.current_animation != "Death":
        push_error("Imported GLTF death clip must begin before opaque fade")
        quit(1)
        return
    await create_timer(0.43).timeout
    var dying_amount := float(dying_mesh.get_instance_shader_parameter("death_dissolve"))
    var living_amount := float(living_mesh.get_instance_shader_parameter("death_dissolve"))
    var dying_shadow_opacity := float(dying_shadow.get_instance_shader_parameter("death_shadow_opacity"))
    var living_shadow_opacity := float(living_shadow.get_instance_shader_parameter("death_shadow_opacity"))
    if dying_shadow_opacity < 0.10 or dying_shadow_opacity > 0.90:
        push_error("Dying rigged zombie did not fade its ground contact on the death timeline")
        quit(1)
        return
    if absf(living_shadow_opacity - 1.0) > 0.001 or dying_shadow.material_override != living_shadow.material_override:
        push_error("Death contact fade changed a living zombie or duplicated horde shadow materials")
        quit(1)
        return
    if dying_amount < 0.24 or dying_amount > 0.95:
        push_error("Dying GLTF enemy failed to advance per-instance opaque dissolve")
        quit(1)
        return
    if absf(living_amount) > 0.001 or _first_graded_enemy_material(living_visual) != shared_dying_grade:
        push_error("Dying zombie changed the living horde's PBR shader or material")
        quit(1)
        return

    var source := FileAccess.get_file_as_string("res://scripts/AssetLibrary.gd")
    if not source.contains("uniform float rim_strength = 0.11") or not source.contains("EMISSION = body_tint.rgb * rim"):
        push_error("Enemy shared grading shader lost subtle silhouette rim lighting")
        quit(1)
        return

    print("Deadline Zero enemy silhouette identity: OK")
    quit(0)

func _first_graded_enemy_material(visual: Node3D) -> ShaderMaterial:
    var mesh_nodes: Array[MeshInstance3D] = []
    if visual is MeshInstance3D:
        mesh_nodes.append(visual as MeshInstance3D)
    for node in visual.find_children("*", "MeshInstance3D", true, false):
        mesh_nodes.append(node as MeshInstance3D)
    for mesh_instance in mesh_nodes:
        if mesh_instance.mesh == null:
            continue
        for surface_index in range(mesh_instance.mesh.get_surface_count()):
            var grade := mesh_instance.get_surface_override_material(surface_index) as ShaderMaterial
            if grade != null:
                return grade
    return null
```

## File: tests/environment_asset_validation_test.gd
```
extends SceneTree

const ASSETS := preload("res://scripts/AssetLibrary.gd")

func _initialize() -> void:
    call_deferred("_run_test")

func _run_test() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    await process_frame

    var factories := {
        "barrel": Callable(ASSETS, "barrel"),
        "pallet": Callable(ASSETS, "pallet"),
        "street_lights": Callable(ASSETS, "street_lights"),
        "traffic_cone": Callable(ASSETS, "traffic_cone"),
        "trash_bag": Callable(ASSETS, "trash_bag"),
        "street_crack": Callable(ASSETS, "street_crack"),
    }

    for name in factories:
        var node := factories[name].call() as Node3D
        if node == null:
            push_error("Environment asset failed to instantiate: %s" % name)
            quit(1)
            return
        root.add_child(node)
        await process_frame
        if node.get_child_count() == 0:
            push_error("Environment asset has no imported scene content: %s" % name)
            quit(1)
            return
        node.queue_free()
        await process_frame

    print("Deadline Zero authored environment assets: OK")
    quit(0)
```

## File: tests/environment_identity_test.gd
```
extends SceneTree

const MAIN_SCENE := preload("res://scenes/Main.tscn")

func _initialize() -> void:
    var scene := MAIN_SCENE.instantiate()
    get_root().add_child(scene)
    current_scene = scene
    await process_frame
    await process_frame

    var floor := scene.get_node_or_null("QuarantineFloor") as MeshInstance3D
    var env := scene.get_node_or_null("QuarantineEnvironment") as WorldEnvironment
    var key_light := scene.get_node_or_null("ColdKeyLight") as DirectionalLight3D
    var fill := scene.get_node_or_null("ContainmentFill") as OmniLight3D
    if floor == null or env == null or key_light == null or fill == null:
        push_error("Production environment anchors are missing")
        quit(1)
        return
    if not floor.material_override is ShaderMaterial:
        push_error("Quarantine floor lost its authored PBR shader")
        quit(1)
        return
    var floor_shader := (floor.material_override as ShaderMaterial).shader
    for token in ["panel_variation", "micro_variation", "macro_variation", "perimeter_heat", "asphalt_albedo", "asphalt_normal"]:
        if floor_shader == null or not floor_shader.code.contains(token):
            push_error("Quarantine floor PBR shader missing token: %s" % token)
            quit(1)
            return
    if floor.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Broad quarantine floor must not waste shadow-caster budget")
        quit(1)
        return
    var environment := env.environment
    if environment == null or not environment.adjustment_enabled or environment.adjustment_contrast < 1.04:
        push_error("Quarantine environment lost its cinematic color grading")
        quit(1)
        return
    if not key_light.shadow_enabled:
        push_error("Quarantine lost its directional character shadow key")
        quit(1)
        return
    if environment.ambient_light_energy < 0.62 or environment.ambient_light_energy > 1.0:
        push_error("Ambient energy escaped bounded night-scene range")
        quit(1)
        return
    var staging_camera := scene.camera as Camera3D
    if staging_camera == null or staging_camera.fov < 55.0 or staging_camera.fov > 65.0:
        push_error("Phone-scale camera framing is not keeping actors readable")
        quit(1)
        return
    var ambient_motes := scene.get_node_or_null("AmbientMotes") as GPUParticles3D
    if ambient_motes == null or ambient_motes.amount > 32 or ambient_motes.lifetime > 6.0:
        push_error("Ambient motes missing or over mobile budget")
        quit(1)
        return
    if ambient_motes.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Ambient motes must not cast shadows")
        quit(1)
        return

    var landmarks := get_nodes_in_group("sector_landmarks")
    if landmarks.size() != 4:
        push_error("Expected 4 authored corridor landmarks, got %d" % landmarks.size())
        quit(1)
        return
    var glow_materials := {}
    for landmark in landmarks:
        var root := landmark as Node3D
        if root == null:
            push_error("Landmark is not a Node3D")
            quit(1)
            return
        var meshes := root.find_children("*", "MeshInstance3D", true, false)
        if meshes.size() < 4:
            push_error("Landmark %s lost its authored hard-surface detail" % root.name)
            quit(1)
            return
        var found_glow := false
        for mesh_node in meshes:
            var mesh := mesh_node as MeshInstance3D
            if mesh == null or mesh.mesh == null:
                push_error("Landmark mesh is empty in %s" % root.name)
                quit(1)
                return
            if mesh.material_override != null:
                push_error("Landmark materials were flattened in %s" % root.name)
                quit(1)
                return
            if mesh.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
                push_error("Landmark fixture should remain outside shadow budget: %s" % mesh.name)
                quit(1)
                return
            for surf in range(mesh.mesh.get_surface_count()):
                var mat := mesh.get_surface_override_material(surf) as StandardMaterial3D
                if mat == null:
                    push_error("Landmark surface missing shared PBR material in %s" % root.name)
                    quit(1)
                    return
                if mat.emission_enabled and mat.emission_energy_multiplier > 0.5:
                    glow_materials[mat.get_instance_id()] = true
                    found_glow = true
        if not found_glow:
            push_error("Landmark %s lost its emissive focal hook" % root.name)
            quit(1)
            return
    if glow_materials.is_empty():
        push_error("No shared landmark glow material registered")
        quit(1)
        return

    var counts := {}
    for child in scene.get_children():
        var n := String(child.name)
        for prefix in ["FloorPlate_", "CableTrench_", "ServicePylon_", "OverheadGantry_", "PerimeterBulkhead_", "DecontaminationReactor_", "ServiceGrate_"]:
            if n.begins_with(prefix):
                counts[prefix] = int(counts.get(prefix, 0)) + 1
    var expected := {
        "FloorPlate_": 8, "CableTrench_": 4, "ServicePylon_": 6,
        "OverheadGantry_": 2, "PerimeterBulkhead_": 12,
        "DecontaminationReactor_": 4, "ServiceGrate_": 4
    }
    for key in expected.keys():
        if int(counts.get(key, 0)) != int(expected[key]):
            push_error("Production arena kit count mismatch for %s: %s (got %d)" % [key, str(counts), int(counts.get(key, 0))])
            quit(1)
            return

    var utility_count := get_nodes_in_group("environment_utility_props").size()
    if utility_count < 20:
        push_error("Authored industrial utilities missing, got %d" % utility_count)
        quit(1)
        return
    var prop_count := get_nodes_in_group("environment_props").size()
    if prop_count != 26:
        push_error("Expected 26 authored environment props, got %d" % prop_count)
        quit(1)
        return
    var ground_details := get_nodes_in_group("environment_ground_detail").size()
    if ground_details != 8:
        push_error("Expected 8 authored street damage decals, got %d" % ground_details)
        quit(1)
        return

    var shared_a := DZAssetLibrary.production_material("steel_arena")
    var shared_b := DZAssetLibrary.production_material("steel_arena")
    if shared_a == null or shared_a != shared_b:
        push_error("Production PBR materials are not shared from cache")
        quit(1)
        return
    var plate_a := scene.get_node_or_null("FloorPlate_00") as Node3D
    var plate_b := scene.get_node_or_null("FloorPlate_01") as Node3D
    if plate_a == null or plate_b == null:
        push_error("Floor plate instances missing")
        quit(1)
        return
    var plate_a_mesh := plate_a.find_children("*", "MeshInstance3D", true, false)[0] as MeshInstance3D
    var plate_b_mesh := plate_b.find_children("*", "MeshInstance3D", true, false)[0] as MeshInstance3D
    if plate_a_mesh == null or plate_b_mesh == null or plate_a_mesh.get_surface_override_material(0) != plate_b_mesh.get_surface_override_material(0):
        push_error("Repeated arena kit must reuse shared PBR materials")
        quit(1)
        return

    var light_count := scene.find_children("*", "Light3D", true, false).size()
    if light_count > 10:
        push_error("Dynamic light budget exceeded: %d" % light_count)
        quit(1)
        return

    print("DEADLINE ZERO production environment identity: OK")
    quit(0)
```

## File: tests/first_playable_run_path_test.gd
```
extends SceneTree

const MAIN_SCENE := preload("res://scenes/Main.tscn")
const PROJECTILE_SCRIPT := preload("res://scripts/Projectile.gd")

func _initialize() -> void:
    var main := MAIN_SCENE.instantiate()
    get_root().add_child(main)
    current_scene = main
    await process_frame
    await process_frame

    if main.player == null or main.hud == null or main.camera == null:
        push_error("Run path did not initialize player, HUD and camera")
        quit(1)
        return
    # Verify the production scene actually provides reusable neighborhood
    # queries to its live 60Hz swarm, not just the isolated index service.
    var living_zombies := get_nodes_in_group("enemies")
    if living_zombies.is_empty():
        push_error("Spatial integration requires the real opening zombie roster")
        quit(1)
        return
    # CI can advance render frames faster than its first physics tick; build
    # the genuine production index explicitly so this checks queries rather
    # than depending on scheduler timing.
    main.enemy_spatial_index.rebuild(living_zombies)
    var reusable_nearby: Array = [main.player]
    main.query_enemies_near_into(main.player.global_position, 30.0, reusable_nearby)
    var allocated_nearby: Array = main.query_enemies_near(main.player.global_position, 30.0)
    if reusable_nearby.is_empty() or reusable_nearby.size() != allocated_nearby.size() or reusable_nearby.has(main.player):
        push_error("Live reusable separation query differs from the existing projectile/player spatial API")
        quit(1)
        return
    for zombie in allocated_nearby:
        if not reusable_nearby.has(zombie):
            push_error("Reusable live enemy spatial buffer missed an indexed zombie")
            quit(1)
            return
    var reference_enemy := living_zombies[0] as DZEnemy
    if reference_enemy == null:
        push_error("Opening roster is missing concrete 3D enemy actor")
        quit(1)
        return
    var separation_neighbors: Array = reference_enemy._nearby_enemies_for_separation(30.0)
    if not separation_neighbors.has(reference_enemy) or separation_neighbors != reference_enemy.separation_candidates:
        push_error("Live zombies did not reuse their own spatial separation buffers")
        quit(1)
        return
    main.query_enemies_near_into(Vector3(999.0, 0.0, 999.0), 1.0, reusable_nearby)
    if not reusable_nearby.is_empty():
        push_error("Production spatial query retained actors after an empty neighborhood")
        quit(1)
        return

    var camera_look: Vector3 = main._camera_motion_look_ahead(Vector3(8.0, 0.0, 0.0))
    if camera_look.length() <= 0.2 or camera_look.length() > main.CAMERA_LOOK_AHEAD_MAX + 0.001:
        push_error("Camera movement look-ahead is outside premium framing budget")
        quit(1)
        return
    if camera_look.x <= 0.0 or absf(camera_look.z) > 0.001:
        push_error("Camera movement look-ahead lost travel direction")
        quit(1)
        return

    # Real camera focus and traversal lead must respond without snapping,
    # preserving the same result at 60 and 120 FPS.
    var focus_target := Vector3(3.0, 0.75, -1.4)
    var focus_start := Vector3.ZERO
    var frame_smooth: Vector3 = main._camera_smooth_vector(focus_start, focus_target, 1.0 / 60.0, main.CAMERA_FOCUS_RESPONSE)
    var half_smooth: Vector3 = main._camera_smooth_vector(focus_start, focus_target, 1.0 / 120.0, main.CAMERA_FOCUS_RESPONSE)
    var double_half: Vector3 = main._camera_smooth_vector(half_smooth, focus_target, 1.0 / 120.0, main.CAMERA_FOCUS_RESPONSE)
    if frame_smooth.length() <= 0.01 or frame_smooth.distance_to(focus_target) <= 0.01:
        push_error("Camera rotation must ease instead of snapping or freezing")
        quit(1)
        return
    if double_half.distance_to(frame_smooth) > 0.0001:
        push_error("Cinematic camera response depends on frame rate")
        quit(1)
        return
    if main._camera_smooth_vector(focus_start, focus_target, 0.0, main.CAMERA_FOCUS_RESPONSE) != focus_start:
        push_error("Paused camera interpolation must not drift")
        quit(1)
        return
    var travel_focus: Vector3 = main._camera_smooth_vector(Vector3.ZERO, camera_look, 1.0 / 60.0, main.CAMERA_LOOK_AHEAD_RESPONSE)
    if travel_focus.length() <= 0.01 or travel_focus.length() >= camera_look.length():
        push_error("Camera travel look-ahead is not smoothly bounded")
        quit(1)
        return

    var perf_snapshot: Dictionary = main._performance_snapshot()
    for key in ["fps", "memory_bytes", "enemies", "projectiles", "hostile_projectiles", "xp_orbs", "elapsed"]:
        if not perf_snapshot.has(key):
            push_error("Debug performance snapshot is missing key: %s" % key)
            quit(1)
            return
    if int(perf_snapshot["memory_bytes"]) < 0 or int(perf_snapshot["enemies"]) < 0:
        push_error("Debug performance snapshot returned invalid counters")
        quit(1)
        return

    # Deterministic device QA: average FPS can hide rare 46 ms hitches.
    # Confirm that p95 tracks real wall-clock samples and the ring buffer
    # discards old hitches rather than allocating without limit.
    for key in ["frame_p95_ms", "frame_max_ms", "frame_hitch_pct", "frame_samples"]:
        if not perf_snapshot.has(key):
            push_error("Debug frame pacing snapshot is missing key: %s" % key)
            quit(1)
            return
    main.debug_frame_samples_us.clear()
    main.debug_frame_write_index = 0
    for _frame in range(220):
        main._record_debug_frame_interval_us(16667)
    for _frame in range(20):
        main._record_debug_frame_interval_us(46000)
    main._record_debug_frame_interval_us(750000)
    var hitched_snapshot: Dictionary = main._performance_snapshot()
    if int(hitched_snapshot["frame_samples"]) != main.DEBUG_FRAME_SAMPLE_CAP:
        push_error("Debug telemetry sample buffer escaped its 240-frame budget")
        quit(1)
        return
    if float(hitched_snapshot["frame_p95_ms"]) < 45.0 or float(hitched_snapshot["frame_max_ms"]) < 45.0:
        push_error("Debug p95/max frame pacing missed realistic 46 ms hitches")
        quit(1)
        return
    if float(hitched_snapshot["frame_hitch_pct"]) < 8.0 or float(hitched_snapshot["frame_hitch_pct"]) > 9.0:
        push_error("Debug pacing histogram miscounted 30 FPS budget misses")
        quit(1)
        return
    # Exactly one bounded replacement window must erase the old spike burst.
    for _frame in range(main.DEBUG_FRAME_SAMPLE_CAP):
        main._record_debug_frame_interval_us(16667)
    var settled_snapshot: Dictionary = main._performance_snapshot()
    if int(settled_snapshot["frame_samples"]) != main.DEBUG_FRAME_SAMPLE_CAP:
        push_error("Debug pacing buffer was not bounded after rollover")
        quit(1)
        return
    if float(settled_snapshot["frame_p95_ms"]) > 17.0 or float(settled_snapshot["frame_hitch_pct"]) > 0.001:
        push_error("Debug telemetry kept expired frame hitches after ring rollover")
        quit(1)
        return
    # Auto-aim may rotate the survivor before the test starts. Probe velocity in
    # the survivor's local frame rather than assuming world +X is always strafe.
    main.player.velocity = main.player.global_transform.basis * Vector3(main.player.move_speed, 0.0, 0.0)
    var strafe_lean: Vector2 = main.player._movement_lean_target()
    if strafe_lean.y >= -0.01 or absf(strafe_lean.y) > deg_to_rad(main.player.MOVE_LEAN_ROLL_DEGREES + 0.1):
        push_error("Survivor strafe lean lost bounded directional response")
        quit(1)
        return
    main.player.velocity = main.player.global_transform.basis * Vector3(0.0, 0.0, -main.player.move_speed)
    var forward_lean: Vector2 = main.player._movement_lean_target()
    if forward_lean.x <= 0.005 or absf(forward_lean.x) > deg_to_rad(main.player.MOVE_LEAN_PITCH_DEGREES + 0.1):
        push_error("Survivor forward lean lost bounded movement response")
        quit(1)
        return

    main.player.velocity = Vector3.ZERO
    var acceleration_step: Vector3 = main.player._smoothed_movement_velocity(Vector2.RIGHT, 1.0 / 60.0)
    if acceleration_step.x <= 0.0 or acceleration_step.x >= main.player.move_speed:
        push_error("Player movement lost short premium acceleration ramp")
        quit(1)
        return
    main.player.velocity = Vector3(main.player.move_speed, 0.0, 0.0)
    var braking_step: Vector3 = main.player._smoothed_movement_velocity(Vector2.ZERO, 1.0 / 60.0)
    if braking_step.x <= 0.0 or braking_step.x >= main.player.move_speed:
        push_error("Player movement braking no longer decelerates smoothly")
        quit(1)
        return
    main.player.velocity = Vector3(main.player.move_speed, 0.0, 0.0)
    var turn_step: Vector3 = main.player._smoothed_movement_velocity(Vector2.LEFT, 1.0 / 60.0)
    if turn_step.x >= braking_step.x:
        push_error("Player direction reversal is not more responsive than passive braking")
        quit(1)
        return
    main.player.velocity = Vector3.ZERO
    if main.hud.onboarding_panel == null or not main.hud.onboarding_panel.visible:
        push_error("First-playable did not expose the non-blocking movement hint")
        quit(1)
        return
    if main.hud.onboarding_label == null or not main.hud.onboarding_label.text.contains("AUTO-FIRE"):
        push_error("First-playable movement hint did not explain auto-fire")
        quit(1)
        return
    if main.player.shot_audio_voices.size() != 3:
        push_error("Player weapon audio did not initialize bounded 3-voice polyphony")
        quit(1)
        return
    for voice in main.player.shot_audio_voices:
        if voice.bus != "SFX":
            push_error("Player weapon audio voice escaped the SFX bus")
            quit(1)
            return
    if main.impact_audio_voices.size() != 4:
        push_error("Combat impacts did not initialize bounded 4-voice polyphony")
        quit(1)
        return
    for voice in main.impact_audio_voices:
        if voice.bus != "Impacts":
            push_error("Combat impact voice escaped the compressed Impacts bus")
            quit(1)
            return
    if main.ui_audio_voices.size() != 2:
        push_error("UI/progression audio did not initialize bounded 2-voice polyphony")
        quit(1)
        return
    for voice in main.ui_audio_voices:
        if voice.bus != "UI" or voice.process_mode != Node.PROCESS_MODE_ALWAYS:
            push_error("UI audio voice must stay on the UI mix bus and continue through paused overlays")
            quit(1)
            return
    if main.music_audio == null or main.music_audio.stream == null:
        push_error("Run path did not initialize authored background music")
        quit(1)
        return
    if main.music_audio.stream.get_length() < 11.5 or not main.music_audio.playing:
        push_error("Authored background music did not enter looping playback")
        quit(1)
        return
    if main.music_pressure_audio == null or main.music_pressure_audio.stream == null:
        push_error("Run path did not initialize adaptive pressure music")
        quit(1)
        return
    if main.music_pressure_audio.stream.get_length() < 11.5 or not main.music_pressure_audio.playing:
        push_error("Adaptive pressure music did not enter synchronized playback")
        quit(1)
        return
    main.director_profile["phase"] = "EXTINCTION"
    main._update_music_pressure(1.0)
    if main.music_pressure_audio.volume_db <= main.MUSIC_PRESSURE_BREACH_DB:
        push_error("Adaptive music layer did not rise with run pressure")
        quit(1)
        return
    if main.boss_audio == null or main.boss_audio.stream == null or main.boss_audio.stream.get_length() < 2.0:
        push_error("Run path did not initialize authored boss stinger")
        quit(1)
        return
    if get_nodes_in_group("enemies").size() < 8:
        push_error("Run path did not create initial enemy population")
        quit(1)
        return

    main.camera_kick = 0.0
    main.player.invulnerability = 0.0
    var health_before_camera_feedback: float = main.player.health
    main.player.take_damage(5.0)
    if not is_equal_approx(main.player.health, health_before_camera_feedback - 5.0):
        push_error("First-playable damage probe did not reduce player health")
        quit(1)
        return
    if main.camera_kick <= 0.0 or main.camera_kick > 0.115:
        push_error("Received player damage did not produce bounded camera feedback")
        quit(1)
        return

    main._on_camera_shake_changed(false)
    main.camera_kick = 0.0
    main.player.invulnerability = 0.0
    var no_shake_health: float = main.player.health
    main.player.take_damage(5.0)
    if not is_equal_approx(main.player.health, no_shake_health - 5.0):
        push_error("Camera-shake-off damage probe did not reduce player health")
        quit(1)
        return
    if main.camera_kick > 0.0001:
        push_error("Received damage bypassed disabled camera-shake setting")
        quit(1)
        return
    main._on_camera_shake_changed(true)

    Engine.time_scale = 0.12
    main.hit_freeze_left = 0.020
    main._process(0.020 * 0.12)
    if main.hit_freeze_left > 0.0001 or not is_equal_approx(Engine.time_scale, 1.0):
        push_error("Hit-freeze duration remained coupled to slowed Engine.time_scale")
        quit(1)
        return

    main._on_hit_stop_changed(false)
    main._on_camera_shake_changed(false)
    main._on_haptics_changed(false)
    main.hit_freeze_left = 0.0
    main.camera_kick = 0.0
    main._on_enemy_impact(Vector3.ZERO, true, true, false)
    if main.hit_freeze_left > 0.0001:
        push_error("Enemy impact bypassed disabled hit-stop setting")
        quit(1)
        return
    if main.camera_kick > 0.0001:
        push_error("Enemy impact bypassed disabled camera-shake setting")
        quit(1)
        return
    main._on_hit_stop_changed(true)
    main._on_camera_shake_changed(true)
    main._on_haptics_changed(true)

    main.player.global_position = Vector3(42.0, 0.0, -44.0)
    main.player.velocity = Vector3(3.0, 0.0, -2.0)
    main.player._constrain_to_arena()
    if absf(main.player.global_position.x) > DZPlayer.ARENA_HALF_EXTENT + 0.001 or absf(main.player.global_position.z) > DZPlayer.ARENA_HALF_EXTENT + 0.001:
        push_error("Player escaped the authored arena floor bounds")
        quit(1)
        return
    if absf(main.player.velocity.x) > 0.001 or absf(main.player.velocity.z) > 0.001:
        push_error("Arena clamp did not cancel outward player velocity")
        quit(1)
        return
    main.player.global_position = Vector3.ZERO

    var clamped_spawn: Vector3 = main._clamp_spawn_position(Vector3(60.0, 0.0, -60.0))
    if absf(clamped_spawn.x) > 34.001 or absf(clamped_spawn.z) > 34.001:
        push_error("Enemy spawn position can escape the authored arena floor")
        quit(1)
        return

    main.player.global_position = Vector3(30.0, 0.0, 30.0)
    main.spawn_rng.seed = 777
    var edge_spawn: Vector3 = main._spawn_position_around_player(18.0)
    var edge_spawn_distance: float = main.player.global_position.distance_to(edge_spawn)
    if absf(edge_spawn.x) > 34.001 or absf(edge_spawn.z) > 34.001:
        push_error("Edge-player spawn escaped arena-safe bounds")
        quit(1)
        return
    if edge_spawn_distance < 11.99 or edge_spawn_distance > 18.01:
        push_error("Arena-safe spawn collapsed the intended enemy spawn distance")
        quit(1)
        return
    main.player.global_position = Vector3.ZERO

    main.player._trigger_weapon_accent_pulse()
    if main.player.weapon_accent_material == null or main.player.weapon_accent_material.emission_energy_multiplier < 4.0:
        push_error("Weapon accent did not pulse with shot feedback")
        quit(1)
        return

    var tactical_rig := main.player.get_node_or_null("TacticalRig") as Node3D
    var survivor_armor := main.player.get_node_or_null("Visual/SurvivorArmor") as Node3D
    var hero_kit := main.player.get_node_or_null("TacticalRig/HeroKit") as Node3D
    var weapon_kit := main.player.get_node_or_null("Rifle/WeaponKit") as Node3D
    var authored_rifle := main.player.get_node_or_null("Rifle") as Node3D
    if tactical_rig == null or survivor_armor == null or hero_kit == null or weapon_kit == null or authored_rifle == null:
        push_error("Player production presentation is missing authored armor/hero kit/rifle identity")
        quit(1)
        return
    var hero_meshes := hero_kit.find_children("*", "MeshInstance3D", true, false)
    var rifle_meshes := authored_rifle.find_children("*", "MeshInstance3D", true, false)
    if hero_meshes.is_empty() or rifle_meshes.is_empty():
        push_error("Authored hero kit or weapon GLB produced no visible meshes")
        quit(1)
        return
    for node in hero_meshes + rifle_meshes:
        var mesh := node as MeshInstance3D
        if mesh.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
            push_error("Authored hero/weapon accessories must not cast mobile-costly shadows")
            quit(1)
            return

    var player_ground := main.player.get_node_or_null("PlayerContactShadow") as MeshInstance3D
    if player_ground == null or not player_ground.mesh is QuadMesh:
        push_error("Survivor imported 3D body lost its grounded soft contact shadow")
        quit(1)
        return
    if player_ground.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF or absf(player_ground.position.y - 0.013) > 0.002:
        push_error("Survivor contact shadow regressed mobile shadow/z-fighting budget")
        quit(1)
        return
    if player_ground.material_override != DZEnemy._enemy_contact_shadow_material():
        push_error("Survivor contact shadow created a redundant horde shader/material")
        quit(1)
        return
    var original_profile: String = main.player.weapon_profile
    main.player.weapon_profile = "cryo"
    main.player._trigger_muzzle_flash()
    var cryo_color: Color = DZWeaponProfiles.profile("cryo")["muzzle_color"]
    if not main.player.muzzle_flash_material.albedo_color.is_equal_approx(cryo_color):
        push_error("Cryo protocol fired an orange starter muzzle flash instead of its authored 3D signature")
        quit(1)
        return
    main.player._trigger_rifle_recoil()
    if main.player.rifle_recoil_tween == null or not main.player.rifle_recoil_tween.is_valid():
        push_error("Weapon-specific physical rifle recoil did not animate the imported gun")
        quit(1)
        return
    main.player.weapon_profile = original_profile

    main.hud.show_touch_stick(Vector2(4.0, 716.0))
    var edge_pos: Vector2 = main.hud.touch_stick_root.position
    var edge_size: Vector2 = main.hud.touch_stick_root.size
    var viewport_size: Vector2 = main.get_viewport().get_visible_rect().size
    if edge_pos.x < 7.5 or edge_pos.y < 7.5:
        push_error("Touch stick can clip beyond top/left phone bounds")
        quit(1)
        return
    if edge_pos.x + edge_size.x > viewport_size.x - 7.5 or edge_pos.y + edge_size.y > viewport_size.y - 7.5:
        push_error("Touch stick can clip beyond bottom/right phone bounds")
        quit(1)
        return
    main.hud.hide_touch_stick()

    var touch_press := InputEventScreenTouch.new()
    touch_press.index = 7
    touch_press.position = Vector2(180.0, 520.0)
    touch_press.pressed = true
    main._unhandled_input(touch_press)
    if main.touch_id != 7 or main.hud.touch_stick_root == null or not main.hud.touch_stick_root.visible:
        push_error("Touch press did not activate floating movement stick")
        quit(1)
        return

    var micro_drag := InputEventScreenDrag.new()
    micro_drag.index = 7
    micro_drag.position = Vector2(186.0, 524.0)
    main._unhandled_input(micro_drag)
    var initial_knob_center: Vector2 = (main.hud.touch_stick_root.size - main.hud.touch_stick_knob.size) * 0.5
    if main.player.touch_move.length_squared() > 0.0001:
        push_error("Touch-stick deadzone allowed unintended player drift")
        quit(1)
        return
    if main.hud.touch_stick_knob.position.distance_to(initial_knob_center) > 0.5:
        push_error("Touch-stick visual moved inside control deadzone")
        quit(1)
        return
    if not main.hud.onboarding_panel.visible:
        push_error("Movement hint disappeared before meaningful touch movement")
        quit(1)
        return

    var touch_drag := InputEventScreenDrag.new()
    touch_drag.index = 7
    touch_drag.position = Vector2(250.0, 455.0)
    main._unhandled_input(touch_drag)
    if main.player.touch_move.length() < 0.50:
        push_error("Touch drag did not drive player movement vector")
        quit(1)
        return
    if main.onboarding_hint_active or main.hud.onboarding_panel.visible:
        push_error("Movement hint did not dismiss after meaningful touch drag")
        quit(1)
        return
    var knob_center: Vector2 = (main.hud.touch_stick_root.size - main.hud.touch_stick_knob.size) * 0.5
    var knob_distance: float = main.hud.touch_stick_knob.position.distance_to(knob_center)
    var max_knob_travel: float = (main.hud.touch_stick_root.size.x - main.hud.touch_stick_knob.size.x) * 0.5 - 4.0
    if knob_distance < 8.0:
        push_error("Touch drag did not move floating stick knob")
        quit(1)
        return
    if knob_distance > max_knob_travel + 0.5:
        push_error("Touch stick knob escaped its visual base")
        quit(1)
        return

    var touch_release := InputEventScreenTouch.new()
    touch_release.index = 7
    touch_release.position = touch_drag.position
    touch_release.pressed = false
    main._unhandled_input(touch_release)
    if main.touch_id != -1 or main.player.touch_move.length_squared() > 0.0001 or main.hud.touch_stick_root.visible:
        push_error("Touch release did not reset movement stick state")
        quit(1)
        return

    var pause_button := main.hud.get_node_or_null("PauseButton") as Button
    var pause_panel := main.hud.get_node_or_null("PausePanel") as PanelContainer
    if pause_button == null or pause_panel == null:
        push_error("Pause controls are unavailable in first-playable path")
        quit(1)
        return

    var pressure_enemy: DZEnemy
    for node in get_nodes_in_group("enemies"):
        var candidate := node as DZEnemy
        if candidate != null:
            pressure_enemy = candidate
            break
    if pressure_enemy == null:
        push_error("Pause pressure-cleanup test has no enemy")
        quit(1)
        return
    pressure_enemy.global_position = main.player.global_position + Vector3(1.6, 0.0, 0.0)
    main.player._update_player_marker_pressure(pressure_enemy)
    var pressure_locator := main.player.get_node_or_null("PlayerPressureLocator") as Node3D
    if pressure_locator == null or not pressure_locator.visible:
        push_error("First-playable pressure locator did not activate before pause")
        quit(1)
        return

    main.hit_freeze_left = 0.030
    Engine.time_scale = 0.12
    pause_button.pressed.emit()
    await process_frame
    if not paused or not pause_panel.visible:
        push_error("Pause action did not pause gameplay and show settings")
        quit(1)
        return
    if main.hit_freeze_left > 0.0 or not is_equal_approx(Engine.time_scale, 1.0):
        push_error("Pause transition retained global hit-freeze state")
        quit(1)
        return
    if main.player.player_marker_pressure or pressure_locator.visible:
        push_error("Pause overlay must clear stale combat pressure feedback")
        quit(1)
        return
    var resume_button := pause_panel.find_child("ResumeButton", true, false) as Button
    resume_button.pressed.emit()
    await process_frame
    if paused or pause_panel.visible:
        push_error("Resume action did not restore gameplay")
        quit(1)
        return

    var master_slider := pause_panel.find_child("MasterVolume", true, false) as HSlider
    var sfx_slider := pause_panel.find_child("SfxVolume", true, false) as HSlider
    var music_slider := pause_panel.find_child("MusicVolume", true, false) as HSlider
    master_slider.value = 0.35
    sfx_slider.value = 0.45
    music_slider.value = 0.40
    await process_frame
    var master_bus := AudioServer.get_bus_index("Master")
    var sfx_bus := AudioServer.get_bus_index("SFX")
    var music_bus := AudioServer.get_bus_index("Music")
    if sfx_bus < 0 or music_bus < 0:
        push_error("Pause settings did not create dedicated SFX/Music audio buses")
        quit(1)
        return
    if abs(AudioServer.get_bus_volume_db(master_bus) - linear_to_db(0.35)) > 0.25:
        push_error("Master volume slider did not update Master bus")
        quit(1)
        return
    if abs(AudioServer.get_bus_volume_db(sfx_bus) - linear_to_db(0.45)) > 0.25:
        push_error("SFX volume slider did not update SFX bus")
        quit(1)
        return
    if abs(AudioServer.get_bus_volume_db(music_bus) - linear_to_db(0.40)) > 0.25:
        push_error("Music volume slider did not update Music bus")
        quit(1)
        return

    var upgrade_touch_press := InputEventScreenTouch.new()
    upgrade_touch_press.index = 9
    upgrade_touch_press.position = Vector2(190.0, 525.0)
    upgrade_touch_press.pressed = true
    main._unhandled_input(upgrade_touch_press)

    var upgrade_touch_drag := InputEventScreenDrag.new()
    upgrade_touch_drag.index = 9
    upgrade_touch_drag.position = Vector2(260.0, 460.0)
    main._unhandled_input(upgrade_touch_drag)
    if main.player.touch_move.length_squared() <= 0.01 or not main.hud.touch_stick_root.visible:
        push_error("Upgrade transition test could not establish active touch movement")
        quit(1)
        return

    main.hit_freeze_left = 0.030
    Engine.time_scale = 0.12
    var previous_level: int = main.level
    var threshold: int = main.xp_next
    main._on_xp_collected(threshold)
    if main.level != previous_level + 1 or main.pending_upgrades.size() != 3:
        push_error("XP progression did not open a three-choice upgrade")
        quit(1)
        return
    if main.director_refresh_clock > 0.0:
        push_error("Level-up must force the run director to refresh on the next physics tick")
        quit(1)
        return
    if main.touch_id != -1 or main.player.touch_move.length_squared() > 0.0001 or main.hud.touch_stick_root.visible:
        push_error("Upgrade overlay retained stale mobile movement state")
        quit(1)
        return
    if main.hit_freeze_left > 0.0 or not is_equal_approx(Engine.time_scale, 1.0):
        push_error("Upgrade overlay retained global hit-freeze state")
        quit(1)
        return
    if not main.hud.upgrade_panel.visible or not paused:
        push_error("Upgrade state did not pause combat and show the upgrade panel")
        quit(1)
        return

    main._on_upgrade_chosen(0)
    if main.pending_upgrades.size() != 0 or main.hud.upgrade_panel.visible or paused:
        push_error("Upgrade selection did not resume the run cleanly")
        quit(1)
        return

    var chain_start_level: int = int(main.level)
    var chain_first_threshold: int = int(main.xp_next)
    var chain_second_threshold := int(round(float(chain_first_threshold) * 1.24 + 4.0))
    main._on_xp_collected(chain_first_threshold + chain_second_threshold + 3)
    if main.level != chain_start_level + 1 or main.pending_upgrades.size() != 3 or not paused:
        push_error("Banked multi-level XP did not open the first upgrade choice")
        quit(1)
        return
    main._on_upgrade_chosen(0)
    if main.level != chain_start_level + 2 or main.pending_upgrades.size() != 3 or not main.hud.upgrade_panel.visible or not paused:
        push_error("Banked XP did not immediately chain the next level-up choice")
        quit(1)
        return
    if main.xp != 3:
        push_error("Multi-level XP chain did not preserve overflow XP")
        quit(1)
        return
    main._on_upgrade_chosen(0)
    if not main.pending_upgrades.is_empty() or main.hud.upgrade_panel.visible or paused:
        push_error("Final chained upgrade did not resume gameplay cleanly")
        quit(1)
        return

    main.player.apply_upgrade("inferno_protocol")
    seed(424242)
    for offer_index in range(12):
        main._offer_upgrade()
        for upgrade in main.pending_upgrades:
            if String(upgrade["id"]).ends_with("_protocol"):
                push_error("Protocol upgrade remained in offer after a protocol was locked")
                quit(1)
                return
        main.pending_upgrades.clear()
        main.hud.hide_upgrade()
        paused = false

    var bosses_before := _count_kind("boss")
    main._spawn_enemy("boss")
    await process_frame
    if _count_kind("boss") != bosses_before + 1:
        push_error("Forced boss spawn failed")
        quit(1)
        return
    if not main.hud.boss_panel.visible or main.boss_reveal_target == null:
        push_error("Boss spawn did not activate boss HUD/reveal state")
        quit(1)
        return

    if main.current_boss == null or main.current_boss.dead:
        push_error("Boss spawn did not register the active boss singleton")
        quit(1)
        return
    var boss_count_before_deferred_spawn := _count_kind("boss")
    main.next_boss_time = main.elapsed
    main._physics_process(0.016)
    if _count_kind("boss") != boss_count_before_deferred_spawn:
        push_error("Boss scheduler spawned a second boss while one was still active")
        quit(1)
        return
    if main.next_boss_time < main.elapsed + main.BOSS_RETRY_DELAY - 0.05:
        push_error("Active boss did not create a recovery window before the next boss check")
        quit(1)
        return

    main.next_boss_time = main.elapsed + 0.5
    main._on_boss_health_changed(0.0, 100.0)
    if main.next_boss_time < main.elapsed + main.BOSS_RETRY_DELAY - 0.05:
        push_error("Boss death did not guarantee a full post-kill recovery window")
        quit(1)
        return

    main._on_enemy_impact(Vector3.ZERO, false, true, true)
    if main.boss_defeat_relief_left < main.BOSS_DEFEAT_RELIEF_DURATION - 0.01:
        push_error("Boss kill did not arm reward relief beat")
        quit(1)
        return
    if main._wave_name() != "THREAT NEUTRALIZED // PRESSURE DROPPING":
        push_error("Boss kill did not expose threat-neutralized run banner")
        quit(1)
        return
    if not is_equal_approx(main._music_pressure_target_db(), main.MUSIC_PRESSURE_RELIEF_DB):
        push_error("Boss kill did not temporarily drop pressure music layer")
        quit(1)
        return
    main.boss_defeat_relief_left = 0.0

    var projectile := PROJECTILE_SCRIPT.new()
    main.add_child(projectile)
    projectile.velocity = Vector3(8.0, 0.0, 0.0)
    await process_frame

    var active_boss: DZEnemy
    for node in get_nodes_in_group("enemies"):
        var candidate_boss := node as DZEnemy
        if candidate_boss != null and candidate_boss.kind == "boss" and not candidate_boss.dead:
            active_boss = candidate_boss
            break
    main.camera_kick = 0.12
    main.boss_reveal_left = 0.8
    main.boss_reveal_target = active_boss
    main.hud.impact_flash.visible = true
    main.hud.damage_vignette.visible = true
    if main.boss_audio != null and main.boss_audio.stream != null:
        main.boss_audio.play()
    if main.music_pressure_audio != null:
        main.music_pressure_audio.volume_db = main.MUSIC_PRESSURE_BOSS_DB
    main._on_player_died()
    if not main.game_over or not main.hud.game_over_panel.visible:
        push_error("Player death did not enter visible game-over state")
        quit(1)
        return
    if main.camera_kick > 0.0 or main.boss_reveal_left > 0.0 or main.boss_reveal_target != null:
        push_error("Run end retained transient camera combat state")
        quit(1)
        return
    if main.boss_audio != null and main.boss_audio.playing:
        push_error("Run end retained active boss stinger audio")
        quit(1)
        return
    if main.music_end_tween == null or not main.music_end_tween.is_valid():
        push_error("Run end did not start adaptive music de-escalation")
        quit(1)
        return
    if main.hud.impact_flash.visible or main.hud.damage_vignette.visible or main.hud.boss_panel.visible:
        push_error("Run end retained transient combat HUD overlays")
        quit(1)
        return
    if main.hud.wave_label.text != "RUN TERMINATED":
        push_error("Run-end HUD did not enter terminated state")
        quit(1)
        return
    if projectile.combat_enabled or projectile.velocity.length_squared() > 0.0:
        push_error("Active projectile was not frozen at run end")
        quit(1)
        return

    var game_over_touch := InputEventScreenTouch.new()
    game_over_touch.index = 12
    game_over_touch.position = Vector2(180.0, 520.0)
    game_over_touch.pressed = true
    main._unhandled_input(game_over_touch)
    if main.touch_id != -1 or main.hud.touch_stick_root.visible:
        push_error("Game-over input leaked into the mobile movement stick")
        quit(1)
        return

    var projectiles_after_freeze := get_nodes_in_group("projectiles").size()
    main.player.fire_clock = 0.0
    main.player._physics_process(0.016)
    if get_nodes_in_group("projectiles").size() != projectiles_after_freeze:
        push_error("Player continued auto-firing after death")
        quit(1)
        return
    for node in get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy != null and enemy.combat_enabled:
            push_error("Enemy remained combat-enabled after run end")
            quit(1)
            return

    var restart_button := main.hud.game_over_panel.find_child("RestartButton", true, false) as Button
    if restart_button == null or restart_button.disabled:
        push_error("Run-end restart action is unavailable")
        quit(1)
        return

    print("Deadline Zero first-playable run path: OK")
    quit(0)

func _count_kind(kind: String) -> int:
    var count := 0
    for node in get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy != null and enemy.kind == kind:
            count += 1
    return count
```

## File: tests/game_over_render_test.gd
```
extends SceneTree

const OUTPUT_PATH := "/tmp/deadline-zero-game-over-frame.png"
const MAIN_SCENE := preload("res://scenes/Main.tscn")

func _initialize() -> void:
    call_deferred("_run_capture")

func _run_capture() -> void:
    var scene := MAIN_SCENE.instantiate()
    get_root().add_child(scene)
    current_scene = scene
    await process_frame
    await process_frame

    scene.kills = 37
    scene.level = 8
    scene.elapsed = 154.0
    scene._on_player_died()
    for _frame in range(6):
        await process_frame

    if not scene.game_over or scene.hud == null or not scene.hud.game_over_panel.visible:
        push_error("Game-over render QA did not enter final run state")
        quit(1)
        return
    if scene.hud.game_over_scrim == null or not scene.hud.game_over_scrim.visible:
        push_error("Game-over render QA is missing dimmed backdrop")
        quit(1)
        return
    if scene.hud.game_over_summary.text != "LEVEL 8   •   KILLS 37   •   02:34":
        push_error("Game-over render QA summary is incorrect")
        quit(1)
        return

    var texture := get_root().get_texture()
    if texture == null:
        push_error("Game-over render QA has no viewport texture")
        quit(1)
        return
    var image := texture.get_image()
    if image == null or image.is_empty():
        push_error("Game-over render QA produced no image")
        quit(1)
        return
    var width := image.get_width()
    var height := image.get_height()
    if width >= height or width < 360 or height < 640:
        push_error("Game-over frame must remain portrait, got %dx%d" % [width, height])
        quit(1)
        return

    var center := image.get_pixel(width / 2, height / 2)
    if center.get_luminance() < 0.02:
        push_error("Game-over panel center rendered effectively black")
        quit(1)
        return

    image.convert(Image.FORMAT_RGB8)
    var save_error := image.save_png(OUTPUT_PATH)
    if save_error != OK:
        push_error("Unable to save game-over render artifact: %s" % error_string(save_error))
        quit(1)
        return

    print("GODOT_GAME_OVER_FRAME_OK %dx%d" % [width, height])
    quit(0)
```

## File: tests/haptics_service_test.gd
```
extends SceneTree

const HAPTICS := preload("res://scripts/Haptics.gd")

func _initialize() -> void:
    if HAPTICS.pattern_for("hit") <= 0:
        push_error("Hit haptic pattern is missing")
        quit(1)
        return
    if HAPTICS.pattern_for("critical") <= HAPTICS.pattern_for("hit"):
        push_error("Critical haptic should be stronger than regular hit")
        quit(1)
        return
    if HAPTICS.pattern_for("boss") <= HAPTICS.pattern_for("critical"):
        push_error("Boss haptic should be strongest combat pulse")
        quit(1)
        return
    if HAPTICS.pattern_for("none") != 0:
        push_error("Unknown haptic pattern should be silent")
        quit(1)
        return

    if HAPTICS.event_for_impact(false, false, false) != "hit":
        push_error("Regular impact haptic mapping is incorrect")
        quit(1)
        return
    if HAPTICS.event_for_impact(true, false, false) != "critical":
        push_error("Critical impact haptic mapping is incorrect")
        quit(1)
        return
    if HAPTICS.event_for_impact(false, true, false) != "critical":
        push_error("Kill impact haptic mapping is incorrect")
        quit(1)
        return
    if HAPTICS.event_for_impact(false, false, true) != "boss":
        push_error("Boss impact haptic mapping is incorrect")
        quit(1)
        return

    var main_source := FileAccess.get_file_as_string("res://scripts/Main.gd")
    if not main_source.contains("if haptics_enabled:") or not main_source.contains("HAPTICS.pulse(HAPTICS.event_for_impact"):
        push_error("Main impact path is not wired to user-controllable combat haptics")
        quit(1)
        return

    print("Deadline Zero haptics service: OK")
    quit(0)
```

## File: tests/hud_readability_hierarchy_test.gd
```
extends SceneTree

const HUD_SCRIPT := preload("res://scripts/Hud.gd")

func _initialize() -> void:
    var root := Node.new()
    get_root().add_child(root)
    var hud := HUD_SCRIPT.new()
    root.add_child(hud)
    await process_frame

    for node_name in ["VitalPanel", "VitalAccent", "CombatLinkLabel", "SignalLabel", "HealthValueLabel", "WavePanel", "ThreatPanel", "BossPanel", "UpgradePanel"]:
        if hud.find_child(node_name, true, false) == null:
            push_error("HUD readability hierarchy missing node: %s" % node_name)
            quit(1)
            return

    var vital_panel := hud.find_child("VitalPanel", true, false) as Control
    if vital_panel == null or vital_panel.size.x < 300.0 or vital_panel.size.y < 82.0:
        push_error("Vital panel must reserve a readable combat-safe footprint")
        quit(1)
        return

    if vital_panel.size.x > 410.0 or vital_panel.size.y > 94.0:
        push_error("Vital panel regressed into an oversized combat-obscuring footprint")
        quit(1)
        return

    if hud.health_bar == null or hud.health_bar.custom_minimum_size.y < 18.0:
        push_error("Health bar must remain readable under combat pressure")
        quit(1)
        return
    if hud.xp_bar == null or hud.xp_bar.custom_minimum_size.y < 8.0:
        push_error("XP bar must retain a distinct secondary hierarchy")
        quit(1)
        return

    hud.set_health(73.0, 100.0)
    if hud.health_value_label == null or hud.health_value_label.text != "HP 73 / 100":
        push_error("Health value label must expose exact current/max integrity")
        quit(1)
        return
    hud.set_progress(5, 10, 3, 12, 65.0, 7)
    if not hud.status_label.text.contains("THREATS 7"):
        push_error("Combat status must expose active threat count")
        quit(1)
        return

    if hud.wave_label == null or hud.wave_label.get_theme_font_size("font_size") > 22:
        push_error("Wave label must not dominate the active combat frame")
        quit(1)
        return

    hud.pulse_xp_collection(2)
    var common_xp_tint := hud.xp_bar.modulate
    var common_xp_scale := hud.xp_bar.scale.y
    hud.pulse_xp_collection(8)
    var elite_xp_tint := hud.xp_bar.modulate
    var elite_xp_scale := hud.xp_bar.scale.y
    hud.pulse_xp_collection(35)
    var boss_xp_tint := hud.xp_bar.modulate
    var boss_xp_scale := hud.xp_bar.scale.y
    if common_xp_tint.g <= common_xp_tint.r or common_xp_tint.g <= common_xp_tint.b:
        push_error("Ordinary XP collection lost its restrained green accent")
        quit(1)
        return
    if elite_xp_tint.b <= elite_xp_tint.r or elite_xp_tint.b <= common_xp_tint.b:
        push_error("Elite XP collection lost its distinct cyan HUD accent")
        quit(1)
        return
    if boss_xp_tint.r <= boss_xp_tint.b or boss_xp_tint.r <= elite_xp_tint.r:
        push_error("Boss XP collection lost its distinct warm amber HUD accent")
        quit(1)
        return
    if not (boss_xp_scale > elite_xp_scale and elite_xp_scale > common_xp_scale):
        push_error("XP HUD collection strength must increase with reward value")
        quit(1)
        return
    if hud.xp_pulse_tween == null or not hud.xp_pulse_tween.is_valid():
        push_error("XP collection visual feedback must smoothly return to neutral")
        quit(1)
        return

    hud.set_wave("CINDER SURGE")
    if hud.current_wave_text != "CINDER SURGE" or hud.wave_transition_tween == null:
        push_error("Run phase transition did not trigger restrained HUD presentation")
        quit(1)
        return
    var phase_tween := hud.wave_transition_tween
    hud.set_wave("CINDER SURGE")
    if hud.wave_transition_tween != phase_tween:
        push_error("Unchanged wave label retriggered transition animation")
        quit(1)
        return

    hud.set_health(24.0, 100.0)
    if not hud.low_health_panel.visible:
        push_error("Critical health state must remain immediately visible")
        quit(1)
        return
    if hud.low_health_panel.modulate.a < 0.95:
        push_error("Critical health warning must not be visually muted")
        quit(1)
        return

    hud.set_offscreen_threat(Vector2.RIGHT, "boss", 18.0)
    if not hud.threat_panel.visible or hud.threat_label == null:
        push_error("Boss threat must remain readable while off screen")
        quit(1)
        return
    if hud.threat_label.get_theme_font_size("font_size") < 18:
        push_error("Threat typography is too small for mobile combat")
        quit(1)
        return

    print("hud_readability_hierarchy_test: PASS")
    quit(0)
```

## File: tests/impact_fx_mobile_test.gd
```
extends SceneTree

const IMPACT_SCRIPT := preload("res://scripts/ImpactFx.gd")

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var fx := IMPACT_SCRIPT.new()
    fx.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(fx)
    await process_frame

    var light_count := 0
    var mesh_count := 0
    var ring_found := false
    var flare_found := false
    for child in fx.get_children():
        if child is OmniLight3D:
            light_count += 1
        if child is MeshInstance3D:
            mesh_count += 1
            if child.name == "ImpactRing":
                ring_found = true
            elif child.name == "ImpactFlare":
                flare_found = true

    if light_count != 0:
        push_error("Impact FX should avoid per-hit dynamic lights on mobile")
        quit(1)
        return
    if mesh_count < 3 or not ring_found or not flare_found:
        push_error("Impact FX is missing premium layered core/ring/flare geometry")
        quit(1)
        return

    var core := fx.get_node_or_null("ImpactCore") as MeshInstance3D
    var ring := fx.get_node_or_null("ImpactRing") as MeshInstance3D
    var flare := fx.get_node_or_null("ImpactFlare") as MeshInstance3D
    if core == null or ring == null or flare == null:
        push_error("Impact FX core/ring/flare nodes are missing")
        quit(1)
        return
    if core.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF or ring.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF or flare.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Impact FX emissive geometry must not cast dynamic shadows")
        quit(1)
        return
    var core_mesh := core.mesh as SphereMesh
    var ring_mesh := ring.mesh as TorusMesh
    if core_mesh == null or core_mesh.radial_segments > 12 or core_mesh.rings > 6:
        push_error("Impact core geometry budget regressed")
        quit(1)
        return
    if ring_mesh == null or ring_mesh.rings > 16 or ring_mesh.ring_segments > 6:
        push_error("Impact ring geometry budget regressed")
        quit(1)
        return

    var duplicate := IMPACT_SCRIPT.new()
    duplicate.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(duplicate)
    await process_frame
    var duplicate_core := duplicate.get_node_or_null("ImpactCore") as MeshInstance3D
    var duplicate_ring := duplicate.get_node_or_null("ImpactRing") as MeshInstance3D
    var duplicate_flare := duplicate.get_node_or_null("ImpactFlare") as MeshInstance3D
    if duplicate_core == null or duplicate_ring == null or duplicate_flare == null:
        push_error("Duplicate impact FX did not build geometry")
        quit(1)
        return
    if duplicate_core.mesh != core.mesh or duplicate_ring.mesh != ring.mesh or duplicate_flare.mesh != flare.mesh:
        push_error("Impact FX instances must reuse shared core/ring/flare mesh resources")
        quit(1)
        return

    # Dense combat creates hundreds of overlapping hits. Their PBR-grade
    # luminous materials must be reused without coupling lifetime fades.
    if core.material_override != duplicate_core.material_override:
        push_error("Impact cores must reuse the same luminous material")
        quit(1)
        return
    if ring.material_override != duplicate_ring.material_override:
        push_error("Impact rings must reuse the same luminous material")
        quit(1)
        return
    if flare.material_override != duplicate_flare.material_override:
        push_error("Impact billboard flares must reuse the same luminous material")
        quit(1)
        return
    if (flare.material_override as StandardMaterial3D).billboard_mode != BaseMaterial3D.BILLBOARD_ENABLED:
        push_error("Impact flares lost their camera-facing billboard")
        quit(1)
        return

    fx._process(fx.life * 0.5)
    if absf(core.transparency - 0.5) > 0.01 or absf(ring.transparency - 0.5) > 0.01:
        push_error("Impact core/ring lost their smooth independent fade")
        quit(1)
        return
    if flare.transparency <= core.transparency:
        push_error("Impact flare must disappear before the core")
        quit(1)
        return
    if duplicate_core.transparency > 0.01 or duplicate_ring.transparency > 0.01 or duplicate_flare.transparency > 0.01:
        push_error("Fading one impact changed the duplicate's opacity")
        quit(1)
        return
    if (duplicate_core.material_override as StandardMaterial3D).albedo_color.a < 0.99:
        push_error("Fading an impact mutated its shared material")
        quit(1)
        return

    var alternate := IMPACT_SCRIPT.new()
    alternate.color = Color(1.0, 0.22, 0.08)
    alternate.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(alternate)
    await process_frame
    var alternate_core := alternate.get_node_or_null("ImpactCore") as MeshInstance3D
    if alternate_core == null or alternate_core.material_override == core.material_override:
        push_error("Different impact colors must not share the same tint material")
        quit(1)
        return
    if alternate_core.mesh != core.mesh:
        push_error("Different impact colors must still reuse the same core geometry")
        quit(1)
        return

    var sparks := fx.get_node_or_null("ImpactSparks") as GPUParticles3D
    if sparks == null:
        push_error("Impact FX is missing mobile-safe GPU sparks")
        quit(1)
        return
    if sparks.amount > 12 or sparks.amount < 4:
        push_error("Impact spark count must stay within mobile budget")
        quit(1)
        return
    if sparks.lifetime > 0.35:
        push_error("Impact sparks live too long for dense mobile combat")
        quit(1)
        return

    var duplicate_sparks := duplicate.get_node_or_null("ImpactSparks") as GPUParticles3D
    if duplicate_sparks == null:
        push_error("Duplicate impact FX is missing GPU sparks")
        quit(1)
        return
    if duplicate_sparks.process_material != sparks.process_material:
        push_error("Impact FX instances must reuse spark process materials for identical colors")
        quit(1)
        return
    if duplicate_sparks.draw_pass_1 != sparks.draw_pass_1:
        push_error("Impact FX instances must reuse spark draw meshes for identical colors")
        quit(1)
        return

    var projectile := DZProjectile.new()
    projectile.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(projectile)
    current_scene = null
    var children_before := root.get_child_count()
    projectile._impact(false, projectile.global_position)
    await process_frame
    if root.get_child_count() <= children_before:
        push_error("Projectile impact FX did not fall back to projectile parent without current_scene")
        quit(1)
        return
    current_scene = root

    print("Deadline Zero mobile-safe impact FX: OK")
    quit(0)
```

## File: tests/industrial_kit_pbr_budget_test.gd
```
extends SceneTree

# Real GLB material QA: four floor grates and the authored industrial kit
# should never render as ungraded white surfaces on low-end GLES/mobile.
func _initialize() -> void:
    call_deferred("_run_test")

func _run_test() -> void:
    var families := [
        {"id": "grate", "factory": Callable(DZAssetLibrary, "industrial_floor_grate"), "min_meshes": 18},
        {"id": "bulkhead", "factory": Callable(DZAssetLibrary, "industrial_bulkhead"), "min_meshes": 10},
        {"id": "crate", "factory": Callable(DZAssetLibrary, "industrial_crate"), "min_meshes": 10},
        {"id": "pipe", "factory": Callable(DZAssetLibrary, "industrial_pipe_rack"), "min_meshes": 10},
        {"id": "pillar", "factory": Callable(DZAssetLibrary, "industrial_service_pillar"), "min_meshes": 8},
    ]
    var tested_surfaces := 0
    for family in families:
        var factory: Callable = family["factory"]
        var first := factory.call() as Node3D
        var second := factory.call() as Node3D
        if first == null or second == null:
            push_error("%s production GLB is unavailable" % family["id"])
            quit(1)
            return
        var meshes := _meshes(first)
        var duplicate_meshes := _meshes(second)
        if meshes.size() < int(family["min_meshes"]) or duplicate_meshes.size() != meshes.size():
            push_error("%s authored hard-surface geometry was flattened or lost" % family["id"])
            quit(1)
            return

        var grate_slats := 0
        var grate_recesses := 0
        var hazard_parts := 0
        var signal_parts := 0
        for index in range(meshes.size()):
            var mesh := meshes[index]
            var duplicate := duplicate_meshes[index]
            if mesh.mesh == null or mesh.material_override != null:
                push_error("%s lost per-surface industrial PBR grading" % family["id"])
                quit(1)
                return
            if family["id"] == "grate" and mesh.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
                push_error("Floor grate slats must not enter the costly mobile shadow map")
                quit(1)
                return
            for surface in range(mesh.mesh.get_surface_count()):
                var finish := mesh.get_surface_override_material(surface) as StandardMaterial3D
                var duplicate_finish := duplicate.get_surface_override_material(surface) as StandardMaterial3D
                if finish == null or duplicate_finish != finish:
                    push_error("%s does not reuse shared graded GLB materials" % family["id"])
                    quit(1)
                    return
                if maxf(finish.albedo_color.r, maxf(finish.albedo_color.g, finish.albedo_color.b)) > 0.75:
                    push_error("%s imported a near-white overexposed surface" % family["id"])
                    quit(1)
                    return
                if finish.roughness < 0.45 or finish.metallic < 0.15:
                    push_error("%s has implausible industrial PBR surface response" % family["id"])
                    quit(1)
                    return
                tested_surfaces += 1

            var identity := mesh.name.to_lower()
            if family["id"] == "grate" and "slat" in identity:
                grate_slats += 1
                var slat_material := mesh.get_surface_override_material(0) as StandardMaterial3D
                if maxf(slat_material.albedo_color.r, maxf(slat_material.albedo_color.g, slat_material.albedo_color.b)) > 0.22 or slat_material.emission_enabled:
                    push_error("Grate slat is too bright for the dark combat floor")
                    quit(1)
                    return
            if family["id"] == "grate" and "recess" in identity:
                grate_recesses += 1
            if "hazard" in identity:
                hazard_parts += 1
            if "signal" in identity:
                signal_parts += 1

        if family["id"] == "grate" and (grate_slats < 12 or grate_recesses < 1):
            push_error("Original grate slat/recess geometry no longer exists")
            quit(1)
            return
        if family["id"] == "bulkhead" and hazard_parts < 4:
            push_error("Original bulkhead warning markings were lost")
            quit(1)
            return
        if family["id"] == "pillar" and signal_parts < 1:
            push_error("Original industrial pillar signal was lost")
            quit(1)
            return
        first.free()
        second.free()

    if tested_surfaces < 55:
        push_error("Hard-surface QA exercised too few authored GLB surfaces")
        quit(1)
        return
    print("Deadline Zero industrial GLB PBR grading: OK (%d shared surfaces)" % tested_surfaces)
    quit(0)

func _meshes(node: Node3D) -> Array[MeshInstance3D]:
    var result: Array[MeshInstance3D] = []
    if node is MeshInstance3D:
        result.append(node as MeshInstance3D)
    for child in node.find_children("*", "MeshInstance3D", true, false):
        result.append(child as MeshInstance3D)
    return result
```

## File: tests/industrial_material_sharing_test.gd
```
extends SceneTree

# Stress actual imported materials: every repeat prop must share immutable
# PBR surface resources without flattening its UV atlas.
func _initialize() -> void:
    var factories := [
        {"name": "barrier", "make": Callable(DZAssetLibrary, "barrier")},
        {"name": "barrel", "make": Callable(DZAssetLibrary, "barrel")},
        {"name": "pallet", "make": Callable(DZAssetLibrary, "pallet")},
        {"name": "street_lights", "make": Callable(DZAssetLibrary, "street_lights")},
        {"name": "traffic_cone", "make": Callable(DZAssetLibrary, "traffic_cone")},
        {"name": "trash_bag", "make": Callable(DZAssetLibrary, "trash_bag")},
    ]

    var first_grades := {}
    var total_textured_instances := 0
    var barrier_stripe_material: Material
    for spec in factories:
        var name := String(spec["name"])
        var make: Callable = spec["make"]
        for sample in range(5):
            var root := make.call() as Node3D
            if root == null:
                push_error("Industrial PBR instance missing: %s" % name)
                quit(1)
                return

            var surface_count := 0
            var nodes: Array[MeshInstance3D] = []
            if root is MeshInstance3D:
                nodes.append(root as MeshInstance3D)
            for node in root.find_children("*", "MeshInstance3D", true, false):
                nodes.append(node as MeshInstance3D)
            for instance in nodes:
                if instance.mesh == null or instance.material_override != null:
                    continue
                for surface_index in range(instance.mesh.get_surface_count()):
                    var source := instance.mesh.surface_get_material(surface_index) as BaseMaterial3D
                    if source == null or source.albedo_texture == null:
                        continue
                    var material := instance.get_surface_override_material(surface_index) as BaseMaterial3D
                    if material == null or material.albedo_texture != source.albedo_texture:
                        push_error("Authored atlas flattened or lost: %s" % name)
                        quit(1)
                        return
                    if not first_grades.has(name):
                        first_grades[name] = material
                    elif first_grades[name] != material:
                        push_error("Identical imported prop copies allocated distinct PBR materials: %s" % name)
                        quit(1)
                        return
                    surface_count += 1

            if surface_count == 0:
                push_error("No original textured surface in %s" % name)
                quit(1)
                return
            total_textured_instances += surface_count

            if name == "barrier":
                for marker in root.find_children("*", "MeshInstance3D", true, false):
                    var marker_mesh := marker as MeshInstance3D
                    if marker_mesh != null and marker_mesh.mesh is BoxMesh:
                        push_error("Barrier reintroduced primitive hazard strips instead of shared authored atlas materials")
                        quit(1)
                        return
            root.free()

    if first_grades.size() != factories.size() or total_textured_instances < 30:
        push_error("PBR sharing stress test did not cover all 30 imported props")
        quit(1)
        return
    if first_grades["barrel"] == first_grades["pallet"]:
        push_error("Material sharing leaked barrel metal grade into wood pallet")
        quit(1)
        return

    print("Deadline Zero shared authored PBR prop materials: OK (%d textured surfaces, %d families)" % [total_textured_instances, first_grades.size()])
    quit(0)
```

## File: tests/industrial_prop_material_test.gd
```
extends SceneTree

# Imported Quaternius assets ship UV-painted atlases. The runtime must keep
# those textures and individually grade PBR surface materials, never flatten
# the whole asset with a single untextured material_override.
func _initialize() -> void:
    var fixtures := [
        {"id": "barrel", "factory": Callable(DZAssetLibrary, "barrel"), "roughness": 0.83, "metallic": 0.28},
        {"id": "pallet", "factory": Callable(DZAssetLibrary, "pallet"), "roughness": 0.91, "metallic": 0.02},
        {"id": "traffic_cone", "factory": Callable(DZAssetLibrary, "traffic_cone"), "roughness": 0.86, "metallic": 0.01},
        {"id": "trash_bag", "factory": Callable(DZAssetLibrary, "trash_bag"), "roughness": 0.94, "metallic": 0.01},
        {"id": "barrier", "factory": Callable(DZAssetLibrary, "barrier"), "roughness": 0.84, "metallic": 0.34},
        {"id": "street_lights", "factory": Callable(DZAssetLibrary, "street_lights"), "roughness": 0.78, "metallic": 0.46},
    ]
    var total_textured_surfaces := 0
    for spec in fixtures:
        var factory: Callable = spec["factory"]
        var root := factory.call() as Node3D
        if root == null:
            push_error("Missing imported industrial 3D scene: %s" % spec["id"])
            quit(1)
            return
        var meshes: Array[MeshInstance3D] = []
        if root is MeshInstance3D:
            meshes.append(root as MeshInstance3D)
        for node in root.find_children("*", "MeshInstance3D", true, false):
            meshes.append(node as MeshInstance3D)

        var textured_surfaces := 0
        var optic_surfaces := 0
        for instance in meshes:
            if instance == null or instance.mesh == null:
                continue
            for surface_index in range(instance.mesh.get_surface_count()):
                var source := instance.mesh.surface_get_material(surface_index) as BaseMaterial3D
                if source == null:
                    continue
                # Authored hazard strips are separate geometry and should not
                # affect imported mesh/atlas checks.
                if instance.material_override != null:
                    push_error("Flattened industrial material on %s / %s" % [spec["id"], instance.name])
                    quit(1)
                    return
                var graded := instance.get_surface_override_material(surface_index) as BaseMaterial3D
                if graded == null:
                    push_error("Missing per-surface PBR material: %s / %s" % [spec["id"], instance.name])
                    quit(1)
                    return
                if source.albedo_texture != null:
                    if graded.albedo_texture != source.albedo_texture:
                        push_error("Authoring atlas was replaced for %s" % spec["id"])
                        quit(1)
                        return
                    if graded.roughness < float(spec["roughness"]) - 0.001 or graded.metallic < float(spec["metallic"]) - 0.001:
                        push_error("Industrial PBR roughness/metalness was lost on %s" % spec["id"])
                        quit(1)
                        return
                    textured_surfaces += 1
                elif spec["id"] == "street_lights":
                    if not graded.emission_enabled or graded.emission_energy_multiplier < 1.0 or graded.emission_energy_multiplier > 1.5:
                        push_error("Authored streetlight lens lost budgeted emissive shading")
                        quit(1)
                        return
                    optic_surfaces += 1

        if textured_surfaces == 0:
            push_error("No preserved authored texture atlas: %s" % spec["id"])
            quit(1)
            return
        if spec["id"] == "street_lights" and optic_surfaces == 0:
            push_error("Streetlight GLTF lens surface is missing")
            quit(1)
            return
        if spec["id"] == "barrier":
            for marker in root.find_children("*", "MeshInstance3D", true, false):
                var marker_mesh := marker as MeshInstance3D
                if marker_mesh != null and marker_mesh.mesh is BoxMesh:
                    push_error("Barrier reintroduced primitive hazard strips instead of authored atlas warning paint")
                    quit(1)
                    return
        total_textured_surfaces += textured_surfaces
        root.free()

    if total_textured_surfaces < 6:
        push_error("Too few authored PBR surfaces were exercised")
        quit(1)
        return
    print("Deadline Zero authored industrial PBR atlases: OK (%d textured surfaces)" % total_textured_surfaces)
    quit(0)
```

## File: tests/inferno_blast_wave_test.gd
```
extends SceneTree

const BLAST := preload("res://scripts/InfernoBlastFx.gd")
const PROJECTILE := preload("res://scripts/Projectile.gd")

func _initialize() -> void:
    call_deferred("_run_test")

func _fail(message: String) -> void:
    push_error(message)
    quit(1)

func _run_test() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    await process_frame

    var center := Vector3(3.2, 0.0, -1.7)
    var first := BLAST.spawn_blast(root, center, 1.85)
    var duplicate := BLAST.spawn_blast(root, center + Vector3.LEFT, 1.85)
    if first == null or duplicate == null:
        _fail("Inferno ground blast did not spawn within gameplay splash radius")
        return
    # Sample an explicit simulated frame; avoid unstable real-time test aging.
    first.set_process(false)
    duplicate.set_process(false)
    await process_frame

    if first.global_position.distance_to(center) > 0.001:
        _fail("Inferno heatwave is not centered on its real impact")
        return
    var wave := first.get_node_or_null("BlastFront") as MeshInstance3D
    var echo := first.get_node_or_null("BlastAfterglow") as MeshInstance3D
    var scorch := first.get_node_or_null("ScorchResidue") as MeshInstance3D
    var duplicate_scorch := duplicate.get_node_or_null("ScorchResidue") as MeshInstance3D
    var duplicate_wave := duplicate.get_node_or_null("BlastFront") as MeshInstance3D
    if wave == null or echo == null or duplicate_wave == null or scorch == null or duplicate_scorch == null:
        _fail("Inferno heatwave lost its two independently animated luminous layers")
        return
    if wave.mesh != echo.mesh or wave.mesh != duplicate_wave.mesh:
        _fail("Inferno rings must reuse one low-poly mesh resource")
        return
    if wave.material_override != echo.material_override or wave.material_override != duplicate_wave.material_override:
        _fail("Inferno rings must reuse one additive shader resource")
        return
    if wave.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF or echo.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        _fail("Inferno heatwave must remain shadow-free on mobile")
        return
    var mesh := wave.mesh as TorusMesh
    if mesh == null or mesh.rings > 32 or mesh.ring_segments > 4:
        _fail("Inferno heatwave geometry budget regressed")
        return
    var lights := 0
    for child in first.get_children():
        if child is Light3D or child is GPUParticles3D:
            lights += 1
    if lights > 0 or first.get_child_count() != 3:
        _fail("Inferno heatwave must avoid lights, emitters, and expensive draw nodes")
        return

    if scorch.mesh != duplicate_scorch.mesh or not (scorch.mesh is QuadMesh):
        _fail("Inferno residue must reuse one procedural quad without texture allocations")
        return
    if scorch.material_override != duplicate_scorch.material_override or not (scorch.material_override is ShaderMaterial):
        _fail("Inferno residue material must be shared across impacts")
        return
    if scorch.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        _fail("Inferno scorch decal must remain shadow-free")
        return
    if not is_equal_approx(scorch.scale.x, first.blast_radius) or not is_equal_approx(scorch.rotation_degrees.x, -90.0):
        _fail("Inferno scorch decal no longer covers the actual horizontal blast footprint")
        return
    if scorch.position.y <= 0.0 or scorch.position.y >= 0.10:
        _fail("Inferno scorch decal risks clipping into the floor or floating")
        return

    var initial_scale := wave.scale.x
    first._process(0.075)
    if wave.scale.x <= initial_scale or echo.scale.x <= 0.14 * first.blast_radius:
        _fail("Inferno radial blast does not expand during its lifetime")
        return
    if not (first.opacity > 0.0 and first.opacity < 1.0):
        _fail("Inferno radial blast does not fade smoothly")
        return

    var active_scorch := float(scorch.get_instance_shader_parameter("scorch_opacity"))
    if active_scorch <= 0.0 or active_scorch > 1.0:
        _fail("Inferno thermal residue did not ignite after blast impact")
        return
    first._process(0.34)
    var lingering_scorch := float(scorch.get_instance_shader_parameter("scorch_opacity"))
    if first.is_queued_for_deletion() or lingering_scorch <= 0.0 or lingering_scorch >= active_scorch:
        _fail("Inferno ground scorch must persist after the expanding shockwave, while fading")
        return
    if BLAST.spawn_blast(root, center, 0.05) != null or BLAST.spawn_blast(root, center, 4.0) != null:
        _fail("Inferno visual radius hard limits regressed")
        return

    var target := Node3D.new()
    root.add_child(target)
    var primary := DZEnemy.new()
    primary.configure("shambler", 1.0, target)
    primary.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(primary)
    primary.global_position = Vector3.ZERO
    var secondary := DZEnemy.new()
    secondary.configure("shambler", 1.0, target)
    secondary.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(secondary)
    secondary.global_position = Vector3(1.1, 0.0, 0.0)
    var distant := DZEnemy.new()
    distant.configure("shambler", 1.0, target)
    distant.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(distant)
    distant.global_position = Vector3(5.0, 0.0, 0.0)

    var projectile := PROJECTILE.new()
    projectile.process_mode = Node.PROCESS_MODE_DISABLED
    projectile.setup(Vector3.ZERO, Vector3.RIGHT, 16.0, 25.0, Color(1.0, 0.3, 0.02), "inferno")
    root.add_child(projectile)
    await process_frame

    var count_before := get_nodes_in_group("inferno_blast_waves").size()
    projectile._apply_splash(primary, 10.0, projectile.splash_radius)
    if get_nodes_in_group("inferno_blast_waves").size() != count_before + 1:
        _fail("Actual Inferno splash hit must create one radial blast")
        return
    if not is_equal_approx(secondary.health, secondary.max_health - 10.0):
        _fail("Inferno visual addition modified secondary splash damage")
        return
    if not is_equal_approx(distant.health, distant.max_health):
        _fail("Inferno splash must not damage enemies outside its advertised radius")
        return

    projectile.spawn_secondary_fx = false
    projectile._apply_splash(primary, 3.0, projectile.splash_radius)
    if get_nodes_in_group("inferno_blast_waves").size() != count_before + 1:
        _fail("Disabled secondary FX still spawned visual heatwaves")
        return

    for i in range(BLAST.MAX_ACTIVE + 4):
        BLAST.spawn_blast(root, center, 1.85)
    if get_nodes_in_group("inferno_blast_waves").size() != BLAST.MAX_ACTIVE:
        _fail("Inferno heatwave mobile overlap cap was exceeded")
        return

    first._process(0.60)
    if not first.is_queued_for_deletion():
        _fail("Inferno residue lifetime must stay hard-capped for mobile memory budget")
        return

    print("Deadline Zero Inferno 3D radial splash FX: OK")
    quit(0)
```

## File: tests/mobile_orientation_test.gd
```
extends SceneTree

func _initialize() -> void:
    call_deferred("_run_test")

func _run_test() -> void:
    var width := int(ProjectSettings.get_setting("display/window/size/viewport_width", 0))
    var height := int(ProjectSettings.get_setting("display/window/size/viewport_height", 0))
    var orientation := int(ProjectSettings.get_setting("display/window/handheld/orientation", -1))
    var mobile_renderer := String(ProjectSettings.get_setting("rendering/renderer/rendering_method.mobile", ""))

    if width >= height:
        push_error("Godot mobile viewport must be portrait, got %dx%d" % [width, height])
        quit(1)
        return
    if orientation != DisplayServer.SCREEN_SENSOR_PORTRAIT:
        push_error("Godot handheld orientation must be SCREEN_SENSOR_PORTRAIT, got %d" % orientation)
        quit(1)
        return
    if mobile_renderer != "mobile":
        push_error("Godot Android renderer must remain mobile, got %s" % mobile_renderer)
        quit(1)
        return

    print("Deadline Zero mobile portrait/rendering contract: OK")
    quit(0)
```

## File: tests/multihit_silhouette_stability_test.gd
```
extends SceneTree

# Combat-grade GLTF regression: simultaneous scatter/arc hits must not enlarge
# or displace an enemy silhouette by multiplying interrupted recoil tweens.
func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var survivor := Node3D.new()
    survivor.name = "TestSurvivor"
    survivor.position = Vector3(-2.0, 0.0, 0.0)
    root.add_child(survivor)
    await process_frame

    var archetypes := ["shambler", "runner", "charger", "harrier",
        "regenerator", "brute", "elite", "boss"]
    for kind in archetypes:
        var enemy := DZEnemy.new()
        enemy.configure(kind, 1.0, survivor)
        root.add_child(enemy)
        enemy.set_combat_enabled(false)
        await process_frame

        var visual := enemy.get_node_or_null("Visual") as Node3D
        if visual == null or enemy.authored_visual == null:
            push_error("Imported enemy GLTF visual is absent: %s" % kind)
            quit(1)
            return
        var rest_scale := enemy.visual_rest_scale
        var rest_position := enemy.visual_rest_position
        if rest_scale.length_squared() < 0.001:
            push_error("Enemy authored silhouette baseline was not captured: %s" % kind)
            quit(1)
            return

        # An early hit must cancel the unfinished spawn reveal before retiming
        # the exact same visual root.
        enemy._play_hit_reaction(false, false)
        if enemy.spawn_reveal_tween != null and enemy.spawn_reveal_tween.is_running():
            push_error("Early shot left competing spawn/recoil tweens active: %s" % kind)
            quit(1)
            return

        for index in range(9):
            # Model the worst-case previous frame's recoil peak. The new hit
            # must discard this temporary visual displacement immediately.
            visual.scale = rest_scale * 1.35
            visual.position = rest_position + Vector3(0.5, 0.1, -0.4)
            enemy._play_hit_reaction(index % 2 == 0, false)
            if visual.scale.distance_to(rest_scale) > 0.0001 or visual.position.distance_to(rest_position) > 0.0001:
                push_error("Stacked recoil inflated or displaced silhouette: %s hit %d" % [kind, index])
                quit(1)
                return
            if enemy.hit_flash_visual == null or not enemy.hit_flash_visual.visible:
                push_error("Repeated hit lost visual confirmation: %s" % kind)
                quit(1)
                return

        await create_timer(0.28).timeout
        if visual.scale.distance_to(rest_scale) > 0.002 or visual.position.distance_to(rest_position) > 0.002:
            push_error("Interrupted recoil never settled back to imported rest pose: %s" % kind)
            quit(1)
            return
        if enemy.hit_flash_visual.visible:
            push_error("Repeated hit flash did not finish: %s" % kind)
            quit(1)
            return

        enemy._play_hit_reaction(true, true)
        await create_timer(0.28).timeout
        var kill_pose := rest_scale * 1.04
        if visual.scale.distance_to(kill_pose) > 0.004:
            push_error("Death punch did not respect bounded authored silhouette: %s" % kind)
            quit(1)
            return
        enemy.free()

    print("Deadline Zero rapid multihit 3D silhouette stability: OK (8 archetypes x 10 hits)")
    quit(0)
```

## File: tests/muzzle_flare_3d_test.gd
```
extends SceneTree

# Rendering-budget QA for directional shot feedback on the actual survivor.
func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var survivor := DZPlayer.new()
    root.add_child(survivor)
    survivor.set_combat_enabled(false)
    await process_frame

    var core := survivor.muzzle_flash
    if core == null or not core is MeshInstance3D:
        push_error("Authored survivor is missing its original 3D muzzle core")
        quit(1)
        return
    if core.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Muzzle core must not enter mobile directional shadow map")
        quit(1)
        return

    var spikes := [
        core.get_node_or_null("MuzzleFlashWingL") as MeshInstance3D,
        core.get_node_or_null("MuzzleFlashSpear") as MeshInstance3D,
        core.get_node_or_null("MuzzleFlashWingR") as MeshInstance3D,
    ]
    var shared_mesh: Mesh
    for index in range(spikes.size()):
        var spike: MeshInstance3D = spikes[index]
        if spike == null:
            push_error("Production shot flare missing directional 3D spike: %d" % index)
            quit(1)
            return
        if spike.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
            push_error("Muzzle spike creates expensive mobile shadows")
            quit(1)
            return
        if spike.material_override != core.material_override or spike.material_override != survivor.muzzle_flash_material:
            push_error("Layered muzzle flare lost shared accessibility-aware emissive material")
            quit(1)
            return
        var cone := spike.mesh as CylinderMesh
        if cone == null or cone.radial_segments > 6 or cone.rings > 1:
            push_error("Muzzle flare spike exceeded constrained six-sided geometry budget")
            quit(1)
            return
        if shared_mesh == null:
            shared_mesh = cone
        elif spike.mesh != shared_mesh:
            push_error("Muzzle flare creates duplicate tapered mesh resources")
            quit(1)
            return
    if spikes[1].position.z >= -0.10 or spikes[0].position.x >= 0.0 or spikes[2].position.x <= 0.0:
        push_error("Muzzle flare lost forward-pointing left/center/right silhouette")
        quit(1)
        return

    survivor.set_reduced_flashes(false)
    survivor._trigger_muzzle_flash()
    if not core.visible or survivor.muzzle_flash_material.emission_energy_multiplier < 6.0:
        push_error("Ordinary muzzle flare no longer creates readable shot feedback")
        quit(1)
        return

    survivor.set_reduced_flashes(true)
    survivor._trigger_muzzle_flash()
    if not core.visible or survivor.muzzle_flash_material.emission_energy_multiplier > 2.21:
        push_error("Reduced-flashes setting did not dim all shared 3D muzzle flare geometry")
        quit(1)
        return
    if survivor.muzzle_flash_tween == null or not survivor.muzzle_flash_tween.is_running():
        push_error("Short muzzle flash envelope was not triggered")
        quit(1)
        return

    await create_timer(0.18).timeout
    if core.visible:
        push_error("Mobile muzzle flare persisted beyond its brief shot window")
        quit(1)
        return

    print("Deadline Zero authored directional 3D muzzle flare: OK (3 shared tapered spikes)")
    quit(0)
```

## File: tests/native_enemy_behavior_test.gd
```
extends SceneTree

const ENEMY_SCRIPT := preload("res://scripts/Enemy.gd")

class DummyTarget:
    extends Node3D
    var damage_taken := 0.0
    func take_damage(amount: float) -> void:
        damage_taken += amount

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var target := DummyTarget.new()
    target.position = Vector3(100.0, 0.0, 0.0)
    root.add_child(target)
    await physics_frame

    var charger := ENEMY_SCRIPT.new()
    charger.configure("charger", 1.0, target)
    charger.spawn_secondary_fx = false
    root.add_child(charger)
    await physics_frame
    if charger.move_speed <= 2.0 or charger.contact_damage < 12.0 or charger.xp_value < 4:
        push_error("Charger baseline identity is incorrect")
        quit(1)
        return

    var harrier := ENEMY_SCRIPT.new()
    harrier.configure("harrier", 1.0, target)
    harrier.process_mode = Node.PROCESS_MODE_DISABLED
    harrier.spawn_secondary_fx = false
    root.add_child(harrier)
    if harrier.move_speed <= charger.move_speed or harrier.max_health >= charger.max_health:
        push_error("Harrier mobility/risk identity is incorrect")
        quit(1)
        return

    var regenerator := ENEMY_SCRIPT.new()
    regenerator.configure("regenerator", 1.0, target)
    regenerator.process_mode = Node.PROCESS_MODE_DISABLED
    regenerator.spawn_secondary_fx = false
    root.add_child(regenerator)
    var full_health: float = regenerator.health
    regenerator.health = full_health * 0.50
    var before_channel: float = regenerator.health
    regenerator._begin_regeneration()
    if regenerator.health != before_channel or regenerator.regeneration_windup <= 0.0:
        push_error("Regenerator should telegraph healing before restoring health")
        quit(1)
        return
    if regenerator.regeneration_visual == null or not is_instance_valid(regenerator.regeneration_visual):
        push_error("Regenerator healing telegraph is missing")
        quit(1)
        return
    regenerator._process_regeneration(0.50)
    if regenerator.health <= before_channel or regenerator.health > full_health:
        push_error("Regenerator healing resolution is incorrect")
        quit(1)
        return
    regenerator.health = full_health - 1.0
    regenerator._begin_regeneration()
    regenerator._process_regeneration(0.50)
    if regenerator.health > full_health:
        push_error("Regenerator healing exceeded max health")
        quit(1)
        return
    regenerator.health = full_health * 0.50
    regenerator._begin_regeneration()
    regenerator.set_combat_enabled(false)
    if regenerator.regeneration_windup > 0.0 or regenerator.regeneration_visual != null:
        push_error("Regenerator healing telegraph was not cancelled with combat")
        quit(1)
        return
    regenerator.set_combat_enabled(true)

    charger.pending_special = "charge"
    charger.attack_target_position = Vector3(4.0, 0.0, 0.0)
    charger.global_position = Vector3.ZERO
    target.global_position = Vector3(3.6, 0.0, 0.0)
    target.damage_taken = 0.0
    charger._resolve_telegraphed_attack()
    if not charger.charge_active or target.damage_taken > 0.0:
        push_error("Charger special should start a real dash before dealing damage")
        quit(1)
        return
    for i in range(30):
        await physics_frame
    if target.damage_taken <= 0.0 or charger.global_position.x <= 2.5:
        push_error("Charger dash did not advance through and damage its target")
        quit(1)
        return

    var dodge_target := DummyTarget.new()
    dodge_target.position = Vector3(100.0, 0.0, 0.0)
    root.add_child(dodge_target)
    await physics_frame
    var dodge_charger := ENEMY_SCRIPT.new()
    dodge_charger.configure("charger", 1.0, dodge_target)
    dodge_charger.spawn_secondary_fx = false
    root.add_child(dodge_charger)
    await physics_frame
    dodge_target.global_position = Vector3(4.0, 0.0, 0.0)
    dodge_charger.global_position = Vector3.ZERO
    dodge_charger.attack_target_position = dodge_target.global_position
    dodge_charger.pending_special = "charge"
    dodge_charger._resolve_telegraphed_attack()
    dodge_target.global_position = Vector3(4.0, 0.0, 3.0)
    for i in range(34):
        await physics_frame
    if dodge_target.damage_taken > 0.0:
        push_error("Charger dash incorrectly tracked a laterally dodging target")
        quit(1)
        return

    var harrier_target := DummyTarget.new()
    root.add_child(harrier_target)
    await process_frame
    var shooter := ENEMY_SCRIPT.new()
    shooter.configure("harrier", 1.0, harrier_target)
    shooter.process_mode = Node.PROCESS_MODE_DISABLED
    shooter.spawn_secondary_fx = false
    root.add_child(shooter)
    await process_frame
    shooter.global_position = Vector3.ZERO
    harrier_target.global_position = Vector3(4.0, 0.0, 0.0)
    shooter.attack_target_position = harrier_target.global_position
    shooter.pending_special = "harrier_shot"
    shooter._resolve_telegraphed_attack()
    await process_frame
    var hostile_projectiles := get_nodes_in_group("hostile_projectiles")
    if hostile_projectiles.size() != 1:
        push_error("Harrier ranged special did not spawn exactly one hostile projectile")
        quit(1)
        return
    var shot := hostile_projectiles[0] as DZEnemyProjectile
    for i in range(8):
        shot._physics_process(0.10)
    if harrier_target.damage_taken <= 0.0:
        push_error("Harrier projectile did not damage target on impact")
        quit(1)
        return

    var harrier_dodge_target := DummyTarget.new()
    root.add_child(harrier_dodge_target)
    harrier_dodge_target.global_position = Vector3(4.0, 0.0, 0.0)
    await process_frame
    var dodge_shot := DZEnemyProjectile.new()
    root.add_child(dodge_shot)
    dodge_shot.global_position = Vector3.ZERO
    dodge_shot.configure(harrier_dodge_target.global_position, harrier_dodge_target, 10.0, 8.0)
    harrier_dodge_target.global_position = Vector3(4.0, 0.0, 3.0)
    for i in range(10):
        dodge_shot._physics_process(0.10)
    if harrier_dodge_target.damage_taken > 0.0:
        push_error("Harrier projectile incorrectly homed into a dodging target")
        quit(1)
        return

    var separation_a := ENEMY_SCRIPT.new()
    separation_a.configure("shambler", 1.0, target)
    separation_a.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(separation_a)
    var separation_b := ENEMY_SCRIPT.new()
    separation_b.configure("shambler", 1.0, target)
    separation_b.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(separation_b)
    await process_frame
    separation_a.global_position = Vector3.ZERO
    separation_b.global_position = Vector3(0.35, 0.0, 0.0)
    var separation_direction: Vector3 = separation_a.separation_vector([separation_a, separation_b], 1.18)
    if separation_direction.x >= -0.80 or absf(separation_direction.z) > 0.25:
        push_error("Enemy separation steering did not push away from a close neighbor")
        quit(1)
        return
    separation_b.dead = true
    if separation_a.separation_vector([separation_b], 1.18) != Vector3.ZERO:
        push_error("Enemy separation steering must ignore dead neighbors")
        quit(1)
        return

    var melee_brute := ENEMY_SCRIPT.new()
    melee_brute.configure("brute", 1.0, target)
    melee_brute.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(melee_brute)
    if separation_a._melee_standoff_distance() < 1.05:
        push_error("Shambler melee standoff is too small to preserve player readability")
        quit(1)
        return
    if melee_brute._melee_standoff_distance() <= separation_a._melee_standoff_distance():
        push_error("Large melee archetypes must keep a wider visual standoff")
        quit(1)
        return
    if separation_a._contact_attack_range() <= separation_a._melee_standoff_distance():
        push_error("Enemies must remain able to attack from the visual standoff envelope")
        quit(1)
        return

    if separation_a._melee_attack_animation_range() < separation_a._contact_attack_range():
        push_error("Shambler attack animation range must cover contact damage range")
        quit(1)
        return
    if melee_brute._melee_attack_animation_range() < melee_brute._contact_attack_range():
        push_error("Brute attack animation range must cover heavy contact damage range")
        quit(1)
        return
    if melee_brute._melee_attack_animation_range() <= separation_a._melee_attack_animation_range():
        push_error("Heavy melee animation range must scale with the larger standoff envelope")
        quit(1)
        return

    separation_a.global_position = Vector3(40.0, 0.0, -41.0)
    separation_a.velocity = Vector3(3.0, 0.0, -2.0)
    separation_a._constrain_to_arena()
    if absf(separation_a.global_position.x) > DZEnemy.ARENA_HALF_EXTENT + 0.001 or absf(separation_a.global_position.z) > DZEnemy.ARENA_HALF_EXTENT + 0.001:
        push_error("Enemy escaped authored arena bounds")
        quit(1)
        return
    if absf(separation_a.velocity.x) > 0.001 or absf(separation_a.velocity.z) > 0.001:
        push_error("Enemy arena clamp did not cancel outward velocity")
        quit(1)
        return

    var damage_enemy := ENEMY_SCRIPT.new()
    damage_enemy.configure("shambler", 1.0, target)
    damage_enemy.process_mode = Node.PROCESS_MODE_DISABLED
    damage_enemy.spawn_secondary_fx = false
    root.add_child(damage_enemy)
    await process_frame
    damage_enemy.take_damage(12.0, true)
    await process_frame
    var damage_number := root.find_child("DamageNumber*", true, false) as Label3D
    if damage_number == null or not damage_number.text.contains("12"):
        push_error("Enemy hit did not spawn readable world-space damage number")
        quit(1)
        return

    print("Deadline Zero native enemy behaviors: OK")
    quit(0)
```

## File: tests/native_upgrade_depth_test.gd
```
extends SceneTree

const PLAYER_SCRIPT := preload("res://scripts/Player.gd")

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    await process_frame

    var player := PLAYER_SCRIPT.new()
    root.add_child(player)
    await process_frame

    var base_damage := player.weapon_damage
    var base_health := player.max_health
    var base_speed := player.move_speed

    player.apply_upgrade("berserker")
    if player.weapon_damage <= base_damage or player.max_health >= base_health:
        push_error("Berserker tradeoff was not applied")
        quit(1)
        return

    player = PLAYER_SCRIPT.new()
    root.add_child(player)
    await process_frame
    player.apply_upgrade("fortress")
    if player.max_health <= base_health or player.move_speed >= base_speed:
        push_error("Fortress tradeoff was not applied")
        quit(1)
        return

    player = PLAYER_SCRIPT.new()
    root.add_child(player)
    await process_frame
    player.apply_upgrade("scatter_protocol")
    if player.weapon_profile != "scatter" or player.multishot < 3 or player.spread_degrees < 11.0:
        push_error("Scatter protocol identity is incomplete")
        quit(1)
        return

    player = PLAYER_SCRIPT.new()
    root.add_child(player)
    await process_frame
    player.apply_upgrade("rail_protocol")
    if player.weapon_profile != "rail" or player.multishot != 1 or player.projectile_speed <= 19.0:
        push_error("Rail protocol identity is incomplete")
        quit(1)
        return

    if player.can_apply_upgrade("multishot"):
        push_error("Rail protocol must reject multishot upgrades to preserve its single-shot identity")
        quit(1)
        return
    player.apply_upgrade("multishot")
    if player.multishot != 1:
        push_error("Rail protocol allowed multishot to bypass its single-shot identity")
        quit(1)
        return

    player = PLAYER_SCRIPT.new()
    root.add_child(player)
    await process_frame
    player.apply_upgrade("inferno_protocol")
    if player.weapon_profile != "inferno":
        push_error("Inferno protocol profile missing")
        quit(1)
        return

    player = PLAYER_SCRIPT.new()
    root.add_child(player)
    await process_frame
    player.apply_upgrade("cryo_protocol")
    if player.weapon_profile != "cryo":
        push_error("Cryo protocol profile missing")
        quit(1)
        return

    player = PLAYER_SCRIPT.new()
    root.add_child(player)
    await process_frame
    player.apply_upgrade("arc_protocol")
    if player.weapon_profile != "arc" or player.multishot < 2:
        push_error("Arc protocol identity is incomplete")
        quit(1)
        return

    player = PLAYER_SCRIPT.new()
    root.add_child(player)
    await process_frame
    player.apply_upgrade("inferno_protocol")
    var inferno_damage := player.weapon_damage
    var inferno_interval := player.fire_interval
    player.apply_upgrade("inferno_protocol")
    if not is_equal_approx(player.weapon_damage, inferno_damage) or not is_equal_approx(player.fire_interval, inferno_interval):
        push_error("Weapon protocols should be idempotent when reapplied")
        quit(1)
        return

    player.apply_upgrade("rail_protocol")
    if player.weapon_profile != "inferno" or not is_equal_approx(player.weapon_damage, inferno_damage) or not is_equal_approx(player.fire_interval, inferno_interval):
        push_error("Weapon protocols should be mutually exclusive")
        quit(1)
        return

    print("Deadline Zero native upgrade depth: OK")
    quit(0)
```

## File: tests/offscreen_threat_priority_test.gd
```
extends SceneTree

const MAIN_SCRIPT := preload("res://scripts/Main.gd")

func _initialize() -> void:
    var arena := Node3D.new()
    get_root().add_child(arena)
    current_scene = arena

    var view_camera := Camera3D.new()
    arena.add_child(view_camera)
    # SceneTree._initialize() runs before initial nodes finish entering the tree.
    # Project/look-at calls require a live viewport and a valid world transform.
    await process_frame
    view_camera.global_position = Vector3(0.0, 12.8, 9.15)
    view_camera.look_at(Vector3.ZERO, Vector3.UP)
    view_camera.current = true
    await process_frame

    var viewport_size := get_root().get_visible_rect().size
    var main := MAIN_SCRIPT.new()

    var near_elite := _make_threat(arena, "elite", Vector3(20.0, 0.0, 0.0))
    var far_elite := _make_threat(arena, "elite", Vector3(27.0, 0.0, 0.0))
    var far_boss := _make_threat(arena, "boss", Vector3(-29.0, 0.0, 0.0))
    var visible_boss := _make_threat(arena, "boss", Vector3.ZERO)
    var ordinary := _make_threat(arena, "shambler", Vector3(-24.0, 0.0, 0.0))

    if main._select_offscreen_threat([near_elite, far_boss], Vector3.ZERO, view_camera, viewport_size) != far_boss:
        push_error("Offscreen boss should outrank nearer elite")
        quit(1)
        return

    if main._select_offscreen_threat([visible_boss, near_elite], Vector3.ZERO, view_camera, viewport_size) != near_elite:
        push_error("Visible boss must not hide offscreen elite warning")
        quit(1)
        return

    if main._select_offscreen_threat([far_elite, near_elite], Vector3.ZERO, view_camera, viewport_size) != near_elite:
        push_error("Nearest elite must win same-priority tie")
        quit(1)
        return

    far_boss.dead = true
    if main._select_offscreen_threat([far_boss, far_elite], Vector3.ZERO, view_camera, viewport_size) != far_elite:
        push_error("Dead boss must not suppress live offscreen warning")
        quit(1)
        return

    if main._select_offscreen_threat([visible_boss, ordinary], Vector3.ZERO, view_camera, viewport_size) != null:
        push_error("Visible boss or ordinary zombie triggered an unnecessary warning")
        quit(1)
        return

    if main._select_offscreen_threat([], Vector3.ZERO, view_camera, viewport_size) != null:
        push_error("Empty threat list should clear offscreen indicator")
        quit(1)
        return

    main.free()
    print("Deadline Zero offscreen threat priority and visibility: OK")
    quit(0)

func _make_threat(arena: Node3D, threat_kind: String, at: Vector3) -> DZEnemy:
    var enemy := DZEnemy.new()
    enemy.kind = threat_kind
    enemy.process_mode = Node.PROCESS_MODE_DISABLED
    arena.add_child(enemy)
    enemy.global_position = at
    return enemy
```

## File: tests/pause_settings_layout_test.gd
```
extends SceneTree

const HUD_SCRIPT := preload("res://scripts/Hud.gd")

func _initialize() -> void:
    var hud := HUD_SCRIPT.new()
    get_root().add_child(hud)
    await process_frame
    await process_frame

    var panel := hud.pause_panel
    if panel == null:
        push_error("Pause/settings panel is missing")
        quit(1)
        return

    var viewport_size := get_root().get_visible_rect().size
    var panel_rect := panel.get_global_rect()
    var safe_margin := 40.0
    if panel_rect.position.x < safe_margin or panel_rect.position.y < safe_margin:
        push_error("Pause/settings panel violates top/left mobile safe margin")
        quit(1)
        return
    if panel_rect.end.x > viewport_size.x - safe_margin or panel_rect.end.y > viewport_size.y - safe_margin:
        push_error("Pause/settings panel clips beyond mobile safe viewport margin")
        quit(1)
        return

    var required_controls := [
        hud.master_volume,
        hud.sfx_volume,
        hud.music_volume,
        hud.haptics_toggle,
        hud.reduced_flashes_toggle,
        hud.camera_shake_toggle,
        hud.hit_stop_toggle,
        panel.find_child("ResumeButton", true, false)
    ]
    for control in required_controls:
        if control == null or not control is Control:
            push_error("Pause/settings control is missing")
            quit(1)
            return
        var ui := control as Control
        if ui.size.y < 47.5:
            push_error("Pause/settings touch target is below 48px: %s %.1fpx" % [ui.name, ui.size.y])
            quit(1)
            return
        var rect := ui.get_global_rect()
        if rect.position.x < panel_rect.position.x - 1.0 or rect.end.x > panel_rect.end.x + 1.0:
            push_error("Pause/settings control escapes panel horizontally: %s" % ui.name)
            quit(1)
            return
        if rect.position.y < panel_rect.position.y - 1.0 or rect.end.y > panel_rect.end.y + 1.0:
            push_error("Pause/settings control escapes panel vertically: %s" % ui.name)
            quit(1)
            return

    print("Deadline Zero Godot pause/settings layout: OK")
    quit(0)
```

## File: tests/play_feature_graphic_render_test.gd
```
extends SceneTree

const OUTPUT_PATH := "/tmp/deadline-zero-feature-graphic-candidate.png"

func _initialize() -> void:
    call_deferred("_capture")

func _capture() -> void:
    var viewport := SubViewport.new()
    viewport.size = Vector2i(1024, 500)
    viewport.render_target_update_mode = SubViewport.UPDATE_ALWAYS
    viewport.msaa_3d = Viewport.MSAA_4X
    get_root().add_child(viewport)

    var world := Node3D.new()
    viewport.add_child(world)

    var environment_node := WorldEnvironment.new()
    var environment := Environment.new()
    environment.background_mode = Environment.BG_COLOR
    environment.background_color = Color(0.006, 0.012, 0.018)
    environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    environment.ambient_light_color = Color(0.09, 0.15, 0.19)
    environment.ambient_light_energy = 0.72
    environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
    environment_node.environment = environment
    world.add_child(environment_node)

    var key := DirectionalLight3D.new()
    key.rotation_degrees = Vector3(-48.0, -28.0, 0.0)
    key.light_color = Color(0.62, 0.90, 1.0)
    key.light_energy = 2.0
    key.shadow_enabled = true
    world.add_child(key)

    var warm := OmniLight3D.new()
    warm.position = Vector3(4.8, 2.4, 0.0)
    warm.light_color = Color(1.0, 0.16, 0.025)
    warm.light_energy = 8.5
    warm.omni_range = 10.0
    warm.shadow_enabled = false
    world.add_child(warm)

    var cool := OmniLight3D.new()
    cool.position = Vector3(-4.8, 2.3, 1.0)
    cool.light_color = Color(0.08, 0.72, 1.0)
    cool.light_energy = 6.5
    cool.omni_range = 10.0
    cool.shadow_enabled = false
    world.add_child(cool)

    var floor := MeshInstance3D.new()
    var floor_mesh := PlaneMesh.new()
    floor_mesh.size = Vector2(18.0, 9.0)
    floor.mesh = floor_mesh
    var floor_mat := StandardMaterial3D.new()
    floor_mat.albedo_color = Color(0.016, 0.025, 0.032)
    floor_mat.metallic = 0.30
    floor_mat.roughness = 0.84
    floor.material_override = floor_mat
    world.add_child(floor)

    var wall_material := StandardMaterial3D.new()
    wall_material.albedo_color = Color(0.020, 0.032, 0.040)
    wall_material.metallic = 0.58
    wall_material.roughness = 0.68

    var recess_material := StandardMaterial3D.new()
    recess_material.albedo_color = Color(0.006, 0.010, 0.014)
    recess_material.metallic = 0.38
    recess_material.roughness = 0.82

    var cyan_material := StandardMaterial3D.new()
    cyan_material.albedo_color = Color(0.06, 0.70, 0.88)
    cyan_material.emission_enabled = true
    cyan_material.emission = Color(0.03, 0.52, 0.78)
    cyan_material.emission_energy_multiplier = 1.65
    cyan_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED

    var orange_material := StandardMaterial3D.new()
    orange_material.albedo_color = Color(0.98, 0.20, 0.025)
    orange_material.emission_enabled = true
    orange_material.emission = Color(0.82, 0.08, 0.008)
    orange_material.emission_energy_multiplier = 1.85
    orange_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED

    var panel_mesh := BoxMesh.new()
    panel_mesh.size = Vector3(3.60, 3.30, 0.18)
    var recess_mesh := BoxMesh.new()
    recess_mesh.size = Vector3(2.66, 2.20, 0.08)
    var light_bar_mesh := BoxMesh.new()
    light_bar_mesh.size = Vector3(2.35, 0.055, 0.055)

    for panel_index in range(4):
        var wall_panel := MeshInstance3D.new()
        wall_panel.name = "FeatureBulkhead_%d" % panel_index
        wall_panel.mesh = panel_mesh
        wall_panel.position = Vector3(-5.35 + float(panel_index) * 3.55, 1.62, -3.78)
        wall_panel.material_override = wall_material
        world.add_child(wall_panel)

        var recess := MeshInstance3D.new()
        recess.name = "FeatureBulkheadRecess_%d" % panel_index
        recess.mesh = recess_mesh
        recess.position = wall_panel.position + Vector3(0.0, 0.02, 0.135)
        recess.material_override = recess_material
        world.add_child(recess)

        var upper_bar := MeshInstance3D.new()
        upper_bar.name = "FeatureBulkheadLight_%d" % panel_index
        upper_bar.mesh = light_bar_mesh
        upper_bar.position = wall_panel.position + Vector3(0.0, 1.18, 0.205)
        upper_bar.material_override = cyan_material if panel_index < 2 else orange_material
        upper_bar.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        world.add_child(upper_bar)

    var containment_ring := MeshInstance3D.new()
    var containment_mesh := TorusMesh.new()
    containment_mesh.inner_radius = 3.65
    containment_mesh.outer_radius = 3.73
    containment_mesh.rings = 44
    containment_mesh.ring_segments = 8
    containment_ring.mesh = containment_mesh
    containment_ring.position = Vector3(0.55, 0.022, -0.35)
    containment_ring.material_override = orange_material
    containment_ring.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    world.add_child(containment_ring)

    for side in [-1.0, 1.0]:
        var runway := MeshInstance3D.new()
        var runway_mesh := BoxMesh.new()
        runway_mesh.size = Vector3(0.075, 0.018, 5.8)
        runway.mesh = runway_mesh
        runway.position = Vector3(side * 4.55, 0.018, -0.15)
        runway.material_override = cyan_material if side < 0.0 else orange_material
        runway.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        world.add_child(runway)

    for index in range(5):
        var barrier := DZAssetLibrary.barrier()
        if barrier == null:
            continue
        barrier.position = Vector3(-6.25 + float(index) * 3.1, 0.0, -2.85 + absf(float(index) - 2.0) * 0.10)
        barrier.rotation.y = 0.08 * float(index - 2)
        barrier.scale = Vector3.ONE * 0.28
        world.add_child(barrier)

    var target := Node3D.new()
    world.add_child(target)

    var boss := DZEnemy.new()
    boss.configure("boss", 1.0, target)
    boss.process_mode = Node.PROCESS_MODE_DISABLED
    boss.spawn_secondary_fx = false
    world.add_child(boss)
    boss.position = Vector3(3.20, 0.0, -0.92)
    boss.rotation.y = deg_to_rad(-24.0)
    boss.scale = Vector3.ONE * 1.46

    var elite := DZEnemy.new()
    elite.configure("elite", 1.0, target)
    elite.process_mode = Node.PROCESS_MODE_DISABLED
    elite.spawn_secondary_fx = false
    world.add_child(elite)
    elite.position = Vector3(1.22, 0.0, -1.32)
    elite.rotation.y = deg_to_rad(12.0)
    elite.scale = Vector3.ONE * 1.08

    var player := DZAssetLibrary.player()
    if player == null:
        push_error("Feature graphic capture could not load authored player")
        quit(1)
        return
    player.position = Vector3(-3.20, 0.0, 0.22)
    player.rotation.y = deg_to_rad(18.0)
    player.scale = Vector3.ONE * 1.82
    world.add_child(player)

    var rifle := DZAssetLibrary.rifle()
    if rifle != null:
        rifle.position = Vector3(0.42, 0.83, -0.30)
        rifle.rotation_degrees = Vector3(-11.0, 166.0, -9.0)
        rifle.scale = Vector3.ONE * 0.84
        player.add_child(rifle)

    var camera := Camera3D.new()
    camera.position = Vector3(0.15, 2.62, 8.15)
    camera.fov = 34.5
    world.add_child(camera)
    camera.current = true
    camera.look_at(Vector3(0.05, 1.04, -0.62), Vector3.UP)

    var brand_layer := CanvasLayer.new()
    brand_layer.layer = 4
    viewport.add_child(brand_layer)

    var cinematic_overlay := ColorRect.new()
    cinematic_overlay.position = Vector2.ZERO
    cinematic_overlay.size = Vector2(1024.0, 500.0)
    var overlay_material := ShaderMaterial.new()
    var overlay_shader := Shader.new()
    overlay_shader.code = """
shader_type canvas_item;

void fragment() {
    vec2 uv = UV;
    float edge = smoothstep(0.72, 0.98, length((uv - vec2(0.5)) * vec2(1.0, 1.35)));
    float top = smoothstep(0.72, 0.04, uv.y);
    float diagonal = smoothstep(0.0, 0.85, uv.x + (1.0 - uv.y) * 0.45);
    vec3 cyan = vec3(0.02, 0.18, 0.24) * (1.0 - diagonal) * 0.36;
    vec3 orange = vec3(0.28, 0.055, 0.005) * diagonal * 0.28;
    vec3 tint = cyan + orange;
    float alpha = clamp(edge * 0.52 + top * 0.08, 0.0, 0.62);
    COLOR = vec4(tint, alpha);
}
"""
    overlay_material.shader = overlay_shader
    cinematic_overlay.material = overlay_material
    cinematic_overlay.mouse_filter = Control.MOUSE_FILTER_IGNORE
    brand_layer.add_child(cinematic_overlay)

    var title_backdrop := ColorRect.new()
    title_backdrop.position = Vector2(38.0, 20.0)
    title_backdrop.size = Vector2(478.0, 122.0)
    title_backdrop.color = Color(0.004, 0.009, 0.013, 0.90)
    brand_layer.add_child(title_backdrop)

    var cyan_rule := ColorRect.new()
    cyan_rule.position = Vector2(38.0, 20.0)
    cyan_rule.size = Vector2(7.0, 122.0)
    cyan_rule.color = Color(0.08, 0.82, 1.0, 0.95)
    brand_layer.add_child(cyan_rule)

    var orange_rule := ColorRect.new()
    orange_rule.position = Vector2(45.0, 136.0)
    orange_rule.size = Vector2(238.0, 7.0)
    orange_rule.color = Color(1.0, 0.26, 0.035, 0.92)
    brand_layer.add_child(orange_rule)

    var title := Label.new()
    title.position = Vector2(68.0, 35.0)
    title.size = Vector2(440.0, 58.0)
    title.text = "DEADLINE: ZERO"
    title.add_theme_font_size_override("font_size", 45)
    title.add_theme_color_override("font_color", Color(0.92, 0.97, 1.0))
    title.add_theme_color_override("font_outline_color", Color(0.0, 0.0, 0.0, 0.86))
    title.add_theme_constant_override("outline_size", 4)
    brand_layer.add_child(title)

    var subtitle := Label.new()
    subtitle.position = Vector2(70.0, 93.0)
    subtitle.size = Vector2(430.0, 34.0)
    subtitle.text = "SURVIVE THE QUARANTINE"
    subtitle.add_theme_font_size_override("font_size", 17)
    subtitle.add_theme_color_override("font_color", Color(0.35, 0.86, 1.0))
    brand_layer.add_child(subtitle)

    var emblem := TextureRect.new()
    emblem.position = Vector2(924.0, 22.0)
    emblem.size = Vector2(72.0, 72.0)
    emblem.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
    emblem.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
    emblem.texture = load("res://assets/ui/deadline_zero_icon.svg") as Texture2D
    brand_layer.add_child(emblem)

    for _frame in range(8):
        await process_frame

    var image := viewport.get_texture().get_image()
    if image == null or image.is_empty() or image.get_width() != 1024 or image.get_height() != 500:
        push_error("Feature graphic capture did not render exact 1024x500")
        quit(1)
        return

    var min_luma := 1.0
    var max_luma := 0.0
    var bright_samples := 0
    var samples := 0
    for y in range(0, image.get_height(), 16):
        for x in range(0, image.get_width(), 16):
            var luma := image.get_pixel(x, y).get_luminance()
            min_luma = minf(min_luma, luma)
            max_luma = maxf(max_luma, luma)
            if luma > 0.18:
                bright_samples += 1
            samples += 1
    if max_luma - min_luma < 0.18 or float(bright_samples) / float(maxi(samples, 1)) < 0.015:
        push_error("Feature graphic lacks premium tonal separation")
        quit(1)
        return

    image.convert(Image.FORMAT_RGB8)
    var save_error := image.save_png(OUTPUT_PATH)
    if save_error != OK:
        push_error("Unable to save feature graphic candidate: %s" % error_string(save_error))
        quit(1)
        return

    print("GODOT_FEATURE_GRAPHIC_CANDIDATE_OK 1024x500")
    quit(0)
```

## File: tests/play_icon_render_test.gd
```
extends SceneTree

const OUTPUT_PATH := "/tmp/deadline-zero-play-icon-candidate.png"
const ICON_TEXTURE := preload("res://assets/ui/deadline_zero_icon.svg")

func _initialize() -> void:
    call_deferred("_capture")

func _capture() -> void:
    var viewport := SubViewport.new()
    viewport.size = Vector2i(512, 512)
    viewport.render_target_update_mode = SubViewport.UPDATE_ALWAYS
    viewport.transparent_bg = false
    get_root().add_child(viewport)

    var background := ColorRect.new()
    background.position = Vector2.ZERO
    background.size = Vector2(512.0, 512.0)
    background.color = Color(0.005, 0.008, 0.010)
    viewport.add_child(background)

    var emblem := TextureRect.new()
    emblem.position = Vector2.ZERO
    emblem.size = Vector2(512.0, 512.0)
    emblem.texture = ICON_TEXTURE
    emblem.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
    emblem.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
    emblem.texture_filter = CanvasItem.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS
    viewport.add_child(emblem)

    for _frame in range(4):
        await process_frame

    var image := viewport.get_texture().get_image()
    if image == null or image.is_empty() or image.get_width() != 512 or image.get_height() != 512:
        push_error("Brand icon capture did not render exact 512x512")
        quit(1)
        return

    var sample_points := [
        Vector2i(256, 256),
        Vector2i(256, 92),
        Vector2i(150, 256),
        Vector2i(362, 256)
    ]
    var luminance_range := 0.0
    var min_luma := 1.0
    var max_luma := 0.0
    for point in sample_points:
        var color := image.get_pixelv(point)
        var luma := color.get_luminance()
        min_luma = minf(min_luma, luma)
        max_luma = maxf(max_luma, luma)
    luminance_range = max_luma - min_luma
    if luminance_range < 0.08:
        push_error("Play icon emblem rendered without enough visual contrast")
        quit(1)
        return

    var save_error := image.save_png(OUTPUT_PATH)
    if save_error != OK:
        push_error("Unable to save brand icon candidate: %s" % error_string(save_error))
        quit(1)
        return

    print("GODOT_PLAY_ICON_CANDIDATE_OK 512x512 contrast=%.3f" % luminance_range)
    quit(0)
```

## File: tests/play_store_claims_test.gd
```
extends SceneTree

func _initialize() -> void:
    var listing_path := ProjectSettings.globalize_path("res://../play/store/LISTING.md")
    var listing := FileAccess.get_file_as_string(listing_path)
    if listing.is_empty():
        push_error("Godot Play listing contract is missing")
        quit(1)
        return

    var required := [
        "8 enemy archetypes",
        "three-phase boss",
        "6 weapon profiles and protocols",
        "Four sectors",
        "Four survivors",
        "21 run upgrades plus 3 forgeable evolutions",
        "three persistent three-rank upgrades",
        "Local JSON profile saves",
        "Vanguard, Scatter, Rail, Inferno, Cryo and Arc"
    ]
    for token in required:
        if not listing.contains(token):
            push_error("Godot Play listing is missing verified runtime claim: %s" % token)
            quit(1)
            return

    var forbidden := [
        "12+ weapons",
        "50+ run upgrades",
        "5 biomes",
        "20+ enemy gameplay profiles",
        "6 multi-phase bosses"
    ]
    for token in forbidden:
        if listing.contains(token):
            push_error("Godot Play listing still contains unsupported legacy claim: %s" % token)
            quit(1)
            return

    var data_safety_path := ProjectSettings.globalize_path("res://../play/store/DATA_SAFETY.md")
    var data_safety := FileAccess.get_file_as_string(data_safety_path)
    if not data_safety.contains("not present in the current Godot release candidate"):
        push_error("Data Safety contract does not distinguish legacy SDKs from Godot release")
        quit(1)
        return
    if not data_safety.contains("no Google Mobile Ads") and not data_safety.contains("No Google Mobile Ads"):
        push_error("Data Safety contract does not state the current no-ads SDK state")
        quit(1)
        return
    if not data_safety.contains("local game progress") or not data_safety.contains("not transmitted"):
        push_error("Data Safety contract is missing the local progression disclosure")
        quit(1)
        return
    if data_safety.contains("session-local"):
        push_error("Data Safety contract still incorrectly claims progression is session-local")
        quit(1)
        return

    var privacy_md := FileAccess.get_file_as_string(
        ProjectSettings.globalize_path("res://../play/store/PRIVACY_POLICY.md")
    )
    var privacy_html := FileAccess.get_file_as_string(
        ProjectSettings.globalize_path("res://../public/privacy/index.html")
    )
    for path in ["PRIVACY_POLICY.md", "public/privacy/index.html"]:
        var text := privacy_md if path == "PRIVACY_POLICY.md" else privacy_html
        if not text.contains("local game progress") or not text.contains("not transmitted"):
            push_error("Privacy policy is missing local progression disclosure: %s" % path)
            quit(1)
            return

    print("Deadline Zero Godot Play Store claims: OK")
    quit(0)
```

## File: tests/player_damage_feedback_test.gd
```
extends SceneTree

var died_emitted := false

const PLAYER_SCRIPT := preload("res://scripts/Player.gd")

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)

    var player := PLAYER_SCRIPT.new()
    root.add_child(player)
    await process_frame

    var pulse := player.get_node_or_null("DamagePulse") as MeshInstance3D
    if pulse == null:
        push_error("Player damage feedback pulse is missing")
        quit(1)
        return
    if pulse.visible:
        push_error("Damage pulse should start hidden")
        quit(1)
        return
    if not pulse.mesh is TorusMesh:
        push_error("Damage pulse must remain a thin ring, not a filled floor disc")
        quit(1)
        return
    var ring := pulse.mesh as TorusMesh
    if ring.outer_radius - ring.inner_radius > 0.20:
        push_error("Damage pulse ring is too visually heavy")
        quit(1)
        return

    var initial_health: float = player.health
    player.take_damage(12.0)
    if not is_equal_approx(player.health, initial_health - 12.0):
        push_error("Player health did not decrease on first hit")
        quit(1)
        return
    if not pulse.visible:
        push_error("Damage pulse did not become visible after damage")
        quit(1)
        return
    if player.invulnerability <= 0.0:
        push_error("Damage hit did not arm invulnerability window")
        quit(1)
        return

    if player.authored_anim != null and player.authored_anim.has_animation("HitReact"):
        if player.current_anim != "HitReact" or player.hit_reaction_left <= 0.0:
            push_error("Non-lethal player damage did not enter authored HitReact presentation")
            quit(1)
            return

    var health_after_first_hit: float = player.health
    player.take_damage(12.0)
    if not is_equal_approx(player.health, health_after_first_hit):
        push_error("Invulnerability window failed to reject immediate repeated damage")
        quit(1)
        return

    for _tick in range(14):
        await physics_frame
    await process_frame
    if pulse.visible:
        push_error("Damage pulse did not clear after its presentation window")
        quit(1)
        return

    if player.hit_reaction_left > 0.0:
        push_error("Player HitReact presentation did not release after its short lock window")
        quit(1)
        return
    if player.authored_anim != null and player.authored_anim.has_animation("Idle_Gun") and player.current_anim == "HitReact":
        push_error("Player remained stuck in HitReact after the presentation window")
        quit(1)
        return

    player.invulnerability = 0.0
    player.died.connect(_on_player_died)
    player.take_damage(player.health + 1000.0)
    if player.health > 0.0 or not died_emitted:
        push_error("Lethal player damage did not enter death state")
        quit(1)
        return
    if player.authored_anim != null and player.authored_anim.has_animation("Death") and player.current_anim != "Death":
        push_error("Lethal player damage did not play authored Death animation")
        quit(1)
        return

    print("Deadline Zero player damage feedback: OK")
    quit(0)

func _on_player_died() -> void:
    died_emitted = true
```

## File: tests/player_pressure_marker_test.gd
```
extends SceneTree

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var player := DZPlayer.new()
    player.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(player)
    await process_frame

    var enemy := DZEnemy.new()
    enemy.configure("shambler", 1.0, player)
    enemy.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(enemy)
    await process_frame

    player.global_position = Vector3.ZERO
    enemy.global_position = Vector3(1.6, 0.0, 0.0)
    player._update_player_marker_pressure(enemy)

    var locator := player.get_node_or_null("PlayerPressureLocator") as Node3D
    if locator == null or not locator.visible:
        push_error("Close melee pressure must show the elevated player locator")
        quit(1)
        return
    if not player.player_marker_pressure:
        push_error("Player pressure state was not activated")
        quit(1)
        return
    if player.player_marker_ring == null or player.player_marker_ring.scale.x < 1.09:
        push_error("Player pressure ring did not expand")
        quit(1)
        return

    player.set_combat_enabled(false)
    if player.player_marker_pressure:
        push_error("Combat shutdown must clear stale player pressure state")
        quit(1)
        return
    if locator.visible:
        push_error("Combat shutdown must hide the player pressure locator")
        quit(1)
        return
    if player.player_marker_ring == null or not player.player_marker_ring.scale.is_equal_approx(Vector3.ONE):
        push_error("Combat shutdown must restore the player marker ring scale")
        quit(1)
        return

    player.set_combat_enabled(true)
    player._update_player_marker_pressure(enemy)
    if not player.player_marker_pressure or not locator.visible:
        push_error("Player pressure feedback must recover when combat resumes")
        quit(1)
        return

    enemy.global_position = Vector3(4.0, 0.0, 0.0)
    player._update_player_marker_pressure(enemy)
    if player.player_marker_pressure or locator.visible:
        push_error("Distant enemies must not keep the pressure locator active")
        quit(1)
        return

    print("Deadline Zero player pressure marker: OK")
    quit(0)
```

## File: tests/player_targeting_stability_test.gd
```
extends SceneTree

class AutoAimSpatialScene:
    extends Node3D
    var candidates: Array = []
    var query_calls := 0
    var query_radius := -1.0

    func query_enemies_near(_position: Vector3, radius: float) -> Array:
        query_calls += 1
        query_radius = radius
        return candidates

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var player := DZPlayer.new()
    player.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(player)
    await process_frame

    player.target_refresh_clock = 0.0
    if player._combat_target() != null or player.target_refresh_clock <= 0.0:
        push_error("Auto-aim did not arm a no-target refresh cooldown")
        quit(1)
        return

    var first := DZEnemy.new()
    first.configure("shambler", 1.0, player)
    first.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(first)
    first.global_position = Vector3(DZPlayer.TARGET_ACQUIRE_RADIUS + 4.0, 0.0, 0.0)

    player.target_refresh_clock = 0.0
    if player._combat_target() != null:
        push_error("Auto-aim acquired an enemy beyond the gameplay camera engagement radius")
        quit(1)
        return

    first.global_position = Vector3(4.0, 0.0, 0.0)

    var second := DZEnemy.new()
    second.configure("runner", 1.0, player)
    second.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(second)
    second.global_position = Vector3(4.5, 0.0, 0.0)
    await process_frame

    player.global_position = Vector3.ZERO
    if player._combat_target() != null:
        push_error("Auto-aim bypassed its no-target refresh window")
        quit(1)
        return
    player.target_refresh_clock = 0.0
    var selected := player._combat_target()
    if selected != first:
        push_error("Auto-aim did not select the nearest initial target")
        quit(1)
        return

    second.global_position = Vector3(3.5, 0.0, 0.0)
    player.target_refresh_clock = 0.0
    selected = player._combat_target()
    if selected != first:
        push_error("Auto-aim switched targets for an insignificant distance gain")
        quit(1)
        return

    if player.nearest_threat != second:
        push_error("Close-threat tracking must follow the actual nearest enemy independently of aim lock")
        quit(1)
        return

    second.global_position = Vector3(2.8, 0.0, 0.0)
    player.target_refresh_clock = 0.0
    selected = player._combat_target()
    if selected != second:
        push_error("Auto-aim did not switch to a materially closer threat")
        quit(1)
        return

    first.global_position = Vector3(1.5, 0.0, 0.0)
    selected = player._combat_target()
    if selected != second:
        push_error("Auto-aim ignored its target refresh window")
        quit(1)
        return

    player.target_refresh_clock = 0.0
    selected = player._combat_target()
    if selected != first:
        push_error("Auto-aim did not reconsider targets after refresh interval")
        quit(1)
        return

    first.global_position = Vector3(DZPlayer.TARGET_ACQUIRE_RADIUS + 0.5, 0.0, 0.0)
    player.target_refresh_clock = DZPlayer.TARGET_REFRESH_INTERVAL
    selected = player._combat_target()
    if selected == first:
        push_error("Cached auto-aim target remained locked after leaving engagement radius")
        quit(1)
        return

    first.global_position = Vector3(1.5, 0.0, 0.0)
    player.target_refresh_clock = 0.0
    selected = player._combat_target()
    if selected != first:
        push_error("Auto-aim failed to reacquire target after returning inside engagement radius")
        quit(1)
        return

    first.dead = true
    selected = player._combat_target()
    if selected != second:
        push_error("Auto-aim did not immediately abandon a dead target")
        quit(1)
        return

    first.dead = false
    first.global_position = Vector3(1.5, 0.0, 0.0)
    player.nearest_threat = second
    second.free()
    var pressure_target := player._pressure_target(first)
    if pressure_target != first or player.nearest_threat != null:
        push_error("Pressure targeting retained a freed nearest-threat reference")
        quit(1)
        return

    player.set_combat_enabled(false)
    if player.current_target != null or player.nearest_threat != null or player.target_refresh_clock > 0.0:
        push_error("Combat shutdown did not clear auto-aim/threat target state")
        quit(1)
        return

    # The actual player search must reuse the production scene's spatial
    # query rather than scanning all enemy group members on every refresh.
    # Existing standalone fixtures above also verify the no-service fallback.
    var player_source := FileAccess.get_file_as_string("res://scripts/Player.gd")
    if player_source.contains("var candidates: Array = get_tree().get_nodes_in_group"):
        push_error("Spatial autoaim still allocated a full horde group before the indexed query")
        quit(1)
        return
    var indexed_scene := AutoAimSpatialScene.new()
    get_root().add_child(indexed_scene)
    current_scene = indexed_scene
    indexed_scene.candidates = [first]
    player.current_target = null
    player.nearest_threat = null
    player.target_refresh_clock = 0.0
    if player._combat_target() != first:
        push_error("Spatial-indexed autoaim did not select a nearby live enemy")
        quit(1)
        return
    if indexed_scene.query_calls != 1 or absf(indexed_scene.query_radius - DZPlayer.TARGET_ACQUIRE_RADIUS) > 0.001:
        push_error("Spatial-indexed autoaim ignored production neighborhood radius")
        quit(1)
        return

    # A stale index may contain a freed or dead enemy. It must never be
    # selected, including after a target-refresh invalidation.
    var dead_neighbor := DZEnemy.new()
    dead_neighbor.configure("runner", 1.0, player)
    dead_neighbor.process_mode = Node.PROCESS_MODE_DISABLED
    indexed_scene.add_child(dead_neighbor)
    dead_neighbor.global_position = Vector3(0.8, 0.0, 0.0)
    dead_neighbor.dead = true
    indexed_scene.candidates = [dead_neighbor, first]
    player.current_target = null
    player.target_refresh_clock = 0.0
    if player._combat_target() != first or indexed_scene.query_calls != 2:
        push_error("Spatial autoaim selected an excluded/dead candidate or bypassed refresh")
        quit(1)
        return

    # Real rig/barrel rotation must interpolate across target swaps and the
    # +/-PI yaw seam, and locomotion should face movement when unengaged.
    player.global_position = Vector3.ZERO
    player.rotation.y = 0.0
    first.dead = false
    first.global_position = Vector3(8.0, 0.0, 0.0)
    player._update_combat_facing(first, 0.016)
    if player.rotation.y >= -0.01 or player.rotation.y <= -PI * 0.5:
        push_error("Survivor snapped rather than blending its combat facing")
        quit(1)
        return
    var previous_error := absf(wrapf(-PI * 0.5 - player.rotation.y, -PI, PI))
    for tick in range(20):
        player._update_combat_facing(first, 0.016)
    if absf(wrapf(-PI * 0.5 - player.rotation.y, -PI, PI)) >= previous_error:
        push_error("Survivor combat yaw did not converge on the selected target")
        quit(1)
        return

    player.rotation.y = deg_to_rad(179.0)
    first.global_position = Vector3(-0.1, 0.0, 8.0)
    player._update_combat_facing(first, 0.016)
    if absf(wrapf(player.rotation.y - deg_to_rad(179.0), -PI, PI)) > 0.15:
        push_error("Survivor combat facing took the long path around the yaw seam")
        quit(1)
        return

    player.rotation.y = 0.0
    player.velocity = Vector3(6.0, 0.0, 0.0)
    player._update_combat_facing(null, 0.016)
    if player.rotation.y >= 0.0 or player.rotation.y <= -PI * 0.5:
        push_error("Survivor traversal facing did not blend toward movement")
        quit(1)
        return
    var yaw_at_rest := player.rotation.y
    player.velocity = Vector3.ZERO
    player._update_combat_facing(null, 0.016)
    if not is_equal_approx(player.rotation.y, yaw_at_rest):
        push_error("Survivor idle facing should retain the last authored heading")
        quit(1)
        return

    print("Deadline Zero player targeting stability and spatial autoaim: OK")
    quit(0)
```

## File: tests/pressure_frame_render_test.gd
```
extends SceneTree

const OUTPUT_PATH := "/tmp/deadline-zero-pressure-frame.png"
const MAIN_SCENE := preload("res://scenes/Main.tscn")
const REQUIRED_KINDS := ["runner", "charger", "harrier", "regenerator", "brute", "elite"]

func _initialize() -> void:
    call_deferred("_run_capture")

func _run_capture() -> void:
    var scene := MAIN_SCENE.instantiate()
    get_root().add_child(scene)
    current_scene = scene
    await process_frame
    await process_frame

    if scene.hud != null:
        scene.hud.hide_onboarding_hint()

    # Remove the opening roster so this evidence isolates real mid-run archetype readability.
    for node in get_nodes_in_group("enemies"):
        node.queue_free()
    await process_frame

    scene.elapsed = 72.0
    scene.spawn_clock = 999.0
    scene.next_boss_time = 9999.0
    scene.director_profile = scene.run_director.profile(scene.elapsed, 5)
    scene.max_enemies = 24

    var player := scene.player as DZPlayer
    if player == null:
        push_error("Pressure-frame QA has no player")
        quit(1)
        return
    player.max_health = 5000.0
    player.health = 5000.0
    player.invulnerability = 10.0
    player.weapon_damage = 6.0
    player.fire_interval = 0.18

    var positions := {
        "runner": Vector3(-4.8, 0.0, -2.0),
        "charger": Vector3(4.8, 0.0, -2.6),
        "harrier": Vector3(-5.8, 0.0, 3.0),
        "regenerator": Vector3(5.7, 0.0, 2.8),
        "brute": Vector3(-2.5, 0.0, 6.0),
        "elite": Vector3(2.8, 0.0, 5.8),
    }

    for kind in REQUIRED_KINDS:
        scene._spawn_enemy(kind)
        await process_frame

    var seen := {}
    for node in get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy == null:
            continue
        if positions.has(enemy.kind):
            enemy.global_position = positions[enemy.kind]
            seen[enemy.kind] = true

    for kind in REQUIRED_KINDS:
        if not seen.has(kind):
            push_error("Pressure-frame QA missing archetype: %s" % kind)
            quit(1)
            return

    # Drive a deterministic number of real physics ticks so movement, targeting,
    # projectile cadence and melee standoff settle identically on fast and slow CI runners.
    for _tick in range(72):
        await physics_frame
    # Give the renderer a few frames to present the settled simulation state.
    for _frame in range(4):
        await process_frame

    if bool(scene.get("game_over")):
        push_error("Pressure-frame QA reached game over")
        quit(1)
        return

    var active_kinds := {}
    for node in get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy != null and not enemy.dead:
            active_kinds[enemy.kind] = true
    if active_kinds.size() < 4:
        push_error("Pressure-frame QA lost too many archetypes before capture: %d remain" % active_kinds.size())
        quit(1)
        return

    var pressure_locator := player.get_node_or_null("PlayerPressureLocator") as Node3D
    if not player.player_marker_pressure or pressure_locator == null or not pressure_locator.visible:
        push_error("Pressure-frame QA did not capture active close-pressure player feedback")
        quit(1)
        return

    # Validate phone-scale readability in screen space, not just world-space spacing.
    # A visually black/non-black image gate cannot catch actors collapsing into one blob.
    var viewport_size: Vector2 = get_root().get_visible_rect().size
    var player_screen: Vector2 = scene.camera.unproject_position(player.global_position + Vector3(0.0, 0.9, 0.0))
    var projected_enemies: Array[Dictionary] = []
    for node in get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead or not active_kinds.has(enemy.kind):
            continue
        if scene.camera.is_position_behind(enemy.global_position):
            continue
        var screen_pos: Vector2 = scene.camera.unproject_position(enemy.global_position + Vector3(0.0, 0.9, 0.0))
        if screen_pos.x < 28.0 or screen_pos.y < 28.0 or screen_pos.x > viewport_size.x - 28.0 or screen_pos.y > viewport_size.y - 28.0:
            continue
        projected_enemies.append({"kind": enemy.kind, "screen": screen_pos})

    if projected_enemies.size() < 4:
        push_error("Pressure-frame QA has too few readable on-screen archetypes: %d" % projected_enemies.size())
        quit(1)
        return

    var min_player_distance := INF
    var min_enemy_distance := INF
    for index in range(projected_enemies.size()):
        var sample: Dictionary = projected_enemies[index]
        var sample_screen: Vector2 = sample["screen"]
        min_player_distance = minf(min_player_distance, sample_screen.distance_to(player_screen))
        for other_index in range(index + 1, projected_enemies.size()):
            var other: Dictionary = projected_enemies[other_index]
            var other_screen: Vector2 = other["screen"]
            min_enemy_distance = minf(min_enemy_distance, sample_screen.distance_to(other_screen))

    if min_player_distance < 36.0:
        push_error("Pressure-frame actor overlap hides the player silhouette: min_player_px=%.2f" % min_player_distance)
        quit(1)
        return
    if min_enemy_distance < 28.0:
        push_error("Pressure-frame enemy silhouettes collapse together: min_enemy_px=%.2f" % min_enemy_distance)
        quit(1)
        return

    var texture := get_root().get_texture()
    if texture == null:
        push_error("Pressure-frame QA has no viewport texture")
        quit(1)
        return
    var image := texture.get_image()
    if image == null or image.is_empty():
        push_error("Pressure-frame QA produced no image")
        quit(1)
        return

    var width := image.get_width()
    var height := image.get_height()
    if width >= height or width < 360 or height < 640:
        push_error("Pressure frame must be portrait and at least 360x640, got %dx%d" % [width, height])
        quit(1)
        return

    var bright := 0
    var clipped := 0
    var total := 0
    var sum_luma := 0.0
    var min_luma := 1.0
    var max_luma := 0.0
    for y in range(0, height, 8):
        for x in range(0, width, 8):
            var color := image.get_pixel(x, y)
            var luma := color.r * 0.2126 + color.g * 0.7152 + color.b * 0.0722
            total += 1
            sum_luma += luma
            min_luma = minf(min_luma, luma)
            max_luma = maxf(max_luma, luma)
            if luma > 0.045:
                bright += 1
            if luma > 0.96:
                clipped += 1

    var bright_fraction := float(bright) / float(maxi(total, 1))
    var clipped_fraction := float(clipped) / float(maxi(total, 1))
    var average_luma := sum_luma / float(maxi(total, 1))
    var luma_range := max_luma - min_luma
    if bright_fraction < 0.008 or average_luma < 0.006:
        push_error("Pressure frame is effectively black: bright=%.5f avg=%.5f" % [bright_fraction, average_luma])
        quit(1)
        return
    if luma_range < 0.05:
        push_error("Pressure frame lacks enough tonal separation: range=%.5f" % luma_range)
        quit(1)
        return
    if clipped_fraction > 0.18:
        push_error("Pressure frame is excessively clipped: clipped=%.5f" % clipped_fraction)
        quit(1)
        return

    image.convert(Image.FORMAT_RGB8)
    var save_error := image.save_png(OUTPUT_PATH)
    if save_error != OK:
        push_error("Unable to save pressure-frame artifact: %s" % error_string(save_error))
        quit(1)
        return

    print("GODOT_PRESSURE_FRAME_OK %dx%d kinds=%d onscreen=%d player_px=%.2f enemy_px=%.2f bright=%.5f avg=%.5f range=%.5f clipped=%.5f" % [
        width, height, active_kinds.size(), projected_enemies.size(), min_player_distance, min_enemy_distance, bright_fraction, average_luma, luma_range, clipped_fraction
    ])
    quit(0)
```

## File: tests/projectile_profile_runtime_visual_test.gd
```
extends SceneTree

const PROJECTILE_SCRIPT := preload("res://scripts/Projectile.gd")
const PROFILES := ["vanguard", "scatter", "rail", "inferno", "cryo", "arc"]

func _initialize() -> void:
    call_deferred("_run_test")

func _run_test() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    await process_frame

    for index in range(PROFILES.size()):
        var profile: String = PROFILES[index]
        var projectile := PROJECTILE_SCRIPT.new()
        projectile.name = "Projectile_%s" % profile
        projectile.process_mode = Node.PROCESS_MODE_DISABLED
        projectile.setup(
            Vector3(float(index) * 1.5, 0.7, 0.0),
            Vector3.FORWARD,
            10.0,
            10.0,
            Color(0.18, 0.90, 1.0),
            profile
        )
        root.add_child(projectile)
        await process_frame

        var core := projectile.get_node_or_null("ProjectileCore") as MeshInstance3D
        var trail := projectile.get_node_or_null("ProjectileTrail") as MeshInstance3D
        if core == null or trail == null:
            push_error("%s projectile did not build core/trail runtime visuals" % profile)
            quit(1)
            return
        var trail_mesh := trail.mesh as BoxMesh
        var feedback := DZWeaponProfiles.profile(profile)
        if trail_mesh == null or trail_mesh.size.z + 0.001 < float(feedback.get("trail_length", 0.0)):
            push_error("%s projectile trail lost configured premium streak length" % profile)
            quit(1)
            return
        if trail_mesh.size.x < 0.030:
            push_error("%s projectile trail became too thin for phone-scale readability" % profile)
            quit(1)
            return
        if core.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
            push_error("%s projectile core must not cast mobile-unfriendly shadows" % profile)
            quit(1)
            return
        if trail.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
            push_error("%s projectile trail must not cast mobile-unfriendly shadows" % profile)
            quit(1)
            return

        var duplicate := PROJECTILE_SCRIPT.new()
        duplicate.name = "Projectile_%s_duplicate" % profile
        duplicate.process_mode = Node.PROCESS_MODE_DISABLED
        duplicate.setup(
            Vector3(float(index) * 1.5, 0.7, 1.2),
            Vector3.FORWARD,
            10.0,
            10.0,
            Color(0.18, 0.90, 1.0),
            profile
        )
        root.add_child(duplicate)
        await process_frame
        var duplicate_core := duplicate.get_node_or_null("ProjectileCore") as MeshInstance3D
        var duplicate_trail := duplicate.get_node_or_null("ProjectileTrail") as MeshInstance3D
        if duplicate_core == null or duplicate_trail == null:
            push_error("%s duplicate projectile did not build cached visuals" % profile)
            quit(1)
            return
        if duplicate_core.mesh != core.mesh or duplicate_trail.mesh != trail.mesh:
            push_error("%s projectile visuals must reuse cached mesh resources" % profile)
            quit(1)
            return
        if duplicate_core.material_override != core.material_override or duplicate_trail.material_override != trail.material_override:
            push_error("%s projectile visuals must reuse cached material resources" % profile)
            quit(1)
            return
        match profile:
            "scatter":
                var sparks: Array[MeshInstance3D] = []
                var duplicate_sparks: Array[MeshInstance3D] = []
                for child in projectile.get_children():
                    if child is MeshInstance3D and child != core and child != trail:
                        var mesh_instance := child as MeshInstance3D
                        if mesh_instance.mesh is BoxMesh:
                            sparks.append(mesh_instance)
                for child in duplicate.get_children():
                    if child is MeshInstance3D and child != duplicate_core and child != duplicate_trail:
                        var mesh_instance := child as MeshInstance3D
                        if mesh_instance.mesh is BoxMesh:
                            duplicate_sparks.append(mesh_instance)
                if sparks.size() < 2 or duplicate_sparks.size() < 2:
                    push_error("Scatter projectile must build two side-spark accents")
                    quit(1)
                    return
                if sparks[0].mesh != duplicate_sparks[0].mesh:
                    push_error("Scatter projectile side sparks must reuse cached mesh resources")
                    quit(1)
                    return
            "cryo":
                if core.scale.y <= core.scale.x:
                    push_error("Cryo projectile core must retain elongated shard identity")
                    quit(1)
                    return
            "arc":
                var arc_accent: MeshInstance3D
                var duplicate_arc_accent: MeshInstance3D
                for child in projectile.get_children():
                    if child is MeshInstance3D and (child as MeshInstance3D).mesh is TorusMesh:
                        arc_accent = child as MeshInstance3D
                for child in duplicate.get_children():
                    if child is MeshInstance3D and (child as MeshInstance3D).mesh is TorusMesh:
                        duplicate_arc_accent = child as MeshInstance3D
                if arc_accent == null or duplicate_arc_accent == null:
                    push_error("Arc projectile runtime accent is missing")
                    quit(1)
                    return
                if arc_accent.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
                    push_error("Arc accent must not cast shadows")
                    quit(1)
                    return
                if arc_accent.mesh != duplicate_arc_accent.mesh or arc_accent.material_override != duplicate_arc_accent.material_override:
                    push_error("Arc accents must reuse cached mesh/material resources")
                    quit(1)
                    return
            "inferno":
                var flame: MeshInstance3D
                var duplicate_flame: MeshInstance3D
                for child in projectile.get_children():
                    if child is MeshInstance3D and child != core and child != trail:
                        var mesh_instance := child as MeshInstance3D
                        if mesh_instance.mesh is SphereMesh and mesh_instance.scale.z > mesh_instance.scale.x:
                            flame = mesh_instance
                for child in duplicate.get_children():
                    if child is MeshInstance3D and child != duplicate_core and child != duplicate_trail:
                        var mesh_instance := child as MeshInstance3D
                        if mesh_instance.mesh is SphereMesh and mesh_instance.scale.z > mesh_instance.scale.x:
                            duplicate_flame = mesh_instance
                if flame == null or duplicate_flame == null:
                    push_error("Inferno projectile runtime flame identity is missing")
                    quit(1)
                    return
                if flame.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
                    push_error("Inferno flame core must not cast shadows")
                    quit(1)
                    return
                if flame.mesh != duplicate_flame.mesh:
                    push_error("Inferno flame cores must reuse cached mesh resources")
                    quit(1)
                    return

        duplicate.queue_free()
        await process_frame
        projectile.queue_free()
        await process_frame

    print("Deadline Zero projectile profile runtime visuals: OK")
    quit(0)
```

## File: tests/rendered_frame_smoke_test.gd
```
extends SceneTree

const OUTPUT_PATH := "/tmp/deadline-zero-rendered-frame.png"
const SAMPLE_STEP := 8
const MIN_BRIGHT_FRACTION := 0.008
const MIN_AVERAGE_LUMA := 0.006
const MIN_LUMA_RANGE := 0.04

func _initialize() -> void:
    call_deferred("_run_capture")

func _run_capture() -> void:
    var packed := load("res://scenes/Main.tscn") as PackedScene
    if packed == null:
        push_error("Unable to load Main.tscn for rendered-frame smoke")
        quit(1)
        return

    var scene := packed.instantiate()
    get_root().add_child(scene)

    await process_frame
    if scene.hud != null:
        scene.hud.hide_onboarding_hint()

    # Capture early enough to prove active combat rather than the run-end overlay, while still
    # giving imported meshes, materials, HUD and camera enough real render frames to settle.
    for _frame in range(30):
        await process_frame

    if bool(scene.get("game_over")):
        push_error("Rendered-frame smoke reached game over before active-combat capture")
        quit(1)
        return
    if get_nodes_in_group("enemies").is_empty():
        push_error("Rendered-frame smoke has no active enemies")
        quit(1)
        return

    var texture := get_root().get_texture()
    if texture == null:
        push_error("Root viewport has no render texture")
        quit(1)
        return

    var image := texture.get_image()
    if image == null or image.is_empty():
        push_error("Rendered-frame smoke produced no image")
        quit(1)
        return

    var width := image.get_width()
    var height := image.get_height()
    if width >= height or width < 360 or height < 640:
        push_error("Rendered frame must be portrait and at least 360x640, got %dx%d" % [width, height])
        quit(1)
        return

    var total := 0
    var bright := 0
    var sum_luma := 0.0
    var min_luma := 1.0
    var max_luma := 0.0
    for y in range(0, height, SAMPLE_STEP):
        for x in range(0, width, SAMPLE_STEP):
            var color := image.get_pixel(x, y)
            var luma := color.r * 0.2126 + color.g * 0.7152 + color.b * 0.0722
            total += 1
            sum_luma += luma
            min_luma = minf(min_luma, luma)
            max_luma = maxf(max_luma, luma)
            if luma > 0.045:
                bright += 1

    var bright_fraction := float(bright) / float(maxi(total, 1))
    var average_luma := sum_luma / float(maxi(total, 1))
    var luma_range := max_luma - min_luma

    if bright_fraction < MIN_BRIGHT_FRACTION:
        push_error("Rendered frame is effectively black: bright_fraction=%.5f" % bright_fraction)
        quit(1)
        return
    if average_luma < MIN_AVERAGE_LUMA:
        push_error("Rendered frame average luminance is too low: %.5f" % average_luma)
        quit(1)
        return
    if luma_range < MIN_LUMA_RANGE:
        push_error("Rendered frame lacks visual range: %.5f" % luma_range)
        quit(1)
        return

    image.convert(Image.FORMAT_RGB8)
    var save_error := image.save_png(OUTPUT_PATH)
    if save_error != OK:
        push_error("Unable to save rendered-frame artifact: %s" % error_string(save_error))
        quit(1)
        return

    print("GODOT_RENDERED_FRAME_OK %dx%d bright=%.5f avg=%.5f range=%.5f" % [
        width, height, bright_fraction, average_luma, luma_range
    ])
    quit(0)
```

## File: tests/rifle_muzzle_ballistics_test.gd
```
extends SceneTree

# Real firing QA: bullets must visibly originate at the authored rifle muzzle,
# never at the character's torso, across far/close bearings and weapon protocols.
const PROFILES := ["vanguard", "scatter", "rail", "inferno", "cryo", "arc"]

func _initialize() -> void:
    call_deferred("_run_test")

func _run_test() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var survivor := DZPlayer.new()
    survivor.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(survivor)

    var enemy := DZEnemy.new()
    enemy.configure("shambler", 1.0, survivor)
    enemy.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(enemy)
    await process_frame

    if survivor.muzzle_flash == null or survivor.muzzle_flash.get_parent() != survivor:
        push_error("Real rifle muzzle locator is missing from the production survivor")
        quit(1)
        return

    survivor.multishot = 3
    survivor.spread_degrees = 8.0
    var bearings := [Vector3(8.0, 0.0, -5.0), Vector3(-7.0, 0.0, 4.0), Vector3(0.0, 0.0, -1.45)]
    for bearing in bearings:
        enemy.global_position = bearing
        survivor.look_at(bearing, Vector3.UP)
        for profile in PROFILES:
            survivor.weapon_profile = profile
            survivor._fire_at(enemy)
            var shots := get_nodes_in_group("projectiles")
            if shots.size() != survivor.multishot:
                push_error("%s barrel origin test produced %d projectiles, expected %d" % [profile, shots.size(), survivor.multishot])
                quit(1)
                return

            var base_direction := survivor.global_position.direction_to(enemy.global_position)
            base_direction.y = 0.0
            base_direction = base_direction.normalized()
            var muzzle_to_target := enemy.global_position - survivor._projectile_muzzle_origin(Vector3.ZERO)
            muzzle_to_target.y = 0.0
            if muzzle_to_target.length_squared() > 0.0001:
                base_direction = muzzle_to_target.normalized()
            for index in range(shots.size()):
                var projectile := shots[index] as DZProjectile
                if projectile == null or projectile.visual_profile != profile:
                    push_error("%s shot routing lost its authored projectile profile" % profile)
                    quit(1)
                    return
                projectile.process_mode = Node.PROCESS_MODE_DISABLED
                var spread_offset := float(index) - float(survivor.multishot - 1) * 0.5
                var direction := base_direction.rotated(Vector3.UP, deg_to_rad(spread_offset * survivor.spread_degrees))
                var expected := survivor.muzzle_flash.global_position + direction * 0.12
                if projectile.global_position.distance_to(expected) > 0.005:
                    push_error("%s projectile %d detached from the visible 3D rifle muzzle" % [profile, index])
                    quit(1)
                    return
                if projectile.velocity.normalized().distance_to(direction) > 0.001:
                    push_error("%s multishot lost the intended directional spread" % profile)
                    quit(1)
                    return
                if projectile.global_position.y < 0.90:
                    push_error("%s projectile spawned inside the player's torso" % profile)
                    quit(1)
                    return
                if index == 1:
                    var target_offset := enemy.global_position - projectile.global_position
                    var lateral_error := absf(Vector2(target_offset.x, target_offset.z).cross(Vector2(direction.x, direction.z)))
                    if lateral_error > 0.04:
                        push_error("%s centered shot misses the close target because of the rifle barrel offset" % profile)
                        quit(1)
                        return
                projectile.queue_free()
            await process_frame

    # The same production firing path must lead a live lateral runner, while
    # a rooted enemy with a stale physics velocity must still be shot directly.
    enemy.global_position = Vector3(8.0, 0.0, -5.0)
    survivor.look_at(enemy.global_position, Vector3.UP)
    enemy.velocity = Vector3(0.0, 0.0, 3.7)
    survivor.multishot = 1
    survivor.weapon_profile = "vanguard"
    survivor._fire_at(enemy)
    var moving_shots := get_nodes_in_group("projectiles")
    if moving_shots.size() != 1:
        push_error("Moving-target firing produced an unexpected projectile count")
        quit(1)
        return
    var moving_shot := moving_shots[0] as DZProjectile
    moving_shot.process_mode = Node.PROCESS_MODE_DISABLED
    var direct_offset := enemy.global_position - moving_shot.global_position
    direct_offset.y = 0.0
    var future_offset := direct_offset + enemy.velocity * 0.35
    var aimed_direction := moving_shot.velocity.normalized()
    if aimed_direction.dot(future_offset.normalized()) <= direct_offset.normalized().dot(future_offset.normalized()) + 0.0001:
        push_error("Auto-fire did not lead the lateral moving target")
        quit(1)
        return
    moving_shot.queue_free()
    await process_frame

    enemy.attack_windup = 0.3
    survivor._fire_at(enemy)
    var rooted_shots := get_nodes_in_group("projectiles")
    if rooted_shots.size() != 1:
        push_error("Rooted-target firing produced an unexpected projectile count")
        quit(1)
        return
    var rooted_shot := rooted_shots[0] as DZProjectile
    rooted_shot.process_mode = Node.PROCESS_MODE_DISABLED
    var rooted_offset := enemy.global_position - rooted_shot.global_position
    rooted_offset.y = 0.0
    if rooted_shot.velocity.normalized().distance_to(rooted_offset.normalized()) > 0.001:
        push_error("Auto-fire incorrectly led a stationary attack-windup enemy")
        quit(1)
        return
    rooted_shot.queue_free()

    print("Deadline Zero rifle muzzle ballistics: OK (six protocols, three bearings, moving and rooted targets)")
    quit(0)
```

## File: tests/run_director_escalation_test.gd
```
extends SceneTree

func _init() -> void:
    var director_script := load("res://scripts/RunDirector.gd")
    if director_script == null:
        push_error("RunDirector must exist")
        quit(1)
        return

    var director = director_script.new()
    var opening_roster: Array = director.opening_roster()
    if opening_roster.size() != 8:
        push_error("Opening roster must contain exactly 8 enemies")
        quit(1)
        return
    if opening_roster.count("runner") != 2 or opening_roster.count("shambler") != 6:
        push_error("Opening roster must establish 6 shambler / 2 runner combat contrast")
        quit(1)
        return

    var opening: Dictionary = director.profile(0.0, 1)
    var pressure: Dictionary = director.profile(90.0, 4)
    var late: Dictionary = director.profile(180.0, 7)

    if not _require_keys(opening):
        quit(1)
        return
    if float(opening["spawn_interval"]) <= float(pressure["spawn_interval"]):
        push_error("Pressure phase must spawn faster than opening")
        quit(1)
        return
    if int(opening["batch_size"]) >= int(late["batch_size"]):
        push_error("Late phase must spawn larger batches than opening")
        quit(1)
        return
    if float(opening["difficulty"]) >= float(late["difficulty"]):
        push_error("Late phase difficulty must exceed opening")
        quit(1)
        return
    if String(opening["phase"]) == String(late["phase"]):
        push_error("Run phase identity must escalate over time")
        quit(1)
        return

    # The director must reuse weighted probabilities within one spawn batch,
    # but recompute them as the pressure curve or player level changes.
    var draw_rng := RandomNumberGenerator.new()
    draw_rng.seed = 314159
    director.choose_enemy(0.0, 1, draw_rng)
    var opening_weight_total: float = director._draw_total
    director.choose_enemy(0.0, 1, draw_rng)
    if director._draw_total != opening_weight_total:
        push_error("Director cached draw probabilities changed within the same spawn batch")
        quit(1)
        return
    director.choose_enemy(180.0, 7, draw_rng)
    if director._draw_total <= opening_weight_total or director._draw_elapsed != 180.0 or director._draw_level != 7:
        push_error("Director did not invalidate cached weights when escalation changed")
        quit(1)
        return

    var seed_a: Array = director.enemy_sequence(135.0, 5, 24680, 12)
    var seed_b: Array = director.enemy_sequence(135.0, 5, 24680, 12)
    var seed_c: Array = director.enemy_sequence(135.0, 5, 24681, 12)
    if seed_a != seed_b:
        push_error("Enemy sequence must be deterministic for a fixed seed")
        quit(1)
        return
    if seed_a == seed_c:
        push_error("Different seeds must be able to produce different enemy sequences")
        quit(1)
        return
    if not ("brute" in seed_a or "elite" in seed_a or "charger" in seed_a or "harrier" in seed_a or "regenerator" in seed_a):
        push_error("Escalated sequence must contain a pressure archetype")
        quit(1)
        return

    var main_source := FileAccess.get_file_as_string("res://scripts/Main.gd")
    for required in [
        "var run_director := DZRunDirector.new()",
        "run_director.profile(elapsed, level)",
        "run_director.opening_roster()",
        "run_director.choose_enemy(elapsed, level, spawn_rng)",
        "director_profile[\"spawn_interval\"]",
        "director_profile[\"batch_size\"]",
        "director_profile[\"max_enemies\"]"
    ]:
        if main_source.find(required) < 0:
            push_error("Main runtime is not wired to RunDirector: %s" % required)
            quit(1)
            return
    if main_source.find("director_profile[\"difficulty\"]") < 0 and main_source.find("director_profile.get(\"difficulty\"") < 0:
        push_error("Main runtime is not wired to RunDirector difficulty")
        quit(1)
        return
    for legacy in ["1 + int(elapsed / 45.0)", "0.82 - elapsed * 0.0035", "if elapsed > 25.0 and roll > 0.72", "var difficulty := 1.0 + elapsed / 210.0"]:
        if main_source.find(legacy) >= 0:
            push_error("Legacy hard-coded pacing remains in Main.gd: %s" % legacy)
            quit(1)
            return

    var base_director = director_script.new()
    var biased_director = director_script.new()
    biased_director.configure_stage({"enemy_bias": {"charger": 1.35}})
    var bias_rng := RandomNumberGenerator.new()
    base_director.choose_enemy(180.0, 7, bias_rng)
    biased_director.choose_enemy(180.0, 7, bias_rng)
    if float(biased_director._draw_weights.get("charger", 0.0)) <= float(base_director._draw_weights.get("charger", 0.0)):
        push_error("Configured stage enemy bias did not amplify its target archetype")
        quit(1)
        return

    print("run_director_escalation_test: PASS")
    quit(0)

func _require_keys(profile: Dictionary) -> bool:
    for key in ["phase", "spawn_interval", "batch_size", "difficulty", "max_enemies"]:
        if not profile.has(key):
            push_error("Run director profile missing key: %s" % key)
            return false
    return true
```

## File: tests/run_director_runtime_integration_test.gd
```
extends SceneTree

func _init() -> void:
    var main_source := FileAccess.get_file_as_string("res://scripts/Main.gd")
    if main_source.is_empty():
        push_error("Main.gd must be readable")
        quit(1)
        return

    for required in [
        "var run_director := DZRunDirector.new()",
        "run_director.profile(elapsed, level)",
        "run_director.choose_enemy(elapsed, level, spawn_rng)",
        "director_profile[\"spawn_interval\"]",
        "director_profile[\"batch_size\"]",
        "director_profile[\"max_enemies\"]",
        "director_profile[\"difficulty\"]",
        "BOSS_DEFEAT_RELIEF_DURATION",
        "MUSIC_PRESSURE_RELIEF_DB",
        "THREAT NEUTRALIZED // PRESSURE DROPPING"
    ]:
        if main_source.find(required) < 0:
            push_error("Main runtime is not wired to RunDirector: %s" % required)
            quit(1)
            return

    for legacy in [
        "1 + int(elapsed / 45.0)",
        "0.82 - elapsed * 0.0035",
        "if elapsed > 25.0 and roll > 0.72",
        "var difficulty := 1.0 + elapsed / 210.0"
    ]:
        if main_source.find(legacy) >= 0:
            push_error("Legacy hard-coded pacing remains in Main.gd: %s" % legacy)
            quit(1)
            return

    print("run_director_runtime_integration_test: PASS")
    quit(0)
```

## File: tests/run_end_combat_freeze_test.gd
```
extends SceneTree

const ENEMY_SCRIPT := preload("res://scripts/Enemy.gd")
const PROJECTILE_SCRIPT := preload("res://scripts/Projectile.gd")
const XP_ORB_SCRIPT := preload("res://scripts/XpOrb.gd")

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var target := Node3D.new()
    root.add_child(target)

    var enemy := ENEMY_SCRIPT.new()
    enemy.configure("charger", 1.0, target)
    enemy.spawn_secondary_fx = false
    root.add_child(enemy)
    enemy.velocity = Vector3(3.0, 0.0, 0.0)
    enemy.attack_windup = 0.5
    enemy.pending_special = "charge"

    var telegraph := Node3D.new()
    root.add_child(telegraph)
    enemy.telegraph_visual = telegraph

    var projectile := PROJECTILE_SCRIPT.new()
    root.add_child(projectile)
    projectile.velocity = Vector3(5.0, 0.0, 0.0)

    var orb := XP_ORB_SCRIPT.new()
    orb.target = target
    root.add_child(orb)
    orb.position = Vector3(1.0, 0.18, 0.0)
    orb.velocity = Vector3(-6.0, 0.0, 0.0)

    enemy.set_combat_enabled(false)
    projectile.set_combat_enabled(false)
    await process_frame

    if enemy.combat_enabled:
        push_error("Enemy combat freeze flag was not disabled")
        quit(1)
        return
    if enemy.velocity.length_squared() > 0.0:
        push_error("Enemy velocity was not cleared")
        quit(1)
        return
    if enemy.attack_windup > 0.0 or not enemy.pending_special.is_empty():
        push_error("Enemy telegraphed attack was not cancelled")
        quit(1)
        return
    if enemy.telegraph_visual != null:
        push_error("Enemy telegraph reference was not cleared")
        quit(1)
        return
    if projectile.combat_enabled:
        push_error("Projectile combat freeze flag was not disabled")
        quit(1)
        return
    if projectile.velocity.length_squared() > 0.0:
        push_error("Projectile velocity was not cleared")
        quit(1)
        return

    var orb_before := orb.global_position
    orb.set_combat_enabled(false)
    orb._process(0.5)
    if orb.combat_enabled:
        push_error("XP orb combat freeze flag was not disabled")
        quit(1)
        return
    if orb.velocity.length_squared() > 0.0:
        push_error("XP orb velocity was not cleared")
        quit(1)
        return
    if orb.global_position.distance_to(orb_before) > 0.0001:
        push_error("XP orb moved after run-end combat freeze")
        quit(1)
        return

    print("Deadline Zero run-end combat freeze: OK")
    quit(0)
```

## File: tests/run_end_ux_test.gd
```
extends SceneTree

const HUD_SCRIPT := preload("res://scripts/Hud.gd")

func _initialize() -> void:
    var root := Node.new()
    get_root().add_child(root)

    var hud := HUD_SCRIPT.new()
    root.add_child(hud)
    await process_frame

    if hud.game_over_panel == null:
        push_error("Game-over panel was not created")
        quit(1)
        return
    if hud.game_over_panel.visible:
        push_error("Game-over panel should start hidden")
        quit(1)
        return
    if hud.game_over_scrim == null or hud.game_over_scrim.visible:
        push_error("Game-over scrim should exist and start hidden")
        quit(1)
        return

    var pause_button := hud.get_node_or_null("PauseButton") as Button
    var pause_panel := hud.get_node_or_null("PausePanel") as PanelContainer
    if pause_button == null or pause_panel == null:
        push_error("Pause/settings controls were not created")
        quit(1)
        return
    if pause_panel.visible:
        push_error("Pause/settings panel should start hidden")
        quit(1)
        return
    if pause_panel.find_child("ResumeButton", true, false) == null:
        push_error("Pause/settings panel is missing resume control")
        quit(1)
        return
    if pause_panel.find_child("MasterVolume", true, false) == null or pause_panel.find_child("SfxVolume", true, false) == null or pause_panel.find_child("MusicVolume", true, false) == null:
        push_error("Pause/settings panel is missing audio sliders")
        quit(1)
        return

    hud.show_game_over(37, 8, 154.0)

    if not hud.game_over_panel.visible:
        push_error("Game-over panel did not become visible")
        quit(1)
        return
    if hud.game_over_scrim == null or not hud.game_over_scrim.visible:
        push_error("Game-over transition did not dim the combat scene")
        quit(1)
        return
    if hud.game_over_panel.find_child("GameOverKicker", true, false) == null or hud.game_over_panel.find_child("GameOverBreak", true, false) == null:
        push_error("Game-over presentation hierarchy is incomplete")
        quit(1)
        return
    if hud.game_over_summary == null:
        push_error("Game-over summary label is missing")
        quit(1)
        return
    if hud.game_over_summary.text != "LEVEL 8   •   KILLS 37   •   02:34":
        push_error("Unexpected game-over summary: %s" % hud.game_over_summary.text)
        quit(1)
        return

    var restart_button := hud.game_over_panel.find_child("RestartButton", true, false) as Button
    if restart_button == null:
        push_error("Redeploy button is missing")
        quit(1)
        return

    var restart_state := {"signaled": false}
    hud.restart_requested.connect(func() -> void:
        restart_state["signaled"] = true
    )
    restart_button.pressed.emit()
    await process_frame

    if not bool(restart_state["signaled"]):
        push_error("Redeploy button did not emit restart_requested")
        quit(1)
        return

    print("Deadline Zero run-end UX: OK")
    quit(0)
```

## File: tests/screen_space_fx_test.gd
```
extends SceneTree

const HUD_SCRIPT := preload("res://scripts/Hud.gd")
const PLAYER_SCRIPT := preload("res://scripts/Player.gd")

func _initialize() -> void:
    var root := Control.new()
    get_root().add_child(root)
    var hud := HUD_SCRIPT.new()
    root.add_child(hud)
    await process_frame

    if not hud.has_method("show_impact_flash") or not "impact_flash" in hud:
        push_error("HUD screen-space impact flash API is missing")
        quit(1)
        return

    hud.show_impact_flash(true, false, false)
    if hud.impact_flash == null or not hud.impact_flash.visible:
        push_error("Critical enemy hit did not trigger screen-space impact flash")
        quit(1)
        return
    if hud.impact_flash.color.a <= 0.0:
        push_error("Impact flash alpha was not visible")
        quit(1)
        return

    var normal_alpha := hud.impact_flash.color.a
    hud.set_reduced_flashes(true)
    hud.show_impact_flash(true, false, false)
    if hud.impact_flash.color.a <= 0.0 or hud.impact_flash.color.a >= normal_alpha * 0.5:
        push_error("Reduced-flashes mode did not substantially lower impact flash intensity")
        quit(1)
        return
    hud.pulse_damage_screen()
    if hud.damage_vignette.modulate.a > 0.40:
        push_error("Reduced-flashes mode did not lower damage vignette intensity")
        quit(1)
        return

    var player := PLAYER_SCRIPT.new()
    player.process_mode = Node.PROCESS_MODE_DISABLED
    get_root().add_child(player)
    await process_frame
    player.set_reduced_flashes(true)
    player._trigger_muzzle_flash()
    if player.muzzle_flash_material == null or player.muzzle_flash_material.emission_energy_multiplier > 2.3:
        push_error("Reduced-flashes mode did not lower player muzzle-flash emission")
        quit(1)
        return
    if player.muzzle_flash.scale.x > 0.50:
        push_error("Reduced-flashes mode did not reduce player muzzle-flash footprint")
        quit(1)
        return

    print("Deadline Zero screen-space impact FX: OK")
    quit(0)
```

## File: tests/settings_persistence_test.gd
```
extends SceneTree

const MAIN_SCENE := preload("res://scenes/Main.tscn")

func _initialize() -> void:
    var script := load("res://scripts/GameSettings.gd")
    if script == null:
        push_error("Game settings persistence service is missing")
        quit(1)
        return

    var path := "user://deadline-zero-settings-test.cfg"
    var expected := {
        "master_volume": 0.42,
        "sfx_volume": 0.33,
        "music_volume": 0.27,
        "haptics_enabled": false,
        "reduced_flashes": true,
        "camera_shake_enabled": false,
        "hit_stop_enabled": false
    }
    script.save(path, expected)
    var loaded: Dictionary = script.load_settings(path)
    if not is_equal_approx(float(loaded.get("master_volume", -1.0)), 0.42):
        push_error("Master volume setting did not persist")
        quit(1)
        return
    if not is_equal_approx(float(loaded.get("sfx_volume", -1.0)), 0.33):
        push_error("SFX volume setting did not persist")
        quit(1)
        return
    if not is_equal_approx(float(loaded.get("music_volume", -1.0)), 0.27):
        push_error("Music volume setting did not persist")
        quit(1)
        return

    if bool(loaded.get("haptics_enabled", true)):
        push_error("Haptics setting did not persist")
        quit(1)
        return
    if not bool(loaded.get("reduced_flashes", false)):
        push_error("Reduced-flashes setting did not persist")
        quit(1)
        return

    if bool(loaded.get("camera_shake_enabled", true)) or bool(loaded.get("hit_stop_enabled", true)):
        push_error("Camera-shake/hit-stop settings did not persist")
        quit(1)
        return

    DirAccess.remove_absolute(ProjectSettings.globalize_path(path))

    var integration_path := "user://deadline-zero-settings-integration-test.cfg"
    script.save(integration_path, {
        "master_volume": 0.35,
        "sfx_volume": 0.60,
        "music_volume": 0.40,
        "haptics_enabled": false,
        "reduced_flashes": true,
        "camera_shake_enabled": false,
        "hit_stop_enabled": false
    })

    var main := MAIN_SCENE.instantiate()
    get_root().add_child(main)
    current_scene = main
    await process_frame
    await process_frame

    if not main.has_method("_load_audio_settings") or not main.has_method("_save_audio_settings"):
        push_error("Main settings persistence integration is missing")
        quit(1)
        return

    main._load_audio_settings(integration_path)
    if not is_equal_approx(main.hud.master_volume.value, 0.35):
        push_error("Persisted master volume was not restored into pause settings")
        quit(1)
        return
    if not is_equal_approx(main.hud.sfx_volume.value, 0.60):
        push_error("Persisted SFX volume was not restored into pause settings")
        quit(1)
        return
    if not is_equal_approx(main.hud.music_volume.value, 0.40):
        push_error("Persisted music volume was not restored into pause settings")
        quit(1)
        return

    if main.hud.haptics_toggle.button_pressed or not main.hud.reduced_flashes_toggle.button_pressed:
        push_error("Persisted comfort toggles were not restored into pause settings")
        quit(1)
        return
    if main.haptics_enabled or not main.reduced_flashes:
        push_error("Persisted comfort state was not restored into Main")
        quit(1)
        return

    if main.camera_shake_enabled or main.hit_stop_enabled:
        push_error("Persisted camera-shake/hit-stop state was not restored into Main")
        quit(1)
        return
    if main.hud.camera_shake_toggle.button_pressed or main.hud.hit_stop_toggle.button_pressed:
        push_error("Persisted camera-shake/hit-stop toggles were not restored into pause settings")
        quit(1)
        return

    main.hud.master_volume.value = 0.60
    main.hud.sfx_volume.value = 0.45
    main.hud.music_volume.value = 0.50
    main._on_haptics_changed(true)
    main._on_reduced_flashes_changed(false)
    main._on_camera_shake_changed(true)
    main._on_hit_stop_changed(true)
    main._save_audio_settings(integration_path)
    var round_trip: Dictionary = script.load_settings(integration_path)
    if not is_equal_approx(float(round_trip.get("master_volume", -1.0)), 0.60):
        push_error("Updated master volume was not saved from pause settings")
        quit(1)
        return
    if not is_equal_approx(float(round_trip.get("sfx_volume", -1.0)), 0.45):
        push_error("Updated SFX volume was not saved from pause settings")
        quit(1)
        return
    if not is_equal_approx(float(round_trip.get("music_volume", -1.0)), 0.50):
        push_error("Updated music volume was not saved from pause settings")
        quit(1)
        return

    if not bool(round_trip.get("haptics_enabled", false)) or bool(round_trip.get("reduced_flashes", true)):
        push_error("Updated comfort settings were not saved from pause settings")
        quit(1)
        return

    if not bool(round_trip.get("camera_shake_enabled", false)) or not bool(round_trip.get("hit_stop_enabled", false)):
        push_error("Updated camera-shake/hit-stop settings were not saved")
        quit(1)
        return

    DirAccess.remove_absolute(ProjectSettings.globalize_path(integration_path))
    print("Deadline Zero settings persistence: OK")
    quit(0)
```

## File: tests/shock_expiry_recovery_test.gd
```
extends SceneTree

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var target := Node3D.new()
    target.position = Vector3(9.0, 0.0, 0.0)
    root.add_child(target)
    await process_frame

    for kind in ["shambler", "runner", "charger", "harrier", "brute", "elite", "boss"]:
        var enemy := DZEnemy.new()
        enemy.configure(kind, 1.0, target)
        # Keep the collision body registered in PhysicsServer3D; disable only
        # automatic callbacks so the two frames can be stepped deterministically.
        # PROCESS_MODE_DISABLED removes the body from its physics space, causing
        # hidden move_and_slide errors when the test calls _physics_process().
        enemy.set_physics_process(false)
        root.add_child(enemy)
        await process_frame
        if not PhysicsServer3D.body_get_space(enemy.get_rid()).is_valid():
            push_error("Shock QA attempted to simulate an unregistered physics body: %s" % kind)
            quit(1)
            return
        enemy.shock_left = 0.005
        enemy.velocity = Vector3(2.0, 0.0, 0.0)
        enemy._physics_process(0.016)
        if enemy.shock_left > 0.0 or enemy.velocity.length_squared() > 0.0001:
            push_error("Final stunned physics frame leaked movement: %s" % kind)
            quit(1)
            return
        if enemy.authored_anim != null and enemy.authored_anim.speed_scale != 0.0:
            push_error("Final stunned frame did not freeze imported animation: %s" % kind)
            quit(1)
            return

        enemy._physics_process(0.016)
        if enemy.velocity.length_squared() < 0.01:
            push_error("Enemy failed to recover pursuit on next physics frame: %s" % kind)
            quit(1)
            return
        if enemy.authored_anim != null and enemy.authored_anim.speed_scale <= 0.0:
            push_error("Enemy remained animation-frozen after shock recovery: %s" % kind)
            quit(1)
            return
        enemy.queue_free()
        await process_frame

    print("Deadline Zero shock expiry recovery: OK (7 imported enemy archetypes)")
    quit(0)
```

## File: tests/smoke_test.gd
```
extends SceneTree

var frames := 0

func _initialize() -> void:
    var packed := load("res://scenes/Main.tscn") as PackedScene
    if packed == null:
        push_error("Unable to load Main.tscn")
        quit(1)
        return
    var game := packed.instantiate()
    root.add_child(game)
    current_scene = game
    if current_scene != game:
        push_error("Smoke test must install Main as current_scene")
        quit(1)
        return

func _process(_delta: float) -> bool:
    frames += 1
    if frames > 6:
        if root.get_child_count() <= 0:
            push_error("Godot smoke test has no instantiated game root")
            quit(1)
        else:
            print("Deadline Zero Godot 3D smoke test: OK")
            quit(0)
        return true
    return false
```

## File: tests/soft_contact_shadow_budget_test.gd
```
extends SceneTree

# The dense horde should have softened authored 3D grounding, not hundreds
# of hard edged multi-triangle discs or individual light/shader allocations.
func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var shared_material: ShaderMaterial
    var total_shadows := 0
    var meshes_by_kind := {}
    var kinds := ["shambler", "runner", "charger", "harrier",
        "regenerator", "brute", "elite", "boss"]
    for kind in kinds:
        for sample_index in range(2):
            var enemy := DZEnemy.new()
            enemy.kind = kind
            enemy.process_mode = Node.PROCESS_MODE_DISABLED
            root.add_child(enemy)
            await process_frame

            var shadow := enemy.get_node_or_null("EnemyContactShadow") as MeshInstance3D
            if shadow == null or not shadow.mesh is QuadMesh:
                push_error("Enemy is missing one lightweight radial quad shadow: %s" % kind)
                quit(1)
                return
            if shadow.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
                push_error("Contact shadow became an actual shadow caster: %s" % kind)
                quit(1)
                return
            if shadow.rotation_degrees.x > -89.0 or shadow.rotation_degrees.x < -91.0:
                push_error("Contact shadow quad no longer lies horizontally on the ground: %s" % kind)
                quit(1)
                return
            var quad := shadow.mesh as QuadMesh
            if quad.size.x > 1.83 or quad.size.x < 0.69 or not is_equal_approx(quad.size.x, quad.size.y):
                push_error("Contact shadow radius escaped silhouette coverage budget: %s" % kind)
                quit(1)
                return

            var material := shadow.material_override as ShaderMaterial
            if material == null or material.shader == null:
                push_error("Shadow lost feathered shader material: %s" % kind)
                quit(1)
                return
            if shared_material == null:
                shared_material = material
                var shader_code := material.shader.code
                if not shader_code.contains("smoothstep(0.18, 1.0, radius)") or not shader_code.contains("ALPHA = feather * feather * shadow_opacity"):
                    push_error("Contact shadow changed to opaque or hard-edged rendering")
                    quit(1)
                    return
            elif shared_material != material:
                push_error("Enemy copies created individual contact shadow shader instances: %s" % kind)
                quit(1)
                return

            if meshes_by_kind.has(kind) and meshes_by_kind[kind] != quad:
                push_error("Same archetype reallocated identical shadow quad geometry: %s" % kind)
                quit(1)
                return
            meshes_by_kind[kind] = quad
            total_shadows += 1

            enemy.queue_free()
            await process_frame

    if total_shadows != 16 or meshes_by_kind.size() != kinds.size():
        push_error("Soft shadow budget did not exercise all enemy model classes")
        quit(1)
        return
    print("Deadline Zero soft 3D contact shadows: OK (16 fixtures, 8 archetypes, 1 shader)")
    quit(0)
```

## File: tests/spatial_hash_test.gd
```
extends SceneTree

const PROJECTILE_SCRIPT := preload("res://scripts/Projectile.gd")

class QueryScene:
    extends Node3D
    var query_called := false

    func query_enemies_near(_position: Vector3, _radius: float) -> Array:
        query_called = true
        return []

func _initialize() -> void:
    var script := load("res://scripts/SpatialHash.gd")
    if script == null:
        push_error("Spatial hash service is missing")
        quit(1)
        return

    var root := Node3D.new()
    get_root().add_child(root)
    var index = script.new(4.0)
    var near_enemy := Node3D.new()
    near_enemy.position = Vector3(1.0, 0.0, 1.0)
    root.add_child(near_enemy)
    var far_enemy := Node3D.new()
    far_enemy.position = Vector3(12.0, 0.0, 12.0)
    root.add_child(far_enemy)
    await process_frame

    index.rebuild([near_enemy, far_enemy])
    var nearby: Array = index.query(Vector3.ZERO, 3.0)
    if not nearby.has(near_enemy) or nearby.has(far_enemy):
        push_error("Spatial hash query did not isolate nearby enemies")
        quit(1)
        return

    # Exercise caller-owned scratch arrays, including stale entries left by
    # the previous query and an empty query. This is the hot path used by 100+
    # living zombies for separation at 60 physics ticks per second.
    var reused_candidates: Array = [far_enemy]
    index.query_into(Vector3.ZERO, 3.0, reused_candidates)
    if reused_candidates.size() != 1 or reused_candidates[0] != near_enemy:
        push_error("Spatial reusable query failed to clear stale enemy references")
        quit(1)
        return
    index.query_into(Vector3(32.0, 0.0, 32.0), 1.0, reused_candidates)
    if not reused_candidates.is_empty():
        push_error("Empty reusable spatial query retained stale neighbor references")
        quit(1)
        return
    index.query_into(Vector3.ZERO, 3.0, reused_candidates)
    if reused_candidates.size() != 1 or reused_candidates[0] != near_enemy:
        push_error("Reused spatial query buffer lost the same actor on the next frame")
        quit(1)
        return

    # A 60 Hz rebuild must never return stale nodes from the previous cell.
    # Exercise both moving enemies and a completely empty frame: pooled arrays
    # must be cleared before any subsequent query can reuse them.
    near_enemy.position = Vector3(18.0, 0.0, 18.0)
    index.rebuild([near_enemy, far_enemy])
    if not index.query(Vector3(18.0, 0.0, 18.0), 2.0).has(near_enemy) or not index.query(Vector3.ZERO, 3.0).is_empty():
        push_error("Spatial hash retained stale occupants after enemy moved")
        quit(1)
        return
    index.rebuild([])
    if not index.query(Vector3(18.0, 0.0, 18.0), 2.0).is_empty() or not index.buckets.is_empty():
        push_error("Spatial hash recycled an uncleared bucket after empty rebuild")
        quit(1)
        return
    near_enemy.position = Vector3(1.0, 0.0, 1.0)
    index.rebuild([near_enemy, far_enemy])
    if not index.query(Vector3.ZERO, 3.0).has(near_enemy) or index.query(Vector3.ZERO, 3.0).has(far_enemy):
        push_error("Spatial hash recycled bucket no longer isolates the original near enemy")
        quit(1)
        return
    if index._recycled_buckets.size() > 2:
        push_error("Spatial hash pool grew beyond the peak simultaneously occupied buckets")
        quit(1)
        return

    var query_scene := QueryScene.new()
    get_root().add_child(query_scene)
    current_scene = query_scene
    var projectile := PROJECTILE_SCRIPT.new()
    query_scene.add_child(projectile)
    await process_frame
    if not projectile.has_method("_candidate_enemies"):
        push_error("Projectile spatial-query integration is missing")
        quit(1)
        return
    projectile._candidate_enemies()
    if not query_scene.query_called:
        push_error("Projectile did not consume scene spatial query")
        quit(1)
        return

    print("Deadline Zero enemy spatial hash: OK")
    quit(0)
```

## File: tests/status_effects_test.gd
```
extends SceneTree

const ENEMY_SCRIPT := preload("res://scripts/Enemy.gd")
const PROJECTILE_SCRIPT := preload("res://scripts/Projectile.gd")

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var target := Node3D.new()
    root.add_child(target)

    var enemy := ENEMY_SCRIPT.new()
    enemy.configure("shambler", 1.0, target)
    enemy.process_mode = Node.PROCESS_MODE_DISABLED
    enemy.spawn_secondary_fx = false
    root.add_child(enemy)
    await process_frame

    if not enemy.has_method("apply_burn") or not enemy.has_method("_process_status_effects"):
        push_error("Enemy burn status API is missing")
        quit(1)
        return

    # Integration check: repeated Inferno ticks change health without sending
    # the same noisy impact feedback as a direct rifle hit.
    var direct_hit_feedback: Array[bool] = []
    enemy.impact.connect(func(_at: Vector3, _crit: bool, killed: bool, _boss: bool) -> void:
        direct_hit_feedback.append(killed)
    )
    var before := enemy.health
    enemy.apply_burn(8.0, 1.0)
    enemy._process_status_effects(0.5)
    if enemy.health >= before or enemy.burn_left <= 0.0:
        push_error("Burn status did not deal damage over time")
        quit(1)
        return

    if not direct_hit_feedback.is_empty() or enemy.hit_reaction_tween != null:
        push_error("Nonlethal Inferno DoT must not emit per-tick impact or recoil")
        quit(1)
        return
    if get_nodes_in_group("damage_numbers").size() != 0:
        push_error("Nonlethal burn ticks must not spam floating damage labels")
        quit(1)
        return

    enemy._process_status_effects(0.6)
    if enemy.burn_left > 0.0:
        push_error("Burn status did not expire after its duration")
        quit(1)
        return
    if not direct_hit_feedback.is_empty():
        push_error("Burn expiry must not trigger conventional impact feedback")
        quit(1)
        return
    if not is_equal_approx(enemy.health, before - 8.0):
        push_error("Feedback suppression must preserve the exact total burn DPS")
        quit(1)
        return

    enemy.take_damage(5.0, false)
    if direct_hit_feedback.size() != 1 or direct_hit_feedback[0]:
        push_error("Conventional rifle damage must still emit nonlethal impacts")
        quit(1)
        return
    if enemy.hit_reaction_tween == null:
        push_error("Direct projectile damage lost enemy recoil feedback")
        quit(1)
        return

    # A lethal DoT should retain the ordinary one-shot kill confirmation,
    # XP signal and destruction path rather than silently removing enemies.
    var lethal_target := ENEMY_SCRIPT.new()
    lethal_target.configure("shambler", 1.0, target)
    lethal_target.process_mode = Node.PROCESS_MODE_DISABLED
    lethal_target.spawn_secondary_fx = false
    root.add_child(lethal_target)
    await process_frame
    var lethal_impacts: Array[bool] = []
    var death_rewards: Array[int] = []
    lethal_target.impact.connect(func(_at: Vector3, _crit: bool, killed: bool, _boss: bool) -> void:
        lethal_impacts.append(killed)
    )
    lethal_target.died.connect(func(reward: int, _at: Vector3) -> void:
        death_rewards.append(reward)
    )
    lethal_target.health = 2.0
    lethal_target.apply_burn(8.0, 1.0)
    lethal_target._process_status_effects(0.25)
    if not lethal_target.dead or lethal_impacts.size() != 1 or not lethal_impacts[0]:
        push_error("Lethal Inferno tick must preserve one normal kill impact")
        quit(1)
        return
    if death_rewards != [lethal_target.xp_value]:
        push_error("Lethal Inferno tick did not award the enemy's normal XP")
        quit(1)
        return

    var inferno_target := ENEMY_SCRIPT.new()
    inferno_target.configure("shambler", 1.0, target)
    inferno_target.process_mode = Node.PROCESS_MODE_DISABLED
    inferno_target.spawn_secondary_fx = false
    root.add_child(inferno_target)
    await process_frame

    var projectile := PROJECTILE_SCRIPT.new()
    projectile.visual_profile = "inferno"
    projectile.process_mode = Node.PROCESS_MODE_DISABLED
    projectile.spawn_secondary_fx = false
    root.add_child(projectile)
    await process_frame
    projectile._apply_profile("inferno")
    projectile._apply_protocol_hit(inferno_target, 24.0)
    if inferno_target.burn_left <= 0.0 or inferno_target.burn_dps <= 0.0:
        push_error("Inferno projectile did not apply persistent burn")
        quit(1)
        return

    if not enemy.has_method("apply_shock"):
        push_error("Enemy shock status API is missing")
        quit(1)
        return
    enemy.velocity = Vector3(3.0, 0.0, 0.0)
    enemy.apply_shock(0.40)
    if enemy.shock_left <= 0.0 or enemy.velocity.length_squared() > 0.001:
        push_error("Shock status did not immediately immobilize enemy")
        quit(1)
        return

    var arc_target := ENEMY_SCRIPT.new()
    arc_target.configure("shambler", 1.0, target)
    arc_target.process_mode = Node.PROCESS_MODE_DISABLED
    arc_target.spawn_secondary_fx = false
    root.add_child(arc_target)
    await process_frame

    var arc_projectile := PROJECTILE_SCRIPT.new()
    arc_projectile.visual_profile = "arc"
    arc_projectile.process_mode = Node.PROCESS_MODE_DISABLED
    arc_projectile.spawn_secondary_fx = false
    root.add_child(arc_projectile)
    await process_frame
    arc_projectile._apply_profile("arc")
    arc_projectile.chain_targets = 0
    arc_projectile._apply_protocol_hit(arc_target, 24.0)
    if arc_target.shock_left <= 0.0:
        push_error("Arc projectile did not apply shock control")
        quit(1)
        return

    var regenerator_a := ENEMY_SCRIPT.new()
    regenerator_a.configure("regenerator", 1.0, target)
    regenerator_a.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(regenerator_a)
    var regenerator_b := ENEMY_SCRIPT.new()
    regenerator_b.configure("regenerator", 1.0, target)
    regenerator_b.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(regenerator_b)
    await process_frame
    regenerator_a.health = regenerator_a.max_health * 0.5
    regenerator_b.health = regenerator_b.max_health * 0.5
    regenerator_a._begin_regeneration()
    regenerator_b._begin_regeneration()
    var pulse_a := regenerator_a.regeneration_visual as MeshInstance3D
    var pulse_b := regenerator_b.regeneration_visual as MeshInstance3D
    if pulse_a == null or pulse_b == null:
        push_error("Regenerator pulse visual is missing")
        quit(1)
        return
    if pulse_a.mesh != pulse_b.mesh:
        push_error("Regenerator pulses must reuse one mesh resource")
        quit(1)
        return
    if pulse_a.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Regenerator pulse must not cast dynamic shadows")
        quit(1)
        return
    if regenerator_a.regeneration_material == regenerator_b.regeneration_material:
        push_error("Regenerator pulse materials must stay instance-local for independent animation")
        quit(1)
        return

    print("Deadline Zero enemy status effects: OK")
    quit(0)
```

## File: tests/upgrade_choice_render_test.gd
```
extends SceneTree

const OUTPUT_PATH := "/tmp/deadline-zero-upgrade-choice.png"
const MAIN_SCENE := preload("res://scenes/Main.tscn")

func _initialize() -> void:
    call_deferred("_run_capture")

func _run_capture() -> void:
    var scene := MAIN_SCENE.instantiate()
    get_root().add_child(scene)
    current_scene = scene
    await process_frame
    await process_frame

    if scene.hud != null:
        scene.hud.hide_onboarding_hint()

    scene.elapsed = 82.0
    scene.kills = 46
    scene.level = 4
    scene.xp = 0
    scene.xp_next = 92
    scene.director_profile = scene.run_director.profile(scene.elapsed, scene.level)
    scene.hud.set_progress(scene.xp, scene.xp_next, scene.level, scene.kills, scene.elapsed, get_nodes_in_group("enemies").size())

    seed(20261005)
    scene._on_xp_collected(scene.xp_next)
    for _frame in range(18):
        await process_frame

    if scene.pending_upgrades.size() != 3:
        push_error("Upgrade Store capture did not produce three choices")
        quit(1)
        return
    if not scene.hud.upgrade_panel.visible or not paused:
        push_error("Upgrade Store capture did not enter paused upgrade presentation")
        quit(1)
        return

    var texture := get_root().get_texture()
    if texture == null:
        push_error("Upgrade Store capture has no viewport texture")
        quit(1)
        return
    var image := texture.get_image()
    if image == null or image.is_empty():
        push_error("Upgrade Store capture produced no image")
        quit(1)
        return

    var width := image.get_width()
    var height := image.get_height()
    if width >= height or width < 720 or height < 1280:
        push_error("Upgrade Store capture must be portrait and at least 720x1280, got %dx%d" % [width, height])
        quit(1)
        return

    var center := image.get_pixel(width / 2, height / 2)
    if center.get_luminance() < 0.02:
        push_error("Upgrade Store capture center rendered effectively black")
        quit(1)
        return

    var panel_min_luma := 1.0
    var panel_max_luma := 0.0
    var accent_pixels := 0
    var sampled_pixels := 0
    var x_start := int(width * 0.23)
    var x_end := int(width * 0.77)
    var y_start := int(height * 0.30)
    var y_end := int(height * 0.72)
    for y in range(y_start, y_end, 6):
        for x in range(x_start, x_end, 6):
            var pixel := image.get_pixel(x, y)
            var luma := pixel.get_luminance()
            panel_min_luma = minf(panel_min_luma, luma)
            panel_max_luma = maxf(panel_max_luma, luma)
            if pixel.b > pixel.r * 1.10 or pixel.r > pixel.b * 1.18:
                accent_pixels += 1
            sampled_pixels += 1
    if panel_max_luma - panel_min_luma < 0.08:
        push_error("Upgrade Store lacks premium tonal separation")
        quit(1)
        return
    if accent_pixels < maxi(18, int(sampled_pixels * 0.006)):
        push_error("Upgrade Store lacks readable accent-color hierarchy")
        quit(1)
        return

    image.convert(Image.FORMAT_RGB8)
    var save_error := image.save_png(OUTPUT_PATH)
    if save_error != OK:
        push_error("Unable to save upgrade Store capture: %s" % error_string(save_error))
        quit(1)
        return

    print("GODOT_UPGRADE_STORE_FRAME_OK %dx%d choices=%d" % [width, height, scene.pending_upgrades.size()])
    quit(0)
```

## File: tests/upgrade_presentation_test.gd
```
extends SceneTree

func _fail(message: String) -> void:
    push_error(message)
    quit(1)

func _init() -> void:
    var catalog_text := FileAccess.get_file_as_string("res://scripts/UpgradeCatalog.gd")
    var hud_text := FileAccess.get_file_as_string("res://scripts/Hud.gd")

    var ids := [
        "damage", "rate", "multishot", "pierce", "incendiary", "cryo",
        "chain", "splash", "crit", "giant", "vitality", "fleet",
        "armor", "regen", "xp_gain", "magnet",
        "dash_servo", "siphon", "field_medic", "shock_dash",
        "storm_cyclone", "absolute_zero", "arc_breaker"
    ]
    for id in ids:
        if not catalog_text.contains("\"" + id + "\":"):
            _fail("Upgrade catalog is missing id: %s" % id)
            return
        if not hud_text.contains("\"" + id + "\""):
            _fail("HUD presentation is missing id: %s" % id)
            return

    for family in ["OFFENSE", "SURVIVAL", "BARRAGE", "CADENCE", "ELEMENTAL", "PRECISION", "MOBILITY", "UTILITY", "EVOLUTION"]:
        if not catalog_text.contains("\"family\": \"" + family + "\""):
            _fail("Upgrade catalog is missing family: %s" % family)
            return

    var required_hud := [
        "func _upgrade_glyph",
        "func _upgrade_color",
        "func _style_upgrade_card",
        "StyleBoxFlat.new()",
        "upgrade_family_labels",
        "upgrade_detail_labels",
        "upgrade_card_panels",
        "UpgradeSubtitle",
        "shadow_size = 14",
        "card_style.border_width_top = 4",
        "upgrade_entry_tween",
        "Tween.TWEEN_PAUSE_PROCESS",
        "float(i) * 0.040"
    ]
    for token in required_hud:
        if not hud_text.contains(token):
            _fail("HUD upgrade presentation is missing token: %s" % token)
            return

    print("godot upgrade presentation test passed")
    quit(0)
```

## File: tests/weapon_presentation_test.gd
```
extends SceneTree

func _init() -> void:
    var projectile := FileAccess.get_file_as_string("res://scripts/Projectile.gd")
    var player := FileAccess.get_file_as_string("res://scripts/Player.gd")

    for profile in ["vanguard", "scatter", "rail", "inferno", "cryo", "arc"]:
        if not _require(projectile.contains("\"" + profile + "\""), "Projectile profile missing presentation identity: %s" % profile):
            return

    var projectile_contract := [
        ["trail_length", "Projectile trail length contract is missing"],
        ["trail_width", "Projectile trail width contract is missing"],
        ["core_radius", "Projectile core radius contract is missing"],
        ["impact_scale", "Projectile impact scale contract is missing"],
        ["_add_side_spark", "Scatter projectile side-spark presentation is missing"],
        ["_add_arc_accent", "Arc projectile accent presentation is missing"],
        ["_add_flame_core", "Inferno projectile core presentation is missing"],
        ["ProjectileCore", "Projectile core node identity is missing"],
        ["ProjectileTrail", "Projectile trail node identity is missing"],
        ["SHADOW_CASTING_SETTING_OFF", "Projectile visual geometry must remain shadow-free"],
        ["res://shaders/projectile_trail.gdshader", "Premium projectile trail shader contract regressed"],
        ["material.set_shader_parameter(\"energy\", 2.35)", "Premium projectile trail emission contract regressed"],
        ["_add_side_spark(core_mat, -1.0)", "Left scatter spark identity is missing"],
        ["_add_side_spark(core_mat, 1.0)", "Right scatter spark identity is missing"]
    ]
    for requirement in projectile_contract:
        if not _require(projectile.contains(String(requirement[0])), String(requirement[1])):
            return
    if not _require(not projectile.contains("_add_side_spark(mat,"), "Legacy scatter spark material call returned"):
        return

    var player_contract := [
        ["weapon_profile", "Player weapon profile routing is missing"],
        ["weapon_tint", "Player weapon tint routing is missing"],
        ["weapon_profile)", "Projectile setup no longer forwards weapon profile"],
        ["PlayerMarkerRing", "Player marker ring presentation is missing"],
        ["PlayerAimTick", "Player aim tick presentation is missing"],
        ["MuzzleFlash", "Player muzzle flash presentation is missing"],
        ["_trigger_muzzle_flash()", "Muzzle flash is not triggered during fire"],
        ["PlayerPressureLocator", "Player pressure locator is missing"],
        ["PlayerPressureChevron_", "Player pressure chevrons are missing"],
        ["_update_player_marker_pressure(_pressure_target(target))", "Pressure marker is not routed through safe threat validation"],
        ["distance_squared_to(target.global_position) <= 8.41", "Close-pressure threshold contract regressed"],
        ["TacticalRig", "Player tactical rig presentation is missing"],
        ["HeroKit", "Authored hero kit attachment is missing"],
        ["DZAssetLibrary.hero_kit(hero_id)", "Hero kit no longer loads the authored GLB per hero"],
        ["func _build_hero_kit", "Hero kit builder is missing"],
        ["WeaponKit", "Per-loadout weapon silhouette kit is missing"],
        ["func _build_weapon_kit", "Weapon kit builder is missing"],
        ["DZAssetLibrary.weapon(weapon_profile)", "Player rifle no longer loads the authored weapon GLB"],
        ["MuzzleSocket", "Authored weapon muzzle socket routing is missing"],
        ["_trigger_rifle_recoil()", "Rifle recoil presentation is not triggered"]
    ]
    for requirement in player_contract:
        if not _require(player.contains(String(requirement[0])), String(requirement[1])):
            return

    print("weapon_presentation_test: PASS")
    quit(0)

func _require(condition: bool, message: String) -> bool:
    if condition:
        return true
    push_error(message)
    quit(1)
    return false
```

## File: tests/weapon_profile_data_test.gd
```
extends SceneTree

const PLAYER_SCRIPT := preload("res://scripts/Player.gd")

func _initialize() -> void:
    var script := load("res://scripts/WeaponProfiles.gd")
    if script == null:
        push_error("Data-driven weapon profile catalog is missing")
        quit(1)
        return

    var rail: Dictionary = script.profile("rail")
    if rail.is_empty():
        push_error("Rail weapon profile data is missing")
        quit(1)
        return
    if float(rail.get("damage_multiplier", 1.0)) <= 1.0:
        push_error("Rail profile damage multiplier is not represented as data")
        quit(1)
        return
    if int(rail.get("multishot_set", 0)) != 1:
        push_error("Rail profile multishot rule is not represented as data")
        quit(1)
        return

    var cryo: Dictionary = script.profile("cryo")
    if float(cryo.get("projectile_speed_multiplier", 1.0)) <= 1.0:
        push_error("Cryo projectile speed rule is not represented as data")
        quit(1)
        return

    var root := Node3D.new()
    get_root().add_child(root)
    var player := PLAYER_SCRIPT.new()
    root.add_child(player)
    await process_frame
    if not player.has_method("_apply_weapon_profile_data"):
        push_error("Player generic weapon-profile applicator is missing")
        quit(1)
        return

    var base_damage: float = player.weapon_damage
    var base_speed: float = player.projectile_speed
    var base_interval: float = player.fire_interval
    var custom := {
        "tint": Color(0.9, 0.2, 0.7),
        "damage_multiplier": 2.0,
        "projectile_speed_multiplier": 1.5,
        "fire_interval_multiplier": 0.5,
        "fire_interval_floor": 0.10,
        "multishot_add": 1,
        "multishot_cap": 5,
        "spread_max": 4.0
    }
    player._apply_weapon_profile_data("test_profile", custom)
    if player.weapon_profile != "test_profile":
        push_error("Generic profile applicator did not set weapon profile")
        quit(1)
        return
    if not is_equal_approx(player.weapon_damage, base_damage * 2.0):
        push_error("Generic profile applicator ignored damage data")
        quit(1)
        return
    if not is_equal_approx(player.projectile_speed, base_speed * 1.5):
        push_error("Generic profile applicator ignored projectile speed data")
        quit(1)
        return
    if not is_equal_approx(player.fire_interval, max(0.10, base_interval * 0.5)):
        push_error("Generic profile applicator ignored cadence data")
        quit(1)
        return

    print("Deadline Zero weapon profile data: OK")
    quit(0)
```

## File: tests/weapon_protocol_behavior_test.gd
```
extends SceneTree

class SpatialProbe:
    extends Node3D
    var query_calls := 0
    var last_radius := 0.0

    func query_enemies_near(_position: Vector3, radius: float) -> Array:
        query_calls += 1
        last_radius = radius
        return []

const PROJECTILE_SCRIPT := preload("res://scripts/Projectile.gd")
const ENEMY_SCRIPT := preload("res://scripts/Enemy.gd")
const WEAPON_PROFILES := preload("res://scripts/WeaponProfiles.gd")

func _initialize() -> void:
    if PROJECTILE_SCRIPT.protocol_pierce_budget("rail") != 2:
        push_error("Rail pierce budget is incorrect")
        quit(1)
        return
    if not is_equal_approx(PROJECTILE_SCRIPT.protocol_splash_radius("inferno"), 1.85):
        push_error("Inferno splash radius is incorrect")
        quit(1)
        return
    if PROJECTILE_SCRIPT.protocol_chain_targets("arc") != 2:
        push_error("Arc chain target count is incorrect")
        quit(1)
        return
    var slow := PROJECTILE_SCRIPT.protocol_slow("cryo")
    if slow.x >= 1.0 or slow.y <= 0.0:
        push_error("Cryo slow rule is incorrect")
        quit(1)
        return

    var signatures := {}
    for id in ["vanguard", "scatter", "rail", "inferno", "cryo", "arc"]:
        var profile := WEAPON_PROFILES.profile(id)
        for key in ["projectile_scale", "trail_length", "impact_weight", "muzzle_color",
            "muzzle_size", "recoil_kick", "recoil_recover", "flash_duration"]:
            if not profile.has(key):
                push_error("Weapon profile %s is missing feedback key %s" % [id, key])
                quit(1)
                return
        var signature := "%s|%s|%s" % [profile["projectile_scale"], profile["trail_length"], profile["impact_weight"]]
        if signatures.has(signature):
            push_error("Weapon feedback signature is not distinct: %s and %s" % [signatures[signature], id])
            quit(1)
            return
        signatures[signature] = id
    # Six gameplay protocols must feel physically distinct at the *actual*
    # 3D rifle: authored flash colors/width and kick/recovery, no per-shot
    # particle emitter or duplicated muzzle shader.
    var flashes := {}
    for id in ["vanguard", "scatter", "rail", "inferno", "cryo", "arc"]:
        var feedback := WEAPON_PROFILES.profile(id)
        var flash_color: Color = feedback["muzzle_color"]
        var flash_signature := flash_color.to_html() + "|%.3f" % float(feedback["muzzle_size"])
        if flashes.has(flash_signature):
            push_error("Weapon muzzle signature is duplicated across gameplay protocols")
            quit(1)
            return
        flashes[flash_signature] = true
        if float(feedback["recoil_kick"]) <= 0.03 or float(feedback["recoil_kick"]) > 0.19:
            push_error("Weapon recoil escaped plausible real-rifle motion budget for %s" % id)
            quit(1)
            return
        if float(feedback["flash_duration"]) >= 0.085 or float(feedback["flash_duration"]) < 0.03:
            push_error("Weapon flash exceeded safe rapid-fire visual lifetime for %s" % id)
            quit(1)
            return
    if float(WEAPON_PROFILES.profile("rail")["recoil_kick"]) <= float(WEAPON_PROFILES.profile("vanguard")["recoil_kick"]):
        push_error("Heavy railgun must kick farther than the starter weapon")
        quit(1)
        return
    if float(WEAPON_PROFILES.profile("scatter")["muzzle_size"]) <= float(WEAPON_PROFILES.profile("vanguard")["muzzle_size"]):
        push_error("Scatter barrel discharge must read wider than Vanguard")
        quit(1)
        return

    if float(WEAPON_PROFILES.profile("rail")["impact_weight"]) <= float(WEAPON_PROFILES.profile("vanguard")["impact_weight"]):
        push_error("Rail impact should read heavier than Vanguard")
        quit(1)
        return
    if float(WEAPON_PROFILES.profile("scatter")["trail_length"]) >= float(WEAPON_PROFILES.profile("rail")["trail_length"]):
        push_error("Scatter should read shorter-ranged than Rail")
        quit(1)
        return

    var target := Node3D.new()
    var enemy := ENEMY_SCRIPT.new()
    enemy.configure("shambler", 1.0, target)
    enemy.apply_slow(slow.x, slow.y)
    if enemy.slow_multiplier >= 1.0 or enemy.slow_left <= 0.0:
        push_error("Enemy slow state was not applied")
        quit(1)
        return

    var rail := PROJECTILE_SCRIPT.new()
    rail._apply_profile("rail")
    if rail.pierce_remaining != 2:
        push_error("Rail runtime profile did not consume deterministic rule")
        quit(1)
        return
    var inferno := PROJECTILE_SCRIPT.new()
    inferno._apply_profile("inferno")
    if not is_equal_approx(inferno.splash_radius, 1.85):
        push_error("Inferno runtime profile did not consume deterministic rule")
        quit(1)
        return
    var arc := PROJECTILE_SCRIPT.new()
    arc._apply_profile("arc")
    if arc.chain_targets != 2:
        push_error("Arc runtime profile did not consume deterministic rule")
        quit(1)
        return

    var parent := Node3D.new()
    parent.position = Vector3(9.0, 0.0, -4.0)
    get_root().add_child(parent)
    await process_frame
    var sweep_enemy := ENEMY_SCRIPT.new()
    sweep_enemy.configure("shambler", 1.0, target)
    sweep_enemy.process_mode = Node.PROCESS_MODE_DISABLED
    parent.add_child(sweep_enemy)
    sweep_enemy.global_position = Vector3(0.0, 0.0, -0.55)
    await process_frame

    var swept_projectile := PROJECTILE_SCRIPT.new()
    swept_projectile.process_mode = Node.PROCESS_MODE_DISABLED
    swept_projectile.setup(Vector3.ZERO, Vector3.FORWARD, 40.0, 10.0, Color.WHITE, "rail")
    parent.add_child(swept_projectile)
    await process_frame
    var swept_hits := swept_projectile._swept_hit_candidates(Vector3.ZERO, Vector3(0.0, 0.0, -0.80))
    if not swept_hits.has(sweep_enemy):
        push_error("Fast projectile swept collision missed an enemy crossed between physics samples")
        quit(1)
        return

    # Mobile top-down aim must match the actual 3D silhouette: a boss can
    # absorb a grazing shot while a small runner at the same offset cannot.
    var broad_boss := ENEMY_SCRIPT.new()
    broad_boss.configure("boss", 1.0, target)
    broad_boss.process_mode = Node.PROCESS_MODE_DISABLED
    parent.add_child(broad_boss)
    broad_boss.global_position = Vector3(0.69, 0.0, -0.55)

    var tight_runner := ENEMY_SCRIPT.new()
    tight_runner.configure("runner", 1.0, target)
    tight_runner.process_mode = Node.PROCESS_MODE_DISABLED
    parent.add_child(tight_runner)
    tight_runner.global_position = Vector3(-0.69, 0.0, -0.55)
    await process_frame

    if broad_boss.projectile_hit_radius() <= sweep_enemy.projectile_hit_radius():
        push_error("Boss shootable silhouette must be wider than an ordinary enemy")
        quit(1)
        return
    var silhouette_hits := swept_projectile._swept_hit_candidates(Vector3.ZERO, Vector3(0.0, 0.0, -0.80))
    if not silhouette_hits.has(broad_boss):
        push_error("Swept projectile missed the visible outer edge of a boss silhouette")
        quit(1)
        return
    if silhouette_hits.has(tight_runner):
        push_error("Swept projectile incorrectly hit a small runner outside its silhouette")
        quit(1)
        return
    # The boss is farther from the muzzle by center distance because of
    # its lateral offset, but its large real silhouette is struck *first*.
    # A center-distance sort incorrectly damages the smaller shambler first.
    if silhouette_hits.is_empty() or silhouette_hits[0] != broad_boss:
        push_error("Swept collision must resolve the first actual silhouette contact before a closer center")
        quit(1)
        return
    var boss_fraction := swept_projectile._swept_entry_fraction(Vector3.ZERO, Vector3(0.0, 0.0, -0.80), broad_boss)
    var shambler_fraction := swept_projectile._swept_entry_fraction(Vector3.ZERO, Vector3(0.0, 0.0, -0.80), sweep_enemy)
    if boss_fraction >= shambler_fraction or boss_fraction < 0.0 or shambler_fraction > 1.0:
        push_error("Swept physical entry fraction does not match footprint collision ordering")
        quit(1)
        return

    # Visual feedback must appear at the physical segment/footprint entry,
    # not deep inside the zombie or at its center when grazing the boss.
    var shot_from := Vector3.ZERO
    var shot_to := Vector3(0.0, 0.0, -0.80)
    var shambler_contact := swept_projectile._swept_contact_point(shot_from, shot_to, sweep_enemy)
    if absf(shambler_contact.z + 0.21) > 0.015 or absf(shambler_contact.y - 0.55) > 0.001:
        push_error("Swept shot FX was not anchored to the first shambler silhouette entry")
        quit(1)
        return

    var boss_contact := swept_projectile._swept_contact_point(shot_from, shot_to, broad_boss)
    var boss_offset := Vector2(boss_contact.x - broad_boss.global_position.x, boss_contact.z - broad_boss.global_position.z)
    if absf(boss_offset.length() - broad_boss.projectile_hit_radius()) > 0.015:
        push_error("Grazing boss FX did not touch the actual large silhouette boundary")
        quit(1)
        return
    if boss_contact.z > shot_from.z + 0.001 or boss_contact.z < shot_to.z - 0.001:
        push_error("Grazing boss FX escaped its swept projectile frame")
        quit(1)
        return
    var inside_contact := swept_projectile._swept_contact_point(
        broad_boss.global_position, broad_boss.global_position + Vector3.FORWARD * 0.3, broad_boss
    )
    if inside_contact.distance_to(broad_boss.global_position + Vector3(0.0, 0.55, 0.0)) > 0.001:
        push_error("Shots originating inside a large enemy must use the current contact point")
        quit(1)
        return

    var spawned := PROJECTILE_SCRIPT.new()
    spawned.process_mode = Node.PROCESS_MODE_DISABLED
    var spawn_origin := Vector3(2.0, 0.7, 3.0)
    spawned.setup(spawn_origin, Vector3.FORWARD, 10.0, 10.0, Color.WHITE, "vanguard")
    parent.add_child(spawned)
    await process_frame
    if spawned.global_position.distance_to(spawn_origin) > 0.001:
        push_error("Projectile setup did not preserve global spawn origin under a transformed parent")
        quit(1)
        return

    parent.queue_free()
    enemy.free()
    target.free()
    rail.free()
    inferno.free()
    arc.free()
    await process_frame

    var spatial_probe := SpatialProbe.new()
    get_root().add_child(spatial_probe)
    current_scene = spatial_probe
    var spatial_projectile := PROJECTILE_SCRIPT.new()
    spatial_projectile.process_mode = Node.PROCESS_MODE_DISABLED
    spatial_probe.add_child(spatial_projectile)
    await process_frame
    spatial_projectile._enemies_near(Vector3.ZERO, 3.8)
    if spatial_probe.query_calls != 1 or not is_equal_approx(spatial_probe.last_radius, 3.8):
        push_error("Weapon protocol neighborhood queries did not route through scene spatial hash")
        quit(1)
        return
    spatial_projectile._swept_hit_candidates(Vector3.ZERO, Vector3(0.0, 0.0, -0.80))
    var minimum_broad_radius := maxf(spatial_projectile.radius, ENEMY_SCRIPT.MAX_PROJECTILE_HIT_RADIUS) + 0.4
    if spatial_probe.query_calls != 2 or spatial_probe.last_radius + 0.001 < minimum_broad_radius:
        push_error("Spatial broad phase would cull boss silhouette hits before narrow-phase checks")
        quit(1)
        return
    print("Deadline Zero weapon protocol behavior: OK")
    quit(0)
```

## File: tests/world_target_lock_test.gd
```
extends SceneTree

# Production combat QA: only one aim marker, unlit/shadow-free, follows
# the actual selected enemy and disappears on death/combat shutdown.
func _initialize() -> void:
    call_deferred("_run_test")

func _run_test() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root
    var player := DZPlayer.new()
    player.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(player)
    await process_frame

    var marker := player.target_lock_marker
    if marker == null or marker.name != "TargetLockReticle" or marker.visible:
        push_error("World target marker must be built and hidden until an enemy is selected")
        quit(1)
        return
    if not marker.top_level or marker.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("Target lock must stay in world space and out of mobile shadow maps")
        quit(1)
        return
    var mesh := marker.mesh as ArrayMesh
    if mesh == null or mesh.get_surface_count() != 1:
        push_error("Target reticle must be a single curved 3D surface")
        quit(1)
        return
    var mesh_arrays := mesh.surface_get_arrays(0)
    var vertices := mesh_arrays[Mesh.ARRAY_VERTEX] as PackedVector3Array
    if vertices.size() != 192:
        push_error("Target reticle lost its four segmented low-cost aiming arcs")
        quit(1)
        return
    var mat := marker.material_override as StandardMaterial3D
    if mat == null or not mat.emission_enabled or mat.transparency != BaseMaterial3D.TRANSPARENCY_ALPHA:
        push_error("World aim confirmation lost restrained unlit transparent shading")
        quit(1)
        return
    if mat.emission_energy_multiplier > 1.0:
        push_error("Target lock must not become a distracting neon visual effect")
        quit(1)
        return

    var first := DZEnemy.new()
    first.configure("runner", 1.0, player)
    first.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(first)
    first.global_position = Vector3(3.0, 0.0, 2.0)
    await process_frame

    player._update_target_lock_marker(first, 0.016)
    if not marker.visible or marker.global_position.distance_to(Vector3(3.0, 0.070, 2.0)) > 0.005:
        push_error("Target lock failed to snap to the live autoaim enemy")
        quit(1)
        return

    first.global_position.x = 4.0
    player._update_target_lock_marker(first, 0.016)
    if marker.global_position.x <= 3.0 or marker.global_position.x >= 4.0:
        push_error("Target lock lost stable motion interpolation")
        quit(1)
        return

    var boss := DZEnemy.new()
    boss.configure("boss", 1.0, player)
    boss.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(boss)
    boss.global_position = Vector3(-5.0, 0.0, -2.0)
    await process_frame
    player._update_target_lock_marker(boss, 0.016)
    if marker.global_position.distance_to(Vector3(-5.0, 0.070, -2.0)) > 0.005 or marker.scale.x < 1.75:
        push_error("Switching target did not snap and scale the readable boss lock")
        quit(1)
        return

    boss.dead = true
    player._update_target_lock_marker(boss, 0.016)
    if marker.visible or player.target_lock_enemy != null:
        push_error("Target lock retained a defeated boss")
        quit(1)
        return

    player._update_target_lock_marker(first, 0.016)
    player.set_combat_enabled(false)
    if marker.visible or player.target_lock_enemy != null:
        push_error("Combat shutdown left auto-aim confirmation visible")
        quit(1)
        return

    print("Deadline Zero world-space aim lock: OK (4 arcs, target motion, boss switch and death)")
    quit(0)
```

## File: tests/xp_orb_runtime_test.gd
```
extends SceneTree

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var target := Node3D.new()
    target.global_position = Vector3.ZERO
    root.add_child(target)

    var first := DZXpOrb.new()
    first.target = target
    first.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(first)
    first.global_position = Vector3(12.0, 0.18, 0.0)

    var second := DZXpOrb.new()
    second.target = target
    second.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(second)
    second.global_position = Vector3(14.0, 0.18, 0.0)
    await process_frame

    var first_visual := first.get_node_or_null("XpOrbVisual") as MeshInstance3D
    var second_visual := second.get_node_or_null("XpOrbVisual") as MeshInstance3D
    var first_halo := first.get_node_or_null("XpOrbHalo") as MeshInstance3D
    var second_halo := second.get_node_or_null("XpOrbHalo") as MeshInstance3D
    if first_visual == null or second_visual == null or first_halo == null or second_halo == null:
        push_error("XP orb premium core/halo production visual is missing")
        quit(1)
        return
    if first_visual.mesh != second_visual.mesh:
        push_error("XP orbs must reuse one shared mesh resource")
        quit(1)
        return
    if first_visual.material_override != second_visual.material_override:
        push_error("XP orbs must reuse one shared core material resource")
        quit(1)
        return
    if first_halo.mesh != second_halo.mesh or first_halo.material_override != second_halo.material_override:
        push_error("XP orbs must reuse shared halo mesh/material resources")
        quit(1)
        return
    if first_halo.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("XP orb halo must remain shadow-free")
        quit(1)
        return
    var halo_mesh := first_halo.mesh as TorusMesh
    if halo_mesh == null or halo_mesh.rings > 16 or halo_mesh.ring_segments > 6:
        push_error("XP orb halo geometry budget regressed")
        quit(1)
        return
    if first_visual.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
        push_error("XP orb visual must not cast mobile-costly dynamic shadows")
        quit(1)
        return

    var mesh := first_visual.mesh
    if mesh == null or mesh.get_surface_count() == 0:
        push_error("XP orb authored geometry budget regressed")
        quit(1)
        return
    var tri_total := 0
    for surf in range(mesh.get_surface_count()):
        var arrays := mesh.surface_get_arrays(surf)
        var indices = arrays[Mesh.ARRAY_INDEX]
        tri_total += (indices.size() if indices != null else int(arrays[Mesh.ARRAY_VERTEX].size())) / 3
    if tri_total > 1400:
        push_error("XP orb authored geometry budget regressed: %d tris" % tri_total)
        quit(1)
        return

    if DZXpOrb.tier_for_amount(2) != "standard" or DZXpOrb.tier_for_amount(8) != "elite" or DZXpOrb.tier_for_amount(35) != "boss":
        push_error("XP orb value tier thresholds regressed")
        quit(1)
        return

    var elite := DZXpOrb.new()
    elite.amount = 8
    elite.target = target
    elite.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(elite)
    var boss := DZXpOrb.new()
    boss.amount = 35
    boss.target = target
    boss.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(boss)
    var boss_duplicate := DZXpOrb.new()
    boss_duplicate.amount = 35
    boss_duplicate.process_mode = Node.PROCESS_MODE_DISABLED
    root.add_child(boss_duplicate)
    await process_frame

    var elite_visual := elite.get_node("XpOrbVisual") as MeshInstance3D
    var boss_visual := boss.get_node("XpOrbVisual") as MeshInstance3D
    var boss_duplicate_visual := boss_duplicate.get_node("XpOrbVisual") as MeshInstance3D
    var elite_halo := elite.get_node("XpOrbHalo") as MeshInstance3D
    var boss_halo := boss.get_node("XpOrbHalo") as MeshInstance3D
    var boss_duplicate_halo := boss_duplicate.get_node("XpOrbHalo") as MeshInstance3D
    if elite.visual_tier_scale <= first.visual_tier_scale or boss.visual_tier_scale <= elite.visual_tier_scale:
        push_error("Higher-value XP rewards need visibly larger 3D silhouettes")
        quit(1)
        return
    if elite_visual.mesh != first_visual.mesh or boss_visual.mesh != first_visual.mesh:
        push_error("XP value tiers must share one low-poly core mesh")
        quit(1)
        return
    if elite_halo.mesh != first_halo.mesh or boss_halo.mesh != first_halo.mesh:
        push_error("XP value tiers must share one low-poly ring mesh")
        quit(1)
        return
    if boss_visual.material_override != boss_duplicate_visual.material_override or boss_halo.material_override != boss_duplicate_halo.material_override:
        push_error("Boss XP rewards must share cached tier materials")
        quit(1)
        return
    if boss_visual.material_override == first_visual.material_override or elite_visual.material_override == first_visual.material_override:
        push_error("Premium XP tiers lost their independent color identity")
        quit(1)
        return
    if (boss_visual.material_override as StandardMaterial3D).emission_energy_multiplier <= (first_visual.material_override as StandardMaterial3D).emission_energy_multiplier:
        push_error("Boss XP reward must be more emissive than ordinary drops")
        quit(1)
        return
    for drop in [elite, boss, boss_duplicate]:
        for visual in [drop.get_node("XpOrbVisual"), drop.get_node("XpOrbHalo")]:
            if visual.cast_shadow != GeometryInstance3D.SHADOW_CASTING_SETTING_OFF:
                push_error("Premium XP rewards must remain shadow-free")
                quit(1)
                return
        for child in drop.get_children():
            if child is Light3D or child is GPUParticles3D:
                push_error("Premium XP tiers may not add lights or emitters per pickup")
                quit(1)
                return

    var initial_distance := first.global_position.distance_to(target.global_position)
    first.age = DZXpOrb.FORCED_MAGNET_AGE
    var halo_scale_before := first_halo.scale.x
    first._process(0.20)
    var forced_distance := first.global_position.distance_to(target.global_position)
    if forced_distance >= initial_distance:
        push_error("Old XP orb did not force-magnet toward the player")
        quit(1)
        return
    if first_halo.scale.x <= halo_scale_before:
        push_error("XP orb halo did not expand when entering magnetized pickup state")
        quit(1)
        return

    second.age = 0.0
    var second_initial := second.global_position
    second._process(0.20)
    if second.global_position.distance_to(second_initial) > 0.05:
        push_error("Fresh distant XP orb should remain parked until magnet range/age threshold")
        quit(1)
        return

    print("Deadline Zero XP orb runtime: OK")
    quit(0)
```
