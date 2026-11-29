extends SceneTree

var game: Node2D

func _init() -> void:
	call_deferred("run")

func wait_seconds(seconds: float) -> void:
	await create_timer(seconds).timeout

func run() -> void:
	game = load("res://main.tscn").instantiate()
	game.settings_path = "user://simulation-test.cfg"
	root.add_child(game)
	game.sound_on = false
	game.haptics_on = false
	for index in range(game.levels.size()):
		game.load_level(index)
		await wait_seconds(1.5)
		assert(game.enemies_left() == game.levels[index].enemies.size(), "Level must remain stable before a shot")
		assert(game.state == "playing")
		assert(game.shots == 3)
		print("PASS: level %d loads and remains stable" % (index+1))
	game.load_level(0)
	await wait_seconds(0.2)
	var press := InputEventMouseButton.new()
	press.button_index = MOUSE_BUTTON_LEFT
	press.pressed = true
	press.position = Vector2(300,610)
	game._unhandled_input(press)
	assert(game.aiming)
	var motion := InputEventMouseMotion.new()
	motion.position = Vector2(370,585)
	game._unhandled_input(motion)
	assert(game.aim_angle < 0)
	var release := InputEventMouseButton.new()
	release.button_index = MOUSE_BUTTON_LEFT
	release.pressed = false
	release.position = motion.position
	game._unhandled_input(release)
	assert(not game.aiming)
	assert(game.shots == 2)
	game.fire()
	assert(game.shots == 2, "No simultaneous rockets")
	assert(game.has_rocket())
	await wait_seconds(5)
	assert(not game.has_rocket(), "Rocket must expire")
	game.load_level(0)
	await wait_seconds(0.2)
	game.explode(Vector2(370,595))
	await wait_seconds(0.1)
	assert(game.enemies_left() < 2, "Blast must kill nearby enemy")
	game.explode(Vector2(458,545))
	await wait_seconds(0.2)
	assert(game.state == "won")
	print("PASS: explosions kill enemies and trigger victory")
	game.load_level(1)
	await wait_seconds(1.0)
	var deck: RigidBody2D
	for body in game.world.get_children():
		if body is RigidBody2D and body.kind == "stone":
			deck = body
	var original_position := deck.position
	game.explode(Vector2(285,700))
	await wait_seconds(3)
	assert(not is_instance_valid(deck) or deck.position.distance_to(original_position)>25,"Destroyed support must collapse deck")
	print("PASS: destroyed support causes physical collapse")
	game.load_level(2)
	await wait_seconds(0.5)
	game.explode(Vector2(370,510))
	await wait_seconds(0.5)
	var barrels := 0
	for body in game.world.get_children():
		if body is RigidBody2D and body.kind == "barrel":
			barrels += 1
	assert(barrels < 2,"Barrels must detonate")
	print("PASS: barrel blast chain reaction")
	game.load_level(0)
	await wait_seconds(0.1)
	game.shots = 0
	game.shot_time = 0
	await wait_seconds(0.5)
	assert(game.state == "playing", "Do not lose during settling")
	await wait_seconds(3)
	assert(game.state == "lost")
	game.load_level(0)
	await wait_seconds(0.1)
	assert(game.shots == 3 and game.enemies_left() == 2 and game.state == "playing")
	game.explode(game.player)
	await wait_seconds(0.1)
	assert(game.state == "lost" and not game.player_alive)
	print("PASS: delayed ammo defeat, retry reset, player blast defeat")
	game.load_level(0)
	game.show_settings()
	assert(game.world.process_mode == Node.PROCESS_MODE_DISABLED)
	game.close_panel()
	assert(game.world.process_mode == Node.PROCESS_MODE_INHERIT)
	print("PASS: settings pause/resume")
	game.load_level(3)
	await wait_seconds(0.1)
	game.update_aim(Vector2(80,600))
	assert(cos(game.aim_angle) < 0,"Right-side player must aim left")
	game.aiming = true
	game._notification(Node.NOTIFICATION_WM_WINDOW_FOCUS_OUT)
	assert(not game.aiming)
	game.aiming = true
	game.show_settings()
	assert(not game.aiming)
	game.close_panel()
	print("PASS: mirrored aiming and focus/pause cancellation")
	game.queue_free()
	await process_frame
	quit()
