# Findings

- Unity 6000.6.11f1 and Web Build Support are installed. Ten native checkpoint replays passed previously, with retuned Unity-specific layouts/solutions.
- Existing levels use 540×960 pixel coordinates, converted to metres by /100; gravity is 3.2 and rocket speed is 6.8. Three rockets, 1.12 m blast radius and real polygon craters.
- Campaign metadata targets 500 levels/25 chapters. Actual content currently contains ten. Level selection already pages 20 entries per chapter.
- Existing hosted Godot PWA is https://adesmith001.github.io/bazooka-boy/index.html. It must be replaced only after the Unity web export is verified.
- Apple supports Safari Share → Add to Home Screen with Open as Web App enabled. Source: https://support.apple.com/en-az/guide/iphone/iphea86e5236/26/ios/26 . Unity 6.6 supports mobile web; real Safari behavior remains a device check.
- Authoring may use deterministic offline generation as an aid, but final layouts and native-verified solutions are stored in the project, not generated at runtime.

- Authored 500 candidates across 25 chapter families; structural checks reject identical or reflected coarse geometry. First run found a one-pixel off-screen edge, corrected by bounding platform centers.
- Native first-40 run: 38 passed. Level 2 exposed damage from cosmetic fragments (mass was clamped to half a character's mass); level 10 has an enemy partially embedded in a ledge. Correcting these causes before rerunning. This run uses a two-second stability wait and independent per-level seeds.
- Official Unity APIs support single-threaded WebGL and decompression fallback, suitable for GitHub Pages without custom compression headers.

- Second batch through 100: 96 passed; four starts unstable (7, 10, 61, 65). Terrain currently exposes internal tessellation edges as separate collider paths. Testing Unity's native composite polygon collider to merge those seams while preserving crater holes. Source: https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/compositecollider2d/geometrytype/polygons .

- Rest initialization after two fixed steps eliminated starting-collapse failures in the next 100-level run (98 passed; two roof layouts needed a third shot). The authoring runner previously tried only the two initial targets even when a third rocket remained. Adding a real aiming/release finisher in authoring mode and storing that exact input; pure replay mode will never invent shots.
