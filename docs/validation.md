# Prototype validation — 2026-11-29

Engine: official Godot 4.7.2 for Windows. Rendering: OpenGL compatibility on Intel UHD Graphics 620.

## Verified

- Headless editor import and script compilation.
- Blast falloff at center, halfway and outside radius; shared gravity trajectory.
- Victory and defeat precedence; zero ammunition waits until action settles.
- Three JSON levels with valid geometry and materials.
- All three levels remain stable before a shot.
- Mouse press/motion/release fires one rocket and spends one shot; simultaneous rockets are rejected.
- Projectiles expire, explosions eliminate enemies, destroyed supports produce physical collapse, and barrels detonate.
- Retry restores ammunition, enemies and active play; player blast damage causes defeat.
- Settings pause and resume the world.
- All three levels can be completed with actual rockets within the three-shot budget.
- Portrait gameplay, aiming and options rendered to PNG for visual inspection.

## Fixes found during validation

A support in level two originally ended above the ground, dropping the tower before play. It now rests on the terrain. Screen shake originally changed the parent physics transform and interfered with falling bodies; it now uses the viewport canvas transform. Immediate retry also clears the old panel reference synchronously.

## Limits

No physical Android/iOS device has been tested. Haptics depend on device support. No APK/export templates or store delivery are included. Test solutions demonstrate solvability; they do not establish difficulty balance across players. Physics debris and ragdoll motion vary between runs. Sound is generated locally, with no downloaded assets. This is an original 2D prototype inspired by the supplied references, not a recreation of the original game's 3D assets or complete progression systems.

Rules assertions were written before the implementation but first executed after Godot finished downloading. Simulation failures were reproduced and fixed during the build.
