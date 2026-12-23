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
        var room := AudioEffectReverb.new()
        room.room_size = 0.30
        room.damping = 0.62
        room.spread = 0.55
        room.wet = 0.09
        room.dry = 1.0
        AudioServer.add_bus_effect(impacts, room)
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
