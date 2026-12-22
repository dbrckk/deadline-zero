# Deadline: Zero — Play visual approval evidence

Visual review of the generated Google Play candidates for runtime commit:

`7aab23a892eaede69efe50562705aa73e0e0b1d0` (main runtime commit with field cache supply drops)

## CI evidence

Workflow: `Godot Play Screenshots`

Run: `50941403311`

### Gameplay screenshot artifact

- Artifact ID: `17497906976`
- Name: `deadline-zero-play-screenshot-candidates-7aab23a892eaede69efe50562705aa73e0e0b1d0`
- SHA-256 digest: `eec73abea54add6c4743d44316a60980bd4277cc2078ef638bbac3c1b5957217`
- Contains five real 1080×1920 portrait runtime screenshots (opaque RGB).

### Branding artifact

- Artifact ID: `17496938912`
- Name: `deadline-zero-play-branding-candidates-7aab23a892eaede69efe50562705aa73e0e0b1d0`
- SHA-256 digest: `4b00762d989d8a8c606aa6af858332fe2c073764caec3f3615e71f23c0f9b049`
- Contains the 512×512 icon candidate and 1024×500 feature-graphic candidate.

## Promoted Store file hashes

- `play/store/icon.png` — `33c8672a1aba92ad981322e8d43c389fcca7e611cb3661673470ae21915e023b`
- `play/store/feature-graphic.png` — `977a3499df267912cda77223ca9509598810a4bd304747070ec3a0d41c6f43d`
- `play/store/phone-screenshots/01-first-playable.png` — `06538968294aa377e30a1c04e1bed0af31949861521e388471f10f7c76933a66`
- `play/store/phone-screenshots/02-midrun-pressure.png` — `013e5e757fc6ea743f115b905db760750e47a395a422fcf855c28e3f15bf6d64`
- `play/store/phone-screenshots/03-boss-encounter.png` — `b158da4457cb44274b723310d33ae28ad49b94613589f2ea5ee0b38c21d64146`
- `play/store/phone-screenshots/04-upgrade-choice.png` — `461fc04f320f1118b3c816facd1fd7e1ed491efeceb2be40e8fe45b973fd10dc`
- `play/store/phone-screenshots/05-run-end.png` — `22193fabf01758df4af1e3ed09c62524c2a5fe59751ad53a950c192bf767aa9d`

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
