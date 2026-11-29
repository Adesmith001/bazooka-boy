# Gameplay fidelity and 400-level campaign

**Current revision:** the user subsequently selected Unity and increased the campaign to **500 levels in 25 chapters of 20**. See [Unity migration](unity-migration.md). The engine choices and 400-level counts below record the original approval; the gameplay requirements and review checkpoints still apply.

Status: approved by the user on 2026-11-29. The first deliverable is the ten-level fidelity playtest checkpoint.

## User goal

A personal, free, offline game with the gameplay and visual feel shown in the supplied Bazooka Boy recording, without advertisements. Target 400 enjoyable levels. Keep pushing major milestones to GitHub. Quality is evaluated through repeated play and comparison, rather than a promise of exact equivalence.

This expands the approved three-level prototype. That prototype demonstrates basic physics but does not yet meet the new fidelity target.

## Recording observations

Source: the user-supplied ScreenRecording_11-29-2026 11-10-11_1.mp4. FFmpeg reports approximately 113 seconds with variable frame timing. Observations are based on sampled decoded frames, not internal specifications of the original game.

- Portrait, side-on play with blue sky, sandy terrain, rounded blue/red characters and shaded objects with visible depth.
- The player appears on either side of a level. Dotted aiming previews point toward targets in either direction.
- Three visible ammunition slots are consumed as shots are fired.
- Impacts remove circular portions of large sandy objects and terrain. Surviving pieces remain visible and affect later shots.
- A large supported piece tips after damage. Boulders, beams and debris continue moving through the scene.
- Explosions throw enemies into ragdoll motion; falling objects and explosive barrels enable indirect kills.
- Completion feedback includes double-kill/annihilation messages, earned currency and reward progress.
- Weapon selection and cosmetic categories are visible. Advertising interrupts progression and also gates some rewards in the reference.

The video does not establish exact speed, blast radius, damage, recoil, material strength or timing constants. These require measurement and tuning. Still frames alone cannot establish the precise touch gesture or audio feel.

## Gaps in the current build

The current project uses flat procedural figures; terrain remains static; destructible blocks disappear as whole objects; there are no boulders; the player is drawn at one fixed left-side position; aiming is clamped to the right. There is one weapon, three levels, no earned-currency inventory and no campaign selection. Jointed ragdolls and simple barrel chains already exist but need tuning.

## Approach options

1. Recommended: retain Godot's 2D physics and introduce an orthographic 3D presentation layer. Original low-poly character and object meshes follow their 2D simulation bodies. This preserves planar puzzle behavior and allows shaded depth without rebuilding working physics in three dimensions.
2. Keep the entirely 2D renderer and improve sprites/shading. Lower implementation cost, but the visual gap from the reference remains larger.
3. Rebuild using constrained 3D physics. Native mesh/physics alignment, but it replaces the tested simulation and increases the tuning work before useful new levels can be delivered.

Use free Godot tooling and original procedural or locally authored assets. No paid asset packs, hosted services or network requirement.

## First implementation checkpoint: ten reference-quality levels

### Simulation

Move the player start, aim direction, ammo and camera framing into level data. Support mirrored layouts and unrestricted target direction with safe cancellation and touch handling. The trajectory preview and fired projectile must share speed, gravity and muzzle calculation.

Represent blast-cuttable terrain and large movable slabs with polygon geometry. Subtract bounded circular blast shapes, rebuild collision and visible geometry, and allow disconnected movable fragments to simulate separately. Preserve static ground that is not cut loose. Bound fragment counts and minimum fragment area so repeated explosions do not create unbounded physics work. Fragment updates must occur outside physics callbacks.

Add physical boulders and consistent impact damage based on relative contact motion. Improve character bodies, death transitions, support removal and barrel chains. Make player recoil/displacement explicit tuning parameters; determine their final values from recording analysis and playtesting. Reset every body and pending effect on retry.

### Presentation and flow

Use an orthographic side camera with original rounded low-poly blue/red figures, shaded sand, purple-gray rocks and visible object thickness. Match relative scene scale and portrait composition. Add readable ammo silhouettes, aim dots, explosion flashes, dust, trails, sound, modest shake and short kill feedback.

Level clear must offer immediate next/retry controls. Earned currency and reward progress can animate briefly, but cannot block play with advertisements or simulated advertisement waits. Optional rewards previously tied to ads become free claims or normal gameplay rewards. Settings persist locally.

### Acceptance

- Ten distinct levels cover direct hits, left/right aim, terrain craters, slab separation, collapsing supports, rolling rocks, barrel chains and ammo pressure.
- Each has a saved solution replay that completes through actual input/rockets, without test-only explosions.
- Replay representative solutions repeatedly to detect unstable outcomes. Test crater-edge collisions, detached-fragment cleanup, player death, zero-ammo settling, cancel/focus loss, pause/resume and retries.
- Compare screenshots and short gameplay captures against the supplied reference for composition and behavior.
- Playtest on the user's actual target device before treating mobile performance, touch and haptics as verified. Provide a free locally installable build for that device where tooling permits.
- The user reviews gameplay feel at this checkpoint before campaign production locks the physics constants.

## Campaign: 400 persistent levels

Organize the campaign into 20 chapters of 20 levels. Each chapter introduces or combines mechanics and ends with a more demanding puzzle. Vary platform connectivity, height, player side, shielding, enemy grouping, support weaknesses, blast paths and weapon decisions; mirrored or recolored copies alone do not count as new puzzles.

Use data-driven authoring with deterministic generation as an authoring aid. Store the final 400 level definitions and their solution replays, rather than generating unknown puzzles at runtime. Curate generated candidates, reject near-duplicate structures, and verify that their solutions fit the ammo budget. A numerical level count is not sufficient acceptance.

Implement multiple weapons as data with behavior handlers: impact launcher, arcing grenade, sticky explosive, scatter shot, beam and shock launcher. Introduce them progressively through play. Ensure every required weapon is obtainable before the level that requires it. Final unlock pacing is tuned against the curated campaign.

Add chapter/level selection, replay, best-shot results, earned currency, unlocked equipment and robust versioned local saves. Provide a safe recovery path for invalid saves. No authentication, backend, purchase, energy gate or advertisement dependency.

## Delivery milestones

1. Fidelity mechanics and presentation: ten polished levels and recorded comparison, then user playtest.
2. Campaign shell and weapons: level select, progression, unlocks, saved replays and 40 curated levels.
3. Expand to 100 levels, review difficulty and variety, fix discovered mechanic problems.
4. Expand to 200 levels with full replay validation and device performance checks.
5. Complete 400 levels, audit duplicates/solutions/unlocks, run the full regression suite and deliver the installable game.

Commit and push each milestone. Treat feedback and bug fixes as necessary work throughout. Automated replay checks demonstrate solvability; they do not substitute for human enjoyment and feel testing.

## Immediate next step

Approve this expanded design, then prepare the implementation plan for the first ten-level fidelity checkpoint. The next build targets the destruction and visual gaps before scaling campaign content.
