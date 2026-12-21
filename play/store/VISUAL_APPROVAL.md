# Deadline: Zero — Play visual approval evidence

Visual review of the generated Google Play candidates for runtime commit:

`2e7d35466b52cdd2a1551f2c571197f2df2f9e29` (main runtime commit; PR #428 merged as dfe3cd2d, industrial-kit auto-commit reverted to restore the verified reactor glTF)

## CI evidence

Workflow: `Godot Play Screenshots`

Run: `50922381750`

### Gameplay screenshot artifact

- Artifact ID: `17488469310`
- Name: `deadline-zero-play-screenshot-candidates-2e7d35466b52cdd2a1551f2c571197f2df2f9e29`
- SHA-256 digest: `aa83644e057497c867da5d24682b1a777261a1f138aeb935ea79c4f5773ee10a`
- Contains five real 1080×1920 portrait runtime screenshots (opaque RGB).

### Branding artifact

- Artifact ID: `17489302848`
- Name: `deadline-zero-play-branding-candidates-2e7d35466b52cdd2a1551f2c571197f2df2f9e29`
- SHA-256 digest: `dc4dc61463809571f162b6406847f134feabfad8baeda20d88abb2ab1ab9d3af`
- Contains the 512×512 icon candidate and 1024×500 feature-graphic candidate.

## Promoted Store file hashes

- `play/store/icon.png` — `33c8672a1aba92ad981322e8d43c389fcca7e611cb3661673470ae21915e023b`
- `play/store/feature-graphic.png` — `977a3499df267912cda77223ca9509598810a4bd304747070ec3a0d41c6f43d`
- `play/store/phone-screenshots/01-first-playable.png` — `b025d1fb2d44742fc2030173d46298a9ac162fc5451c34a5bdce4e16247bff6f`
- `play/store/phone-screenshots/02-midrun-pressure.png` — `731f6d914fed5a52993a774f8ddba58d415c7906b5b01fa1bbb527889d510222`
- `play/store/phone-screenshots/03-boss-encounter.png` — `a469c16d3e6a98a5dc5447f947855ccf0a1bcea3540bc74e24f51192c76362e9`
- `play/store/phone-screenshots/04-upgrade-choice.png` — `2340a1b87234354a2bfa9f4cd99c194001784fa09139b80d83f6975aba4723e0`
- `play/store/phone-screenshots/05-run-end.png` — `b192017f3a240082716d15e84f69c575479623ce242af56ab808e59818e13c77`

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
