extends Node2D

const Rules = preload("res://scripts/rules.gd")
const Actor = preload("res://scripts/actor.gd")
const Terrain = preload("res://scripts/terrain.gd")
const Presentation = preload("res://scripts/presentation.gd")
var presentation: Node
var presentation_enabled: bool = false
var player_body: RigidBody2D
var settings_path: String = "user://settings.cfg"
var coins: int = 0
var best: Dictionary = {}
var kills_this_shot: int = 0
var kill_label: Label
var kill_timer: float = 0.0
var level_epoch: int = 0
var levels: Array = []
var level_index: int = 0
var shots: int = 3
var state: String = "playing"
var player_alive: bool = true
var aiming: bool = false
var aim_angle: float = -0.65
var drag_start: Vector2
var player := Vector2(79, 730)
var world: Node2D
var hud: Control
var panel: Control
var level_label: Label
var shots_label: Label
var enemy_label: Label
var hint_label: Label
var title_label: Label
var effects: Array[Dictionary] = []
var quiet_time: float = 0.0
var shot_time: float = 10.0
var shake: float = 0.0
var sound_on: bool = true
var haptics_on: bool = true
var completed: int = 0
var sound_player: AudioStreamPlayer
var blast_sound: AudioStreamWAV
var settings := ConfigFile.new()

func _ready() -> void:
	levels = JSON.parse_string(FileAccess.get_file_as_string("res://data/levels.json"))
	if settings.load(settings_path) == OK:
		var sound_value: Variant = settings.get_value("settings","sound",true)
		var haptics_value: Variant = settings.get_value("settings","haptics",true)
		var completion_value: Variant = settings.get_value("progress","completed",0)
		var coins_value: Variant = settings.get_value("progress","coins",0)
		var best_value: Variant = settings.get_value("progress","best",{})
		sound_on = sound_value if sound_value is bool else true
		haptics_on = haptics_value if haptics_value is bool else true
		completed = clampi(completion_value,0,levels.size()) if completion_value is int else 0
		coins = maxi(0,coins_value) if coins_value is int else 0
		if best_value is Dictionary:
			for key in best_value:
				if key is String and key.is_valid_int() and int(key)>=0 and int(key)<levels.size() and best_value[key] is int:
					best[key] = clampi(best_value[key],1,int(levels[int(key)].shots))
	make_sound()
	make_hud()
	presentation_enabled = DisplayServer.get_name() != "headless"
	if presentation_enabled:
		presentation = Presentation.new()
		presentation.game = self
		add_child(presentation)
	load_level(0)

func make_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	hud = Control.new()
	hud.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	hud.mouse_filter = Control.MOUSE_FILTER_IGNORE
	layer.add_child(hud)
	var retry_button := button("",Vector2(20,35),Vector2(49,49),func(): load_level(level_index))
	retry_button.icon = preload("res://assets/retry.svg")
	retry_button.icon_alignment = HORIZONTAL_ALIGNMENT_CENTER
	retry_button.tooltip_text = "Retry level"
	var options_button := button("",Vector2(471,35),Vector2(49,49),show_settings)
	options_button.icon = preload("res://assets/settings.svg")
	options_button.icon_alignment = HORIZONTAL_ALIGNMENT_CENTER
	options_button.tooltip_text = "Options"
	button("LEVELS",Vector2(20,190),Vector2(92,36),show_levels).add_theme_font_size_override("font_size",14)
	kill_label = label("",Rect2(30,242,480,50),27)
	level_label = label("", Rect2(150,34,240,43),31)
	shots_label = label("",Rect2(190,83,160,41),26)
	enemy_label = label("",Rect2(350,140,170,28),16)
	title_label = label("",Rect2(20,139,310,28),16)
	title_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
	hint_label = label("",Rect2(30,332,480,80),23)
	label("BLAST PUZZLE",Rect2(20,904,500,24),15).modulate = Color("8b612e")
	label("Drag to aim  /  Release to fire",Rect2(20,930,500,20),13).modulate = Color("8b612e")

func label(text: String, rect: Rect2, size: int, parent: Control = null) -> Label:
	var node := Label.new()
	node.text = text
	node.position = rect.position
	node.size = rect.size
	node.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	node.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	node.add_theme_font_size_override("font_size",size)
	node.add_theme_color_override("font_color",Color.WHITE)
	node.add_theme_color_override("font_outline_color",Color("263647"))
	node.add_theme_constant_override("outline_size",5 if size > 20 else 2)
	(parent if parent != null else hud).add_child(node)
	return node

