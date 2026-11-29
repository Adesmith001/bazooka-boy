extends Node

const Terrain = preload("res://scripts/terrain.gd")
const Actor = preload("res://scripts/actor.gd")
var game: Node2D
var viewport: SubViewport
var scene: Node3D
var camera: Camera3D
var visuals: Dictionary = {}
var materials: Dictionary = {}

func _ready() -> void:
	viewport = SubViewport.new()
	viewport.size = Vector2i(540,960)
	viewport.transparent_bg = true
	viewport.own_world_3d = true
	viewport.render_target_update_mode = SubViewport.UPDATE_ALWAYS
	viewport.msaa_3d = Viewport.MSAA_2X
	add_child(viewport)
	scene = Node3D.new()
	viewport.add_child(scene)
	camera = Camera3D.new()
	camera.projection = Camera3D.PROJECTION_ORTHOGONAL
	camera.keep_aspect = Camera3D.KEEP_HEIGHT
	camera.size = 9.6
	camera.position = Vector3(2.7,-4.8,20)
	scene.add_child(camera)
	camera.current = true
	var light := DirectionalLight3D.new()
	light.rotation_degrees = Vector3(-35,-35,-20)
	light.light_energy = 1.15
	scene.add_child(light)
	var environment := WorldEnvironment.new()
	var settings := Environment.new()
	settings.background_mode = Environment.BG_CLEAR_COLOR
	settings.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	settings.ambient_light_color = Color("cce6ff")
	settings.ambient_light_energy = 0.65
	settings.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	environment.environment = settings
	scene.add_child(environment)

func mat(color: Color) -> StandardMaterial3D:
	var key := color.to_html()
	if materials.has(key):
		return materials[key]
	var result := StandardMaterial3D.new()
	result.albedo_color = color
	result.roughness = 0.48
	result.cull_mode = BaseMaterial3D.CULL_DISABLED
	materials[key] = result
	return result

func mesh(parent: Node3D, resource: Mesh, point: Vector3, color: Color) -> MeshInstance3D:
	var node := MeshInstance3D.new()
	node.mesh = resource
	node.material_override = mat(color)
	node.position = point
	parent.add_child(node)
	return node

func sphere(parent: Node3D, point: Vector3, radius: float, color: Color, scale_size: Vector3 = Vector3.ONE) -> MeshInstance3D:
	var shape := SphereMesh.new()
	shape.radius = radius
	shape.height = radius*2
	shape.radial_segments = 12
	shape.rings = 6
	var node := mesh(parent,shape,point,color)
	node.scale = scale_size
	return node

func box(parent: Node3D, point: Vector3, size: Vector3, color: Color) -> MeshInstance3D:
	var shape := BoxMesh.new()
	shape.size = size
	return mesh(parent,shape,point,color)

func limb(parent: Node3D, a: Vector3, b: Vector3, radius: float, color: Color) -> void:
	var shape := CapsuleMesh.new()
	shape.radius = radius
	shape.height = maxf(a.distance_to(b),radius*2)
	shape.radial_segments = 8
	shape.rings = 3
	var node := mesh(parent,shape,(a+b)*0.5,color)
	var direction := (b-a).normalized()
	if absf(direction.dot(Vector3.UP)) < 0.999:
		node.quaternion = Quaternion(Vector3.UP,direction)

func launcher(parent: Node3D) -> Node3D:
	var gun := Node3D.new()
	gun.name = "Gun"
	parent.add_child(gun)
	var tube := CylinderMesh.new()
	tube.top_radius = 0.047
	tube.bottom_radius = 0.047
	tube.height = 0.48
	tube.radial_segments = 12
	mesh(gun,tube,Vector3(0.04,0,0.15),Color("456a25")).rotation.z = PI/2
	var cone := CylinderMesh.new()
	cone.top_radius = 0.10
	cone.bottom_radius = 0.045
	cone.height = 0.10
	cone.radial_segments = 12
	mesh(gun,cone,Vector3(0.32,0,0.15),Color("456a25")).rotation.z = -PI/2
	box(gun,Vector3(-0.16,0,0.15),Vector3(0.05,0.13,0.13),Color("547b2d"))
	box(gun,Vector3(0.10,-0.08,0.15),Vector3(0.05,0.13,0.05),Color("34551c"))
	return gun

