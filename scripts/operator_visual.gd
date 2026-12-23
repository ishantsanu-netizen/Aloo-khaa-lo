extends MeshInstance3D
## Stylized anime-SF operator built over the Player's placeholder capsule.
##
## The host MeshInstance3D is attached to Player and holds the CapsuleMesh.
## On _ready() the capsule is hidden and replaced by 29 chunky primitive parts
## (24 boxes, 1 prism, 2 cylinders, 2 spheres = ~544 triangles, 8 shared opaque
## materials). Origin = body centre, feet at y = -0.9, helmet top at y ~ +0.87,
## forward = -Z (cyan visor, orange chest clasp, boot toes, faceplate).
## No lights, textures or per-frame callbacks; emissives are limited to
## the visor, backpack core and the small rear gauntlet light.

var _mats: Dictionary = {}


func _ready() -> void:
	# Drop the placeholder capsule and its shadow.
	mesh = null
	cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	_build_materials()
	_build_legs()
	_build_torso()
	_build_arms()
	_build_head()
	_build_coat_tail()
	_build_backpack()


# ----------------------------------------------------------------------------
# Materials: created once, reused by every part through _mats.
# ----------------------------------------------------------------------------

func _make_mat(color: Color, rough: float, metal: float = 0.0, emission: Color = Color.BLACK, energy: float = 0.0, rim: float = 0.0) -> StandardMaterial3D:
	var m := StandardMaterial3D.new()
	m.albedo_color = color
	m.roughness = rough
	m.metallic = metal
	if rim > 0.0:
		m.rim_enabled = true
		m.rim = rim
		m.rim_tint = 0.55
	if energy > 0.0:
		m.emission_enabled = true
		m.emission = emission
		m.emission_energy_multiplier = energy
	return m


func _build_materials() -> void:
	# Endfield-like palette: ceramic white, graphite suit, orange trim, cyan + amber glow.
	_mats["ceramic"] = _make_mat(Color(0.92, 0.93, 0.90), 0.38, 0.05, Color.BLACK, 0.0, 0.30)
	_mats["ceramic_shade"] = _make_mat(Color(0.62, 0.67, 0.73), 0.50, 0.15, Color.BLACK, 0.0, 0.20)
	_mats["graphite"] = _make_mat(Color(0.09, 0.105, 0.135), 0.46, 0.35, Color.BLACK, 0.0, 0.18)
	_mats["rubber"] = _make_mat(Color(0.035, 0.04, 0.052), 0.84, 0.05, Color.BLACK, 0.0, 0.10)
	_mats["steel"] = _make_mat(Color(0.35, 0.39, 0.44), 0.30, 0.78)
	_mats["orange"] = _make_mat(Color(0.97, 0.43, 0.06), 0.42, 0.10, Color.BLACK, 0.0, 0.15)
	_mats["cyan_glow"] = _make_mat(Color(0.30, 0.90, 1.0), 0.35, 0.0, Color(0.10, 0.76, 1.0), 2.2)
	_mats["amber_glow"] = _make_mat(Color(1.0, 0.70, 0.26), 0.35, 0.0, Color(1.0, 0.50, 0.08), 2.2)


# ----------------------------------------------------------------------------
# Primitive helpers. Every part is one child MeshInstance3D.
# ----------------------------------------------------------------------------

func _add_part(node_name: String, prim: PrimitiveMesh, mat_key: String, pos: Vector3, rot: Vector3, scl: Vector3, shadows: bool) -> void:
	var mi := MeshInstance3D.new()
	mi.name = node_name
	mi.mesh = prim
	mi.material_override = _mats[mat_key] as StandardMaterial3D
	mi.position = pos
	mi.rotation = rot
	mi.scale = scl
	mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON if shadows else GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	add_child(mi)


func _part_box(node_name: String, mat_key: String, pos: Vector3, size: Vector3, rot: Vector3 = Vector3.ZERO, shadows: bool = true) -> void:
	var m := BoxMesh.new()
	m.size = size
	_add_part(node_name, m, mat_key, pos, rot, Vector3.ONE, shadows)


func _part_prism(node_name: String, mat_key: String, pos: Vector3, size: Vector3, rot: Vector3 = Vector3.ZERO) -> void:
	var m := PrismMesh.new()
	m.size = size
	m.left_to_right = 0.5
	_add_part(node_name, m, mat_key, pos, rot, Vector3.ONE, true)


func _part_cylinder(node_name: String, mat_key: String, pos: Vector3, bottom_radius: float, top_radius: float, height: float, segments: int, rot: Vector3 = Vector3.ZERO, shadows: bool = true) -> void:
	var m := CylinderMesh.new()
	m.bottom_radius = bottom_radius
	m.top_radius = top_radius
	m.height = height
	m.radial_segments = segments
	m.rings = 1
	_add_part(node_name, m, mat_key, pos, rot, Vector3.ONE, shadows)


func _part_sphere(node_name: String, mat_key: String, pos: Vector3, radii: Vector3, radial: int, rings: int, shadows: bool = true) -> void:
	var m := SphereMesh.new()
	m.radius = 1.0
	m.height = 2.0
	m.radial_segments = radial
	m.rings = rings
	_add_part(node_name, m, mat_key, pos, Vector3.ZERO, radii, shadows)