func button(text: String, pos: Vector2, size: Vector2, action: Callable, parent: Control = null, color: Color = Color("f5f5e9")) -> Button:
	var node := Button.new()
	node.text = text
	node.position = pos
	node.size = size
	node.add_theme_font_size_override("font_size",24)
	node.add_theme_color_override("font_color",Color("263647"))
	var style: StyleBoxFlat = Actor._box(color,12)
	style.shadow_color = color.darkened(0.4)
	style.shadow_size = 0
	style.shadow_offset = Vector2(0,5)
	node.add_theme_stylebox_override("normal",style)
	node.add_theme_stylebox_override("hover",Actor._box(color.lightened(0.1),12))
	node.add_theme_stylebox_override("pressed",Actor._box(color.darkened(0.1),12))
	node.pressed.connect(action)
	(parent if parent != null else hud).add_child(node)
	return node

func load_level(index: int) -> void:
	level_epoch += 1
	if is_instance_valid(world):
		remove_child(world)
		world.queue_free()
	if is_instance_valid(panel):
		panel.queue_free()
		panel = null
	world = Node2D.new()
	add_child(world)
	level_index = posmod(index,levels.size())
	var data: Dictionary = levels[level_index]
	var start: Array = data.get("player",[79,730])
	player = Vector2(start[0],start[1])
	aim_angle = -0.65 if player.x < 270 else -PI+0.65
	shots = int(data.shots)
	state = "playing"
	player_alive = true
	aiming = false
	effects.clear()
	quiet_time = 0.0
	shot_time = 10.0
	kills_this_shot = 0
	kill_label.text = ""
	for terrain in data.terrain:
		var body := Terrain.new()
		body.position = Vector2(terrain[0]+terrain[2]/2.0,terrain[1]+terrain[3]/2.0)
		body.extent = Vector2(terrain[2],terrain[3])
		body.game = self
		world.add_child(body)
	for slab in data.get("slabs",[]):
		var body := Terrain.new()
		body.position = Vector2(slab[0],slab[1])
		body.extent = Vector2(slab[2],slab[3])
		body.anchored = false
		body.game = self
		world.add_child(body)
	for block in data.blocks:
		spawn(str(block[4]),Vector2(block[0],block[1]),Vector2(block[2],block[3]))
	for enemy in data.enemies:
		spawn("enemy",Vector2(enemy[0],enemy[1]),Vector2(18,50))
	for barrel in data.barrels:
		spawn("barrel",Vector2(barrel[0],barrel[1]),Vector2(26,42))
	for rock in data.get("boulders",[]):
		spawn("boulder",Vector2(rock[0],rock[1]),Vector2(rock[2]*2,rock[2]*2))
	player_body = spawn("player",player,Vector2(18,50))
	hint_label.text = str(data.hint)
	hint_label.show()
	refresh_hud()
	queue_redraw()

func spawn(kind: String, pos: Vector2, extent: Vector2) -> Actor:
	var body := Actor.new()
	body.kind = kind
	body.extent = extent
	body.position = pos
	body.game = self
	world.add_child(body)
	return body

func enemies_left() -> int:
	var count := 0
	for body in world.get_children():
		if body is Actor and body.kind == "enemy" and not body.expired:
			count += 1
	return count

func refresh_hud() -> void:
	level_label.text = "Lvl %d" % (level_index+1)
	shots_label.text = ""
	title_label.text = "%02d  /  %s" % [level_index+1,levels[level_index].name]
	enemy_label.text = "%d ENEMIES" % enemies_left()

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventKey and event.pressed and event.keycode == KEY_ESCAPE:
		aiming = false
		if is_instance_valid(panel):
			close_panel()
		return
	if state != "playing" or is_instance_valid(panel) or shots <= 0 or has_rocket():
		return
	if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		if event.pressed and event.position.y > 180:
			aiming = true
			drag_start = event.position
			update_aim(event.position)
		elif not event.pressed and aiming:
			aiming = false
			if drag_start.distance_to(event.position) > 7:
				fire()
	elif event is InputEventMouseMotion and aiming:
		update_aim(event.position)

func _notification(what: int) -> void:
	if what == NOTIFICATION_WM_WINDOW_FOCUS_OUT:
		aiming = false

func update_aim(point: Vector2) -> void:
	point = screen_to_world(point)
	if point.distance_to(player) > 8:
		aim_angle = (point - player).angle()
	queue_redraw()

func screen_to_world(point: Vector2) -> Vector2:
	var view: Dictionary = levels[level_index].get("camera",{"center":[270,480],"height":960})
	return (point-Vector2(270,480))*float(view.height)/960+Vector2(view.center[0],view.center[1])

