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
const SURVIVOR_V2_HELMET := {
    "rook": "res://assets/generated/actors/dz_v2_helmet_rook.glb",
    "vesper": "res://assets/generated/actors/dz_v2_helmet_vesper.glb",
    "anvil": "res://assets/generated/actors/dz_v2_helmet_anvil.glb",
    "wraith": "res://assets/generated/actors/dz_v2_helmet_wraith.glb"
}
const SURVIVOR_V2_ARMOR := {
    "rook": "res://assets/generated/actors/dz_v2_armor_rook.glb",
    "vesper": "res://assets/generated/actors/dz_v2_armor_vesper.glb",
    "anvil": "res://assets/generated/actors/dz_v2_armor_anvil.glb",
    "wraith": "res://assets/generated/actors/dz_v2_armor_wraith.glb"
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

static var _hero_skin_material_cache: Dictionary = {}
static var _hero_fabric_material_cache: ShaderMaterial
static var _hero_armor_material_cache: ShaderMaterial

static func _character_finish_material(albedo_path: String, normal_path: String, orm_path: String, tint: Color, rim: float, sss := 0.0, wetness := 0.0, anisotropy := 0.0) -> ShaderMaterial:
    var material := ShaderMaterial.new()
    material.shader = load("res://shaders/character_finish.gdshader")
    if material.shader == null:
        return null
    material.set_shader_parameter("albedo_tex", load(albedo_path))
    material.set_shader_parameter("normal_tex", load(normal_path))
    material.set_shader_parameter("orm_tex", load(orm_path))
    material.set_shader_parameter("tint", tint)
    material.set_shader_parameter("rim_strength", rim)
    material.set_shader_parameter("sss_strength", sss)
    material.set_shader_parameter("wetness", wetness)
    material.set_shader_parameter("fabric_anisotropy", anisotropy)
    return material

static func survivor_helmet_v2(hero_id: String) -> Node3D:
    var path := String(SURVIVOR_V2_HELMET.get(hero_id, ""))
    if path.is_empty() or not ResourceLoader.exists(path):
        return null
    return _production_asset(path)

static func survivor_v2_armor(hero_id: String) -> Node3D:
    var path := String(SURVIVOR_V2_ARMOR.get(hero_id, ""))
    if path.is_empty() or not ResourceLoader.exists(path):
        return null
    return _production_asset(path)

static func hero_skin_material(hero_id: String = "rook") -> ShaderMaterial:
    if _hero_skin_material_cache.has(hero_id):
        return _hero_skin_material_cache[hero_id] as ShaderMaterial
    var albedo_path := "res://assets/generated/textures/hero_skin_albedo_%s.png" % hero_id
    if not ResourceLoader.exists(albedo_path):
        albedo_path = "res://assets/generated/textures/hero_skin_albedo.png"
    var mat := _character_finish_material(
        albedo_path,
        "res://assets/generated/textures/hero_skin_normal.png",
        "res://assets/generated/textures/hero_skin_orm.png",
        Color(0.95, 0.92, 0.90, 1.0), 0.18, 0.10, 0.0, 0.0
    )
    _hero_skin_material_cache[hero_id] = mat
    return mat

static func hero_armor_material() -> ShaderMaterial:
    if _hero_armor_material_cache == null:
        _hero_armor_material_cache = _character_finish_material(
            "res://assets/generated/textures/hero_armor_albedo.png",
            "res://assets/generated/textures/hero_armor_normal.png",
            "res://assets/generated/textures/hero_armor_orm.png",
            Color(1.0, 1.0, 1.0, 1.0), 0.30, 0.0, 0.08, 0.0
        )
    return _hero_armor_material_cache

static func hero_fabric_material() -> ShaderMaterial:
    if _hero_fabric_material_cache == null:
        _hero_fabric_material_cache = _character_finish_material(
            "res://assets/generated/textures/hero_fabric_albedo.png",
            "res://assets/generated/textures/hero_fabric_normal.png",
            "res://assets/generated/textures/hero_fabric_orm.png",
            Color(1.0, 1.0, 1.0, 1.0), 0.26, 0.0, 0.12, 1.0
        )
    return _hero_fabric_material_cache

static func survivor_v2(hero_id: String) -> Node3D:
    var v2_path := String(SURVIVOR_V2.get(hero_id, ""))
    var node := _load_v2_or_fallback(v2_path, PLAYER)
    if node != null and not v2_path.is_empty() and ResourceLoader.exists(v2_path):
        # Authored PBR skin material shared by every v2 survivor; armor covers
        # most of the body and soft/rubber pieces use the fabric material.
        var skin := hero_skin_material(hero_id)
        var fabric := hero_fabric_material()
        for raw in node.find_children("*", "MeshInstance3D", true, false):
            var v2_mesh := raw as MeshInstance3D
            if v2_mesh == null or v2_mesh.mesh == null:
                continue
            v2_mesh.material_override = null
            for surf in range(v2_mesh.mesh.get_surface_count()):
                var src := v2_mesh.mesh.surface_get_material(surf) as BaseMaterial3D
                var src_name := String(src.resource_name).to_lower() if src != null else ""
                if fabric != null and src_name.contains("fabric"):
                    v2_mesh.set_surface_override_material(surf, fabric)
                elif skin != null and src_name.contains("skin"):
                    v2_mesh.set_surface_override_material(surf, skin)
    return node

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
