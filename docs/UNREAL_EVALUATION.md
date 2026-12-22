# Unreal Engine 5 evaluation gate (conditional, not started)

Status: **not started — requires an explicit owner decision and a machine with
Unreal Engine 5, Android NDK, a GPU and at least 100 GB free**. This container
has no Unreal install, no NVIDIA GPU and ~7.6 GB free on `/opt/data`.

## Go / No-Go criteria for a throwaway Android portrait vertical slice

Build in an isolated `ue5-spike/` branch or repository; never migrate `godot/`
directly.

| Criterion | Target |
| --- | --- |
| Slice content | 1 arena, 1 survivor, 1 enemy archetype, 10 simultaneous enemies, 1 boss |
| Android package | arm64-v8a AAB < 150 MB |
| Frame pacing | p95 < 33 ms on the chosen physical target phone |
| CI build time | < 30 minutes on the chosen CI hardware |
| Asset reuse | >= 60% of authored Blender/GLB/PBR/audio assets reusable via glTF/FBX + WAV |
| Porting estimate | explicit C++/Blueprint/UMG/input/audio/CI estimate vs the 64-test GDScript stack |

If any hard criterion fails (especially p95, AAB size or a credible porting
estimate), stay on Godot 4.7.2 and continue the production art pipeline in
`docs/ART_PIPELINE_V2.md`.

## Non-goals

- No Lumen/Nanite dependence for mid-range Android.
- No deletion or freeze of the Godot lane before the UE slice and physical QA pass.
- No claim that Unreal alone creates a professional look; authored characters,
  materials, lighting, animation and audio remain the main cost.