func world_to_screen(point: Vector2) -> Vector2:
	var view: Dictionary = levels[level_index].get("camera",{"center":[270,480],"height":960})
	return (point-Vector2(view.center[0],view.center[1]))*960/float(view.height)+Vector2(270,480)

func muzzle() -> Vector2:
	return player + Vector2(35,0).rotated(aim_angle)

func fire() -> void:
	if shots <= 0 or state != "playing" or has_rocket():
		return
	shots -= 1
	kills_this_shot = 0
	shot_time = 0
	quiet_time = 0
	hint_label.hide()
	var rocket := spawn("rocket",muzzle(),Vector2(25,9))
	rocket.linear_velocity = Vector2.from_angle(aim_angle)*Rules.SPEED
	if is_instance_valid(player_body):
		player_body.apply_central_impulse(-Vector2.from_angle(aim_angle)*4)
	refresh_hud()
	if haptics_on:
		Input.vibrate_handheld(25)

func has_rocket() -> bool:
	for body in world.get_children():
		if body is Actor and body.kind == "rocket" and not body.expired:
			return true
	return false

func _physics_process(delta: float) -> void:
	if not is_instance_valid(world) or state != "playing" or is_instance_valid(panel):
		return
	shot_time += delta
	if is_instance_valid(player_body) and player_alive:
		player = player_body.position
	var moving := false
	for body in world.get_children():
		if body is RigidBody2D and not body.freeze and body.linear_velocity.length() > 16 and not (body is Actor and body.kind == "debris"):
			moving = true
	quiet_time = 0 if moving or has_rocket() else quiet_time + delta
	var busy := has_rocket() or shot_time < 2.0 or (quiet_time < 1.2 and shot_time < 12.0)
	var result: String = Rules.outcome(enemies_left(),player_alive,shots,busy)
	if result != "playing":
		state = result
		aiming = false
		if result == "won":
			var timer := Timer.new()
			timer.wait_time = 1.3
			timer.one_shot = true
			world.add_child(timer)
			var epoch := level_epoch
			timer.timeout.connect(func(): show_result(epoch); timer.queue_free())
			timer.start()
		else:
			show_result.call_deferred(level_epoch)
	refresh_hud()

func _process(delta: float) -> void:
	for i in range(effects.size()-1,-1,-1):
		effects[i].age += delta
		if effects[i].age > effects[i].life:
			effects.remove_at(i)
	shake = maxf(0,shake-delta*25)
	kill_timer = maxf(0,kill_timer-delta)
	if kill_timer <= 0 and is_instance_valid(kill_label):
		kill_label.text = ""
	# Shake the rendered canvas; moving the physics parent resets body transforms.
	get_viewport().canvas_transform = Transform2D(0,Vector2(sin(Time.get_ticks_msec()*0.1),cos(Time.get_ticks_msec()*0.13))*shake)
	queue_redraw()

func smoke(point: Vector2) -> void:
	effects.append({"pos":point,"age":0.0,"life":0.5,"type":"smoke"})

func explode(point: Vector2, radius: float = Rules.RADIUS, epoch: int = -1) -> void:
	if epoch >= 0 and epoch != level_epoch:
		return
	if OS.get_cmdline_user_args().has("trace"):
		print("BLAST ",point," player ",player)
	quiet_time = 0
	shot_time = 0
	shake = 5
	effects.append({"pos":point,"age":0.0,"life":0.55,"type":"blast","radius":radius})
	if sound_on:
		sound_player.play()
	if haptics_on:
		Input.vibrate_handheld(70)
	for body in world.get_children():
		if body is Terrain and not body.expired:
			body.carve.call_deferred(point,radius*0.54)
			if not body.freeze:
				var power: float = Rules.falloff(point.distance_to(body.global_position),radius+body.extent.length()*0.3)
				body.apply_central_impulse((body.global_position-point).normalized()*power*220)
		if body is Actor and not body.expired and body.kind != "rocket":
			var distance: float = maxf(0,point.distance_to(body.global_position)-body.extent.length()*0.25)
			var power: float = Rules.falloff(distance,radius)
			if power > 0:
				var direction: Vector2 = (body.global_position-point).normalized()
				body.apply_central_impulse((direction+Vector2(0,-0.45))*power*480.0*sqrt(body.mass))
				body.apply_torque_impulse(power*randf_range(-100,100))
				body.damage.call_deferred(power*190)

