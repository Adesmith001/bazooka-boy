extends SceneTree
const Rules = preload("res://scripts/rules.gd")

func _init() -> void:
	call_deferred("run")

func run() -> void:
	var game = load("res://main.tscn").instantiate()
	root.add_child(game)
	game.sound_on = false
	game.haptics_on = false
	var solutions := [
		[Vector2(370,585),Vector2(458,535)],
		[Vector2(285,700),Vector2(466,650)],
		[Vector2(370,503),Vector2(493,545),Vector2(468,717)]
	]
	for index in range(3):
		game.load_level(index)
		await create_timer(1.5).timeout
		for target in solutions[index]:
			if game.state == "won":
				break
			var dx: float = target.x-game.player.x
			var height: float = game.player.y-target.y
			var v2: float = Rules.SPEED*Rules.SPEED
			var root_term := sqrt(v2*v2-Rules.GRAVITY*(Rules.GRAVITY*dx*dx+2*height*v2))
			# Lob over the fallen tower to reach the far enemy on level two.
			var lob: bool = index == 1 and target.x > 400
			game.aim_angle = -atan((v2+(root_term if lob else -root_term))/(Rules.GRAVITY*dx))
			game.fire()
			await create_timer(6).timeout
			print("Level ",index+1," shots left ",game.shots," enemies ",game.enemies_left()," state ",game.state)
		assert(game.state == "won", "Level %d must be solvable with actual rockets" % (index+1))
		print("PASS: level %d completed using actual rockets" % (index+1))
	game.queue_free()
	await process_frame
	quit()
