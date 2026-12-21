# Project state

Status: active

## Working
- Native Godot 4.7.2 3D Android first playable: licensed Quaternius rigged zombies, six weapon protocols, authored industrial 3D PBR art, adaptive lighting, physics-correct projectile hits and progressive enemy AI.
- PRs #413–#423 have been merged after their required CI gates: shared PBR assets, skinned hit lights, real GLTF death dissolve, industrial environment, performance capture, adaptive environment alert lighting and world-locked attack lanes.
- **#424 merged (8/8 CI)**: 60Hz live-horde spatial separation reuses a caller-owned Array per zombie and recycles spatial cell buckets; no new per-frame neighbor arrays.
- **#425 merged (8/8 CI)**: original 5,712-triangle glTF filtration reactor, seven CC0 PBR shared finishes and 4 real production arena instances, Godot rendering and native/legacy Android runtime checks successful.
- **#426 merged (8/8 CI)**: real swept first-contact point drives a brief localized copper wound light on the existing shared opaque skinned enemy GLTF shader; per-instance contact uniform keeps idle hordes cheap.
- **Play Store readiness pass (2026-12-21)**: `feat/zombie-waves-parity` merged to `main` via PR #428 (`dfe3cd2d`); Play listing copy/release notes now match 4 sectors, 4 named bosses, 8 archetypes, 4 survivors, 6 weapons, 20 upgrades + 3 evolutions, workshop and local JSON saves; privacy/Data Safety disclose local progression; portrait 1080×1920 Play screenshots, icon and feature graphic regenerated from main `2e7d3546` and approved (`play/store/VISUAL_APPROVAL.md`); `VIBRATE` retained for haptics; `verify_play_aab.sh` validates manifest/version/targetSdk/minSdk/ABI/signature/requested permissions (AAB 106 MB, package `com.deadlinezero.game`, target 36, min 26, permissions `android.permission.VIBRATE`); GitHub Pages enabled and privacy live at https://dbrckk.github.io/deadline-zero/privacy/ (HTTP 200); pre-merge PR checks Godot 3D Verify / Android First Playable / Play AAB Verify green; post-merge Godot 3D Verify / Play AAB Verify / Android First Playable / Screenshots green. Remaining blockers: production upload keystore + secrets not configured (`PLAY_UPLOAD_KEYSTORE_BASE64`, `PLAY_UPLOAD_KEY_ALIAS`, `PLAY_UPLOAD_KEY_PASSWORD`), support email to supply, signed AAB not built/uploaded, Play Console data safety/content rating/closed testing/QA physical release still manual. Legacy Kenney asset workflow fails pre-existing (Blender ASCII FBX import), legacy android-runtime emulator boot timeout infra flake.
- **Hero mastery pass (2026-12-21)**: level-5 hero masteries with real bonuses in `DZLoadoutCatalog` (`rook` FIELD COMMAND: fire interval x0.90 + 20 HP; `vesper` OVERCLOCKED TRIGGER: fire interval x0.92 + projectile speed x1.12; `anvil` SIEGE PLATFORM: damage x1.14 + 15 HP; `wraith` PHANTOM STEP: dash cooldown x0.75 + move speed x1.08); `DZPlayer.configure_loadout` applies them, exposes `hero_mastery_unlocked`/`hero_mastery_title`, and warms the hero accent; camp hero cards show `MASTERED` with effective HP/speed (level, plating, mastery) and the briefing adds a `HERO MASTERY` line. Probe `HERO_MASTERY_PROBE_OK`; Home heroes tab 720x1280 capture reviewed.
- **Combat feedback pass (2026-12-21)**: `DZDamageDirectionArc` HUD arc with dark outline + pale core; `DZPlayer.take_damage(amount, source_position)` now emits `damaged(amount, source)` and records `last_damage_source`; enemies, harrier projectiles and sector hazards pass their source while remaining one-argument compatible for dummy targets; Main routes source to `Hud.pulse_directional_damage`; reduced-flashes dims the arc; evolution picks show a centered `EVOLUTION ONLINE // <title>` banner with detail and `level_up` cue. Probes pass (`DIRECTIONAL_DAMAGE_PROBE_OK`, `EVOLUTION_TOAST_PROBE_OK`); 720x1280 captures reviewed (right-side red arc, evolution banner).
- **Gameplay/gamefeel/visual polish pass (2026-12-20)**: kill-chain `OVERDRIVE` (>=5 kills: fire interval x0.84, damage x1.12, HUD label + gold marker, pressure marker priority preserved); telegraphed Brute ground pound (1.52 m ring, 0.74 s windup, 0.95 s recovery); boss HUD ghost damage trail (0.14 s delay + 0.42 s convergence) and 65%/30% phase notches; procedural floor containment seal (thin rings, six spokes, gate arcs) in `floor_arena.gdshader`; reduced-flash-safe critical-health edge vignette below 30% HP. Probes pass (`OVERDRIVE_PROBE_OK`, `BRUTE_TELEGRAPH_PROBE_OK`, `BOSS_GHOST_PROBE_OK`, `LOW_HEALTH_PROBE_OK`); full headless CI 64/64; `ASSET_STACK_OK sources=16 mobile_roles=8`; 720x1280 captures of overdrive, low health, damaged boss HUD, and floor seal reviewed.
- **Global improvement pass (2026-12-20)**: camp layout densified (208 px diorama, career stats, settings overlay, sector backdrop shader, ambience/UI clicks); three data-driven maxed-pair upgrade evolutions (`storm_cyclone`, `absolute_zero`, `arc_breaker`) with HUD colors/glyphs and priority draw once eligible; derived per-sector clear `RANK S/A/B` on camp cards/results; direct `DEPLOY NEXT` CTA after first clears; `BOSS/SURGE INBOUND // PREPARE` phase warnings; 15 dead primitive builders removed from `Main.gd` (~2,480 → 1,872 lines); pause panel shows the current weapon/upgrade build summary, camp settings use a compact gear button and primary DEPLOY CTA; the pause also offers `ABANDON RUN` with double-tap confirmation, and a `CODEX` camp tab lists all evolution recipes and weapon masteries. Headless CI 64/64 pass, art-lint violations=0, evolution/rank probes pass, 720×1280 captures reviewed; local render suite needs sequential runs (shared Xvfb :97) and `rendered_frame_smoke_test` passes direct with extended timeout.
- **Workshop meta pass (2026-12-20)**: camp `WORKSHOP` tab with three persistent account upgrades (`BULWARK PLATING`, `MATCH-GRADE BALLISTICS`, `SALVAGE PROTOCOL`), 3 ranks each at 120/240/360 scrap, sanitized `workshop_levels` in the profile, `DZRunSession.workshop_levels` carried into `DZPlayer.configure_loadout` (optional legacy arg defaults preserve old calls), salvage bonus applied in `DZMetaProgression.grant_run`, 3-card rank UI with click-to-buy status, workshop probe and Home end-to-end probe pass; full headless CI 64/64, art-lint 0, 720×1280 workshop capture reviewed.
- **Production art/audio refonte (2026-12-20, local branch)**: authored hard-surface Blender GLBs replace primitive environment props, landmarks, hero kits, weapons, enemy/boss signatures and survivor armor (0 art-lint primitive violations on Main/Home; VFX/contact/ground-decal allowlist); shared PBR finishes use Poly Haven CC0 sets (asphalt, concrete tiles, container side, factory wall, rusty metal, grate, road); per-sector `VisualTheme.gd` drives key/fill/rim/practical lights (<=8 dynamic lights) + fog + grading; external `floor_arena.gdshader`, `post_grade.gdshader`, `hazard_telegraph.gdshader`, `hazard_eruption.gdshader`; 34 WAV 48 kHz audio pack built from Kenney CC0 samples, sampled GeneralUser GS stems and DSP, with bus graph (Music/SFX/UI/Impacts + limiter), 40 s run/pressure loops mastered -16.0 LUFS / -3.8 dBTP, 24 s per-sector ambiences and gameplay cue routing; 64/64 headless tests pass; physical Android Vulkan QA still pending.
- **Local branch `feat/zombie-waves-parity` (not yet merged)**: portrait 720×1280 combat, four stages (Quarantine Yard, Cinder Foundry, Reactor Core, Drowned Relay) with distinct titles/palettes/enemy-roster traits and four visually distinct named bosses with distinct combat patterns (body tint, phase aura, accessory/scale signatures, Forge heavier/faster slams, Zero extra aftershocks and faster chase, Abyssal Warden slower cadence with tighter/harder triple phase-III aftershocks and tide fin/orb accessories), four survivors with unique stats/traits and accents, six unlockable weapons with distinct 3D barrel/muzzle silhouettes and level-5 named masteries with behavior bonuses, twenty catalog upgrades (including armor, regeneration, XP gain, pickup magnet, dash cooldown, kill siphon, medkit potency and shockwave dash), JSON profile saves with sanitized per-sector best records (fastest clear, else kill-best run; shown on stage cards and as amber `NEW BEST` on results), first-clear/campaign-complete result lines (`NEXT SECTOR UNLOCKED // <title>`, final `CAMPAIGN COMPLETE // ALL SECTORS SECURED`), camp deployment briefing with a live 160 px 3D survivor/weapon diorama (SubViewport, stage-tinted key/rim lights, thin accent ring, two-tier platform, contact shadow, slow sweep, updates on loadout/stage change, no shadow map), camp scene, run-result `RETURN TO CAMP`, scrap rewards and capped offline salvage form a complete camp → run → result → camp loop. Sector `ui_accent` colors carry from camp cards/briefing into combat HUD borders, the XP bar is thicker with a matching sector border, the floor shader uses per-sector center/perimeter tints, and a low-intensity high-threshold bloom pass strengthens combat emissions without washing out text. The shared art/feel vocabulary lives in `docs/QUALITY_VOCABULARY.md`. Kill chains show a brief `KILL CHAIN xN` HUD pulse at milestones. Brutes/elites killed while the survivor is at or below 78% health drop a shared-mesh 3D MEDKIT (+22 HP) that magnet-glides to the player, with a green HP-bar pulse and `MEDKIT +N HP` toast. The sector banner shows a live phase subtitle (`THREAT PHASE 0N // BREACH…EXTINCTION`, `BOSS CONTACT // <name>`) with a pulse on transitions. Movement includes a directional dash (double-tap drag zone or Space): 3.3 m burst, 0.24 s i-frames, 2.2 s cooldown with outer ready ring, ground burst and three oriented streak trails. Dash and medkit pickups use dedicated generated audio cues (`ui_dash.wav`, `ui_medkit.wav`); hazard telegraphs play positional `ui_hazard_warning.wav`/`ui_hazard_blast.wav`, and every fifth kill chain step plays `ui_chain.wav`, and sector surges play the dedicated rising `ui_surge.wav` horn (pack now 34 WAV assets). Each of the four survivors wears a distinct shared-material 3D hero kit (Rook antenna mast, Vesper single swept fin, Anvil twin low canisters, Wraith V blades) mounted low on the back with the head crown clear. Cinder Foundry has four flanking PBR-textured furnace stacks with pulsing ember bands; Reactor Core has four flanking containment spires with three glowing rings and a globe; Drowned Relay has four factory-wall PBR relay towers with dish antenna, crossbar beacons and glowing needle tip; Quarantine Yard has four factory-wall PBR checkpoint towers with bunker, amber hazard band, twin cyan lamp lenses and roof beacons; all landmark sets stay out of the central lane and cast no shadows. Drowned Relay non-boss enemies use an icy cobalt/violet palette with stronger rim/fill, and the stage's Abyssal Warden phase transitions add one harrier then an elite plus harrier with indigo/ice phase-burst colors. Boss phase transitions call sector-specific adds (Quarantine runners, Cinder chargers, Reactor harriers/regenerator, Drowned elite/harrier: one at phase II, two at phase III) via the existing enemy cap and burst cue. Boss death enters a 1.05 s victory beat (combat frozen, relief banner/music, soft camera focus toward kill point, HUD updated) before the result modal; freed-boss handles are validity-checked. Pre-boss sector surges enter at 28 s then every 46 s with three trait-themed archetypes (balanced trio, heavy rushers, toxic pair+harrier, elite warband) announced by banner, subtitle, low cue and small kick, gated by `max_enemies`. Weapon level 5 unlocks named masteries with behavior bonuses (pierce, extra pellet, velocity, burn/blast, slow/freeze, chain/damage) shown on camp cards/briefing with brighter captured accent energy. Cinder Foundry, Reactor Core and Drowned Relay each stage four synchronized sector hazards (slag/coolant/brine vents, shared PBR grate, 1.25 s warning ring with rotating tick crown, 0.32 s eruption column, 1.7 m radius, 12×difficulty damage, disabled on run end). Stage accent now also drives arena light-pool decals, street-light pools and mast lamps; Reactor Core non-boss enemies use a magenta/violet palette with stronger rim/fill emission so they separate from the green floor, and survivor armor edges have stronger accent emission. Branch is pushed to `origin/feat/zombie-waves-parity` with no PR opened.
- **Local verification (2026-12-19)**: 64/64 headless Godot tests and 5/5 render tests pass; disposable functional probes cover loadout, profile sanitize, meta rewards, camp flow, boss/run loop and offline salvage. Authentic 720×1280 renders were reviewed for camp, three stage moods, both survivors, upgrade choices and game over.

