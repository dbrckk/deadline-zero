# Deadline: Zero — Play visual approval evidence

Visual review of the generated Google Play candidates for runtime commit:

`0448ac85a2d8a75c8c9091bd42453f600bd3155e` (main runtime commit with per-sector threat tiers)

## CI evidence

Workflow: `Godot Play Screenshots`

Run: `50937055431`

### Gameplay screenshot artifact

- Artifact ID: `17496107614`
- Name: `deadline-zero-play-screenshot-candidates-0448ac85a2d8a75c8c9091bd42453f600bd3155e`
- SHA-256 digest: `37cd8c275720559097467e8b9d0eb77b5f1b86ccde17d15e1d28022dd371caf7`
- Contains five real 1080×1920 portrait runtime screenshots (opaque RGB).

### Branding artifact

- Artifact ID: `17495608968`
- Name: `deadline-zero-play-branding-candidates-0448ac85a2d8a75c8c9091bd42453f600bd3155e`
- SHA-256 digest: `f7aecd99a464f3850503e1490ee3f4d63084b5108d843f08d092faadd4c97468`
- Contains the 512×512 icon candidate and 1024×500 feature-graphic candidate.

## Promoted Store file hashes

- `play/store/icon.png` — `33c8672a1aba92ad981322e8d43c389fcca7e611cb3661673470ae21915e023b`
- `play/store/feature-graphic.png` — `977a3499df267912cda77223ca9509598810a4bd304747070ec3a0d41c6f43d`
- `play/store/phone-screenshots/01-first-playable.png` — `631f3166aa3890ee320ac1ed4c7e1e7492c91e3df093c6610e970403e0b04ee5`
- `play/store/phone-screenshots/02-midrun-pressure.png` — `0635881047b87bd3164c9f1be8f5692806d6cefbae0a9992b25a6dde196cfe3f`
- `play/store/phone-screenshots/03-boss-encounter.png` — `23f4c6356622f83cba704584a185fb87ea3d1429fa318662e836828c677fe7c7`
- `play/store/phone-screenshots/04-upgrade-choice.png` — `02d45d6bd2cccce2a09067accc5518c3701024877124ae756196213594488b6c`
- `play/store/phone-screenshots/05-run-end.png` — `df9b16e103774a36425dad9c9d617c92a6c6aa51550d007257423f3b948cdafb`

## Visual review

### Icon candidate — approved as Store source

- Strong cyan/orange silhouette at small size.
- No text dependency.
- Clear shield/lightning identity.
- Dark background gives reliable edge contrast.
- Consistent with the authored Android launcher identity.

### Feature graphic — approved as Store source

- Product name and `SURVIVE THE QUARANTINE` tagline are readable.
- Player-versus-horde composition uses actual authored game characters rather than unrelated marketing art.
- Cyan/orange lighting matches the in-game visual language.
- No ranking, award, price, download-count, or unavailable-feature claims.

### Gameplay screenshots — portrait 1080×1920

1. **First playable — approved.** Real arena, readable HUD, player/enemy silhouettes and projectile readability in portrait.
2. **Mid-run pressure — approved.** Mixed archetypes, telegraphed attacks, damage numbers and close-pressure combat remain readable.
3. **Boss encounter — approved.** Revenant Prime stays readable below the boss panel; health bar and phase notches are visible.
4. **Upgrade choice — approved.** Three upgrade cards, their icons/details and the `REROLL // 1 LEFT` button are readable in the portrait layout.
5. **Run end — approved.** `SIGNAL LOST` result hierarchy, run summary and `REDEPLOY` / `RETURN TO CAMP` actions are visible.

## Promotion rule

These visuals are approved as the Store source set for the exact runtime commit above. If later runtime changes alter any screenshot or branding scene, regenerate and re-approve on the final commit before uploading to Play Console.

## Remaining manual Store action

The approved files above are present in `play/store/` and still need to be uploaded to Play Console with the signed AAB from the exact final commit. Approval does not imply that the Play Console upload has already occurred.
