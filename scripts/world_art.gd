extends Node3D
## Aurelis District 1 — stylized world dressing (Arknights: Endfield-inspired).
##
## Everything here is procedural so the project needs no imported 3D assets and
## stays light enough for a POCO C55 (PowerVR GE8320):
##   * all static boxes / cylinders / spheres / tori are merged into one
##     MultiMeshInstance3D per material (a handful of draw calls),
##   * only emissive accents, moving rings and holograms are individual meshes,
##   * a single directional sun does all shadow casting; the four beacon omni
##     lights cast no shadows.
## Gameplay nodes (Player, Pillars, Shards, HUD, scripts) are left untouched;
## this node only adds visuals and simple StaticBody3D colliders for solid props.

const STAGE := 2

const CYAN := Color(0.20, 0.85, 1.0)
const AMBER := Color(1.0, 0.58, 0.18)
const IDENTITY := Transform3D.IDENTITY

var _mats: Dictionary = {}
var _box_batches: Dictionary = {}
var _cyl_batches: Dictionary = {}
var _sph_batches: Dictionary = {}
var _tor_batches: Dictionary = {}
var _dyn_meshes: Dictionary = {}
var _spinners: Array = []
var _bobbers: Array = []
var _pulsers: Array = []
var _holo_mats: Dictionary = {}
var _time: float = 0.0


func _ready() -> void:
	_build_materials()
	_build_core()
	_build_pylons()
	_build_gateway()
	_build_shards()
	if STAGE >= 2:
		_build_viaducts()
		_build_buildings()
		_build_lamps()
		_build_containers()
		_build_barricades()
		_build_holo_panels()
		_build_backdrop()
		_build_dunes()
	_flush_batches()


func _process(delta: float) -> void:
	_time += delta
	for s in _spinners:
		var node: Node3D = s[0]
		node.rotate_y(float(s[1]) * delta)
	for b in _bobbers:
		var bnode: Node3D = b[0]
		var base_y: float = b[1]
		bnode.position.y = base_y + sin(_time * float(b[3]) + float(b[4])) * float(b[2])
	for p in _pulsers:
		var light: Light3D = p[0]
		light.light_energy = float(p[1]) + sin(_time * float(p[2]) + float(p[3])) * float(p[4])


# ----------------------------------------------------------------------------
# Materials
# ----------------------------------------------------------------------------

func _add_mat(key: String, color: Color, rough: float, metal: float = 0.0, emission: Color = Color.BLACK, energy: float = 0.0, alpha: float = 1.0, rim: float = 0.0, no_shadow: bool = false, unshaded: bool = false) -> void:
	var m := StandardMaterial3D.new()
	var c := color
	c.a = alpha
	m.albedo_color = c
	m.roughness = rough
	m.metallic = metal
	if unshaded:
		m.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	if energy > 0.0:
		m.emission_enabled = true
		m.emission = emission
		m.emission_energy_multiplier = energy
	if alpha < 1.0:
		m.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		m.cull_mode = BaseMaterial3D.CULL_DISABLED
	if rim > 0.0:
		m.rim_enabled = true
		m.rim = rim
		m.rim_tint = 0.55
	_mats[key] = {"mat": m, "no_shadow": no_shadow}


func _build_materials() -> void:
	# Restrained Endfield-like palette: ceramic white, graphite steel, amber, cyan.
	_add_mat("ceramic", Color(0.87, 0.88, 0.85), 0.40, 0.08, Color.BLACK, 0.0, 1.0, 0.35)
	_add_mat("ceramic_shade", Color(0.62, 0.67, 0.72), 0.52, 0.12, Color.BLACK, 0.0, 1.0, 0.25)
	_add_mat("concrete", Color(0.50, 0.50, 0.48), 0.86, 0.0)
	_add_mat("graphite", Color(0.065, 0.08, 0.105), 0.52, 0.55, Color.BLACK, 0.0, 1.0, 0.2)
	_add_mat("steel", Color(0.33, 0.37, 0.42), 0.32, 0.8)
	_add_mat("orange", Color(0.95, 0.42, 0.07), 0.42, 0.12)
	_add_mat("orange_em", Color(1.0, 0.56, 0.18), 0.40, 0.0, Color(1.0, 0.48, 0.10), 1.7, 1.0, 0.0, true)
	_add_mat("cyan_em", Color(0.30, 0.88, 1.0), 0.40, 0.0, Color(0.12, 0.72, 0.95), 1.6, 1.0, 0.0, true)
	_add_mat("white_em", Color(0.94, 0.97, 1.0), 0.40, 0.0, Color(0.82, 0.90, 1.0), 1.2, 1.0, 0.0, true)
	_add_mat("glass", Color(0.035, 0.06, 0.095), 0.12, 0.65, Color(0.08, 0.34, 0.50), 0.35)
	_add_mat("glass_warm", Color(0.10, 0.07, 0.04), 0.15, 0.5, Color(1.0, 0.52, 0.2), 0.4)
	_add_mat("rubber", Color(0.04, 0.045, 0.055), 0.9, 0.0)
	_add_mat("sand", Color(0.70, 0.55, 0.38), 0.95, 0.0, Color.BLACK, 0.0, 1.0, 0.15)
	_add_mat("sand_dark", Color(0.52, 0.39, 0.27), 0.95, 0.0, Color.BLACK, 0.0, 1.0, 0.12)
	_add_mat("sand_light", Color(0.80, 0.66, 0.48), 0.95, 0.0, Color.BLACK, 0.0, 1.0, 0.15)
	_add_mat("far", Color(0.50, 0.55, 0.62), 0.80, 0.15, Color.BLACK, 0.0, 1.0, 0.2)
	_add_mat("beam_amber", Color(1.0, 0.64, 0.28), 1.0, 0.0, Color(1.0, 0.52, 0.14), 1.2, 0.15, 0.0, true, true)
	_add_mat("beam_amber_soft", Color(1.0, 0.60, 0.24), 1.0, 0.0, Color(1.0, 0.50, 0.12), 1.0, 0.06, 0.0, true, true)
	_add_mat("halo_amber", Color(1.0, 0.70, 0.32), 1.0, 0.0, Color(1.0, 0.58, 0.18), 1.4, 0.24, 0.0, true, true)
	_add_mat("halo_cyan", Color(0.35, 0.88, 1.0), 1.0, 0.0, Color(0.15, 0.75, 0.95), 1.2, 0.18, 0.0, true, true)
	_add_mat("shard", Color(1.0, 0.76, 0.22), 0.18, 0.35, Color(1.0, 0.52, 0.06), 1.45, 1.0, 0.7)


func _holo_material(tint: Color) -> ShaderMaterial:
	var key := tint.to_html()
	if _holo_mats.has(key):
		return _holo_mats[key]
	var sm := ShaderMaterial.new()
	sm.shader = load("res://shaders/aurelis_holo.gdshader")
	sm.set_shader_parameter("tint", tint)
	_holo_mats[key] = sm
	return sm


# ----------------------------------------------------------------------------
# Batched static geometry helpers (unit meshes, world-space transforms)
# ----------------------------------------------------------------------------

func _local_xf(pos: Vector3, parent_xf: Transform3D, rot: Vector3 = Vector3.ZERO, scl: Vector3 = Vector3.ONE) -> Transform3D:
	return parent_xf * Transform3D(Basis.from_euler(rot) * Basis.from_scale(scl), pos)


func _box(pos: Vector3, size: Vector3, mat: String, parent_xf: Transform3D = IDENTITY, rot: Vector3 = Vector3.ZERO) -> void:
	if not _box_batches.has(mat):
		_box_batches[mat] = []
	_box_batches[mat].append(_local_xf(pos, parent_xf, rot, size))


func _cyl(pos: Vector3, radius: float, height: float, mat: String, parent_xf: Transform3D = IDENTITY, rot: Vector3 = Vector3.ZERO, top_ratio: float = 1.0, seg: int = 12) -> void:
	var key := "%s|%.2f|%d" % [mat, top_ratio, float(seg)]
	if not _cyl_batches.has(key):
		_cyl_batches[key] = {"mat": mat, "top": top_ratio, "seg": seg, "items": []}
	var item: Transform3D = _local_xf(pos, parent_xf, rot, Vector3(radius, height, radius))
	_cyl_batches[key]["items"].append(item)


