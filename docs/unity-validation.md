# Unity checkpoint validation

Validated on Windows using Unity 6.6, `6000.6.11f1`, on 2026-11-29. The native editor compiled the C# source and exited successfully after all ten saved solutions completed through `BeginAim`, `Aim` and `EndAim`. Seed: 47. These checks use real projectiles, collisions and ammunition accounting.

The same run verified projectile motion against the preview equation, an empty crater center with a solid rim, a falling boulder killing an enemy, and pause cancelling an active aim. Separate .NET checks cover polygon subtraction area, repeated cuts, connected enclosed craters, detached slab components, and the 500-level campaign metadata.

Unity-specific tuning: level two now uses an elevated first shot; level seven's crossbar and supported actors were raised 10 pixels to remove overlapping starting colliders; level nine uses two supports to prevent its loaded platform tipping before input. Re-running the Godot converter requires an explicit overwrite flag to avoid discarding this tuning. Terrain fragments share the game's contact material rather than allocating a new material for each fragment.

The initial editor Search indexing callback interrupted an early test. The runner now lets editor startup callbacks finish before entering Play Mode. Runtime failures are saved to `UnityGame/Logs/ReplayFailure.txt` before the editor exits; process failure or a missing completion marker fails the command.

![Native Unity aiming capture](unity-aiming.png)

The capture was rendered in Unity and visually inspected for portrait framing, readable UI, figures, terrain and aiming dots. Native replays do not validate actual touchscreen interaction, Safari, phone performance, web export or enjoyment. Those checks remain pending. The current authored content is ten levels; **500 is the campaign target, not a completed level count**. The existing hosted playtest still uses Godot.
