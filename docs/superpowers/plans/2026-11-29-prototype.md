# Blast Puzzle Implementation Plan

> Execute inline with executing-plans, checking each milestone before pushing.

**Goal:** Deliver three playable offline physics puzzles with the reference game's aiming and destruction feel.

**Architecture:** Godot 2D physics, JSON level definitions, a game controller, reusable physical actors and procedural drawing. Pure rules share trajectory and damage calculations between gameplay and tests.

**Tech Stack:** Godot 4.7.2, typed GDScript; no external dependencies.

**Spec:** ../../design.md

## Global constraints

Free tools and original assets. Offline gameplay. Push every major milestone. Portrait display with touch and mouse input.

## Task 1: Foundation and aiming

Files: project.godot, main.tscn, scripts/rules.gd, scripts/game.gd, tests/run.gd.

- [ ] Write assertions for blast falloff, trajectory and ammunition transitions; run before rules exist and observe failure.
- [ ] Implement `Rules.falloff(distance, radius)`, `Rules.trajectory(origin, velocity, time)` and `Rules.outcome(enemies, player_alive, shots, busy)`.
- [ ] Configure 540 by 960 canvas stretch, touch emulation and compatibility rendering.
- [ ] Build the aim/release controller and shared projectile trajectory.
- [ ] Run headless import and rules assertions, then commit and push foundation.

## Task 2: Physical destruction and levels

Files: scripts/actor.gd, scripts/game.gd, data/levels.json.

- [ ] Create physical blocks, enemies, barrels, rockets and jointed ragdolls.
- [ ] Apply blast damage/impulses once per impact and defer physics mutations.
- [ ] Define three original levels with terrain, support structures and barrels.
- [ ] Implement ammo, settled outcomes, player damage, clean retries and progression.
- [ ] Add sound/haptics settings and procedural effects.
- [ ] Run headless simulation checks for explosion, collapse and level outcomes, then commit and push.

## Task 3: Verify and deliver

Files: tests/run.gd, README.md, docs/validation.md, launch.ps1.

- [ ] Exercise three levels, miss-to-defeat, win-to-next, retry reset and settings.
- [ ] Capture and inspect a rendered portrait frame; fix visible layout problems.
- [ ] Document exact commands, limitations and tested behavior.
- [ ] Re-run final checks, commit, push and verify remote commit equality.