func enemy_killed() -> void:
	kills_this_shot += 1
	if kills_this_shot >= 2:
		kill_label.text = "DOUBLE KILL!" if enemies_left() > 0 else "TOTAL ANNIHILATION!"
		kill_timer = 2.0

func ragdoll(point: Vector2, velocity: Vector2, color: Color = Color("ec4939")) -> void:
	var parts: Array[RigidBody2D] = []
	var offsets := [Vector2(0,-20),Vector2.ZERO,Vector2(-11,2),Vector2(11,2),Vector2(-6,18),Vector2(6,18)]
	for i in range(offsets.size()):
		var limb := spawn("debris",point+offsets[i],Vector2(16,16) if i==0 else Vector2(8,20))
		limb.tint = color
		limb.collision_layer = 4
		limb.collision_mask = 1
		limb.linear_velocity = velocity + Vector2(randf_range(-25,25),-50)
		parts.append(limb)
	for i in [0,2,3,4,5]:
		var joint := PinJoint2D.new()
		joint.position = point + offsets[i]*0.5
		world.add_child(joint)
		joint.node_a = joint.get_path_to(parts[1])
		joint.node_b = joint.get_path_to(parts[i])
		var timer := Timer.new()
		timer.wait_time = 5
		timer.one_shot = true
		joint.add_child(timer)
		timer.timeout.connect(joint.queue_free)
		timer.start()

func splinters(point: Vector2, extent: Vector2, material: String) -> void:
	for i in range(4):
		var bit := spawn("debris",point+Vector2(randf_range(-extent.x/3,extent.x/3),randf_range(-extent.y/3,extent.y/3)),Vector2(7,12))
		bit.tint = Color("8589ad") if material == "stone" else Color("d3a46a")
		bit.collision_layer = 4
		bit.collision_mask = 1
		bit.linear_velocity = Vector2(randf_range(-170,170),randf_range(-180,-50))
		bit.angular_velocity = randf_range(-8,8)

func make_panel() -> Control:
	aiming = false
	var overlay := ColorRect.new()
	overlay.color = Color(0.06,0.16,0.26,0.4)
	overlay.size = Vector2(540,960)
	hud.add_child(overlay)
	panel = overlay
	var card := Panel.new()
	card.position = Vector2(48,270)
	card.size = Vector2(444,420)
	card.add_theme_stylebox_override("panel",Actor._box(Color("e9f2ed"),24))
	overlay.add_child(card)
	return overlay

func show_result(epoch: int = -1) -> void:
	if epoch >= 0 and epoch != level_epoch:
		return
	if state == "won":
		completed = maxi(completed,level_index+1)
		var used: int = int(levels[level_index].shots)-shots
		var key := str(level_index)
		if not best.has(key):
			coins += 100+shots*25
		best[key] = mini(int(best.get(key,99)),used)
		save_settings()
	var overlay := make_panel()
	label("LEVEL CLEAR!" if state=="won" else "TRY AGAIN",Rect2(60,305,420,55),38,overlay)
	label("Nice shot. Big consequences." if state=="won" else ("Watch out for your own blast!" if not player_alive else "Every rocket counts."),Rect2(60,380,420,40),20,overlay)
	label("%d / %d rockets used  ·  %d coins" % [int(levels[level_index].shots)-shots,int(levels[level_index].shots),coins],Rect2(70,438,400,35),20,overlay)
	button("NEXT LEVEL" if state=="won" and level_index<levels.size()-1 else "PLAY AGAIN",Vector2(95,506),Vector2(350,64),func(): load_level(level_index+1 if state=="won" else level_index),overlay,Color("75d953"))
	button("RETRY LEVEL",Vector2(95,592),Vector2(350,54),func(): load_level(level_index),overlay)

func show_settings() -> void:
	if is_instance_valid(panel):
		return
	var overlay := make_panel()
	world.process_mode = Node.PROCESS_MODE_DISABLED
	label("OPTIONS",Rect2(70,298,400,55),36,overlay)
	button("SOUND: " + ("ON" if sound_on else "OFF"),Vector2(95,382),Vector2(350,58),func(): sound_on = not sound_on; save_settings(); close_panel(); show_settings(),overlay)
	button("HAPTICS: " + ("ON" if haptics_on else "OFF"),Vector2(95,462),Vector2(350,58),func(): haptics_on = not haptics_on; save_settings(); close_panel(); show_settings(),overlay)
	button("BACK TO GAME",Vector2(95,568),Vector2(350,64),close_panel,overlay,Color("75d953"))
	label("Offline. No ads. Just destruction.",Rect2(50,700,440,35),18,overlay)

