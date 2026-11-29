# Unity migration

The user requested Unity on 2026-11-29, then increased the campaign request to over 400 levels. The current target is **500 distinct levels in 25 chapters of 20**. This supersedes the Godot engine choice and the earlier 400-level target; ad-free gameplay, iPhone/iPad delivery and the ten-level fidelity checkpoint remain the requirements.

Use Unity 6.6 (6000.6.11f1), C#, built-in rendering, original shaded meshes and 2D rigid-body physics. Hub began installing this version during user setup, so reuse that editor instead of downloading a second version. No paid assets, subscriptions, cloud builds, ads or backend services. Unity Personal activation requires the user's Unity Hub account step. A native iOS build requires Apple's macOS/Xcode toolchain; the Windows-accessible phone playtest route remains a single-threaded web build.

Preserve the Godot build at Git tag `godot-fidelity-checkpoint`. The Unity project is in `UnityGame` so development and verification can happen before removing the old project. The ten existing layouts are converted into Unity-friendly typed JSON, with the same pixel coordinate system converted to world units at load time.

## Execution

1. Install Hub and obtain a free Personal activation; install the pinned editor with Web Build Support.
2. Port and independently test convex polygon subtraction/connectivity in C#.
3. Port actors, terrain colliders/meshes, aiming, explosions, ragdolls and level lifecycle.
4. Create the playable scene and portrait UI through an editor setup command, avoiding serialized scene references that cannot be verified before editor import.
5. Compile in Unity, playtest the ten levels, retune physics and record new Unity solutions. Godot replay success is not Unity replay evidence.
6. Export the Unity phone build, test touch/offline behavior, then replace the hosted Godot playtest only after validation.

Commit and push the migration milestones. Do not report the Unity port as playable or validated until the editor has compiled and run it.

## Campaign production

Native checkpoint status: Unity now compiles and completes all ten saved aiming replays. See [validation](unity-validation.md). Web export and actual iPhone/iPad playtesting are the next delivery steps.

`UnityGame/Assets/Resources/campaign.json` records the 500-level target separately from the ten existing checkpoint layouts. It must not be interpreted as 500 implemented or validated puzzles. After the native checkpoint is verified and reviewed, expand the campaign in curated batches with stored solution inputs and replay validation. Do not count mirrored/recolored copies alone as distinct puzzles.
