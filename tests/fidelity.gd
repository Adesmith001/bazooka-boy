extends SceneTree

func _init() -> void:
	call_deferred("run")

func run() -> void:
	var terrain_script = load("res://scripts/terrain.gd")
	if terrain_script == null:
		push_error("Missing blast-cuttable terrain")
		quit(1)
		return
	var terrain = terrain_script.new()
	terrain.extent = Vector2(200,160)
	terrain.position = Vector2(270,600)
	root.add_child(terrain)
	await physics_frame
	var original: float = terrain.area()
	terrain.carve(Vector2(270,600),58)
	assert(terrain.area() < original-9000,"Centered crater must remove actual geometry")
	await physics_frame
	var query := PhysicsPointQueryParameters2D.new()
	query.position = Vector2(270,600)
	assert(root.world_2d.direct_space_state.intersect_point(query).is_empty(),"Crater must clear collision")
	query.position = Vector2(326,600)
	assert(root.world_2d.direct_space_state.intersect_point(query).is_empty(),"Crater edge must be open")
	query.position = Vector2(334,600)
	assert(not root.world_2d.direct_space_state.intersect_point(query).is_empty(),"Surviving rim must retain collision")
	terrain.free()
	var slab = terrain_script.new()
	slab.extent = Vector2(240,40)
	slab.position = Vector2(270,550)
	slab.anchored = false
	root.add_child(slab)
	slab.carve(Vector2(270,550),58)
	assert(root.get_child_count() >= 2,"Severed slab must become independent fragments")
	for child in root.get_children():
		child.queue_free()
	await process_frame
	print("PASS: real crater area, crater collision, independent severed fragments")
	var game = load("res://main.tscn").instantiate()
	game.settings_path = "user://fidelity-test.cfg"
	root.add_child(game)
	game.sound_on = false
	game.haptics_on = false
	await physics_frame
	var rocket = game.spawn("rocket",Vector2(160,300),Vector2(25,9))
	rocket.linear_velocity = Vector2(150,-150)
	await physics_frame
	var origin: Vector2 = rocket.position
	var velocity: Vector2 = rocket.linear_velocity
	for i in range(120):
		await physics_frame
	var expected: Vector2 = game.Rules.trajectory(origin,velocity,1.0)
	assert(rocket.position.distance_to(expected)<3,"Actual rocket must match the shared dotted preview")
	rocket.queue_free()
	var before := 0.0
	for body in game.world.get_children():
		if body is RigidBody2D and body.get("kind")=="sand":
			before += body.area()
	game.explode(Vector2(300,760))
	await process_frame
	await physics_frame
	var after := 0.0
	for body in game.world.get_children():
		if body is RigidBody2D and body.get("kind")=="sand":
			after += body.area()
	assert(after<before)
	var old_epoch: int = game.level_epoch
	game.load_level(0)
	game.explode(game.player,112,old_epoch)
	assert(game.player_alive,"A delayed blast from a previous level must be ignored")
	var restored := 0.0
	for body in game.world.get_children():
		if body is RigidBody2D and body.get("kind")=="sand":
			restored += body.area()
	assert(is_equal_approx(restored,before),"Retry must restore original terrain geometry")
	game.queue_free()
	await process_frame
	print("PASS: trajectory matches physics, crater retry reset, stale blast cancellation")
	var invalid := ConfigFile.new()
	invalid.set_value("progress","completed","bad")
	invalid.set_value("progress","coins","bad")
	invalid.set_value("progress","best",["bad"])
	invalid.set_value("settings","sound","bad")
	invalid.save("user://invalid-save-test.cfg")
	var recovered = load("res://main.tscn").instantiate()
	recovered.settings_path = "user://invalid-save-test.cfg"
	root.add_child(recovered)
	assert(recovered.coins==0 and recovered.completed==0 and recovered.best.is_empty() and recovered.sound_on)
	recovered.coins = 123
	recovered.best["0"] = 2
	recovered.save_settings()
	recovered.queue_free()
	await process_frame
	var restored_game = load("res://main.tscn").instantiate()
	restored_game.settings_path = "user://invalid-save-test.cfg"
	root.add_child(restored_game)
	assert(restored_game.coins==123 and restored_game.best["0"]==2)
	restored_game.queue_free()
	await process_frame
	print("PASS: invalid save values recover safely and valid progress persists")
	quit()