func close_panel() -> void:
	if is_instance_valid(panel):
		panel.queue_free()
		panel = null
	world.process_mode = Node.PROCESS_MODE_INHERIT

func save_settings() -> void:
	settings.set_value("progress","version",2)
	settings.set_value("settings","sound",sound_on)
	settings.set_value("settings","haptics",haptics_on)
	settings.set_value("progress","completed",completed)
	settings.set_value("progress","coins",coins)
	settings.set_value("progress","best",best)
	var result := settings.save(settings_path)
	if result != OK:
		push_warning("Could not save progress: %s" % error_string(result))

func show_levels() -> void:
	if is_instance_valid(panel):
		return
	var overlay := make_panel()
	world.process_mode = Node.PROCESS_MODE_DISABLED
	label("LEVELS",Rect2(60,292,420,50),32,overlay)
	for i in range(levels.size()):
		var index := i
		var item := button(str(i+1),Vector2(83+(i%5)*76,375+(i/5)*85),Vector2(65,65),func(): load_level(index),overlay,Color("75d953") if best.has(str(i)) else Color("f5f5e9"))
		item.tooltip_text = str(levels[i].name)
	button("BACK",Vector2(100,589),Vector2(340,57),close_panel,overlay)

func make_sound() -> void:
	var bytes := PackedByteArray()
	bytes.resize(11025)
	var rng := RandomNumberGenerator.new()
	rng.seed = 11
	for i in range(bytes.size()):
		var fade := pow(1.0-float(i)/bytes.size(),3)
		bytes[i] = int((rng.randf_range(-1,1)*0.65+sin(i*0.035)*0.35)*fade*110) & 255
	blast_sound = AudioStreamWAV.new()
	blast_sound.format = AudioStreamWAV.FORMAT_8_BITS
	blast_sound.mix_rate = 22050
	blast_sound.data = bytes
	sound_player = AudioStreamPlayer.new()
	sound_player.stream = blast_sound
	sound_player.volume_db = -12
	add_child(sound_player)

func _draw() -> void:
	for i in range(96):
		draw_rect(Rect2(0,i*10,540,11),Color("49aff6").lerp(Color("d6fff4"),float(i)/96))
	if levels.is_empty():
		return
	if presentation_enabled and is_instance_valid(presentation):
		draw_texture_rect(presentation.viewport.get_texture(),Rect2(0,0,540,960),false)
	draw_style_box(Actor._box(Color(0.14,0.47,0.67,0.32),13),Rect2(194,83,152,47))
	for i in range(3):
		draw_set_transform(Vector2(226+i*44,106),0.4)
		var ammo_color := Color("484e55") if i < shots else Color("d9e9f9")
		draw_style_box(Actor._box(ammo_color,2),Rect2(-7,-9,14,23))
		draw_colored_polygon(PackedVector2Array([Vector2(-7,-9),Vector2(-5,-16),Vector2(0,-19),Vector2(5,-16),Vector2(7,-9)]),ammo_color)
		draw_line(Vector2(-5,8),Vector2(5,8),ammo_color.darkened(0.25),2)
	draw_set_transform(Vector2.ZERO)
	if aiming:
		var origin := muzzle()
		var velocity := Vector2.from_angle(aim_angle)*Rules.SPEED
		var previous := origin
		for i in range(1,28):
			var point := Rules.trajectory(origin,velocity,i*0.035)
			var query := PhysicsRayQueryParameters2D.create(previous,point,1)
			if not get_world_2d().direct_space_state.intersect_ray(query).is_empty():
				break
			draw_circle(world_to_screen(point),3.5,Color("344555"))
			draw_circle(world_to_screen(point),2.3,Color(1,1,1,1.0-i/35.0))
			previous = point
	for effect in effects:
		var t: float = effect.age/effect.life
		var point: Vector2 = world_to_screen(effect.pos)
		if effect.type == "smoke":
			draw_circle(point+Vector2(0,-t*12),3+t*7,Color(1,1,1,(1-t)*0.65))
		else:
			var radius: float = effect.radius
			draw_arc(point,radius*t,0,TAU,48,Color(1,0.9,0.5,1-t),4)
			draw_circle(point,radius*0.55*(1-t),Color(1,0.51,0.09,1-t))
			draw_circle(point,radius*0.32*(1-t),Color(1,0.94,0.61,1-t))
			for i in range(10):
				var direction := Vector2.from_angle(i*TAU/10)
				draw_circle(point+direction*radius*t,4*(1-t),Color(1,0.85,0.4,1-t))
