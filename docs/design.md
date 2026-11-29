# Proposed first playable design

Status: approved by the user on 2026-11-29. Prioritize the Bazooka Boy gameplay feel and portrait composition.

## Scope

Build an original personal game with the reference's portrait composition, blue sky, sandy platforms, blue player and red enemies. Use original procedural/vector visuals. Do not copy publisher logos, screenshots, advertisements or shop artwork into the game.

The initial deliverable is a three-level Godot prototype, not the full weapon shop, missions, reward wheel or a 60-level campaign. All development tools and assets must be free. The game runs offline and requires no account.

## Approach

Recommended: Godot 4, typed GDScript and Godot Physics 2D. Native rigid bodies and joints support collapse and ragdolls without implementing a physics engine. Level content lives in JSON. No backend or external runtime services are needed.

Alternatives: a browser canvas version makes sharing easier but requires a separate physics library or substantial custom physics. Unity offers a larger mobile ecosystem but adds installation and project complexity. Godot best matches the linked plan and this prototype's needs.

## Components and flow

- Game controller loads level data, tracks ammunition and evaluates outcomes after physics settles.
- Aim controller accepts mouse/touch input, cancels invalid gestures and previews the same trajectory used by the projectile.
- Projectile detects impact once and dispatches an explosion with distance-based damage and impulse.
- Structures use rigid-body blocks with material health; destroyed supports release debris and allow natural collapse.
- Enemies receive explosion and collision damage, then become physical ragdolls. Falling outside the play area removes them.
- HUD shows level, shots and enemies remaining. Result panels offer retry or next level. Settings provide sound and supported-device haptics toggles.

Only allow firing during active play. Wait for projectiles and relevant motion to settle before declaring an ammunition defeat; victory occurs once all enemies are eliminated. Handle player death and out-of-bounds projectiles. Retry rebuilds the level from its source data.

## Levels

1. Direct shot: learn aim and blast radius.
2. Unstable tower: destroy a support and use falling blocks.
3. Chain reaction: trigger an explosive barrel near multiple enemies.

Default ammunition is three shots, configurable per level. Physics constants are tuning values, not claims about the original game's internals.

## Validation

Run Godot's headless import and script checks. Add runnable checks for data validity, ammunition limits, damage falloff and outcome transitions. Play each level with mouse input and verify portrait resizing, trajectory accuracy, collision/explosion handling, collapse, victory, defeat and clean retry. Record what was actually tested and any unavailable mobile-device checks.

## Delivery

Push after each major milestone. Supply editor/run instructions and test results. Android packaging is a later checkpoint unless requested; no paid store publication is required. No purchase or paid service is authorized.
