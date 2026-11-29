extends SceneTree

func _init() -> void:
	call_deferred("run")

func run() -> void:
	seed(47)
	var game = load("res://main.tscn").instantiate()
	game.settings_path = "user://demo-test.cfg"
	root.add_child(game)
	game.sound_on = true
	game.haptics_on = false
	for index in [7,6,9]:
		game.load_level(index)
		await create_timer(1.0).timeout
		var pointer: Vector2 = game.player+Vector2.from_angle(float(game.levels[index].solutions[0].angle))*300
		var press := InputEventMouseButton.new()
		press.button_index = MOUSE_BUTTON_LEFT
		press.pressed = true
		press.position = pointer-Vector2(10,0)
		game._unhandled_input(press)
		var motion := InputEventMouseMotion.new()
		motion.position = pointer
		game._unhandled_input(motion)
		await create_timer(0.8).timeout
		var release := InputEventMouseButton.new()
		release.button_index = MOUSE_BUTTON_LEFT
		release.position = pointer
		game._unhandled_input(release)
		await create_timer(5.5).timeout
	game.queue_free()
	await process_frame
	quit()