func _sphere(pos: Vector3, radii: Vector3, mat: String, parent_xf: Transform3D = IDENTITY, rot: Vector3 = Vector3.ZERO) -> void:
	if not _sph_batches.has(mat):
		_sph_batches[mat] = []
	_sph_batches[mat].append(_local_xf(pos, parent_xf, rot, radii))


func _torus(pos: Vector3, radius: float, mat: String, parent_xf: Transform3D = IDENTITY, rot: Vector3 = Vector3.ZERO, flat: float = 0.8) -> void:
	if not _tor_batches.has(mat):
		_tor_batches[mat] = []
	_tor_batches[mat].append(_local_xf(pos, parent_xf, rot, Vector3(radius, radius * flat, radius)))


func _static_box(center: Vector3, size: Vector3, yaw: float = 0.0) -> void:
	var body := StaticBody3D.new()
	body.position = center
	body.rotation.y = yaw
	var shape := BoxShape3D.new()
	shape.size = size
	var cs := CollisionShape3D.new()
	cs.shape = shape
	add_child(body)
	body.add_child(cs)


func _flush_batches() -> void:
	for mat in _box_batches.keys():
		_add_multimesh(_unit_box(), _box_batches[mat], mat, "Box_" + str(mat))
	for key in _cyl_batches.keys():
		var spec: Dictionary = _cyl_batches[key]
		_add_multimesh(_unit_cyl(float(spec["top"]), int(spec["seg"])), spec["items"], str(spec["mat"]), "Cyl_" + str(key))
	for mat in _sph_batches.keys():
		_add_multimesh(_unit_sphere(), _sph_batches[mat], mat, "Sph_" + str(mat))
	for mat in _tor_batches.keys():
		_add_multimesh(_unit_torus(), _tor_batches[mat], mat, "Tor_" + str(mat))


func _add_multimesh(mesh: PrimitiveMesh, xforms: Array, mat_key: String, node_name: String) -> void:
	mesh.material = _mats[mat_key]["mat"]
	var mm := MultiMesh.new()
	mm.transform_format = MultiMesh.TRANSFORM_3D
	mm.mesh = mesh
	mm.instance_count = xforms.size()
	for i in xforms.size():
		mm.set_instance_transform(i, xforms[i])
	var mmi := MultiMeshInstance3D.new()
	mmi.name = node_name
	mmi.multimesh = mm
	if bool(_mats[mat_key]["no_shadow"]):
		mmi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	add_child(mmi)


func _unit_box() -> BoxMesh:
	var m := BoxMesh.new()
	m.size = Vector3.ONE
	return m


func _unit_cyl(top_ratio: float, seg: int) -> CylinderMesh:
	var m := CylinderMesh.new()
	m.top_radius = top_ratio
	m.bottom_radius = 1.0
	m.height = 1.0
	m.radial_segments = seg
	m.rings = 1
	return m


func _unit_sphere() -> SphereMesh:
	var m := SphereMesh.new()
	m.radius = 1.0
	m.height = 2.0
	m.radial_segments = 12
	m.rings = 6
	return m


func _unit_torus() -> TorusMesh:
	var m := TorusMesh.new()
	m.inner_radius = 0.86
	m.outer_radius = 1.0
	m.rings = 20
	m.ring_segments = 6
	return m


# ----------------------------------------------------------------------------
# Individual dynamic meshes (rings that spin, beams, halos, holograms)
# ----------------------------------------------------------------------------

func _dyn_mesh(kind: String, mat_key: String) -> Mesh:
	var key := kind + "|" + mat_key
	if _dyn_meshes.has(key):
		return _dyn_meshes[key]
	var m: PrimitiveMesh
	if kind == "box":
		m = _unit_box()
	elif kind == "sphere":
		var s := SphereMesh.new()
		s.radius = 1.0
		s.height = 2.0
		s.radial_segments = 16
		s.rings = 8
		m = s
	elif kind == "torus":
		var t := TorusMesh.new()
		t.inner_radius = 0.875
		t.outer_radius = 1.0
		t.rings = 24
		t.ring_segments = 6
		m = t
	else:
		var c := CylinderMesh.new()
		c.top_radius = 1.0
		c.bottom_radius = 1.0
		c.height = 1.0
		c.radial_segments = 12
		c.rings = 1
		m = c
	m.material = _mats[mat_key]["mat"]
	_dyn_meshes[key] = m
	return m


func _dyn(kind: String, mat_key: String, parent: Node3D, pos: Vector3 = Vector3.ZERO, scl: Vector3 = Vector3.ONE, rot: Vector3 = Vector3.ZERO) -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	mi.mesh = _dyn_mesh(kind, mat_key)
	mi.position = pos
	mi.rotation = rot
	mi.scale = scl
	if bool(_mats[mat_key]["no_shadow"]):
		mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	parent.add_child(mi)
	return mi


func _make_crystal_mesh(mat_key: String) -> ArrayMesh:
	var st := SurfaceTool.new()
	st.begin(Mesh.PRIMITIVE_TRIANGLES)
	var top := Vector3(0.0, 1.15, 0.0)
	var bottom := Vector3(0.0, -1.15, 0.0)
	var ring: Array = [
		Vector3(0.62, 0.12, 0.0),
		Vector3(0.0, 0.12, 0.62),
		Vector3(-0.62, 0.12, 0.0),
		Vector3(0.0, 0.12, -0.62),
	]
	for i in 4:
		var a: Vector3 = ring[i]
		var b: Vector3 = ring[(i + 1) % 4]
		# Upper faces: (top, b, a) gives outward-facing winding in Godot.
		st.add_vertex(top)
		st.add_vertex(b)
		st.add_vertex(a)
		# Lower faces: (bottom, a, b).
		st.add_vertex(bottom)
		st.add_vertex(a)
		st.add_vertex(b)
	st.generate_normals()
	var mesh := st.commit()
	mesh.surface_set_material(0, _mats[mat_key]["mat"])
	return mesh


# ----------------------------------------------------------------------------
# Plaza centrepiece — floating "Quantum Core" gyroscope
# ----------------------------------------------------------------------------

func _build_core() -> void:
	# floor inlay rings (flat, non-colliding, under 20 cm high)
	_cyl(Vector3(0.0, 0.06, 0.0), 2.65, 0.12, "graphite")
	_torus(Vector3(0.0, 0.13, 0.0), 2.35, "orange_em", IDENTITY, Vector3.ZERO, 0.35)
	_torus(Vector3(0.0, 0.13, 0.0), 1.55, "cyan_em", IDENTITY, Vector3.ZERO, 0.35)
	_cyl(Vector3(0.0, 0.09, 0.0), 0.9, 0.18, "steel")

	var root := Node3D.new()
	root.name = "QuantumCore"
	root.position = Vector3(0.0, 3.5, 0.0)
	add_child(root)
	_bobbers.append([root, 3.5, 0.22, 1.3, 0.0])

	# Crystal
	var crystal := MeshInstance3D.new()
	crystal.mesh = _make_crystal_mesh("shard")
	crystal.scale = Vector3(0.72, 0.95, 0.72)
	crystal.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	root.add_child(crystal)
	_spinners.append([crystal, 0.9])

	# soft glow halo
	_dyn("sphere", "halo_amber", root, Vector3.ZERO, Vector3(1.55, 1.55, 1.55))

	# two tilted gyroscope rings
	for spec in [[2.05, "cyan_em", Vector3(0.95, 0.0, 0.25), 0.85], [1.55, "orange_em", Vector3(-0.55, 0.0, 1.05), -1.15]]:
		var ring_root := Node3D.new()
		ring_root.position = Vector3.ZERO
		ring_root.rotation = spec[2]
		root.add_child(ring_root)
		_dyn("torus", str(spec[1]), ring_root, Vector3.ZERO, Vector3(float(spec[0]), float(spec[0]) * 0.72, float(spec[0])))
		for k in 4:
			var a := float(k) * PI * 0.5
			_dyn("box", str(spec[1]), ring_root, Vector3(cos(a) * float(spec[0]), 0.0, sin(a) * float(spec[0])), Vector3(0.34, 0.34, 0.34), Vector3(0.0, -a, 0.0))
		_spinners.append([ring_root, float(spec[3])])


