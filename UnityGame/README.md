# Unity game

Open this folder in Unity Hub using **Unity 6.6, 6000.6.11f1**. Unity Personal and original/free assets only. No ads, backend, paid cloud builds or asset purchases.

Open `Assets/Scenes/Main.unity` and press Play. The menu **Blast Puzzle → Prepare Playtest** prepares a scene if needed and preserves an existing scene. Use `./tools/build_unity_ios.ps1` from the repository root for the native iOS export after installing iOS Build Support. See [native installation](../docs/native-iphone.md).

All 500 checkpoint/campaign layouts complete through stored aiming/release inputs with native Unity physics and authoring disabled. The [certificate](../docs/campaign-validation.json) records current results and source hashes. Core checks also cover trajectory, crater collision, falling-boulder damage, harmless cosmetic fragments and pause cancellation. The owner confirmed native installation, launch and shooting on iPhone 14 Pro/iOS 26.5; broader phone playtesting remains ongoing.

The campaign data is `Assets/Resources/levels.json`. The original ten are preserved in `data/unity-checkpoint.json` at the repository root. Authoring generators require explicit overwrite flags. The game loads stored puzzles; it does not invent layouts at runtime.

Run checks from the repository root:

```powershell
python tools/check_campaign.py
dotnet run --project tools/unity-checks/GeometryChecks.csproj
./tools/validate_unity.ps1 -UnityCli 'C:/path/to/unity.exe'
./tools/validate_unity.ps1 -UnityCli 'C:/path/to/unity.exe' -Campaign -From 1 -To 500
```

Add `-Level 9` to select a core replay, or `-CapturePath docs/unity-aiming.png` to render a portrait capture. Campaign `-Solve` enables offline input authoring; accepted inputs can be applied with `tools/apply_campaign_solutions.py`. Release verification must replay stored inputs without `-Solve`.

See [campaign production](../docs/campaign-production.md). The historical Godot version is preserved at Git tag `godot-fidelity-checkpoint`.
