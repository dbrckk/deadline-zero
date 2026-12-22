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