# ----------------------------------------------------------------------------
# Four beacon pylons — ceramic fins, collars, precessing rings, light beams
# ----------------------------------------------------------------------------

func _build_pylons() -> void:
	var pillars := get_parent().get_node_or_null("Pillars")
	if pillars == null:
		return
	for pillar in pillars.get_children():
		if not (pillar is Node3D):
			continue
		var ppos: Vector3 = (pillar as Node3D).position
		var base := Vector3(ppos.x, 0.0, ppos.z)
		_build_single_pylon(base)


func _build_single_pylon(base: Vector3) -> void:
	# base plinth and collars (batched)
	_cyl(base + Vector3(0, 0.45, 0), 3.95, 0.9, "graphite", IDENTITY, Vector3.ZERO, 0.9, 16)
	_cyl(base + Vector3(0, 0.98, 0), 3.72, 0.22, "ceramic", IDENTITY, Vector3.ZERO, 0.92, 16)
	_cyl(base + Vector3(0, 3.5, 0), 3.55, 0.75, "graphite")
	_cyl(base + Vector3(0, 3.96, 0), 3.42, 0.2, "orange_em")
	_cyl(base + Vector3(0, 9.0, 0), 3.25, 0.55, "graphite")
	_cyl(base + Vector3(0, 9.36, 0), 3.14, 0.18, "cyan_em")
	_cyl(base + Vector3(0, 16.2, 0), 2.95, 0.5, "graphite")
	_cyl(base + Vector3(0, 16.52, 0), 2.86, 0.16, "orange_em")

	# four radial ceramic fins with amber tips (local X = radial thickness)
	for k in 4:
		var ang := float(k) * PI * 0.5 + PI * 0.25
		var dir := Vector3(cos(ang), 0.0, sin(ang))
		_box(base + dir * 3.0 + Vector3(0, 11.5, 0), Vector3(0.6, 11.0, 2.1), "ceramic", IDENTITY, Vector3(0.0, -ang, 0.0))
		_box(base + dir * 3.12 + Vector3(0, 17.45, 0), Vector3(0.7, 0.95, 2.2), "orange", IDENTITY, Vector3(0.0, -ang, 0.0))
		_box(base + dir * 3.34 + Vector3(0, 6.1, 0), Vector3(0.12, 0.5, 1.1), "cyan_em", IDENTITY, Vector3(0.0, -ang, 0.0))

	# two precessing rings per pylon
	var ring_root := Node3D.new()
	ring_root.name = "PylonRings"
	ring_root.position = base
	add_child(ring_root)

	for spec in [[8.6, 4.55, "ceramic", "orange_em", 0.34, Vector3(0.20, 0.0, 0.10), 0.38], [14.6, 3.85, "graphite", "cyan_em", 0.28, Vector3(-0.26, 0.0, 0.18), -0.46]]:
		var spinner := Node3D.new()
		spinner.position = Vector3(0.0, float(spec[0]), 0.0)
		spinner.rotation = spec[5]
		ring_root.add_child(spinner)
		var rr := float(spec[1])
		_dyn("torus", str(spec[2]), spinner, Vector3.ZERO, Vector3(rr, rr * float(spec[4]), rr))
		_dyn("torus", str(spec[3]), spinner, Vector3(0.0, 0.06, 0.0), Vector3(rr * 1.008, rr * float(spec[4]) * 0.55, rr * 1.008))
		for k in 4:
			var a := float(k) * PI * 0.5
			_dyn("box", str(spec[3]), spinner, Vector3(cos(a) * rr, 0.0, sin(a) * rr), Vector3(0.62, 0.34, 0.62), Vector3(0.0, -a + PI * 0.25, 0.0))
		_spinners.append([spinner, float(spec[6])])

	# beacon halo, light beams and omni light (beacon sits at world y 22.9)
	var beacon := base + Vector3(0.0, 22.9, 0.0)
	var halo := Node3D.new()
	halo.position = beacon
	ring_root.add_child(halo)
	_dyn("sphere", "halo_amber", halo, Vector3.ZERO, Vector3(2.05, 2.05, 2.05))
	_dyn("torus", "orange_em", halo, Vector3.ZERO, Vector3(2.55, 0.55, 2.55), Vector3(0.0, 0.0, 0.0))
	_spinners.append([halo, 0.6])
	_dyn("cyl", "beam_amber", ring_root, Vector3(0.0, 36.5, 0.0), Vector3(0.72, 26.0, 0.72))
	_dyn("cyl", "beam_amber_soft", ring_root, Vector3(0.0, 36.5, 0.0), Vector3(1.7, 28.0, 1.7))

	var light := OmniLight3D.new()
	light.position = base + Vector3(0.0, 21.5, 0.0)
	light.light_color = Color(1.0, 0.72, 0.42)
	light.light_energy = 1.5
	light.omni_range = 24.0
	light.omni_attenuation = 1.4
	light.shadow_enabled = false
	ring_root.add_child(light)
	_pulsers.append([light, 1.5, 0.9, base.x * 0.13, 0.18])


# ----------------------------------------------------------------------------
# North gateway arch — the skyline landmark
# ----------------------------------------------------------------------------

