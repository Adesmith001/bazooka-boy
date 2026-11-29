# Unity port

Open this folder (`UnityGame`) in Unity Hub using **Unity 6.6, 6000.6.11f1**. Unity Personal and original/free assets only. No ads, backend, paid cloud builds or asset purchases.

The first editor import prepares `Assets/Scenes/Main.unity` if it does not exist. Open that scene and press Play. The menu **Blast Puzzle → Prepare Playtest** also prepares the initial scene, preserving an existing scene. **Blast Puzzle → Build Web Playtest** exports to `Builds/Web` after Web Build Support is installed.

The editor has compiled and run the port. All ten checkpoint layouts complete through saved aiming/release inputs using native Unity physics. Trajectory, crater collision, falling-boulder damage and pause cancellation checks also pass. See [validation](../docs/unity-validation.md). The old implementation is preserved at Git tag `godot-fidelity-checkpoint`.

The ten Unity-tuned layouts and solutions live in `Assets/Resources/levels.json`. Edit that file directly. The one-time Godot migration converter refuses to overwrite it without `--overwrite`, which discards Unity tuning. Run the engine-independent geometry checks with `dotnet run --project tools/unity-checks/GeometryChecks.csproj`.

Run native checks from the repository root with `./tools/validate_unity.ps1 -UnityCli unity`. Supply the installed Unity CLI executable path if it is not on PATH. Add `-Level 9` to replay one level, or `-CapturePath docs/unity-aiming.png` to render a portrait capture with graphics enabled.

Next: export and test the Unity phone build, then review gameplay feel before campaign production. Web export and actual Safari/device behavior remain unverified. The campaign target is **500 levels across 25 chapters of 20**, recorded in `Assets/Resources/campaign.json`. The level file currently contains ten checkpoint layouts; the remaining 490 levels still need authoring and validation.
