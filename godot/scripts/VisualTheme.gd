class_name DZVisualTheme
extends RefCounted

const THEMES := {
    "quarantine_yard": {
        "key_color": Color(0.800, 0.910, 1.0), "key_energy": 1.80, "key_rot": Vector3(-56.0, -30.0, 0.0),
        "fill_color": Color(0.240, 0.580, 0.760), "fill_energy": 1.05, "fill_range": 26.0, "fill_y": 8.0,
        "rim_l": Color(1.0, 0.640, 0.270), "rim_r": Color(0.360, 0.830, 0.970), "rim_energy": 2.8, "rim_range": 16.0,
        "ambient": Color(0.170, 0.230, 0.275), "ambient_energy": 0.82,
        "background": Color(0.016, 0.026, 0.038), "fog_color": Color(0.115, 0.215, 0.265), "fog_density": 0.0072,
        "sun_sky": Color(0.075, 0.118, 0.158), "sun_horizon": Color(0.185, 0.265, 0.305),
        "floor_center": Color(0.085, 0.098, 0.112), "floor_perimeter": Color(0.045, 0.055, 0.070),
        "accent": Color(0.184, 0.820, 1.0), "hazard": Color(1.0, 0.56, 0.16),
        "post_tint": Color(0.975, 1.0, 1.025), "vignette": 0.23, "grain": 0.012,
        "motes_color": Color(0.62, 0.78, 0.88, 0.22), "motes_kind": "dust",
        "weather_mode": 0.0, "weather_intensity": 0.34, "weather_speed": 0.45,
        "puddle_amount": 0.20, "wetness": 0.24
    },
    "cinder_foundry": {
        "key_color": Color(1.0, 0.850, 0.690), "key_energy": 1.85, "key_rot": Vector3(-54.0, -24.0, 0.0),
        "fill_color": Color(0.610, 0.270, 0.120), "fill_energy": 1.35, "fill_range": 26.0, "fill_y": 8.0,
        "rim_l": Color(1.0, 0.460, 0.160), "rim_r": Color(1.0, 0.280, 0.130), "rim_energy": 3.15, "rim_range": 16.0,
        "ambient": Color(0.215, 0.170, 0.138), "ambient_energy": 0.82,
        "background": Color(0.028, 0.017, 0.012), "fog_color": Color(0.198, 0.115, 0.078), "fog_density": 0.0120,
        "sun_sky": Color(0.090, 0.048, 0.032), "sun_horizon": Color(0.285, 0.132, 0.062),
        "floor_center": Color(0.125, 0.092, 0.072), "floor_perimeter": Color(0.135, 0.065, 0.042),
        "accent": Color(1.0, 0.561, 0.161), "hazard": Color(1.0, 0.42, 0.08),
        "post_tint": Color(1.05, 1.0, 0.94), "vignette": 0.24, "grain": 0.014,
        "motes_color": Color(1.0, 0.45, 0.16, 0.30), "motes_kind": "embers",
        "weather_mode": 1.0, "weather_intensity": 0.48, "weather_speed": 0.62,
        "puddle_amount": 0.06, "wetness": 0.12
    },
    "reactor_core": {
        "key_color": Color(0.780, 1.0, 0.910), "key_energy": 1.80, "key_rot": Vector3(-58.0, -22.0, 0.0),
        "fill_color": Color(0.170, 0.550, 0.405), "fill_energy": 1.28, "fill_range": 26.0, "fill_y": 8.0,
        "rim_l": Color(0.380, 1.0, 0.700), "rim_r": Color(1.0, 0.370, 0.840), "rim_energy": 3.0, "rim_range": 16.0,
        "ambient": Color(0.155, 0.225, 0.190), "ambient_energy": 0.82,
        "background": Color(0.012, 0.028, 0.021), "fog_color": Color(0.092, 0.195, 0.152), "fog_density": 0.0110,
        "sun_sky": Color(0.050, 0.090, 0.072), "sun_horizon": Color(0.118, 0.235, 0.185),
        "floor_center": Color(0.068, 0.112, 0.088), "floor_perimeter": Color(0.050, 0.124, 0.090),
        "accent": Color(0.302, 1.0, 0.690), "hazard": Color(0.34, 1.0, 0.60),
        "post_tint": Color(0.975, 1.045, 1.005), "vignette": 0.23, "grain": 0.013,
        "motes_color": Color(0.35, 0.95, 0.68, 0.25), "motes_kind": "spores",
        "weather_mode": 2.0, "weather_intensity": 0.40, "weather_speed": 0.38,
        "puddle_amount": 0.16, "wetness": 0.30
    },
    "drowned_relay": {
        "key_color": Color(0.800, 0.860, 1.0), "key_energy": 1.85, "key_rot": Vector3(-60.0, -26.0, 0.0),
        "fill_color": Color(0.270, 0.390, 0.780), "fill_energy": 1.45, "fill_range": 26.0, "fill_y": 8.0,
        "rim_l": Color(0.650, 0.580, 1.0), "rim_r": Color(0.560, 0.980, 1.0), "rim_energy": 3.25, "rim_range": 16.0,
        "ambient": Color(0.165, 0.190, 0.295), "ambient_energy": 0.80,
        "background": Color(0.014, 0.021, 0.042), "fog_color": Color(0.092, 0.130, 0.270), "fog_density": 0.0100,
        "sun_sky": Color(0.060, 0.075, 0.140), "sun_horizon": Color(0.132, 0.165, 0.305),
        "floor_center": Color(0.080, 0.100, 0.175), "floor_perimeter": Color(0.046, 0.062, 0.135),
        "accent": Color(0.518, 0.580, 1.0), "hazard": Color(0.52, 0.72, 1.0),
        "post_tint": Color(0.965, 1.005, 1.06), "vignette": 0.25, "grain": 0.015,
        "motes_color": Color(0.58, 0.66, 1.0, 0.28), "motes_kind": "rain",
        "weather_mode": 3.0, "weather_intensity": 0.56, "weather_speed": 1.05,
        "puddle_amount": 0.34, "wetness": 0.55
    }
}

static func theme(stage_id: String) -> Dictionary:
    return (THEMES.get(stage_id, THEMES["quarantine_yard"]) as Dictionary).duplicate(true)
