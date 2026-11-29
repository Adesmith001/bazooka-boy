# Blast Puzzle

An original, ad-free Unity physics puzzle game inspired by the supplied Bazooka Boy gameplay references. **500 stored levels, 25 chapters, three rockets per puzzle.** Drag toward a target and release to fire. Destroy sand, topple supports, trigger barrels and drop boulders while keeping the blue player safe.

Unity Personal, original procedural assets and free build tooling only. No ads, purchases, backend or gameplay account. Progress and settings stay on the device.

## Native iPhone app

The native app is installed and playable on the owner's **iPhone 14 Pro, iOS 26.5**. The owner confirmed launch and drag/release shooting. A standard macOS GitHub runner compiles the unsigned IPA for this public repository; Windows Sideloadly signs and installs it locally using the owner's Apple account. The app's name is **Blast Puzzle**, bundle ID `com.adesmith.blastpuzzle`.

See [native installation](docs/native-iphone.md) and [the native build release](https://github.com/Adesmith001/bazooka-boy/releases/tag/native-ios-bc4185cb-77217506). No Apple credentials are uploaded to the repository or build runner. Free Apple signing lasts seven days, so refresh the installed app with the same Apple account and bundle ID to preserve local progress.

## Play and develop in Unity

Open `UnityGame` in Unity Hub with **Unity 6.6 / 6000.6.11f1**, open `Assets/Scenes/Main.unity` and press Play. See [Unity setup](UnityGame/README.md).

All 500 puzzles are available from **LEVELS**, with 20 per chapter. **RETRY** resets a puzzle; **OPTIONS** pauses and controls sound/haptics. The campaign resumes the last visited level and records best rocket counts.

## Validation

The full native Unity replay passed **500/500 with authoring disabled**, using saved aiming/release inputs. The [machine-readable certificate](docs/campaign-validation.json) records the source hashes and results. [Campaign production](docs/campaign-production.md) describes the layout families and checks. The phone launch/shooting smoke playtest passed; the entire campaign has not been manually played through on the phone.

```powershell
python tools/check_campaign.py
dotnet run --project tools/unity-checks/GeometryChecks.csproj
./tools/validate_unity.ps1 -UnityCli 'C:/path/to/unity.exe' -Campaign -From 1 -To 500
```

Major milestones are pushed to GitHub. The historical Godot ten-level checkpoint remains at tag `godot-fidelity-checkpoint`; the old Pages web build is not the native Unity app.
