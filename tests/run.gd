extends SceneTree

func _init() -> void:
	var rules = load("res://scripts/rules.gd")
	assert(rules != null, "Rules must exist")
	assert(is_equal_approx(rules.falloff(0.0, 100.0), 1.0))
	assert(is_equal_approx(rules.falloff(50.0, 100.0), 0.5))
	assert(rules.falloff(150.0, 100.0) == 0.0)
	assert(rules.trajectory(Vector2.ZERO, Vector2(100, -100), 1.0).is_equal_approx(Vector2(100, 60)))
	assert(rules.outcome(0, true, 0, true) == "won")
	assert(rules.outcome(1, false, 2, false) == "lost")
	assert(rules.outcome(1, true, 0, true) == "playing")
	assert(rules.outcome(1, true, 0, false) == "lost")
	print("PASS: blast falloff, shared trajectory, victory priority, player death, delayed ammo defeat")
	quit()