func _build_gateway() -> void:
	var g := Transform3D(Basis.IDENTITY, Vector3(0.0, 0.0, -38.0))

	for side in [-1.0, 1.0]:
		var x: float = 9.0 * side
		# stepped base
		_box(Vector3(x, 1.7, 0.0), Vector3(6.6, 3.4, 7.2), "graphite", g)
		_box(Vector3(x, 3.52, 0.0), Vector3(6.9, 0.26, 7.5), "orange", g)
		_box(Vector3(x, 4.4, 0.0), Vector3(5.7, 1.5, 6.3), "ceramic_shade", g)
		# main tower
		_box(Vector3(x, 12.4, 0.0), Vector3(5.2, 14.6, 5.6), "ceramic", g)
		_box(Vector3(x, 12.0, 2.84), Vector3(2.4, 11.6, 0.22), "graphite", g)
		_box(Vector3(x, 12.0, 2.97), Vector3(0.34, 9.6, 0.12), "cyan_em", g)
		_box(Vector3(x, 12.0, 2.97), Vector3(1.5, 0.28, 0.12), "orange_em", g)
		_box(Vector3(x, 16.6, 2.97), Vector3(1.5, 0.28, 0.12), "orange_em", g)
		_box(Vector3(x, 7.6, 2.97), Vector3(1.5, 0.28, 0.12), "orange_em", g)
		# outer vertical accent fin
		_box(Vector3(x + 2.48 * side, 12.4, 2.72), Vector3(0.34, 12.6, 0.5), "orange", g)
		# side recess strips
		_box(Vector3(x + 2.63 * side, 12.2, 0.0), Vector3(0.12, 10.5, 2.6), "glass", g)
		# leaning buttress on the outer flank
		_box(Vector3(x + 3.9 * side, 6.3, 0.0), Vector3(1.1, 12.5, 2.3), "ceramic_shade", g, Vector3(0.0, 0.0, -0.42 * side))
		_box(Vector3(x + 5.55 * side, 1.0, 0.0), Vector3(1.8, 2.0, 3.0), "graphite", g)
		# vertical service pipes on the inner flank
		_cyl(Vector3(x - 2.95 * side, 11.6, -1.7), 0.3, 15.0, "steel", g)
		_cyl(Vector3(x - 2.95 * side, 11.6, -1.7), 0.42, 0.5, "graphite", g, Vector3.ZERO, 1.0, 12)
		for yy in [6.5, 11.5, 16.5]:
			_box(Vector3(x - 2.95 * side, float(yy), -1.7), Vector3(0.95, 0.26, 0.95), "graphite", g)
		# crown
		_box(Vector3(x, 19.75, 0.0), Vector3(5.9, 1.1, 6.3), "graphite", g)
		_box(Vector3(x, 20.35, 0.0), Vector3(6.3, 0.22, 6.7), "orange", g)
		_box(Vector3(x, 21.7, 0.0), Vector3(6.8, 2.5, 7.1), "ceramic", g)
		_box(Vector3(x, 21.5, 3.58), Vector3(4.4, 1.15, 0.14), "glass", g)
		_box(Vector3(x, 21.5, 3.68), Vector3(3.4, 0.16, 0.08), "cyan_em", g)
		_box(Vector3(x, 23.25, 0.0), Vector3(5.4, 0.6, 5.8), "graphite", g)
		_box(Vector3(x, 23.85, 0.0), Vector3(1.1, 0.66, 1.1), "orange_em", g)
		# beacon mast
		_cyl(Vector3(x - 1.8 * side, 26.2, -1.2), 0.11, 5.4, "steel", g)
		_box(Vector3(x - 1.8 * side, 29.0, -1.2), Vector3(0.34, 0.34, 0.34), "orange_em", g)
		# collider per pylon
		_static_box(Vector3(x, 12.0, -38.0), Vector3(6.8, 24.0, 7.4))

	# main span beam
	_box(Vector3(0.0, 21.3, 0.0), Vector3(19.4, 2.6, 4.6), "ceramic", g)
	_box(Vector3(0.0, 19.72, 0.0), Vector3(20.6, 0.5, 5.2), "graphite", g)
	_box(Vector3(0.0, 22.68, 0.0), Vector3(15.5, 0.26, 4.9), "orange", g)
	# front glass band + cyan rail
	_box(Vector3(0.0, 21.35, 2.36), Vector3(12.8, 1.35, 0.14), "glass", g)
	_box(Vector3(0.0, 21.35, 2.46), Vector3(11.2, 0.14, 0.08), "cyan_em", g)
	# central emblem
	_box(Vector3(0.0, 21.3, 2.46), Vector3(4.6, 2.0, 0.2), "graphite", g)
	_box(Vector3(0.0, 21.3, 2.6), Vector3(1.05, 1.05, 0.14), "orange_em", g, Vector3(0.0, 0.0, PI * 0.25))
	_box(Vector3(-1.75, 21.3, 2.6), Vector3(1.3, 0.2, 0.12), "orange_em", g)
	_box(Vector3(1.75, 21.3, 2.6), Vector3(1.3, 0.2, 0.12), "orange_em", g)
	# rear glass band
	_box(Vector3(0.0, 21.35, -2.36), Vector3(12.8, 1.35, 0.14), "glass", g)
	_box(Vector3(0.0, 21.35, -2.46), Vector3(11.2, 0.14, 0.08), "cyan_em", g)
	# secondary slim cross-beam
	_box(Vector3(0.0, 17.3, 0.0), Vector3(14.6, 0.55, 1.25), "graphite", g)
	_box(Vector3(0.0, 16.95, 0.0), Vector3(11.6, 0.14, 0.8), "orange_em", g)
	# downlights under the span
	for lx in [-5.0, 0.0, 5.0]:
		_box(Vector3(float(lx), 19.36, 1.35), Vector3(0.95, 0.18, 0.55), "white_em", g)
		_box(Vector3(float(lx), 19.36, -1.35), Vector3(0.95, 0.18, 0.55), "white_em", g)


# ----------------------------------------------------------------------------
# Quantum Shards — replace the plain prisms with faceted golden crystals
# ----------------------------------------------------------------------------

func _build_shards() -> void:
	var shards_root := get_parent().get_node_or_null("Shards")
	if shards_root == null:
		return
	var crystal := _make_crystal_mesh("shard")
	for shard in shards_root.get_children():
		var mi := shard.get_node_or_null("MeshInstance3D") as MeshInstance3D
		if mi == null:
			continue
		mi.mesh = crystal
		mi.scale = Vector3(0.82, 0.92, 0.82)
		mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF


# ----------------------------------------------------------------------------
# Stage 2 — viaducts (east/west elevated rail/utility decks)
# ----------------------------------------------------------------------------

func _build_viaducts() -> void:
	for side in [-1.0, 1.0]:
		var x: float = 38.0 * side
		var deck_y := 9.7
		# Deck slab and side rails (long continuous pieces, batched)
		_box(Vector3(x, deck_y, 0.0), Vector3(6.2, 0.55, 72.0), "concrete")
		_box(Vector3(x, deck_y + 0.34, 0.0), Vector3(6.6, 0.14, 72.0), "graphite")
		_box(Vector3(x, deck_y + 0.34, 0.0), Vector3(2.6, 0.16, 72.0), "ceramic_shade")
		# Amber hazard strip along the inner edge
		_box(Vector3(x - 2.85 * side, deck_y + 0.43, 0.0), Vector3(0.35, 0.06, 72.0), "orange")
		_box(Vector3(x + 2.85 * side, deck_y + 0.43, 0.0), Vector3(0.18, 0.06, 72.0), "orange")
		# Guard rails
		for rail_z_off in [-2.7, 2.7]:
			_box(Vector3(x + rail_z_off, deck_y + 1.25, 0.0), Vector3(0.18, 1.6, 72.0), "steel")
			_box(Vector3(x + rail_z_off, deck_y + 2.1, 0.0), Vector3(0.28, 0.16, 72.0), "graphite")
		# Guide pipes running along the deck
		_cyl(Vector3(x - 1.6 * side, deck_y + 1.05, 0.0), 0.22, 72.0, "steel", IDENTITY, Vector3(PI * 0.5, 0.0, 0.0), 1.0, 8)
		_cyl(Vector3(x + 0.2 * side, deck_y + 1.25, 0.0), 0.14, 72.0, "steel", IDENTITY, Vector3(PI * 0.5, 0.0, 0.0), 1.0, 8)
		# Cyan light strip under deck (emissive, batched)
		_box(Vector3(x, deck_y - 0.35, 0.0), Vector3(3.2, 0.1, 72.0), "cyan_em")

		# Columns and cross-bracing at regular intervals
		var z := -33.0
		while z <= 33.0:
			_build_viaduct_column(Vector3(x, 0.0, z), side, deck_y)
			z += 11.0

		# Solid collision for the deck (so nothing falls through if jumped onto)
		_static_box(Vector3(x, deck_y, 0.0), Vector3(6.4, 0.7, 72.0))


func _build_viaduct_column(base: Vector3, side: float, deck_y: float) -> void:
	var h := deck_y - 0.2
	var cy := h * 0.5
	# main column
	_box(base + Vector3(0.0, cy, 0.0), Vector3(1.8, h, 1.8), "ceramic_shade")
	_box(base + Vector3(0.0, cy, 0.92), Vector3(0.9, h - 0.6, 0.12), "graphite")
	# footing
	_box(base + Vector3(0.0, 0.45, 0.0), Vector3(3.2, 0.9, 3.2), "graphite")
	_box(base + Vector3(0.0, 0.96, 0.0), Vector3(3.5, 0.16, 3.5), "orange")
	# capital under deck
	_box(base + Vector3(0.0, deck_y - 0.7, 0.0), Vector3(3.6, 1.0, 2.8), "graphite")
	_box(base + Vector3(0.0, deck_y - 0.14, 0.0), Vector3(4.0, 0.18, 3.2), "ceramic_shade")
	# side bracket
	_box(base + Vector3(-1.8 * side, deck_y - 1.6, 0.0), Vector3(2.2, 0.45, 1.6), "steel")
	_box(base + Vector3(-2.4 * side, deck_y - 2.8, 0.0), Vector3(0.45, 2.2, 1.2), "ceramic_shade")
	# amber/cyan service panel
	_box(base + Vector3(0.92, 2.8, 0.0), Vector3(0.12, 1.8, 0.9), "orange_em")
	_box(base + Vector3(-0.92, 4.8, 0.0), Vector3(0.12, 1.2, 0.7), "cyan_em")
	# pipe clamp rings
	for yy in [2.0, 5.0, 8.0]:
		_box(base + Vector3(0.0, float(yy), 0.0), Vector3(2.1, 0.2, 2.1), "graphite")
	# collision for the column
	_static_box(base + Vector3(0.0, cy, 0.0), Vector3(2.0, h, 2.0))


