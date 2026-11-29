extends RigidBody2D

const CELL := 40.0
const MIN_AREA := 18.0
const MAX_FRAGMENTS := 48
var extent := Vector2(200,160)
var anchored: bool = true
var pieces: Array[Dictionary] = []
var revision: int = 0
var bottom: float
var game: Node2D
var kind: String = "sand"
var expired: bool = false

func _ready() -> void:
	add_to_group("terrain")
	bottom = extent.y/2
	if pieces.is_empty():
		for y in range(int(ceil(extent.y/CELL))):
			for x in range(int(ceil(extent.x/CELL))):
				var start := Vector2(x*CELL,y*CELL)-extent/2
				var end := Vector2(minf((x+1)*CELL,extent.x),minf((y+1)*CELL,extent.y))-extent/2
				pieces.append({"cell":Vector2i(x,y),"poly":PackedVector2Array([start,Vector2(end.x,start.y),end,Vector2(start.x,end.y)])})
	freeze = anchored
	var material := PhysicsMaterial.new()
	material.friction = 0.85
	physics_material_override = material
	continuous_cd = RigidBody2D.CCD_MODE_CAST_SHAPE
	rebuild()

static func polygon_area(poly: PackedVector2Array) -> float:
	var result := 0.0
	for i in range(poly.size()):
		result += poly[i].cross(poly[(i+1)%poly.size()])
	return absf(result)*0.5

func area() -> float:
	var result := 0.0
	for piece in pieces:
		result += polygon_area(piece.poly)
	return result

func rebuild() -> void:
	for child in get_children():
		if child is CollisionPolygon2D:
			remove_child(child)
			child.queue_free()
	for piece in pieces:
		var shape := CollisionPolygon2D.new()
		shape.polygon = piece.poly
		add_child(shape)
	mass = maxf(0.6,area()/2200)
	revision += 1
	queue_redraw()

func carve(point: Vector2, radius: float) -> void:
	if expired or not is_inside_tree():
		return
	var cutter := PackedVector2Array()
	for i in range(32):
		cutter.append(to_local(point+Vector2.from_angle(i*TAU/32)*radius))
	var remaining: Array[Dictionary] = []
	var changed := false
	for piece in pieces:
		var clipped: Array[PackedVector2Array] = Geometry2D.clip_polygons(piece.poly,cutter)
		var before: float = polygon_area(piece.poly)
		var after := 0.0
		for poly in clipped:
			if polygon_area(poly) >= MIN_AREA:
				after += polygon_area(poly)
				remaining.append({"cell":piece.cell,"poly":poly})
		changed = changed or absf(before-after)>0.1
	if not changed:
		return
	pieces = remaining
	if pieces.is_empty():
		expired = true
		queue_free()
		return
	var components: Array = connected_components()
	pieces = components[0]
	for i in range(1,components.size()):
		# ponytail: bound physical fragments; retain geometry in this body at the ceiling.
		if get_tree().get_nodes_in_group("terrain").size() >= MAX_FRAGMENTS:
			pieces.append_array(components[i])
			continue
		var fragment = get_script().new()
		fragment.extent = extent
		fragment.pieces.assign(components[i])
		fragment.anchored = anchored and touches_base(components[i])
		fragment.game = game
		fragment.transform = transform
		get_parent().add_child(fragment)
		fragment.linear_velocity = linear_velocity
		fragment.angular_velocity = angular_velocity
		if not fragment.anchored:
			fragment.apply_central_impulse((fragment.global_position-point).normalized()*25)
	anchored = anchored and touches_base(pieces)
	freeze = anchored
	rebuild()
	if not freeze:
		sleeping = false

func touches_base(component: Array) -> bool:
	for piece in component:
		for vertex in piece.poly:
			if vertex.y >= bottom-0.15:
				return true
	return false

func connected_components() -> Array:
	var groups: Array = []
	var visited: Dictionary = {}
	var cells: Dictionary = {}
	for i in range(pieces.size()):
		var key: Vector2i = pieces[i].cell
		if not cells.has(key):
			cells[key] = []
		cells[key].append(i)
	for first in range(pieces.size()):
		if visited.has(first):
			continue
		var stack: Array[int] = [first]
		var component: Array[Dictionary] = []
		visited[first] = true
		while not stack.is_empty():
			var index: int = stack.pop_back()
			component.append(pieces[index])
			var key: Vector2i = pieces[index].cell
			for neighbor in [key,key+Vector2i.LEFT,key+Vector2i.RIGHT,key+Vector2i.UP,key+Vector2i.DOWN]:
				for candidate in cells.get(neighbor,[]):
					if not visited.has(candidate) and share_edge(pieces[index].poly,pieces[candidate].poly):
						visited[candidate] = true
						stack.append(candidate)
		groups.append(component)
	return groups

static func share_edge(a: PackedVector2Array, b: PackedVector2Array) -> bool:
	for i in range(a.size()):
		var start := a[i]
		var direction := a[(i+1)%a.size()]-start
		var length := direction.length()
		if length < 0.1:
			continue
		direction /= length
		for j in range(b.size()):
			var c := b[j]-start
			var d := b[(j+1)%b.size()]-start
			if absf(direction.cross(c)) < 0.1 and absf(direction.cross(d)) < 0.1:
				var low := maxf(0,minf(c.dot(direction),d.dot(direction)))
				var high := minf(length,maxf(c.dot(direction),d.dot(direction)))
				if high-low > 0.2:
					return true
	return false

func _physics_process(_delta: float) -> void:
	if position.y > 1200:
		queue_free()

func _draw() -> void:
	if is_instance_valid(game) and game.presentation_enabled:
		return
	for piece in pieces:
		draw_colored_polygon(piece.poly,Color("e9b766"))
