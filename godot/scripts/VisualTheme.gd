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