# ----------------------------------------------------------------------------
# Body: dark graphite legs + boots, ceramic jacket, orange trim, visor, pack.
# ----------------------------------------------------------------------------

func _build_legs() -> void:
	_part_box("LegL", "graphite", Vector3(-0.135, -0.46, 0.01), Vector3(0.22, 0.46, 0.25))
	_part_box("LegR", "graphite", Vector3(0.135, -0.46, 0.01), Vector3(0.22, 0.46, 0.25))
	_part_box("BootL", "rubber", Vector3(-0.135, -0.795, -0.035), Vector3(0.25, 0.21, 0.34))
	_part_box("BootR", "rubber", Vector3(0.135, -0.795, -0.035), Vector3(0.25, 0.21, 0.34))
	_part_box("HipPlate", "graphite", Vector3(0.0, -0.20, 0.0), Vector3(0.45, 0.16, 0.27))


func _build_torso() -> void:
	# Graphite under-suit peeks out between the jacket hem and the hip plate.
	_part_box("UnderSuit", "graphite", Vector3(0.0, -0.075, 0.0), Vector3(0.38, 0.16, 0.22))
	_part_box("Jacket", "ceramic", Vector3(0.0, 0.21, 0.0), Vector3(0.50, 0.46, 0.30))
	# Orange chest clasp on the front (-Z) of the jacket.
	_part_box("ChestClasp", "orange", Vector3(0.0, 0.31, -0.16), Vector3(0.20, 0.055, 0.03))
	_part_box("Collar", "orange", Vector3(0.0, 0.45, 0.005), Vector3(0.34, 0.085, 0.25))


func _build_arms() -> void:
	# Ceramic pauldrons with orange lower bands over graphite arms and pale gauntlets.
	_part_box("PauldronL", "ceramic", Vector3(-0.335, 0.35, 0.0), Vector3(0.20, 0.17, 0.28))
	_part_box("PauldronR", "ceramic", Vector3(0.335, 0.35, 0.0), Vector3(0.20, 0.17, 0.28))
	_part_box("ShoulderStripeL", "orange", Vector3(-0.335, 0.255, 0.0), Vector3(0.21, 0.055, 0.29))
	_part_box("ShoulderStripeR", "orange", Vector3(0.335, 0.255, 0.0), Vector3(0.21, 0.055, 0.29))
	_part_box("ArmL", "graphite", Vector3(-0.35, -0.04, 0.0), Vector3(0.14, 0.56, 0.17))
	_part_box("ArmR", "graphite", Vector3(0.35, -0.04, 0.0), Vector3(0.14, 0.56, 0.17))
	_part_box("GauntletL", "ceramic_shade", Vector3(-0.35, -0.20, 0.0), Vector3(0.165, 0.22, 0.19))
	_part_box("GauntletR", "ceramic_shade", Vector3(0.35, -0.20, 0.0), Vector3(0.165, 0.22, 0.19))
	# Small cyan light on the rear (+Z) face of the left gauntlet, visible from the follow camera.
	_part_box("ArmLight", "cyan_glow", Vector3(-0.35, -0.18, 0.105), Vector3(0.06, 0.12, 0.03), Vector3.ZERO, false)


func _build_head() -> void:
	# Low-poly sphere helmet; graphite faceplate and top crest; wrap-around cyan visor.
	_part_sphere("Helmet", "ceramic", Vector3(0.0, 0.67, 0.0), Vector3(0.18, 0.19, 0.18), 12, 6)
	_part_box("Faceplate", "graphite", Vector3(0.0, 0.61, -0.14), Vector3(0.27, 0.16, 0.085))
	_part_box("Visor", "cyan_glow", Vector3(0.0, 0.705, -0.19), Vector3(0.30, 0.06, 0.035), Vector3.ZERO, false)
	_part_box("HelmetCrest", "graphite", Vector3(0.0, 0.84, 0.0), Vector3(0.085, 0.055, 0.24))


func _build_coat_tail() -> void:
	# Prism is narrow at the top (hidden behind the pack) and flares to a 0.50 m hem.
	_part_prism("CoatTail", "ceramic", Vector3(0.0, -0.10, 0.20), Vector3(0.50, 0.66, 0.11))
	_part_box("CoatStripe", "orange", Vector3(0.0, -0.21, 0.20), Vector3(0.35, 0.05, 0.125))
	_part_box("CoatHem", "orange", Vector3(0.0, -0.42, 0.20), Vector3(0.52, 0.06, 0.125))


func _build_backpack() -> void:
	# Slim graphite pack with a glowing amber disc core and a thin tapered antenna.
	_part_box("Backpack", "graphite", Vector3(0.0, 0.20, 0.215), Vector3(0.28, 0.34, 0.15))
	_part_cylinder("BackpackCore", "amber_glow", Vector3(0.0, 0.20, 0.30), 0.08, 0.08, 0.045, 12, Vector3(PI * 0.5, 0.0, 0.0), false)
	_part_cylinder("Antenna", "steel", Vector3(0.115, 0.60, 0.24), 0.018, 0.007, 0.48, 8, Vector3(0.0, 0.0, -0.09))
	_part_sphere("AntennaTip", "orange", Vector3(0.137, 0.839, 0.24), Vector3(0.028, 0.028, 0.028), 8, 4, false)
