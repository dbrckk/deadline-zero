# Repository agent instructions

## Shared development policy — 88 validated rules (2026-10-09)

The project adopts the [88-rule standard](https://github.com/dbrckk/repo-standards/blob/db2f86657ada74a0561e07189f9942d6b66ebb4a/standards/88-rules.md), the [operational agent skill](https://github.com/dbrckk/repo-standards/blob/db2f86657ada74a0561e07189f9942d6b66ebb4a/skills/repo-excellence-88/SKILL.md), and the [educational wiki](https://github.com/dbrckk/repo-standards/blob/db2f86657ada74a0561e07189f9942d6b66ebb4a/docs/WIKI-88.md). Read the relevant parts before substantial work and apply conditional rules only where appropriate.

**Owner preference: do not create new unit tests.** Existing tests may be run for diagnostics; prioritize real functional and integration verification, lint, build, and reproducible checks. Never claim an unexecuted check passed.

Preserve repository-specific constraints and authorized scope. The pinned policy commit above governs the 88 rules; `.repo-standards.yml` continues to configure existing repository intelligence and reusable workflows independently. Do not change workflow refs merely to adopt these rules.


This repository adopts shared standards from `dbrckk/repo-standards` at the release recorded in `.repo-standards.yml`.

Before substantial work:
1. Read the central `AGENTS.md` and relevant standards at the configured ref.
2. Read `.ai/session-state.json` when present.
3. Read `.ai/project-state.md`.
4. Read `.ai/brain/hotset.json`.
5. Read `.ai/brain/context-manifest.json` and only the relevant `.ai/brain/context/<area>.json` packet.
6. Read `.ai/brain/graph-index.json` and the relevant `.ai/brain/graph-shards/<area>.json` when dependency routing matters.
7. Use `.ai/brain/reverse-deps.json` for upstream/downstream file impact.
8. Read `.ai/brain/impact.json` and `.ai/brain/selected-tests.json`.
9. Read `.ai/brain/references.json` and `.ai/brain/symbol-dependencies.json` only when symbol routing requires them.
10. Read `.ai/change-impact.md` and `.ai/architecture.json` when broader structure is needed.
11. Read `.ai/brain/summary.md`, `.ai/brain/incremental-state.json`, and `.ai/brain/capabilities.json` when index freshness/capabilities matter.
12. If ast-grep enrichment is available, route named symbols through `.ai/brain/ast-routing.json` and one `.ai/brain/ast-symbols/<initial>.json` shard.
13. Fall back to `.ai/brain/lookup.json` when AST routing is unavailable or insufficient.
14. Use `.ai/brain/code-graph.json` and `.ai/brain/imports.json` for cross-module context.
15. Read `.ai/dependency-map.json` when dependency context matters.
16. Read `.ai/commands.json`, `.ai/ci-status.md`, and security signals when relevant.
17. Read `.ai/repo-health.md`.
18. Use `.ai/index.md` and segmented maps only if bounded context is insufficient.
19. Read `.ai/repo-map.md` only as a final broad-context fallback.
20. Fetch only task-relevant source files or line ranges.

Repository-specific rules:
- Preserve existing architecture and public interfaces unless the task requires a change.
- Prefer the smallest coherent change.
- Prefer targeted functional or integration checks; existing selected tests may be run as diagnostics, but do not create new unit tests. Expand validation when impact is ambiguous.
- Treat hotset/context packets and graph shards as routing hints, not authoritative source.
- Verify reference/dependency/impact/AST hits against authoritative source before editing.
- Treat security signals and static graph edges as heuristics, not proof.
- Never reproduce suspected secret values.
- Update manual project-state sections when status, blockers, or next priority materially changes.
- Maintain `.ai/session-state.json` for substantial multi-turn work so a later "Continue" can resume without reconstructing the repository.

## Local Android build & test (Hermes host)

- Toolchain pinned to CI: **Unity 6000.0.40f1** (`~/Unity/Hub/Editor/6000.0.40f1/Editor/Unity`, Android Build Support + embedded SDK/NDK), **Godot 4.7.2** (`/usr/local/bin/godot`; export templates `4.7.2.stable` installed; Godot 4.8 kept as `godot-4.8`), **Blender 4.5.18** (`/usr/local/bin/blender` → `/opt/blender-4.5.18-linux-x64/blender`; 5.3 kept as `blender-5.3`).
- Standalone Android SDK for Godot/CLI: `/root/Android/Sdk` (platform-tools 37.0.3, build-tools 35.0.0, platforms;android-35, emulator 37.3.10). Keep it separate from Unity's embedded SDK. `ANDROID_HOME` / `ANDROID_SDK_ROOT` are exported from `/etc/profile.d/android.sh`. JDK 17: `/usr/lib/jvm/java-17-openjdk-amd64`. Godot editor settings: `~/.config/godot/editor_settings-4.7.tres`.
- **No `/dev/kvm` on this host**: local x86_64 emulator/AVD is unusable. Test on a physical phone over USB (`adb devices`; `android-pilot` + `glance`) or in the GitHub Actions emulator workflows. Debug keystore: `~/.android/debug.keystore` (alias `androiddebugkey`, store/key pass `android`).
- Local Unity build:
  - CI/dev APK: `export PATH=$HOME/.local/bin:$PATH; export DZ_SCRATCH=/root/.hermes/cache/scratch/unity; bash tools/unity/build_local.sh`
  - Test APK: prefix `DZ_BUILD_METHOD=DeadlineZero.EditorTools.DzAndroidBuild.BuildTest`
  - Art gate: `python3 tools/assets/audit_art_v3.py`
- Godot headless checks mirror `.github/workflows/godot-verify.yml` (Godot 4.7.2, `--headless --path godot --script res://tests/...`).
- `.hermes/` (plan-mode plans) is local-only and gitignored; never commit it.