# ----------------------------------------------------------------------------
# Stage 2 — modular buildings
# ----------------------------------------------------------------------------

func _build_buildings() -> void:
	# East row (facing west, toward plaza)
	_build_building_block(Vector3(48.0, 0.0, -26.0), Vector3(10.0, 12.0, 14.0), PI * 0.5, true)
	_build_building_block(Vector3(48.0, 0.0, -6.0), Vector3(9.0, 8.5, 12.0), PI * 0.5, false)
	_build_building_block(Vector3(48.0, 0.0, 14.0), Vector3(11.0, 15.0, 16.0), PI * 0.5, true)
	_build_building_block(Vector3(48.0, 0.0, 34.0), Vector3(9.0, 9.5, 12.0), PI * 0.5, false)

	# West row (facing east)
	_build_building_block(Vector3(-48.0, 0.0, -22.0), Vector3(10.0, 10.5, 14.0), -PI * 0.5, false)
	_build_building_block(Vector3(-48.0, 0.0, 0.0), Vector3(11.0, 16.0, 15.0), -PI * 0.5, true)
	_build_building_block(Vector3(-48.0, 0.0, 22.0), Vector3(9.0, 7.5, 12.0), -PI * 0.5, false)
	_build_building_block(Vector3(-48.0, 0.0, 40.0), Vector3(10.0, 11.0, 13.0), -PI * 0.5, true)

	# North backdrop row (facing south, toward plaza)
	_build_building_block(Vector3(-24.0, 0.0, -47.0), Vector3(14.0, 13.0, 10.0), 0.0, true)
	_build_building_block(Vector3(24.0, 0.0, -47.0), Vector3(14.0, 11.0, 10.0), 0.0, false)

	# South row (facing north)
	_build_building_block(Vector3(-26.0, 0.0, 54.0), Vector3(12.0, 9.0, 9.0), PI, false)
	_build_building_block(Vector3(0.0, 0.0, 56.0), Vector3(16.0, 7.5, 8.0), PI, false)
	_build_building_block(Vector3(26.0, 0.0, 54.0), Vector3(12.0, 10.5, 9.0), PI, true)


func _build_building_block(base: Vector3, size: Vector3, yaw: float, with_antenna: bool) -> void:
	# base is ground-level centre of the building footprint.
	var g := Transform3D(Basis(Vector3.UP, yaw), base)
	var w := size.x
	var h := size.y
	var d := size.z
	var hw := w * 0.5
	var hd := d * 0.5

	# main body
	_box(Vector3(0.0, h * 0.5, 0.0), Vector3(w, h, d), "ceramic", g)
	# darker plinth
	_box(Vector3(0.0, 0.6, 0.0), Vector3(w + 0.4, 1.2, d + 0.4), "graphite", g)
	_box(Vector3(0.0, 1.26, 0.0), Vector3(w + 0.5, 0.12, d + 0.5), "orange", g)
	# roof cap
	_box(Vector3(0.0, h + 0.25, 0.0), Vector3(w + 0.6, 0.5, d + 0.6), "graphite", g)
	_box(Vector3(0.0, h + 0.55, 0.0), Vector3(w * 0.7, 0.18, d * 0.7), "ceramic_shade", g)

	# front face (local +Z) — glass band and seams
	_box(Vector3(0.0, h * 0.55, hd + 0.06), Vector3(w * 0.72, h * 0.38, 0.12), "glass", g)
	_box(Vector3(0.0, h * 0.55, hd + 0.14), Vector3(w * 0.62, 0.14, 0.06), "cyan_em", g)
	_box(Vector3(0.0, h * 0.35, hd + 0.14), Vector3(w * 0.62, 0.08, 0.06), "cyan_em", g)
	_box(Vector3(0.0, h * 0.75, hd + 0.14), Vector3(w * 0.62, 0.08, 0.06), "cyan_em", g)
	# vertical front seams
	for sx in [-w * 0.28, 0.0, w * 0.28]:
		_box(Vector3(sx, h * 0.5, hd + 0.08), Vector3(0.25, h * 0.82, 0.12), "graphite", g)
	# door/service panel on front
	_box(Vector3(-w * 0.18, 1.6, hd + 0.1), Vector3(1.6, 2.6, 0.16), "graphite", g)
	_box(Vector3(-w * 0.18, 1.6, hd + 0.18), Vector3(1.1, 0.1, 0.04), "orange_em", g)

	# side fins
	for sx in [-1.0, 1.0]:
		_box(Vector3(hw * sx + 0.15 * sx, h * 0.5, 0.0), Vector3(0.3, h * 0.75, d * 0.55), "ceramic_shade", g)
		_box(Vector3(hw * sx + 0.28 * sx, h * 0.55, 0.0), Vector3(0.08, h * 0.45, d * 0.2), "cyan_em", g)

	# rear utility block
	_box(Vector3(w * 0.12, h * 0.35, -hd - 0.8), Vector3(w * 0.45, h * 0.5, 1.6), "concrete", g)
	_box(Vector3(-w * 0.28, h * 0.25, -hd - 0.6), Vector3(w * 0.22, h * 0.35, 1.2), "graphite", g)

	# roof details: AC/utility units + pipe
	_box(Vector3(-w * 0.2, h + 0.95, -d * 0.1), Vector3(1.8, 0.8, 1.4), "graphite", g)
	_box(Vector3(w * 0.18, h + 0.8, d * 0.15), Vector3(1.4, 0.6, 1.0), "steel", g)
	_cyl(Vector3(w * 0.32, h + 1.4, -d * 0.25), 0.18, 2.2, "steel", g)

	# small gantry on one side
	_box(Vector3(hw + 1.2, h * 0.45, 0.0), Vector3(2.0, 0.22, d * 0.55), "graphite", g)
	_box(Vector3(hw + 2.1, h * 0.45, 0.0), Vector3(0.14, 0.9, d * 0.55), "steel", g)
	_box(Vector3(hw + 2.1, h * 0.92, 0.0), Vector3(0.22, 0.1, d * 0.55), "orange", g)

	if with_antenna:
		_cyl(Vector3(-w * 0.2, h + 3.2, -d * 0.1), 0.1, 5.0, "steel", g)
		_cyl(Vector3(-w * 0.2, h + 5.8, -d * 0.1), 0.22, 0.25, "orange_em", g)
		_box(Vector3(-w * 0.2, h + 4.4, -d * 0.1), Vector3(0.9, 0.08, 0.08), "steel", g)
		_box(Vector3(-w * 0.2, h + 4.8, -d * 0.1), Vector3(0.6, 0.08, 0.08), "steel", g)

	# collision (axis-aligned in world terms by using yawed body)
	_static_box(base + Vector3(0.0, h * 0.5, 0.0), Vector3(w, h, d), yaw)
	# gantry collision
	_static_box(base + (Basis(Vector3.UP, yaw) * Vector3(hw + 1.2, h * 0.45, 0.0)), Vector3(2.2, 1.0, d * 0.6), yaw)# ----------------------------------------------------------------------------
# Stage 2 — hologram panels (3 near plaza)
# ----------------------------------------------------------------------------

func _build_holo_panels() -> void:
	var panels: Array = [
		{"pos": Vector3(0.0, 0.0, 11.0), "yaw": PI, "tint": Color(0.25, 0.85, 1.0, 1.0), "title": "AURELIS S-01", "sub": "QUANTUM GRID ONLINE"},
		{"pos": Vector3(9.5, 0.0, -5.5), "yaw": -1.05, "tint": Color(1.0, 0.62, 0.2, 1.0), "title": "ORIGIN LINK", "sub": "STABILITY 98.2%"},
		{"pos": Vector3(-9.5, 0.0, -5.5), "yaw": 1.05, "tint": Color(0.45, 1.0, 0.75, 1.0), "title": "TRIAL V1", "sub": "COLLECT 8 SHARDS"},
	]
	for p in panels:
		_build_holo_panel(p["pos"], float(p["yaw"]), p["tint"], str(p["title"]), str(p["sub"]))


