extends RigidBody2D

var kind: String = "wood"
var extent: Vector2 = Vector2(28, 60)
var health: float = 60.0
var game: Node2D
var expired: bool = false
var lifetime: float = 0.0
var last_speed: float = 0.0
var last_velocity := Vector2.ZERO
var hit_cooldown: float = 0.0
var epoch: int = 0
var tint: Color = Color.WHITE

func _ready() -> void:
	epoch = game.level_epoch
	var shape := CollisionShape2D.new()
	var rectangle := RectangleShape2D.new()
	rectangle.size = extent
	shape.shape = rectangle
	if kind == "boulder":
		var circle := CircleShape2D.new()
		circle.radius = extent.x/2
		shape.shape = circle
		health = 100000
	add_child(shape)
	contact_monitor = true
	max_contacts_reported = 6
	continuous_cd = RigidBody2D.CCD_MODE_CAST_SHAPE
	var material := PhysicsMaterial.new()
	material.friction = 0.8
	material.bounce = 0.08
	physics_material_override = material
	mass = 0.8 if kind in ["enemy","player"] else maxf(0.4, extent.x * extent.y / 1800.0)
	if kind in ["enemy","player"]:
		lock_rotation = true
	if kind == "player":
		collision_layer = 8
		collision_mask = 1
	if kind == "stone":
		health = 150.0
	if kind == "rocket":
		gravity_scale = 1.0
		linear_damp = 0.0
		linear_damp_mode = RigidBody2D.DAMP_MODE_REPLACE
		collision_layer = 2
		collision_mask = 1
	body_entered.connect(_contact)
	queue_redraw()

func _physics_process(delta: float) -> void:
	lifetime += delta
	last_speed = linear_velocity.length()
	last_velocity = linear_velocity
	hit_cooldown = maxf(0,hit_cooldown-delta)
	if kind == "rocket":
		rotation = linear_velocity.angle()
		if Engine.get_physics_frames() % 5 == 0:
			game.smoke(global_position)
		if lifetime > 5.0 or position.x > 660 or position.x < -120 or position.y > 1100:
			detonate.call_deferred()
	elif position.y > 1100:
		if kind in ["enemy","player"]:
			damage.call_deferred(999.0)
		else:
			queue_free()
	if kind == "debris" and lifetime > 5.0:
		queue_free()

func _contact(other: Node) -> void:
	if expired:
		return
	if kind == "rocket":
		detonate.call_deferred()
	elif kind in ["enemy","barrel","player"]:
		var relative := last_velocity
		if other is RigidBody2D:
			relative -= other.linear_velocity
		if lifetime > 0.6 and relative.length() > 115.0 and hit_cooldown <= 0:
			hit_cooldown = 0.15
			damage.call_deferred((relative.length() - 80.0) * 1.1)

func _integrate_forces(body_state: PhysicsDirectBodyState2D) -> void:
	if kind not in ["enemy","player","barrel"] or lifetime < 0.6 or expired or hit_cooldown > 0:
		return
	for i in range(body_state.get_contact_count()):
		var relative := body_state.get_contact_local_velocity_at_position(i)-body_state.get_contact_collider_velocity_at_position(i)
		var impact := maxf(relative.length(),body_state.get_contact_impulse(i).length()/mass)
		if impact > 140:
			hit_cooldown = 0.15
			damage.call_deferred(impact-80)
			break

func damage(amount: float) -> void:
	if expired or kind == "boulder" or not is_inside_tree() or epoch != game.level_epoch:
		return
	health -= amount
	if health > 0:
		return
	expired = true
	if kind == "barrel":
		game.explode.call_deferred(global_position,145.0,epoch)
	elif kind == "enemy":
		game.ragdoll(global_position, linear_velocity)
		game.enemy_killed()
	elif kind == "player":
		game.player_alive = false
		game.ragdoll(global_position,linear_velocity,Color("3048db"))
	elif kind != "debris":
		game.splinters(global_position, extent, kind)
	queue_free()

