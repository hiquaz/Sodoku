# Capybara Theme - Screen Asset Inventory

Target reference resolution: `1080 x 1920`, portrait.

All sprites listed below are individual PNG files with an ARGB channel and transparent corners. Keep labels and level numbers in TextMeshPro unless a baked logo is explicitly required.

## Mockups

- `Mockups/Screens/Home_Mockup.png`
- `Mockups/Screens/LevelSelect_Mockup.png`
- `Mockups/Popups/LevelComplete_Mockup.png`
- `Mockups/Popups/LevelFailed_Mockup.png`
- `Mockups/Popups/SettingsPopup_Mockup.png`

## Shared sprites

- `Sprites/Common/popup_panel_large.png`: reusable body for result and settings popups; may also back the Level Select list.
- `Sprites/Common/button_primary_green_base.png`: Play, Next Level and Resume.
- `Sprites/Common/button_secondary_cream_base.png`: Levels and secondary actions.
- `Sprites/Common/button_round_orange_base.png`: round navigation button base.
- Existing `Sprites/button_home_base.png` and `Sprites/button_settings_base.png`: Home and Settings navigation.
- Existing star and heart sprites remain the canonical score/life indicators.

## Popup sprites

- `Sprites/Popups/capybara_complete.png`
- `Sprites/Popups/capybara_failed.png`
- `Sprites/Popups/capybara_settings_peek.png`
- `Sprites/Popups/icon_replay.png`
- `Sprites/Popups/icon_close.png`
- `Sprites/Popups/icon_music.png`
- `Sprites/Popups/icon_sound.png`
- `Sprites/Popups/icon_next.png`
- `Sprites/Popups/icon_heart_broken_empty.png`
- `Sprites/Popups/toggle_on.png`
- `Sprites/Popups/toggle_off.png`

## Home sprites

- `Sprites/Home/logo_capybara_puzzle.png`: the only baked-text element.
- `Sprites/Home/capybara_home_hero.png`
- `Sprites/Home/icon_daily_reward.png`
- Reuse the shared green and cream button bases; render `PLAY`, `LEVELS` and `DAILY REWARD` with TextMeshPro.

## Level Select sprites

- `Sprites/LevelSelect/level_card_complete_base.png`
- `Sprites/LevelSelect/level_card_current_base.png`
- `Sprites/LevelSelect/level_card_locked_base.png`
- `Sprites/LevelSelect/icon_lock.png`
- Reuse `Sprites/Popups/icon_next.png` as the current-level play indicator.
- Render level numbers and `SELECT LEVEL` with TextMeshPro; compose star ratings from the existing star sprites.

## AI generation prompt summary

Use the `ui-mockup` prompt family for full screens and `stylized-concept` for isolated game UI sprites. Match the established warm cream, peach, caramel, mint and tangerine palette; soft painted 3D bevels; rounded silhouettes; chocolate-brown typography; original capybaras with round ears, broad muzzles and no feline traits. Require one asset per image, genuine transparent alpha, no simulated checkerboard, no scenery, no watermark, and no extra objects.

## Environment backgrounds

- `Backgrounds/background_home_1080x1920.png`: full-bleed Home room without UI, mascot, rug or foreground props.
- `Backgrounds/background_gameplay_1080x1920.png`: full-bleed Gameplay room with a quiet center for the board and status UI.

## Home decorations

- `Sprites/Decorations/Home/decor_rug_cream.png`
- `Sprites/Decorations/Home/decor_orange_basket.png`
- `Sprites/Decorations/Home/decor_leaves_left.png`
- `Sprites/Decorations/Home/decor_leaves_right.png`
- `Sprites/Decorations/Home/decor_floating_leaves.png`

Suggested Home order from back to front: background, rug, basket and leaf corners, hero capybara, floating leaves, logo and interactive UI.

## Gameplay decorations

- `Sprites/Decorations/Gameplay/decor_sleeping_capybara_cushion.png`
- `Sprites/Decorations/Gameplay/decor_sleeping_capybara_orange.png`
- `Sprites/Decorations/Gameplay/decor_yarn_ball.png`
- Reuse the Home cream rug and leaf-corner sprites when needed.

Suggested Gameplay order from back to front: background, sleeping capybara decorations, board/status UI, combo and hint UI, rug, yarn and foreground leaf corners.

## Validation performed

- Home and Level Select mockups normalized to `1080 x 1920`.
- UI sprite count from the screen pass: 22.
- Environment decoration sprite count: 8.
- Both environment backgrounds are `1080 x 1920`.
- All 30 generated sprites load as `Format32bppArgb`.
- All four corner pixels are transparent for every generated sprite.
