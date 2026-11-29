# Ten-level checkpoint validation — 2026-11-29

## Build

Godot 4.7.2, Windows, OpenGL compatibility on Intel UHD Graphics 620. Original procedural meshes and SVG icons. 2D physics remains authoritative; a transparent orthographic 3D viewport follows body transforms and rebuilds terrain meshes after cuts.

## Checks completed

- Ten valid JSON levels, player starts, material definitions and saved shot inputs.
- All ten puzzles remain stable before shooting.
- All ten are solvable with actual pointer press/motion/release and real rockets within three shots. Full replay runs passed with random seeds 47, 101 and 503.
- A centered blast removes geometry and collision. Points immediately inside/outside the crater rim have the expected collision. Cutting through a slab creates independent bodies.
- Actual rocket flight agrees with the shared preview within three pixels over one simulated second. Rockets explicitly replace global linear damping.
- Destroyed supports collapse, boulders move, contact damage uses relative motion/contact impulse, barrels chain, and dead characters become jointed ragdolls.
- Last-shot defeat waits for action to settle; player death, victory, retry reset, mirrored aim, focus/pause cancellation and options pause/resume pass.
- Retry restores terrain area and ignores an explosion tagged with an older level epoch.
- Invalid saved value types recover to defaults; valid earned progress round-trips to a separate test file.
- Portrait, reverse-aim, options, level-select, crater and severed-slab frames rendered and visually inspected. A 22-second gameplay clip was recorded through Godot's movie writer and encoded as MP4.
- Release web export uses single-threaded WebAssembly, a standalone portrait manifest and local offline caches. A 390×844 Chromium touch session fires a rocket and spends ammo; after initial loading, offline reload boots the game. Browser errors list is empty; see `web-test.json`.

## Findings corrected during this milestone

The old level-three lower barrel intersected terrain; moving it out of solid ground prevents unsolicited collisions. The new elevated player in level ten needed a second support. Default global rocket damping caused long-arc shots to disagree with the preview; using replace mode fixes that. Mirroring meshes with negative scale inverted lighting; left-facing figures now rotate around their vertical axis. Browser builds lacked the default font's menu/retry glyphs; original SVG icons replace those glyphs. The generated worker omitted the manifest and some images from its offline cache; the build step now caches them and warms game/engine files after startup.

## Performance and limits

Terrain uses 40-pixel cells to represent polygon subtraction without enclosed-hole triangulation errors. The game's cutter radius is approximately 60 pixels. Terrain fragments are capped at 48 bodies; at the ceiling, remaining disconnected geometry stays in its current body. Small fragments below 18 square pixels are discarded. These bounds limit runaway work, with an explicitly approximate behavior only at the fragment ceiling.

Native movie capture rendered 667 frames at 30 FPS in approximately 14 seconds on this computer. This is a desktop capture measurement, not a phone performance result. The current material/presentation is still an original approximation of the reference; exact original physics constants and assets have not been recovered.

No physical iPhone/iPad has been tested. Safari touch, audio, memory use, Home Screen storage, offline installation and frame rate remain the user's device playtest checkpoint. Chromium mobile sizing is not Safari emulation. The 400-level campaign and additional weapons are not implemented in this milestone.

## Free iPhone delivery

The chosen delivery is a Safari Home Screen PWA. Godot documents single-threaded web export and PWA support in [its web export guide](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_web.html). The existing repository is public; [GitHub documents free Pages availability for public repositories](https://docs.github.com/en/pages/getting-started-with-github-pages/github-pages-limits). There are no purchased assets, hosted backend services or paid build workflows.
