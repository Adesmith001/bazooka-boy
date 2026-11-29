# Blast Puzzle

**Active development has switched to Unity at the user's request, with a target of 500 levels across 25 chapters.** Open [UnityGame](UnityGame/README.md) for the C# port and [migration notes](docs/unity-migration.md). The Godot checkpoint below is preserved for reference; its playtest and tests do not validate the Unity version.

The Unity campaign now contains **500 stored layouts**. Full native replay verification and the Unity phone release are in progress; see [campaign production](docs/campaign-production.md). The original ten-level validation is preserved in [Unity validation](docs/unity-validation.md).

An original, ad-free physics shooting puzzle game inspired by the supplied gameplay references. Free Godot tooling, original procedural assets, no purchases, no backend and no account.

## Play on iPhone or iPad

Open [the phone playtest](https://adesmith001.github.io/bazooka-boy/index.html) in Safari. Let the first level finish loading, then use **Share → Add to Home Screen**. Launch the new icon once while online and let the game load fully before trying airplane mode. The web package caches the engine and game locally for subsequent offline launches.

This is a Home Screen web app, not an App Store/IPA release. Safari on an actual device still needs user playtesting. Browser storage is local and may be cleared by the browser or by removing site data; progress does not sync between devices. Sound may need an initial tap. Haptics depend on browser/device support.

## Play on Windows

Open `project.godot` in Godot 4.7.2 and press **F5**, or run `./launch.ps1`. An explicit executable can be supplied with `./launch.ps1 -GodotPath 'C:/path/to/Godot.exe'`.

Drag in the play area toward your target, then release to shoot. Dots preview the flight. Clear every red enemy within three rockets while keeping the blue player safe. The top-left arrow retries; the gear opens options. **LEVELS** makes all ten checkpoint puzzles available for playtesting. Escape cancels aiming or closes a panel.

## Ten-level fidelity checkpoint

- Orthographic 3D toy figures, launchers, shaded sand, beams, barrels and boulders follow the 2D physical bodies.
- Blasts cut real polygon geometry and collision. Disconnected pieces fall independently; craters remain for later shots.
- Physical player with modest recoil, left/right aiming, jointed ragdolls, crushing impacts and barrel chains.
- Ten distinct JSON layouts with saved shot solutions, immediate retries/next-level controls, kill feedback, earned coins and best-shot records.
- Persistent local settings/progress, pause/resume, and protection from delayed explosions after retry.

![Aiming](docs/aiming.png)

[Gameplay capture](docs/fidelity-demo.mp4) · [Reverse aiming](docs/reverse-aim.png) · [Terrain crater](docs/crater.png) · [Validation](docs/fidelity-validation.md)

## Verify and rebuild

```powershell
./tools/check.ps1 -GodotPath 'C:/path/to/Godot.exe'
godot --path . --script tests/visual.gd
python tools/fetch_web_template.py
python tools/build_web.py --godot 'C:/path/to/Godot.exe'
```

The check runner fails on Godot script errors as well as process failures. It runs rules/data checks, geometry/trajectory/save checks, simulation checks and all ten saved input replays. Tests use their own local save files. Repeat a replay with `godot --headless --fixed-fps 120 --path . --script tests/playthrough.gd -- seed=101`; use `level=10` to select one level.

The web build uses official single-threaded templates and enables portrait PWA installation. Only the web templates are downloaded, using byte ranges from the official archive. `tools/build_web.py` also includes installation icons and the manifest in the offline cache, and warms the engine cache after the first successful load. Serve `build/web` over localhost or HTTPS, not by opening its HTML as a local file.

`tests/web.cjs` uses Playwright/Chromium (available through the environment or `NODE_PATH`) to check a 390×844 viewport, actual touch drag/release spending ammo, installation metadata and an offline reload. `CHROMIUM_PATH` can select an installed browser executable and `GAME_URL` can select the deployed build. It does not substitute for Safari testing.

`python tools/publish_web.py --publish` publishes the already-built package to `gh-pages` and configures free Pages hosting only for the existing public repository. It uses the existing Git credential helper without printing credentials; no account, paid hosting or Actions workflow is created.

## Next checkpoint

The current target is **500 curated levels**, organized into twenty-five chapters, with more weapons and progression. The Godot delivery below was the ten-level gameplay review checkpoint; Unity is now the active engine. Phone feel/performance and destruction/aiming tuning should be reviewed before expanding through 40, 100, 200 and 500 levels.

See [the approved expansion](docs/400-level-design.md) and [implementation plan](docs/superpowers/plans/2026-11-29-fidelity.md). Major milestones are committed and pushed to GitHub.