func person(parent: Node3D, color: Color, player: bool) -> void:
	sphere(parent,Vector3(0,0.20,0),0.10,color,Vector3(0.9,1.05,0.9))
	sphere(parent,Vector3(0,0.015,0),0.095,color,Vector3(0.85,1.40,0.66))
	limb(parent,Vector3(-0.04,-0.05,0),Vector3(-0.08,-0.20,0),0.041,color)
	limb(parent,Vector3(0.04,-0.05,0),Vector3(0.09,-0.20,0),0.041,color)
	sphere(parent,Vector3(-0.085,-0.22,0.025),0.048,color,Vector3(1.1,0.55,1.4))
	sphere(parent,Vector3(0.095,-0.22,0.025),0.048,color,Vector3(1.1,0.55,1.4))
	limb(parent,Vector3(-0.075,0.075,0),Vector3(-0.12,-0.02,0.10),0.033,color)
	limb(parent,Vector3(0.075,0.075,0),Vector3(0.13,0,0.14),0.033,color)
	if player:
		launcher(parent)
	else:
		var gun := box(parent,Vector3(0.04,-0.005,0.14),Vector3(0.37,0.045,0.045),Color("20292b"))
		gun.rotation.z = 0.15
		box(parent,Vector3(-0.01,-0.055,0.14),Vector3(0.06,0.11,0.04),Color("20292b"))

func make_actor(body: RigidBody2D) -> Node3D:
	var node := Node3D.new()
	scene.add_child(node)
	match body.kind:
		"player", "enemy":
			person(node,Color("233bdb") if body.kind=="player" else Color("e42d19"),body.kind=="player")
		"boulder":
			var rock := SphereMesh.new()
			rock.radius = body.extent.x/200
			rock.height = body.extent.x/100
			rock.radial_segments = 10
			rock.rings = 5
			mesh(node,rock,Vector3.ZERO,Color("777da2"))
		"barrel":
			var barrel := CylinderMesh.new()
			barrel.top_radius = 0.13
			barrel.bottom_radius = 0.13
			barrel.height = 0.42
			barrel.radial_segments = 12
			mesh(node,barrel,Vector3.ZERO,Color("c8301d"))
			for y in [-0.13,0.13]:
				var ring := TorusMesh.new()
				ring.inner_radius = 0.118
				ring.outer_radius = 0.14
				ring.rings = 12
				ring.ring_segments = 6
				mesh(node,ring,Vector3(0,y,0),Color("743326"))
			box(node,Vector3(0,0,0.13),Vector3(0.13,0.13,0.01),Color("ffce51"))
		"rocket":
			var shell := CapsuleMesh.new()
			shell.radius = 0.045
			shell.height = 0.25
			mesh(node,shell,Vector3.ZERO,Color("35422b")).rotation.z = PI/2
		_:
			var color: Color = body.tint if body.kind=="debris" else (Color("8586a5") if body.kind=="stone" else Color("a4703e"))
			if body.kind=="debris" and color.b > color.r:
				sphere(node,Vector3.ZERO,body.extent.x/200,color,Vector3(1,body.extent.y/body.extent.x,0.8))
			else:
				box(node,Vector3.ZERO,Vector3(body.extent.x/100,body.extent.y/100,0.18),color)
				if body.kind=="wood":
					for y in [-0.3,0,0.3]:
						box(node,Vector3(0,y*body.extent.y/100,0.096),Vector3(maxf(0.03,body.extent.x/100-0.04),0.009,0.005),Color("80532b"))
	return node

