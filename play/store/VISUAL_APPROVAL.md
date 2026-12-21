# Deadline: Zero — Play visual approval evidence

Visual review of the generated Google Play candidates for runtime commit:

`7095053e70e07d64638458d7b725c3fa0aff3d19` (main, post-merge Godot release candidate)

## CI evidence

Workflow: `Godot Play Screenshots`

Run: `50920530239`

### Gameplay screenshot artifact

- Artifact ID: `17488518055`
- Name: `deadline-zero-play-screenshot-candidates-7095053e70e07d64638458d7b725c3fa0aff3d19`
- SHA-256 digest: `4ec58665b7da892c1efa6d42ed1672211c23cd33e2c7211d341f08393992d689`
- Contains five real 1080×1920 portrait runtime screenshots (opaque RGB).

### Branding artifact

- Artifact ID: `17487774483`
- Name: `deadline-zero-play-branding-candidates-7095053e70e07d64638458d7b725c3fa0aff3d19`
- SHA-256 digest: `9f958516aab6680404fd7a8dc01d8a2675a1a6d730a350d6354fbb476bad48f5`
- Contains the 512×512 icon candidate and 1024×500 feature-graphic candidate.

## Promoted Store file hashes

- `play/store/icon.png` — `33c8672a1aba92ad981322e8d43c389fcca7e611cb3661673470ae21915e023b`
- `play/store/feature-graphic.png` — `977a3499df267912cda77223ca9509598810a4bd304747070ec3a0d41c6f43d`
- `play/store/phone-screenshots/01-first-playable.png` — `f2afd97225802821045bda2d7f693464313d7a76f1ad4041f15e7b36f3d46daa`
- `play/store/phone-screenshots/02-midrun-pressure.png` — `df0f08bf8ab28ace62c3c28bd063e8998e79e658c93b5346234ae1ed08c0471e`
- `play/store/phone-screenshots/03-boss-encounter.png` — `439f3f094a796cb952d37fe8f87eb60bfd62f547fe9d31509e05a7843bff74e2`
- `play/store/phone-screenshots/04-upgrade-choice.png` — `56ed4460e3803f2e063fbc7d836c56ce65711c523ce8cdfef4b6025d1f214d9c`
- `play/store/phone-screenshots/05-run-end.png` — `8aebe644a4c904849acc9733f02dd7aa4e93bb38d99cab4bca407ef69922d5f2`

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
4. **Upgrade choice — approved.** Three upgrade cards and their icons/details are readable in the portrait layout.
5. **Run end — approved.** `SIGNAL LOST` result hierarchy, run summary and `REDEPLOY` / `RETURN TO CAMP` actions are visible.

## Promotion rule

These visuals are approved as the Store source set for the exact runtime commit above. If later runtime changes alter any screenshot or branding scene, regenerate and re-approve on the final commit before uploading to Play Console.

## Remaining manual Store action

The approved files above are present in `play/store/` and still need to be uploaded to Play Console with the signed AAB from the exact final commit. Approval does not imply that the Play Console upload has already occurred.
