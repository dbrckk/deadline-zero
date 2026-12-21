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