func detonate() -> void:
	if expired or not is_inside_tree() or epoch != game.level_epoch:
		return
	expired = true
	game.explode(global_position,112.0,epoch)
	queue_free()

func _draw() -> void:
	if is_instance_valid(game) and game.presentation_enabled:
		return
	var rect := Rect2(-extent / 2, extent)
	match kind:
		"enemy", "player":
			draw_person(self, Color("ed4334") if kind == "enemy" else Color("354ce9"))
		"boulder":
			draw_circle(Vector2.ZERO,extent.x/2,Color("8589ad"))
		"rocket":
			draw_colored_polygon(PackedVector2Array([Vector2(-15,-5),Vector2(8,-5),Vector2(16,0),Vector2(8,5),Vector2(-15,5)]), Color("334934"))
			draw_line(Vector2(-13,-7),Vector2(-6,0),Color("14271e"),4)
			draw_line(Vector2(-13,7),Vector2(-6,0),Color("14271e"),4)
		"barrel":
			draw_style_box(_box(Color("cb3829"), 5), rect)
			draw_rect(Rect2(-extent.x/2,-9,extent.x,4), Color("792d27"))
			draw_rect(Rect2(-extent.x/2,7,extent.x,4), Color("792d27"))
			draw_circle(Vector2.ZERO,7,Color("ffe29a"))
			draw_line(Vector2(-3,0),Vector2(3,0),Color("a53624"),3)
		"stone":
			draw_style_box(_box(Color("8589ad"), 4), rect)
			draw_line(rect.position+Vector2(3,3),rect.position+Vector2(extent.x-3,3),Color("b6c0db"),3)
			for i in range(1, int(extent.x / 28)):
				draw_line(Vector2(rect.position.x+i*28,rect.position.y+5),Vector2(rect.position.x+i*28+4,extent.y/2-3),Color("6c7193"),1)
		"debris":
			draw_style_box(_box(tint, 4), rect)
		_:
			draw_style_box(_box(Color("bd8752"), 3),rect)
			draw_rect(Rect2(rect.position+Vector2(2,2),Vector2(extent.x-4,4)),Color("efc183"))
			for i in range(3):
				var y := -extent.y/2 + 10 + i * extent.y/3
				draw_line(Vector2(-extent.x/2+4,y),Vector2(extent.x/2-4,y+4),Color("9d693f"),1)

static func _box(color: Color, radius: int) -> StyleBoxFlat:
	var style := StyleBoxFlat.new()
	style.bg_color = color
	style.set_corner_radius_all(radius)
	style.border_color = color.darkened(0.22)
	style.set_border_width_all(1)
	return style

static func draw_person(node: Node2D, color: Color) -> void:
	# Original rounded silhouette, shaded to resemble a small toy figure.
	var dark := color.darkened(0.28)
	node.draw_line(Vector2(-4,8),Vector2(-8,23),dark,8,true)
	node.draw_line(Vector2(4,8),Vector2(9,23),color,8,true)
	node.draw_line(Vector2(-11,24),Vector2(-4,24),dark,5,true)
	node.draw_line(Vector2(6,24),Vector2(13,24),color,5,true)
	node.draw_style_box(_box(color,5),Rect2(-8,-10,16,23))
	node.draw_line(Vector2(-7,-6),Vector2(-12,5),dark,6,true)
	node.draw_line(Vector2(7,-6),Vector2(12,4),color,6,true)
	node.draw_circle(Vector2(0,-20),10,dark)
	node.draw_circle(Vector2(-2,-22),8,color)
	node.draw_circle(Vector2(-4,-25),3,color.lightened(0.15))
	if color.r > 0.5:
		node.draw_line(Vector2(-13,7),Vector2(20,-1),Color("26323a"),5,true)
		node.draw_line(Vector2(16,0),Vector2(25,-4),Color("17252b"),2,true)
