# Unity port

Open this folder (`UnityGame`) in Unity Hub using **Unity 6.6, 6000.6.11f1**. Unity Personal and original/free assets only. No ads, backend, paid cloud builds or asset purchases.

The first editor import prepares `Assets/Scenes/Main.unity` if it does not exist. Open that scene and press Play. The menu **Blast Puzzle → Prepare Playtest** also prepares the initial scene, preserving an existing scene. **Blast Puzzle → Build Web Playtest** exports to `Builds/Web` after Web Build Support is installed.

The editor has compiled and run the port. All ten checkpoint layouts complete through saved aiming/release inputs using native Unity physics. Trajectory, crater collision, falling-boulder damage and pause cancellation checks also pass. See [validation](../docs/unity-validation.md). The old implementation is preserved at Git tag `godot-fidelity-checkpoint`.

The 500 Unity layouts and solutions live in `Assets/Resources/levels.json`. Edit that file directly. The original ten are also preserved in `data/unity-checkpoint.json`. Both authoring generators require explicit overwrite flags before discarding existing tuning. Run data/placement/distinctness checks with `python tools/check_campaign.py` and geometry checks with `dotnet run --project tools/unity-checks/GeometryChecks.csproj`.

Run native checks from the repository root with `./tools/validate_unity.ps1 -UnityCli unity`. Supply the installed Unity CLI executable path if it is not on PATH. Add `-Level 9` to replay one level, or `-CapturePath docs/unity-aiming.png` to render a portrait capture with graphics enabled.

Run campaign batches with `-Campaign -From 1 -To 500`. Adding `-Solve` enables offline input authoring; accepted inputs are written to the native report and can be stored with `tools/apply_campaign_solutions.py`. A release requires a successful pure replay of all stored solutions. Full campaign verification and phone export are currently in progress; see [production status](../docs/campaign-production.md). Actual Safari/device behavior still needs the iPhone 14 Pro/iOS 26.5 playtest.
