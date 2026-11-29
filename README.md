# Blast Puzzle

An original, offline physics shooting puzzle game inspired by the gameplay references supplied for this project.

## Cost and delivery

- Use free tools and original assets. No purchases, ads, backend, or paid services.
- Commit and push to `Adesmith001/bazooka-boy` after every major milestone.
- Reference screenshots guide the gameplay and portrait composition; publisher branding and advertising are not game assets.

## Play

Open `project.godot` in Godot 4.7.2 and press **F6** with `main.tscn` open, or **F5** to run the project. On this machine, run `./launch.ps1` from PowerShell. To use another Godot executable: `./launch.ps1 -GodotPath 'C:/path/to/Godot.exe'`.

Drag anywhere in the play area toward your target, then release to shoot. A dotted preview follows the rocket's trajectory. Each level gives you three rockets. Eliminate all red enemies while keeping the blue player outside the blast radius. Use the top-left button to retry and the top-right button for sound and haptics options. Escape cancels aiming or closes options.

## First playable milestone

Godot 4 with typed GDScript and built-in 2D rigid-body physics. A portrait viewport supports mouse and touch: drag to aim, inspect a dotted trajectory, release to fire. Three original JSON-defined levels introduce direct shots, collapsing supports, and explosive chain reactions. Each level has limited ammunition, enemies, victory/defeat feedback, and immediate retry.

Three levels are implemented: direct hits, a collapsible tower, and explosive barrels. Enemies become jointed ragdolls; blasts damage and push physical blocks. Settings and completion progress save locally. Everything is procedural and runs offline.

See [design](docs/design.md), [validation](docs/validation.md) and [implementation plan](docs/superpowers/plans/2026-11-29-prototype.md).

![Portrait aiming preview](docs/aiming.png)

## Tests

Run these commands with your Godot executable (or replace `godot` with its full path):

```powershell
godot --headless --path . --editor --import --quit
godot --headless --path . --script tests/run.gd
godot --headless --path . --script tests/simulation.gd --quit-after 6000
godot --headless --path . --script tests/playthrough.gd --quit-after 12000
godot --path . --script tests/visual.gd
```

Successful suites print `PASS` messages and exit. Any `SCRIPT ERROR` or failed assertion is a failure, even if Godot later exits through `--quit-after`. The last command opens a rendering window and updates screenshots. Simulation tests write settings/progress in Godot's local application data folder.

## Current scope

The requested next target is a closer match to the supplied gameplay video and a 400-level ad-free campaign. See [the proposed expanded design](docs/400-level-design.md) for the recording comparison, fidelity checkpoint and campaign milestones. This expansion is not implemented yet.

This is the approved three-level prototype. It uses 2D procedural toy figures rather than 3D character models. Weapon collections, missions, a reward wheel, a full campaign and Android APK packaging are future milestones. Touch is implemented through Godot's mouse emulation; physical phone testing is still needed.

## Milestones

1. Repository initialized and proposed design recorded.
2. Godot foundation, data loading, aiming and projectiles.
3. Explosions, destructible structures, enemies and three playable levels.
4. Validation, gameplay tuning and documented launch instructions.

Later work may add weapons, cosmetics, missions and more levels after the core prototype is reviewed.
