# Unity port

Open this folder (`UnityGame`) in Unity Hub using **Unity 6.6, 6000.6.11f1**. Unity Personal and original/free assets only. No ads, backend, paid cloud builds or asset purchases.

The first editor import prepares `Assets/Scenes/Main.unity` if it does not exist. Open that scene and press Play. The menu **Blast Puzzle → Prepare Playtest** also prepares the initial scene, preserving an existing scene. **Blast Puzzle → Build Web Playtest** exports to `Builds/Web` after Web Build Support is installed.

This port is in progress. Geometry math and C# syntax are checked independently, but Unity compilation, physics retuning, ten-level replays and web/Safari behavior require the installed editor. Godot test results do not validate this port. The old implementation is preserved at Git tag `godot-fidelity-checkpoint`.

The ten original levels live in `Assets/Resources/levels.json`. Recreate that typed JSON with `python tools/convert_unity_levels.py` from the repository root. Run the engine-independent geometry checks with `dotnet run --project tools/unity-checks/GeometryChecks.csproj`.

Next: import/compile in the editor, correct runtime issues, verify every solution with Unity physics, then deliver the Unity phone build. The campaign target is now **500 levels across 25 chapters of 20**, recorded in `Assets/Resources/campaign.json`. The level file currently contains the ten checkpoint layouts; the remaining campaign content is produced and validated after gameplay review.
