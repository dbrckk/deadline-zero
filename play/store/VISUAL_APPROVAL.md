# Deadline: Zero — Play visual approval evidence

Visual review of the generated Google Play candidates for runtime commit:

`dfe3cd2d49e1f80fb7906cc8e22b03031a9f9b81` (main, PR #428 merge; industrial kit revert restores verified runtime assets)

## CI evidence

Workflow: `Godot Play Screenshots`

Run: `50919698804`

### Gameplay screenshot artifact

- Artifact ID: `17489740678`
- Name: `deadline-zero-play-screenshot-candidates-dfe3cd2d49e1f80fb7906cc8e22b03031a9f9b81`
- SHA-256 digest: `20f000eea79df3043235f5df357496840313c0ffa8b5c25db8139f55e26c5c83`
- Contains five real 1080×1920 portrait runtime screenshots (opaque RGB).

### Branding artifact

- Artifact ID: `17489696643`
- Name: `deadline-zero-play-branding-candidates-dfe3cd2d49e1f80fb7906cc8e22b03031a9f9b81`
- SHA-256 digest: `1469ac8baebc0f22faf5c495bddadb7476449e23ef9e075a152aaa3e6ece622`
- Contains the 512×512 icon candidate and 1024×500 feature-graphic candidate.

## Promoted Store file hashes

- `play/store/icon.png` — `33c8672a1aba92ad981322e8d43c389fcca7e611cb3661673470ae21915e023b`
- `play/store/feature-graphic.png` — `977a3499df267912cda77223ca9509598810a4bd304747070ec3a0d41c6f43d`
- `play/store/phone-screenshots/01-first-playable.png` — `d2ca92dabc1558d11457e5f1929c8433e8ad9365589c69bcfa3208105f864dba`
- `play/store/phone-screenshots/02-midrun-pressure.png` — `508926cdf83359a46417bb0d266b87452add63e74c4a0b8a50b8dd1217edd110`
- `play/store/phone-screenshots/03-boss-encounter.png` — `dadb1c14e1e9a360023598ebf19e6da7b2272dd367b03826ed84fbc17e7bb3b6`
- `play/store/phone-screenshots/04-upgrade-choice.png` — `7da421e6667e3fa6e63305ee4e2a0baa7f7f294a136f1c778647d2f69a68ff38`
- `play/store/phone-screenshots/05-run-end.png` — `97f3ac76cfc10cb4467ff2530e7dc8f8640a21b5d69266706ac5fb06b609717a`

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
