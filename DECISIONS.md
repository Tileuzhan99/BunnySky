# Bunny Sky — development decisions

## Week 9 · Mobile UI (Assignment 8–9)

- 2026-11-03 Added a SafeArea panel to every screen and set the Canvas Scaler to 1920×1080, Match 1 (landscape).
- 2026-11-03 Problem: on a 4:3 tablet the level title overlapped the hearts and the boss HP bar overlapped the FIRE button. Moved the hint and the HP bar under the top row and renamed "LEVEL 3 - BOSS" to "BOSS" so it fits.
- 2026-11-03 Replaced the "x 3" text with three heart icons, because hearts read faster on a small screen.
- 2026-11-03 Added the pause screen (Resume, Restart, Menu, Time.timeScale = 0). The PAUSED title blended with the hint under the dim layer, so I put the buttons on a dark box.

## Week 10 · Enemy AI (Assignment 10)

- 2026-11-11 Added the AI Navigation package and a SmartEnemy base class: sight check (distance, angle, Raycast), on-screen check and a red tint + warning sound for wind-ups.
- 2026-11-11 Added three enemies with their own state machines: Patroller (crab) Patrol → Chase → Attack, Shooter (bee) Watch → Aim → Cooldown, Charger (skull) Wander → WindUp → Charge → Tired.
- 2026-11-11 Problem: the old Enemy class hurts the player on touch — an attack with no wind-up. New enemies use touchDamage = false and hurt only after a visible wind-up (crab 0.5 s, bee 0.6 s laser, skull 0.7 s).
- 2026-11-11 Charger must not dash from off-screen: it starts the wind-up only if the player is in range, visible by Raycast and the skull is on screen. Tested with the camera turned away: it keeps wandering.
- 2026-11-11 Built Level3, an arena with all three types together and crate walls as cover, so hiding from the bee's laser is a real choice. A tree at the start blocked the camera, so I moved it.
- 2026-11-11 Playtest 1 on a phone, two friends: after getting used to the controls they beat Level 3 on the 1st try — too easy. Some deaths came from missed jumps, not from enemies.
- 2026-11-11 Playtest 2 on a phone, two new testers: 2 tries each. Both deaths came from the Shooter's stinger; the Patroller and the Charger never killed anyone.
- 2026-11-11 Tuning after the playtests: Patroller chaseSpeed 3.5 → 4.2 and Charger chargeSpeed 11 → 13, so the crab and the skull are real threats too; Shooter windUp 0.6 → 0.7 s, so the laser is easier to react to and the bee is not the only killer.

## Week 11 · Data and saves (Assignment 11)

- 2026-11-17 Moved every balance number into ScriptableObjects in Assets/Data: PlayerStats, ItemValues, ProjectileData and enemy stats. The stats classes follow the enemy classes (EnemyStats → SmartEnemyStats → PatrollerStats …), so each enemy reads only its own fields. Field defaults were removed from the scripts.
- 2026-11-17 Replaced the three level scenes with three LevelData assets and one Game scene. A layout prefab keeps the islands; coins, hearts, hazards, enemies with waypoints, goal, start, camera, music and time limit are data. A new level is now a new asset, not new code.
- 2026-11-17 Save: JsonUtility to save.json in persistentDataPath (no BinaryFormatter). Loading is wrapped in try/catch: a missing, empty or broken file gives default progress and a message in the menu; out-of-range values are clamped by SaveData.Fix().
- 2026-11-17 Saving moments: after each level, on every settings change, in OnApplicationPause(true) (Android does not always call OnApplicationQuit) and on quit.
- 2026-11-17 Added level select (locked levels from the save), music/sound settings and reset progress with a confirm panel. Reset keeps the volume settings, because they are not progress. Labels on "RESET PROGRESS" and "YES, RESET" were wider than the buttons on a 4:3 tablet, so I made the font smaller.

## Week 12 · Sound pass (Assignment 12)

- 2026-11-25 Added an AudioMixer with Master, Music and SFX. Problem: a volume set from code through an exposed parameter is no longer controlled by snapshots, so the Paused snapshot could not lower the music. Fix: a child group Soundtrack under Music — the slider controls Music, the snapshot controls Soundtrack (-10 dB, lowpass 700 Hz).
- 2026-11-25 One SoundManager for the whole game (DontDestroyOnLoad). It keeps the music playing between scenes, so restarting a level does not restart the track, and the lose sound is not cut off by the scene reload.
- 2026-11-25 Music switches with a 1.5 s crossfade between two AudioSources; the fade uses unscaled time, and the mixer update mode is unscaled, so both work while the game is paused.
- 2026-11-25 All SFX go through SoundManager.Play with a random pitch 0.92–1.08, so repeated jumps, shots and coins don't sound the same. Enemy sounds are in their data assets; the wind-up sound plays at the start of the wind-up, so you hear an attack before it lands.
- 2026-11-25 Sliders use decibels (Log10 × 20). A slider at 0 would be Log10(0) = -infinity, so the slider minimum is 0.0001 (-80 dB, silent).

## Week 13 · Juice pass (Assignment 13)

- 2026-12-02 Switched from the Built-in pipeline to URP, because Shader Graph and URP Volumes need it. The models were reimported so their materials became URP Lit; bullets and fireballs got brighter emission so bloom makes them glow.
- 2026-12-02 Made a HitFlash Shader Graph (Lerp from the base color to a flash color + emission) and gave it to every enemy. The flash amount is set per enemy with a MaterialPropertyBlock, so hitting one crab does not flash the others.
- 2026-12-02 One GameFeel script reports every event (hit, death, hurt, pickup, dust, win) and decides the particles, shake and hit stop. Game scripts only say what happened; tuning is in Juice.asset.
- 2026-12-02 Problem: hit stop changes Time.timeScale, so it could unpause the game or stay stuck at 0.02 if the level reloads. Fix: it only sets time back to 1 if timeScale is still the hit-stop value, and OnDestroy restores it.
- 2026-12-02 Problem: the enemy wind-up tint tried to recolor the bee's laser, which has no _BaseColor. Now only materials with _BaseColor are tinted. Readability: bursts are short and small, nothing is drawn over the on-screen controls, and EFFECTS ON/OFF in Settings is used for the before/after video.

## Weeks 14–15 · Release sprint (Assignment 14–15)

- 2026-12-08 Added the Google Mobile Ads plugin 11.7.0 with Google's test IDs only. One AdsManager for the whole game: the banner is shown only in the menu scene, interstitials only between levels and never less than 3 minutes apart, and the rewarded ad gives +30 s only inside the reward callback — closing the ad early gives nothing.
- 2026-12-08 Localization in English, Russian and Kazakh with a small own system (a table asset + LocalizedText) instead of the Unity Localization package, because the game has only ~40 strings. The TMP default atlas has no Cyrillic, so I added a dynamic Liberation Sans fallback; it has every Kazakh letter (ә ғ қ ң ө ұ ү һ і). Longer Russian/Kazakh words use TMP auto-size so they fit the buttons.
- 2026-12-08 ObjectPool for bullets, fireballs, stingers and particles. Problem: pooled objects belong to the scene and are destroyed on scene load, so the pools are cleared on every scene load. Problem: a bullet could be returned twice (hit + timeout in the same frame) — Despawn ignores objects that are already inactive.
- 2026-12-08 Signed AAB (version 1.1.0, code 2). The keystore and its password live outside the repository; .gitignore blocks *.keystore so it can never be committed by accident.
- 2026-12-08 The plugin's .meta files used an old importer format and Unity ignored their platform settings, so the Android libraries could be missing from the build. Re-saved them.
