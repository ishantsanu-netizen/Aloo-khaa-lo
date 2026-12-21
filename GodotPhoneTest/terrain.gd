extends Node3D
## Small visual-only phone performance probe, not the full District 1.
func _ready() -> void:
    var surface := SurfaceTool.new()
    surface.begin(Mesh.PRIMITIVE_TRIANGLES)
    var noise := FastNoiseLite.new()
    noise.seed = 404
    noise.frequency = 0.025
    var n := 48
    var step := 2.0
    for z in range(n):
        for x in range(n):
            var a := point(x, z, step, noise)
            var b := point(x + 1, z, step, noise)
            var c := point(x, z + 1, step, noise)
            var d := point(x + 1, z + 1, step, noise)
            for v in [a, c, b, b, c, d]:
                surface.add_vertex(v)
    surface.generate_normals()
    var land := MeshInstance3D.new()
    land.mesh = surface.commit()
    var mat := StandardMaterial3D.new()
    mat.albedo_color = Color(0.23, 0.32, 0.28)
    land.material_override = mat
    add_child(land)
    var sun := DirectionalLight3D.new()
    sun.rotation_degrees = Vector3(-55, -35, 0)
    sun.light_energy = 1.2
    add_child(sun)
    var camera := Camera3D.new()
    camera.position = Vector3(62, 38, 72)
    add_child(camera)
    camera.look_at(Vector3(0, 0, 0), Vector3.UP)
    camera.current = true

func point(x: int, z: int, step: float, noise: FastNoiseLite) -> Vector3:
    var px := (x - 24) * step
    var pz := (z - 24) * step
    return Vector3(px, noise.get_noise_2d(px, pz) * 7.0, pz)
