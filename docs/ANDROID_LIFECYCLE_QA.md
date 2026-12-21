# Android lifecycle and process-recreation QA — Godot runtime

Use the exact release build (`com.deadlinezero.game`) installed from Google Play internal testing, or the debug APK (`com.deadlinezero.godot`) for diagnostic comparison. Record device model, Android version, package, versionCode, commit SHA and result for each case.

## Persistence contract

Local game progress must survive backgrounding, Activity recreation and OS process death:

- scrap;
- cleared sectors and selected sector;
- unlocked survivors and weapons, levels and masteries;
- field workshop ranks;
- per-sector best runs and clear ranks;
- audio and comfort settings (`user://deadline-zero-settings.cfg`).

An active combat run is intentionally ephemeral. The game does not serialize enemy/projectile/world state. After OS process death the next launch must start at the safe camp/menu state using the last durable profile (`user://deadline-zero-profile.json`); the interrupted run must not be settled, rewarded, duplicated or partially resumed.

## Physical-device smoke matrix

Before each case record scrap, cleared sectors, selected sector/hero/weapon, hero/weapon levels, workshop ranks, best run records and settings values.

### 1. Cold start from persisted profile

1. Make a visible durable progression change (buy/upgrade something or clear a sector) and return to camp.
2. Force-stop the app.
3. Relaunch.
4. Verify all recorded values are unchanged.

### 2. Background / foreground

1. Start from camp and record durable values.
2. Background the app for at least 30 seconds.
3. Resume it.
4. Verify the current screen is usable, audio resumes once, and durable values are unchanged.

### 3. Activity recreation

1. Enable Developer options > Don't keep activities, or use an equivalent path.
2. Navigate through camp tabs and start a run.
3. Verify the app returns to a safe usable state without duplicate rewards, stuck audio, or corrupted profile data.

### 4. Process death while in a run

1. Record durable account values.
2. Start a run and earn only run-local progress; do not finish the run.
3. Kill the app process from Android/ADB/Developer options.
4. Relaunch.
5. Verify the app starts at the safe camp state.
6. Verify the interrupted run produced no settlement reward, duplicate reward, stage clear or record entry.
7. Verify previously durable values remain intact.

### 5. Process death immediately after completed settlement

1. Complete a run and reach the result screen.
2. Immediately kill the process.
3. Relaunch.
4. Verify the completed settlement exists exactly once: no lost reward and no duplicate reward.

### 6. Settings persistence

1. Change master/SFX/music volume, haptics, reduced flashes, camera shake and hit stop.
2. Force-stop and relaunch.
3. Verify every control keeps its value and the visible effects respect it (reduced flashes suppresses flashes, hit stop disabled clears freeze, camera shake disabled clears kick, haptics disabled suppresses vibration).

### 7. Rotation and edge-to-edge

1. Confirm the game locks to sensor portrait and does not rotate into landscape.
2. Confirm the HUD, pause/settings overlay and touch controls remain usable with edge-to-edge insets.

## Pass criteria

- Durable local progress survives all supported transitions without loss or duplication.
- An interrupted active run is discarded safely without settlement.
- A completed run settlement persists exactly once.
- No startup crash, ANR, corrupted-profile reset or stuck audio occurs.
- Portrait lock and touch targets remain usable on the smallest supported phone display.

There are no ads, purchases, accounts, cloud save or Play Games in the current Godot release; do not test legacy libGDX purchase/ad cases on this build.
