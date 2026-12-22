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
