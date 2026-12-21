# Deadline: Zero — Play visual approval evidence

Visual review of the generated Google Play candidates for runtime commit:

`2577994772e8b82340291e8763c1a03ddbe70a2f` (main runtime commit with one-per-run upgrade reroll)

## CI evidence

Workflow: `Godot Play Screenshots`

Run: `50924137642`

### Gameplay screenshot artifact

- Artifact ID: `17491800194`
- Name: `deadline-zero-play-screenshot-candidates-2577994772e8b82340291e8763c1a03ddbe70a2f`
- SHA-256 digest: `74c7db528b5bf64882d6cfa315e13e3978f4204953dc28d90adcf3d8a6f9ec4a`
- Contains five real 1080×1920 portrait runtime screenshots (opaque RGB).

### Branding artifact

- Artifact ID: `17490549639`
- Name: `deadline-zero-play-branding-candidates-2577994772e8b82340291e8763c1a03ddbe70a2f`
- SHA-256 digest: `017ecf8fab481aec569dc99b33525c271a0675539799a5b19d0d7539263b511c`
- Contains the 512×512 icon candidate and 1024×500 feature-graphic candidate.

## Promoted Store file hashes

- `play/store/icon.png` — `33c8672a1aba92ad981322e8d43c389fcca7e611cb3661673470ae21915e023b`
- `play/store/feature-graphic.png` — `977a3499df267912cda77223ca9509598810a4bd304747070ec3a0d41c6f43d`
- `play/store/phone-screenshots/01-first-playable.png` — `95a810873e5a65e97d3e88a73b47eb66c49427425ac7bea81dfc88f7fe8453c7`
- `play/store/phone-screenshots/02-midrun-pressure.png` — `b81d30037aa96a36dc988ce617830a75be83777554ff73e453e8a218f0d40b48`
- `play/store/phone-screenshots/03-boss-encounter.png` — `6192bf826df773100cbd21c79d01944b1c47d8b1765a60ae669fb50c677060a2`
- `play/store/phone-screenshots/04-upgrade-choice.png` — `68ffe9ad18283797ba27693c0b14d4f1552ffb8a0777a8abfae297d9f65f9e49`
- `play/store/phone-screenshots/05-run-end.png` — `58913f521c826779cb684b4c682cf2c34b994f0d6872feea9f6a2f52f91421aa`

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
