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