## Remaining blockers
- PR #425 and #426 individually passed 8/8 checks and are merged. Inspect the combined main snapshot separately; main push itself has no check run attached.
- `feat/zombie-waves-parity` is pushed to `origin/feat/zombie-waves-parity` and locally verified; no PR has been opened and it is not merged.
- **No signed-off physical Android Mobile/Vulkan capture, FPS/p95/hitches, touch or sustained thermal session**; Linux renderer and emulator smoke are insufficient.
- High-end rigged hero and enemy meshes/animations remain visually below the user's premium AAA target; the new industrial glTF strengthens the environment only. Camp, stage palettes and survivor accents improve coherence, but characters, bosses and the arena layout are still shared low-poly assets.
- Play Billing real licensed purchases/refunds, process-death on phone and closed-test Play Store gates remain unresolved (#14, #16, #17).

## Priorities
- Review, push and merge `feat/zombie-waves-parity` after checking the combined branch on CI, preserving the verified camp/loop and portrait contracts.
- Preserve verified imported 3D/reactor and skinned impact improvements while moving to real-phone visual/gamefeel QA.
- Run `tools/android/godot_capture_physical_qa.sh` on representative physical mobile Vulkan hardware, review frame pacing, temperature and actual rendered legibility.
- Improve licensed and truly high-fidelity rigged 3D models, animations and non-repetitive visual design within measured device budgets.
- Close Play Store release/lifecycle and account-backed billing gates.

## Validation
- #424 merged after 8/8 checks and existing Godot integration tests.
- #425 and #426 both passed 8/8 CI and were merged. Real 1280×720 Godot render and pressure visual gate passed on each branch independently; combined main has no new CI check run yet.
- Local branch `feat/zombie-waves-parity`: `python3 /opt/data/tools/dz_ci_run.py --jobs 4` -> 64/64 PASS; render suite 5/5 PASS; camp/loop/offline/loadout/save/meta/upgrade probes -> OK; reviewed 720×1280 camp tabs (stages/survivors/weapons), stage ambiances with bloom/floor tint, per-weapon gameplay crops, boss variant sheet and kill-chain HUD.
- Screenshots from Linux Godot and Android emulator must not be represented as physical-device fidelity or AAA certification.

## Last verified
- 2026-12-19

<!-- AUTO:START -->
## Automatic repository state

Generated: 2026-12-21T23:12:01Z

### Git
- Branch: `main`
- Head: `2e7d35466b52`
- Commit date: 2026-12-21T23:11:25Z
- Commit: fix(assets): restore reactor glTF and stop auto-promotion deleting non-GLB files
- Tracked files: 1310

### Recently changed files
- `.github/workflows/build-industrial-kit.yml`
- `play/store/RELEASE_READINESS.md`
- `play/store/VISUAL_APPROVAL.md`
- `play/store/phone-screenshots/01-first-playable.png`
- `play/store/phone-screenshots/02-midrun-pressure.png`
- `play/store/phone-screenshots/03-boss-encounter.png`
- `play/store/phone-screenshots/04-upgrade-choice.png`
- `play/store/phone-screenshots/05-run-end.png`
- `godot/assets/generated/industrial/REACTOR_ASSET.md`
- `godot/assets/generated/industrial/SHA256SUMS.txt`
- `godot/assets/generated/industrial/dz_bulkhead_panel.glb`
- `godot/assets/generated/industrial/dz_cargo_crate.glb`
- `godot/assets/generated/industrial/dz_emergency_light_bar.glb`
- `godot/assets/generated/industrial/dz_filtration_reactor.gltf`
- `godot/assets/generated/industrial/dz_floor_grate.glb`
- `godot/assets/generated/industrial/dz_floor_hatch.glb`
- `godot/assets/generated/industrial/dz_hazard_bollard.glb`
- `godot/assets/generated/industrial/dz_pipe_rack.glb`
- `godot/assets/generated/industrial/dz_service_pillar.glb`
- `godot/assets/generated/industrial/dz_utility_cabinet.glb`

### Project signals
- `build.gradle`
- `settings.gradle`

> Generated by dbrckk/repo-standards. Keep manual priorities and blockers outside the AUTO markers.
<!-- AUTO:END -->
