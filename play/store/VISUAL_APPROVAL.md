# Deadline: Zero — Play visual approval evidence

Visual review of the generated Google Play candidates for runtime commit:

`c2cd83b260a57aafb73e3b9caf178e44497366d0` (main runtime commit with career milestones)

## CI evidence

Workflow: `Godot Play Screenshots`

Run: `50938460481`

### Gameplay screenshot artifact

- Artifact ID: `17497646388`
- Name: `deadline-zero-play-screenshot-candidates-c2cd83b260a57aafb73e3b9caf178e44497366d0`
- SHA-256 digest: `8df835afa95f84f28ef3a81749d569dd62953887c89d65f48a520c820353e6b2`
- Contains five real 1080×1920 portrait runtime screenshots (opaque RGB).

### Branding artifact

- Artifact ID: `17497505865`
- Name: `deadline-zero-play-branding-candidates-c2cd83b260a57aafb73e3b9caf178e44497366d0`
- SHA-256 digest: `d846b809f994b27f39b9c240225a45de9f49a64b8867fb4115bc4db8d120fb7c`
- Contains the 512×512 icon candidate and 1024×500 feature-graphic candidate.

## Promoted Store file hashes

- `play/store/icon.png` — `33c8672a1aba92ad981322e8d43c389fcca7e611cb3661673470ae21915e023b`
- `play/store/feature-graphic.png` — `977a3499df267912cda77223ca9509598810a4bd304747070ec3a0d41c6f43d`
- `play/store/phone-screenshots/01-first-playable.png` — `82b32818049d6cca32101b4bb2fc4fb2b9d583dd6f72211e8728d30929b98d6f`
- `play/store/phone-screenshots/02-midrun-pressure.png` — `582ec626fe6661ee1143dbf25ccb58a02523ee3630272e363341150f7bc78391`
- `play/store/phone-screenshots/03-boss-encounter.png` — `cb4e3877f6ebc93c19259b88f97597ff3c70ef2615e78d31aac618e996e977c1`
- `play/store/phone-screenshots/04-upgrade-choice.png` — `60d491240610cb5908801754e89596f6f24c04a909ff3f8a8dec20fd36fc97d7`
- `play/store/phone-screenshots/05-run-end.png` — `6c9816f3dc0b06b48d2e9548030f7f53dba720e04b3447b72dce59c282d076f9`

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
