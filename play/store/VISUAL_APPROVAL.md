# Deadline: Zero — Play visual approval evidence

Visual review of the generated Google Play candidates for runtime commit:

`a33b17d7da67f1fb5a53cdc1350428ab9edfe82f` (main runtime commit with second wind, boss phase break, sector weather, evolution aura, daily contract, hero codex and tutorial)

## CI evidence

Workflow: `Godot Play Screenshots`

Run: `50934974320`

### Gameplay screenshot artifact

- Artifact ID: `17495007872`
- Name: `deadline-zero-play-screenshot-candidates-a33b17d7da67f1fb5a53cdc1350428ab9edfe82f`
- SHA-256 digest: `bfd1a530c1119e5ace3f70e3a9487d3e4b2e129bb62abaebeeb8beaaeb16a102`
- Contains five real 1080×1920 portrait runtime screenshots (opaque RGB).

### Branding artifact

- Artifact ID: `17494968044`
- Name: `deadline-zero-play-branding-candidates-a33b17d7da67f1fb5a53cdc1350428ab9edfe82f`
- SHA-256 digest: `8429c5f97738210c8fc9d850df9120a62aea39bfa0178d62bfb961d0eedac246`
- Contains the 512×512 icon candidate and 1024×500 feature-graphic candidate.

## Promoted Store file hashes

- `play/store/icon.png` — `33c8672a1aba92ad981322e8d43c389fcca7e611cb3661673470ae21915e023b`
- `play/store/feature-graphic.png` — `977a3499df267912cda77223ca9509598810a4bd304747070ec3a0d41c6f43d`
- `play/store/phone-screenshots/01-first-playable.png` — `c76bae7c694d408035851649ebc037403042c825108c834bad7d73a0ec2c436f`
- `play/store/phone-screenshots/02-midrun-pressure.png` — `7d2d1f41a626e1d0d925f47207b73cbb95511103cec97f3494f010f9f6fdf6d6`
- `play/store/phone-screenshots/03-boss-encounter.png` — `3b7752380e5278653d3e9dc93710599331496d7d47826364a9fd9cd85751e993`
- `play/store/phone-screenshots/04-upgrade-choice.png` — `70e02b36a90e84ccafb773026134281907170f0c7ce698f93a84b8a7eb2e614b`
- `play/store/phone-screenshots/05-run-end.png` — `8c5ccbf924a6c7f49dcb8833494e541aee03c3ec2330694ec76381d64b9d6d48`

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