func make_terrain(body: RigidBody2D) -> Node3D:
	var node := Node3D.new()
	scene.add_child(node)
	var surface := SurfaceTool.new()
	surface.begin(Mesh.PRIMITIVE_TRIANGLES)
	for piece in body.pieces:
		var polygon: PackedVector2Array = piece.poly
		var triangles := Geometry2D.triangulate_polygon(polygon)
		for i in triangles:
			surface.set_normal(Vector3.BACK)
			surface.add_vertex(Vector3(polygon[i].x/100,-polygon[i].y/100,0.02))
		for i in range(polygon.size()):
			var a := Vector3(polygon[i].x/100,-polygon[i].y/100,0.02)
			var b := Vector3(polygon[(i+1)%polygon.size()].x/100,-polygon[(i+1)%polygon.size()].y/100,0.02)
			var back_a := a+Vector3(0.04,0.05,-0.35)
			var back_b := b+Vector3(0.04,0.05,-0.35)
			var normal := (b-a).cross(Vector3(0,0,-1)).normalized()
			for vertex in [a,b,back_a,b,back_b,back_a]:
				surface.set_normal(normal)
				surface.add_vertex(vertex)
	mesh(node,surface.commit(),Vector3.ZERO,Color("e7b15e"))
	# Surface speckles are decorative; keep them only on surviving polygons.
	var speckles := SurfaceTool.new()
	speckles.begin(Mesh.PRIMITIVE_TRIANGLES)
	var rng := RandomNumberGenerator.new()
	rng.seed = 47
	for piece in body.pieces:
		var poly: PackedVector2Array = piece.poly
		var center := Vector2.ZERO
		for vertex in poly:
			center += vertex
		center /= poly.size()
		center += Vector2(rng.randf_range(-10,10),rng.randf_range(-10,10))
		if not Geometry2D.is_point_in_polygon(center,poly):
			continue
		var radius := rng.randf_range(0.009,0.023)
		for i in range(6):
			speckles.set_normal(Vector3.BACK)
			for point in [Vector2.ZERO,Vector2.from_angle(i*TAU/6)*radius,Vector2.from_angle((i+1)*TAU/6)*radius]:
				speckles.add_vertex(Vector3(center.x/100+point.x,-center.y/100+point.y,0.025))
	mesh(node,speckles.commit(),Vector3.ZERO,Color("cf9a51"))
	return node

func _process(_delta: float) -> void:
	if not is_instance_valid(game.world):
		return
	var view: Dictionary = game.levels[game.level_index].get("camera",{"center":[270,480],"height":960})
	camera.size = float(view.height)/100
	camera.position = Vector3(float(view.center[0])/100,-float(view.center[1])/100,20)
	var active: Dictionary = {}
	for body in game.world.get_children():
		if not (body is Terrain or body is Actor) or body.expired:
			continue
		var id: int = body.get_instance_id()
		active[id] = true
		var revision: int = body.revision if body is Terrain else 0
		if visuals.has(id) and visuals[id].revision != revision:
			visuals[id].node.queue_free()
			visuals.erase(id)
		if not visuals.has(id):
			visuals[id] = {"node":make_terrain(body) if body is Terrain else make_actor(body),"revision":revision}
		var node: Node3D = visuals[id].node
		node.position = Vector3(body.position.x/100,-body.position.y/100,0)
		node.rotation.z = -body.rotation
		if body is Actor and body.kind in ["player","enemy"]:
			var facing: float = cos(game.aim_angle) if body.kind=="player" else game.player.x-body.position.x
			# Rotate the model rather than reflecting it: negative scale flips lighting normals.
			node.rotation.y = 0 if facing >= 0 else PI
			if body.kind=="player":
				var gun: Node3D = node.get_node("Gun")
				gun.rotation.z = -game.aim_angle if facing >= 0 else game.aim_angle-PI
	for id in visuals.keys():
		if not active.has(id):
			visuals[id].node.queue_free()
			visuals.erase(id)
