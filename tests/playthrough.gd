extends SceneTree

func _init() -> void:
	call_deferred("run")

func check(condition: bool, message: String) -> bool:
	if not condition:
		push_error(message)
		quit(1)
	return condition

func run() -> void:
	seed(47)
	var game = load("res://main.tscn").instantiate()
	game.settings_path = "user://playthrough-test.cfg"
	root.add_child(game)
	game.sound_on = false
	game.haptics_on = false
	var indices: Array = range(game.levels.size())
	for argument in OS.get_cmdline_user_args():
		if argument.begins_with("seed="):
			seed(int(argument.trim_prefix("seed=")))
		if argument.begins_with("level="):
			indices = [int(argument.trim_prefix("level="))-1]
	for index in indices:
		game.load_level(index)
		await create_timer(1.5).timeout
		if not check(game.state=="playing","Level %d must be stable before play" % (index+1)):
			return
		for shot in game.levels[index].solutions:
			if game.state == "won":
				break
			var pointer: Vector2 = game.player+Vector2.from_angle(float(shot.angle))*300
			var press := InputEventMouseButton.new()
			press.button_index = MOUSE_BUTTON_LEFT
			press.pressed = true
			press.position = pointer-Vector2(10,0)
			game._unhandled_input(press)
			var motion := InputEventMouseMotion.new()
			motion.position = pointer
			game._unhandled_input(motion)
			var release := InputEventMouseButton.new()
			release.button_index = MOUSE_BUTTON_LEFT
			release.position = pointer
			game._unhandled_input(release)
			await create_timer(float(shot.wait)).timeout
			print("Level ",index+1," shots left ",game.shots," enemies ",game.enemies_left()," state ",game.state)
		if not check(game.state=="won","Level %d replay failed within ammo budget" % (index+1)):
			for body in game.world.get_children():
				if body is RigidBody2D and body.get("kind")=="enemy":
					print("Survivor: ",body.position," hp ",body.health)
			return
		print("PASS: level %d completed through saved pointer inputs" % (index+1))
	game.queue_free()
	await process_frame
	quit()
