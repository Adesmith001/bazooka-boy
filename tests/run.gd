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
	var levels = JSON.parse_string(FileAccess.get_file_as_string("res://data/levels.json"))
	assert(levels is Array and levels.size() == 10)
	for level in levels:
		assert(level.shots == 3 and not level.enemies.is_empty())
		assert(level.player.size()==2 and level.solutions.size()<=level.shots)
		for terrain in level.terrain:
			assert(terrain.size() == 4 and terrain[2] > 0 and terrain[3] > 0)
		for block in level.blocks:
			assert(block.size() == 5 and block[2] > 0 and block[3] > 0)
			assert(block[4] in ["wood", "stone"])
	print("PASS: blast falloff, shared trajectory, victory priority, player death, delayed ammo defeat")
	print("PASS: ten valid levels, saved solutions, ammunition and material definitions")
	quit()
