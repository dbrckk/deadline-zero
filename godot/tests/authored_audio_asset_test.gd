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
