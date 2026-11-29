extends SceneTree

func _init() -> void:
	call_deferred("run")

func run() -> void:
	var game = load("res://main.tscn").instantiate()
	game.settings_path = "user://visual-test.cfg"
	root.add_child(game)
	await create_timer(1.5).timeout
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("res://docs/portrait.png")
	game.load_level(1)
	await create_timer(1.5).timeout
	game.aiming = true
	game.aim_angle = -0.8
	await process_frame
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("res://docs/aiming.png")
	game.aiming = false
	game.show_settings()
	await process_frame
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("res://docs/options.png")
	game.close_panel()
	game.load_level(2)
	await create_timer(1.5).timeout
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("res://docs/chain-reaction.png")
	game.load_level(3)
	await create_timer(1.0).timeout
	game.aiming = true
	game.update_aim(Vector2(80,615))
	await process_frame
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("res://docs/reverse-aim.png")
	game.load_level(7)
	await create_timer(1.0).timeout
	game.explode(Vector2(340,650))
	await create_timer(0.2).timeout
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("res://docs/slab-blast.png")
	game.load_level(0)
	await create_timer(1.0).timeout
	game.explode(Vector2(235,760))
	await create_timer(0.8).timeout
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("res://docs/crater.png")
	game.show_levels()
	await process_frame
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("res://docs/level-select.png")
	quit()