func _build_holo_panel(base: Vector3, yaw: float, tint: Color, title: String, subtitle: String) -> void:
	var root := Node3D.new()
	root.name = "HoloPanel"
	root.position = base
	root.rotation.y = yaw
	add_child(root)

	# Base pedestal (static/batched)
	_cyl(base + Vector3(0.0, 0.18, 0.0), 0.75, 0.36, "graphite")
	_cyl(base + Vector3(0.0, 0.42, 0.0), 0.52, 0.12, "steel")
	_box(base + Vector3(0.0, 1.0, 0.0), Vector3(0.22, 1.2, 0.22), "graphite")
	_box(base + Vector3(0.0, 1.0, 0.13), Vector3(0.12, 0.6, 0.04), "cyan_em")

	# Hologram quad (individual, not batched)
	var quad := MeshInstance3D.new()
	quad.name = "HoloQuad"
	quad.position = Vector3(0.0, 2.35, 0.0)
	var qm := QuadMesh.new()
	qm.size = Vector2(2.6, 1.5)
	quad.mesh = qm
	quad.material_override = _holo_material(tint)
	quad.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	root.add_child(quad)

	# Frame accents (batched boxes in world space)
	var g := Transform3D(Basis(Vector3.UP, yaw), base)
	_box(Vector3(0.0, 1.55, 0.0), Vector3(2.8, 0.08, 0.08), "steel", g)
	_box(Vector3(0.0, 3.15, 0.0), Vector3(2.8, 0.08, 0.08), "steel", g)
	_box(Vector3(-1.36, 2.35, 0.0), Vector3(0.08, 1.68, 0.08), "steel", g)
	_box(Vector3(1.36, 2.35, 0.0), Vector3(0.08, 1.68, 0.08), "steel", g)

	# Labels
	var lbl := Label3D.new()
	lbl.name = "Title"
	lbl.position = Vector3(0.0, 2.62, 0.03)
	lbl.text = title
	lbl.font_size = 42
	lbl.outline_size = 8
	lbl.modulate = tint
	lbl.outline_modulate = Color(0.02, 0.03, 0.05, 1.0)
	lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	lbl.billboard = BaseMaterial3D.BILLBOARD_DISABLED
	lbl.no_depth_test = false
	lbl.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	root.add_child(lbl)

	var sub := Label3D.new()
	sub.name = "Subtitle"
	sub.position = Vector3(0.0, 2.18, 0.03)
	sub.text = subtitle
	sub.font_size = 24
	sub.outline_size = 6
	sub.modulate = Color(0.88, 0.94, 1.0, 1.0)
	sub.outline_modulate = Color(0.02, 0.03, 0.05, 1.0)
	sub.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	sub.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	sub.billboard = BaseMaterial3D.BILLBOARD_DISABLED
	sub.no_depth_test = false
	sub.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	root.add_child(sub)

	# Small ground collider for pedestal
	_static_box(base + Vector3(0.0, 0.8, 0.0), Vector3(0.5, 1.6, 0.5), yaw)


# ----------------------------------------------------------------------------
# Stage 2 — street lamps (8 around plaza, clear of shards)
# ----------------------------------------------------------------------------

func _build_lamps() -> void:
	var shard_positions: Array = [
		Vector3(6, 0, -6), Vector3(-8, 0, -10), Vector3(14, 0, -16), Vector3(-16, 0, -2),
		Vector3(4, 0, -20), Vector3(-6, 0, 6), Vector3(18, 0, 6), Vector3(0, 0, -28),
	]
	var angles_deg: Array = [20, 70, 110, 160, 200, 250, 290, 340]
	var radius := 29.0
	for a_deg in angles_deg:
		var a := deg_to_rad(float(a_deg))
		var pos := Vector3(cos(a) * radius, 0.0, sin(a) * radius)
		var too_close := false
		for s in shard_positions:
			if Vector2(pos.x - s.x, pos.z - s.z).length() < 3.0:
				too_close = true
				break
		if too_close:
			continue
		_build_lamp(pos, -a + PI) # face roughly toward centre


func _build_lamp(base: Vector3, yaw: float) -> void:
	var g := Transform3D(Basis(Vector3.UP, yaw), base)
	# base plate
	_cyl(Vector3(0.0, 0.12, 0.0), 0.55, 0.24, "graphite", g)
	_cyl(Vector3(0.0, 0.28, 0.0), 0.38, 0.12, "steel", g)
	# pole
	_cyl(Vector3(0.0, 3.1, 0.0), 0.12, 5.6, "steel", g)
	_cyl(Vector3(0.0, 1.0, 0.0), 0.18, 0.35, "graphite", g)
	_cyl(Vector3(0.0, 5.95, 0.0), 0.18, 0.2, "graphite", g)
	# arm
	_box(Vector3(0.0, 5.85, 0.75), Vector3(0.16, 0.16, 1.7), "steel", g)
	_box(Vector3(0.0, 5.75, 1.45), Vector3(0.28, 0.12, 0.28), "graphite", g)
	# lamp head
	_box(Vector3(0.0, 5.62, 1.45), Vector3(0.72, 0.22, 1.1), "graphite", g)
	_box(Vector3(0.0, 5.48, 1.45), Vector3(0.58, 0.08, 0.9), "white_em", g)
	# small amber marker
	_box(Vector3(0.0, 3.2, 0.14), Vector3(0.08, 0.5, 0.04), "orange_em", g)
	# collision for pole
	_static_box(base + Vector3(0.0, 3.0, 0.0), Vector3(0.4, 6.0, 0.4))


# ----------------------------------------------------------------------------
# Stage 2 — cargo containers
# ----------------------------------------------------------------------------

func _build_containers() -> void:
	# Near (21,17) - single large
	_build_container(Vector3(21.0, 0.0, 17.0), 0.35, "orange", true)
	# Near (-21,21) - stacked pair
	_build_container(Vector3(-21.0, 0.0, 21.0), -0.2, "cyan_em", true)
	_build_container(Vector3(-21.0, 2.2, 21.0), -0.12, "orange", true)
	# Near (-23,-17)
	_build_container(Vector3(-23.0, 0.0, -17.0), 0.55, "orange", true)
	# Near (23,-22)
	_build_container(Vector3(23.0, 0.0, -22.0), -0.4, "cyan_em", true)
	# Small crates (no collision needed, decorative)
	_build_crate(Vector3(18.5, 0.0, 14.5), 0.8)
	_build_crate(Vector3(-18.5, 0.0, 23.5), -0.3)
	_build_crate(Vector3(25.5, 0.0, -19.5), 0.2)


