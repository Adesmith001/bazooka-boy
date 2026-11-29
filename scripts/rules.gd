extends RefCounted

const GRAVITY: float = 320.0
const SPEED: float = 680.0
const RADIUS: float = 112.0

static func falloff(distance: float, radius: float) -> float:
	return clampf(1.0 - distance / maxf(radius, 0.01), 0.0, 1.0)

static func trajectory(origin: Vector2, velocity: Vector2, time: float) -> Vector2:
	return origin + velocity * time + Vector2(0, 0.5 * GRAVITY * time * time)

static func outcome(enemies: int, player_alive: bool, shots: int, busy: bool) -> String:
	if not player_alive:
		return "lost"
	if enemies == 0:
		return "won"
	if shots <= 0 and not busy:
		return "lost"
	return "playing"