func _build_container(base: Vector3, yaw: float, stripe_mat: String, with_collision: bool) -> void:
	var g := Transform3D(Basis(Vector3.UP, yaw), base)
	var h := 2.2
	var w := 2.4
	var d := 5.8
	# body
	_box(Vector3(0.0, h * 0.5, 0.0), Vector3(w, h, d), "ceramic_shade", g)
	# frame ribs
	for zz in [-d * 0.5 + 0.1, -d * 0.2, 0.0, d * 0.2, d * 0.5 - 0.1]:
		_box(Vector3(0.0, h * 0.5, float(zz)), Vector3(w + 0.08, h + 0.04, 0.12), "graphite", g)
	# top/bottom rails
	_box(Vector3(0.0, 0.06, 0.0), Vector3(w + 0.1, 0.12, d + 0.1), "graphite", g)
	_box(Vector3(0.0, h - 0.06, 0.0), Vector3(w + 0.1, 0.12, d + 0.1), "graphite", g)
	# side stripe
	_box(Vector3(w * 0.5 + 0.05, h * 0.5, 0.0), Vector3(0.04, 0.35, d * 0.7), stripe_mat, g)
	_box(Vector3(-w * 0.5 - 0.05, h * 0.5, 0.0), Vector3(0.04, 0.35, d * 0.7), stripe_mat, g)
	# end door detail
	_box(Vector3(0.0, h * 0.5, d * 0.5 + 0.05), Vector3(w * 0.8, h * 0.75, 0.06), "graphite", g)
	_box(Vector3(0.0, h * 0.45, d * 0.5 + 0.09), Vector3(0.08, h * 0.55, 0.04), "steel", g)
	# corner feet
	for sx in [-1.0, 1.0]:
		for sz in [-1.0, 1.0]:
			_box(Vector3(sx * (w * 0.5 - 0.15), 0.12, sz * (d * 0.5 - 0.2)), Vector3(0.3, 0.24, 0.3), "steel", g)
	if with_collision:
		_static_box(base + Vector3(0.0, h * 0.5, 0.0), Vector3(w, h, d), yaw)


func _build_crate(base: Vector3, yaw: float) -> void:
	var g := Transform3D(Basis(Vector3.UP, yaw), base)
	_box(Vector3(0.0, 0.45, 0.0), Vector3(1.1, 0.9, 1.1), "concrete", g)
	_box(Vector3(0.0, 0.92, 0.0), Vector3(1.16, 0.08, 1.16), "graphite", g)
	_box(Vector3(0.0, 0.45, 0.56), Vector3(0.7, 0.12, 0.04), "orange", g)


# ----------------------------------------------------------------------------
# Stage 2 — barricades (8 low blockers around plaza)
# ----------------------------------------------------------------------------

func _build_barricades() -> void:
	var radius := 33.5
	for i in 8:
		var a := (float(i) / 8.0) * TAU
		var pos := Vector3(cos(a) * radius, 0.0, sin(a) * radius)
		# Skip if somehow near a shard (defensive)
		var shard_positions: Array = [
			Vector3(6, 0, -6), Vector3(-8, 0, -10), Vector3(14, 0, -16), Vector3(-16, 0, -2),
			Vector3(4, 0, -20), Vector3(-6, 0, 6), Vector3(18, 0, 6), Vector3(0, 0, -28),
		]
		var ok := true
		for s in shard_positions:
			if Vector2(pos.x - s.x, pos.z - s.z).length() < 3.0:
				ok = false
				break
		if not ok:
			continue
		_build_barricade(pos, -a + PI * 0.5)


func _build_barricade(base: Vector3, yaw: float) -> void:
	var g := Transform3D(Basis(Vector3.UP, yaw), base)
	# concrete base
	_box(Vector3(0.0, 0.35, 0.0), Vector3(2.6, 0.7, 0.9), "concrete", g)
	_box(Vector3(0.0, 0.74, 0.0), Vector3(2.7, 0.1, 1.0), "graphite", g)
	# angled top block
	_box(Vector3(0.0, 1.05, 0.0), Vector3(2.2, 0.5, 0.7), "ceramic_shade", g)
	# hazard stripes
	for i in range(-2, 3):
		_box(Vector3(float(i) * 0.45, 0.45, 0.47), Vector3(0.18, 0.55, 0.04), "orange", g)
	# small cyan marker
	_box(Vector3(0.0, 1.18, 0.36), Vector3(0.6, 0.08, 0.04), "cyan_em", g)
	_static_box(base + Vector3(0.0, 0.65, 0.0), Vector3(2.8, 1.3, 1.1), yaw)

# ----------------------------------------------------------------------------
# Stage 2 — backdrop skyline and distant structures
# ----------------------------------------------------------------------------

func _build_backdrop() -> void:
	# Power station at (-36, 0, -74)
	_build_power_station(Vector3(-36.0, 0.0, -74.0))

	# Mega tower at (34, 0, -72) with spire reaching ~y=64
	_build_mega_tower(Vector3(34.0, 0.0, -72.0))

	# Additional distant towers/blocks
	_build_far_tower(Vector3(-10.0, 0.0, -82.0), Vector3(7.0, 28.0, 7.0), true)
	_build_far_tower(Vector3(12.0, 0.0, -88.0), Vector3(6.0, 22.0, 6.0), false)
	_build_far_tower(Vector3(-58.0, 0.0, -68.0), Vector3(8.0, 20.0, 8.0), false)
	_build_far_tower(Vector3(60.0, 0.0, -64.0), Vector3(7.0, 24.0, 7.0), true)

	# Far block silhouettes
	for spec in [
		[Vector3(-70.0, 0.0, -55.0), Vector3(18.0, 10.0, 10.0)],
		[Vector3(72.0, 0.0, -50.0), Vector3(16.0, 12.0, 10.0)],
		[Vector3(0.0, 0.0, -96.0), Vector3(40.0, 8.0, 12.0)],
		[Vector3(-48.0, 0.0, -90.0), Vector3(14.0, 14.0, 9.0)],
		[Vector3(52.0, 0.0, -86.0), Vector3(14.0, 16.0, 9.0)],
	]:
		var pos: Vector3 = spec[0]
		var sz: Vector3 = spec[1]
		_box(pos + Vector3(0.0, sz.y * 0.5, 0.0), sz, "far")
		_box(pos + Vector3(0.0, sz.y + 0.15, 0.0), Vector3(sz.x * 0.9, 0.3, sz.z * 0.9), "far")
		# a few lit windows
		for wx in [-sz.x * 0.25, sz.x * 0.25]:
			for wy in [sz.y * 0.35, sz.y * 0.65]:
				_box(pos + Vector3(float(wx), float(wy), sz.z * 0.5 + 0.06), Vector3(1.2, 0.8, 0.06), "glass_warm")


func _build_power_station(base: Vector3) -> void:
	# Main hall
	_box(base + Vector3(0.0, 4.5, 0.0), Vector3(18.0, 9.0, 12.0), "concrete")
	_box(base + Vector3(0.0, 9.2, 0.0), Vector3(18.6, 0.5, 12.6), "graphite")
	_box(base + Vector3(0.0, 2.2, 6.1), Vector3(8.0, 3.6, 0.2), "graphite")
	_box(base + Vector3(0.0, 2.2, 6.2), Vector3(1.8, 2.6, 0.1), "orange_em")
	# Side annex
	_box(base + Vector3(11.5, 3.0, -1.0), Vector3(6.0, 6.0, 8.0), "ceramic_shade")
	_box(base + Vector3(11.5, 6.2, -1.0), Vector3(6.4, 0.3, 8.4), "graphite")
	# Smokestacks / vents
	for sx in [-5.5, -1.5, 2.5]:
		_cyl(base + Vector3(float(sx), 8.0, -2.5), 0.9, 10.0, "graphite")
		_cyl(base + Vector3(float(sx), 13.2, -2.5), 1.1, 0.5, "steel")
		_cyl(base + Vector3(float(sx), 3.2, -2.5), 1.2, 0.6, "concrete")
	# Pipes
	_cyl(base + Vector3(5.5, 5.5, 3.0), 0.45, 8.0, "steel", IDENTITY, Vector3(0.0, 0.0, PI * 0.5))
	_cyl(base + Vector3(5.5, 7.0, 1.5), 0.3, 6.0, "steel", IDENTITY, Vector3(0.0, 0.0, PI * 0.5))
	# Amber warning lights
	for sx in [-5.5, 2.5]:
		_box(base + Vector3(float(sx), 13.6, -2.5), Vector3(0.35, 0.35, 0.35), "orange_em")
	# Front sign strip
	_box(base + Vector3(0.0, 7.2, 6.2), Vector3(6.0, 0.5, 0.12), "cyan_em")


func _build_mega_tower(base: Vector3) -> void:
	# Tiered tower reaching ~64m with spire
	# Base podium
	_box(base + Vector3(0.0, 2.0, 0.0), Vector3(14.0, 4.0, 14.0), "graphite")
	_box(base + Vector3(0.0, 4.15, 0.0), Vector3(14.6, 0.3, 14.6), "orange")
	# Lower shaft
	_box(base + Vector3(0.0, 14.0, 0.0), Vector3(10.0, 20.0, 10.0), "ceramic", IDENTITY)
	_box(base + Vector3(0.0, 14.0, 5.05), Vector3(6.0, 14.0, 0.12), "glass")
	_box(base + Vector3(0.0, 14.0, 5.15), Vector3(5.0, 0.12, 0.06), "cyan_em")
	_box(base + Vector3(0.0, 18.0, 5.15), Vector3(5.0, 0.12, 0.06), "cyan_em")
	_box(base + Vector3(0.0, 10.0, 5.15), Vector3(5.0, 0.12, 0.06), "cyan_em")
	# Mid tier
	_box(base + Vector3(0.0, 25.0, 0.0), Vector3(11.0, 2.0, 11.0), "graphite")
	_box(base + Vector3(0.0, 34.0, 0.0), Vector3(7.5, 16.0, 7.5), "ceramic_shade")
	_box(base + Vector3(0.0, 34.0, 3.8), Vector3(4.0, 10.0, 0.12), "glass")
	_box(base + Vector3(0.0, 30.0, 3.9), Vector3(3.2, 0.1, 0.06), "cyan_em")
	_box(base + Vector3(0.0, 36.0, 3.9), Vector3(3.2, 0.1, 0.06), "cyan_em")
	# Upper tier
	_box(base + Vector3(0.0, 43.0, 0.0), Vector3(8.2, 2.0, 8.2), "graphite")
	_box(base + Vector3(0.0, 50.0, 0.0), Vector3(5.0, 12.0, 5.0), "ceramic")
	_box(base + Vector3(0.0, 50.0, 2.55), Vector3(2.8, 7.0, 0.12), "glass")
	# Crown
	_box(base + Vector3(0.0, 56.8, 0.0), Vector3(5.8, 1.2, 5.8), "graphite")
	_box(base + Vector3(0.0, 57.6, 0.0), Vector3(6.2, 0.2, 6.2), "orange")
	# Spire
	_cyl(base + Vector3(0.0, 60.5, 0.0), 0.35, 6.0, "steel")
	_cyl(base + Vector3(0.0, 63.8, 0.0), 0.12, 1.8, "steel")
	_box(base + Vector3(0.0, 64.6, 0.0), Vector3(0.35, 0.35, 0.35), "orange_em")
	# Side fins
	for sx in [-1.0, 1.0]:
		_box(base + Vector3(5.2 * sx, 14.0, 0.0), Vector3(0.4, 16.0, 3.0), "ceramic_shade")
		_box(base + Vector3(3.9 * sx, 34.0, 0.0), Vector3(0.3, 12.0, 2.2), "ceramic_shade")
	# Corner accent strips
	for sx in [-1.0, 1.0]:
		for sz in [-1.0, 1.0]:
			_box(base + Vector3(5.05 * sx, 14.0, 5.05 * sz), Vector3(0.18, 18.0, 0.18), "orange")
			_box(base + Vector3(3.8 * sx, 34.0, 3.8 * sz), Vector3(0.14, 14.0, 0.14), "orange")


func _build_far_tower(base: Vector3, size: Vector3, with_spire: bool) -> void:
	_box(base + Vector3(0.0, size.y * 0.5, 0.0), size, "far")
	_box(base + Vector3(0.0, size.y + 0.2, 0.0), Vector3(size.x * 0.85, 0.4, size.z * 0.85), "far")
	# window bands
	for wy in [size.y * 0.3, size.y * 0.55, size.y * 0.78]:
		_box(base + Vector3(0.0, float(wy), size.z * 0.5 + 0.05), Vector3(size.x * 0.55, 0.4, 0.06), "glass")
		_box(base + Vector3(0.0, float(wy), size.z * 0.5 + 0.09), Vector3(size.x * 0.45, 0.06, 0.04), "cyan_em")
	if with_spire:
		_cyl(base + Vector3(0.0, size.y + 2.5, 0.0), 0.18, 4.5, "steel")
		_box(base + Vector3(0.0, size.y + 4.9, 0.0), Vector3(0.25, 0.25, 0.25), "orange_em")


# ----------------------------------------------------------------------------
# Stage 2 — dunes and rock mesas (only at radius >= 62)
# ----------------------------------------------------------------------------

func _build_dunes() -> void:
	# Sandstone mesas / rock formations (kept far out)
	var mesas: Array = [
		{"pos": Vector3(-72.0, 0.0, -30.0), "s": Vector3(14.0, 5.5, 10.0), "r": 0.2},
		{"pos": Vector3(74.0, 0.0, -24.0), "s": Vector3(12.0, 4.5, 9.0), "r": -0.15},
		{"pos": Vector3(-68.0, 0.0, 32.0), "s": Vector3(10.0, 3.8, 12.0), "r": 0.4},
		{"pos": Vector3(70.0, 0.0, 36.0), "s": Vector3(13.0, 5.0, 11.0), "r": -0.3},
		{"pos": Vector3(-58.0, 0.0, 68.0), "s": Vector3(16.0, 3.2, 10.0), "r": 0.1},
		{"pos": Vector3(62.0, 0.0, 70.0), "s": Vector3(15.0, 4.0, 12.0), "r": -0.25},
		{"pos": Vector3(0.0, 0.0, 82.0), "s": Vector3(22.0, 3.0, 10.0), "r": 0.0},
	]
	for m in mesas:
		var pos: Vector3 = m["pos"]
		if Vector2(pos.x, pos.z).length() < 62.0:
			continue
		var s: Vector3 = m["s"]
		var rot_y := float(m["r"])
		var g := Transform3D(Basis(Vector3.UP, rot_y), pos)
		_box(Vector3(0.0, s.y * 0.5, 0.0), s, "sand_dark", g)
		_box(Vector3(0.0, s.y + 0.3, 0.0), Vector3(s.x * 0.82, 0.6, s.z * 0.82), "sand", g)
		_box(Vector3(s.x * 0.1, s.y * 0.35, s.z * 0.15), Vector3(s.x * 0.45, s.y * 0.7, s.z * 0.5), "sand", g)

	# Low dunes (soft mounds) - all far out
	var dunes: Array = [
		{"pos": Vector3(-66.0, 0.0, -10.0), "r": 7.0, "h": 1.6},
		{"pos": Vector3(68.0, 0.0, -6.0), "r": 6.5, "h": 1.4},
		{"pos": Vector3(-64.0, 0.0, 14.0), "r": 8.0, "h": 1.8},
		{"pos": Vector3(66.0, 0.0, 18.0), "r": 7.5, "h": 1.5},
		{"pos": Vector3(-70.0, 0.0, 52.0), "r": 9.0, "h": 1.7},
		{"pos": Vector3(72.0, 0.0, 54.0), "r": 8.5, "h": 1.6},
		{"pos": Vector3(-20.0, 0.0, 76.0), "r": 7.0, "h": 1.3},
		{"pos": Vector3(24.0, 0.0, 78.0), "r": 8.0, "h": 1.5},
		{"pos": Vector3(-78.0, 0.0, -48.0), "r": 10.0, "h": 2.0},
		{"pos": Vector3(80.0, 0.0, -44.0), "r": 9.0, "h": 1.8},
		{"pos": Vector3(-44.0, 0.0, -78.0), "r": 7.0, "h": 1.2},
		{"pos": Vector3(48.0, 0.0, -80.0), "r": 7.5, "h": 1.3},
	]
	for d in dunes:
		var pos: Vector3 = d["pos"]
		if Vector2(pos.x, pos.z).length() < 62.0:
			continue
		var r := float(d["r"])
		var h := float(d["h"])
		_sphere(pos + Vector3(0.0, h * 0.2, 0.0), Vector3(r, h, r * 0.75), "sand_light")
		_sphere(pos + Vector3(r * 0.25, h * 0.1, r * 0.1), Vector3(r * 0.55, h * 0.65, r * 0.45), "sand")
