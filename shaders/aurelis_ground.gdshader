shader_type spatial;
render_mode cull_back, diffuse_burley, specular_schlick_ggx;
// Aurelis District 1 — single-mesh ground shader.
// Zones (by distance from the plaza centre):
//   0 .. 26 m : dark graphite plaza with painted hazard bands, rings and spokes
//   26 .. 46 m: light concrete apron with panel seams and guide lines
//   46 m+     : sandy basin terrain with subtle dune variation

uniform vec3 plaza_a : source_color = vec3(0.07, 0.09, 0.12);
uniform vec3 plaza_b : source_color = vec3(0.115, 0.14, 0.175);
uniform vec3 seam_color : source_color = vec3(0.022, 0.03, 0.042);
uniform vec3 apron_color : source_color = vec3(0.48, 0.46, 0.42);
uniform vec3 apron_dark : source_color = vec3(0.34, 0.33, 0.31);
uniform vec3 sand_a : source_color = vec3(0.72, 0.55, 0.36);
uniform vec3 sand_b : source_color = vec3(0.56, 0.42, 0.27);
uniform vec3 sand_dark : source_color = vec3(0.40, 0.30, 0.21);
uniform vec3 line_white : source_color = vec3(0.86, 0.87, 0.82);
uniform vec3 line_cyan : source_color = vec3(0.12, 0.72, 0.86);
uniform vec3 line_amber : source_color = vec3(1.0, 0.52, 0.10);
uniform float plaza_radius = 26.0;

varying vec3 wpos;

float hash21(vec2 p) {
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

float vnoise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	float a = hash21(i);
	float b = hash21(i + vec2(1.0, 0.0));
	float c = hash21(i + vec2(0.0, 1.0));
	float d = hash21(i + vec2(1.0, 1.0));
	return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
	float v = 0.0;
	float a = 0.5;
	for (int i = 0; i < 3; i++) {
		v += a * vnoise(p);
		p = p * 2.03 + vec2(17.1, 9.2);
		a *= 0.5;
	}
	return v;
}

float ring(float r, float center, float half_w) {
	return 1.0 - smoothstep(half_w * 0.55, half_w, abs(r - center));
}

void vertex() {
	wpos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	vec2 p = wpos.xz;
	float r = length(p);
	float ang = atan(p.y, p.x);
	float n_low = fbm(p * 0.045);
	float n_mid = fbm(p * 0.21 + 7.3);

	// ---------- outer sandy terrain ----------
	vec3 terrain = mix(sand_b, sand_a, n_low);
	terrain = mix(terrain, sand_dark, smoothstep(0.52, 0.8, fbm(p * 0.11 + 11.0)) * 0.55);
	terrain *= 0.9 + 0.2 * n_mid;

	// ---------- concrete apron ----------
	vec3 apron = apron_color;
	vec2 ac = floor(p / 5.0);
	vec2 af = fract(p / 5.0);
	float aseam = 1.0 - smoothstep(0.0, 0.028, min(min(af.x, 1.0 - af.x), min(af.y, 1.0 - af.y)));
	apron *= 0.88 + 0.2 * hash21(ac) + 0.12 * n_mid;
	apron = mix(apron, apron_dark, aseam * 0.55);

	// inner service band (26 .. 33 m): cooler, finer radial joints
	float aj = abs(fract(ang / TAU * 36.0) - 0.5) * 2.0;
	float radial_seam = 1.0 - smoothstep(0.0, 0.035, 1.0 - aj);
	float band_mask = smoothstep(26.2, 26.8, r) * (1.0 - smoothstep(32.4, 33.0, r));
	vec3 service = mix(apron_dark, vec3(0.30, 0.32, 0.34), n_mid);
	service = mix(service, seam_color, radial_seam * 0.6);
	apron = mix(apron, service, band_mask);
	apron = mix(apron, apron_dark * 0.78, ring(r, 33.0, 0.24) * 0.7);
	apron = mix(apron, apron_dark * 0.8, ring(r, 39.5, 0.2) * 0.5);
	// outer guide lines (dashed cyan + solid amber)
	apron = mix(apron, line_cyan, ring(r, 44.6, 0.17) * step(0.5, fract(ang / TAU * 48.0)) * 0.85);
	apron = mix(apron, line_amber, ring(r, 45.3, 0.14) * 0.9);
	// dashed white lane markers on the apron (radial every 30 deg, 34 .. 43 m)
	float aj30 = abs(fract(ang / TAU * 12.0 + 0.25) - 0.5) * 2.0;
	float lane = (1.0 - smoothstep(0.9, 1.0, aj30)) * smoothstep(34.5, 34.6, r) * (1.0 - smoothstep(43.2, 43.3, r));
	lane *= step(0.45, fract(r * 0.22));
	apron = mix(apron, line_white, lane * 0.55);

	// ---------- plaza ----------
	vec2 tc = floor(p / 3.4);
	vec2 tf = fract(p / 3.4);
	float tseam = 1.0 - smoothstep(0.0, 0.03, min(min(tf.x, 1.0 - tf.x), min(tf.y, 1.0 - tf.y)));
	vec3 plaza = mix(plaza_a, plaza_b, hash21(tc + 3.7));
	plaza *= 0.9 + 0.18 * n_mid;
	plaza = mix(plaza, seam_color, tseam * 0.7);

	// hazard band at plaza edge 25.0 .. 25.75
	float hz_edge = smoothstep(25.0, 25.08, r) * (1.0 - smoothstep(25.68, 25.76, r));
	float hz_stripe = step(0.5, fract(ang / TAU * 60.0 + (r - 25.0) * 1.4));
	plaza = mix(plaza, mix(seam_color, line_amber, hz_stripe), hz_edge * 0.95);

	// central medallion
	float hz_m = smoothstep(2.7, 2.74, r) * (1.0 - smoothstep(3.36, 3.4, r));
	float hz_m_stripe = step(0.5, fract(ang / TAU * 20.0 + (r - 2.7) * 0.9));
	plaza = mix(plaza, mix(seam_color, line_amber, hz_m_stripe), hz_m * 0.95);
	float disc = 1.0 - smoothstep(2.6, 2.7, r);
	plaza = mix(plaza, vec3(0.05, 0.08, 0.115), disc * 0.78);
	plaza = mix(plaza, line_cyan, ring(r, 2.35, 0.12) * 0.95);
	plaza = mix(plaza, line_white, ring(r, 1.1, 0.08) * 0.8);
	plaza = mix(plaza, line_amber, (1.0 - smoothstep(0.36, 0.44, r)) * 0.95);

	// main rings
	plaza = mix(plaza, line_amber, ring(r, 5.55, 0.2) * 0.95);
	plaza = mix(plaza, line_white, ring(r, 5.95, 0.07) * 0.85);
	plaza = mix(plaza, line_cyan, ring(r, 14.8, 0.14) * 0.95);
	plaza = mix(plaza, line_cyan, ring(r, 15.15, 0.05) * 0.7);
	plaza = mix(plaza, line_white, ring(r, 19.6, 0.06) * step(0.5, fract(ang / TAU * 72.0)) * 0.7);
	plaza = mix(plaza, line_white, ring(r, 24.45, 0.08) * step(0.5, fract(ang / TAU * 40.0)) * 0.85);

	// radial spokes
	float k = floor(ang / (PI * 0.25) + 0.5);
	float a_spoke = (ang - k * PI * 0.25) * r;
	float is_axis = 1.0 - step(0.5, abs(mod(k, 2.0)));
	float spoke_in = (1.0 - smoothstep(0.05, 0.12, abs(a_spoke))) * smoothstep(6.1, 6.25, r) * (1.0 - smoothstep(14.45, 14.6, r));
	plaza = mix(plaza, mix(line_white, line_amber, is_axis), spoke_in * mix(0.55, 0.9, is_axis));
	float spoke_out = (1.0 - smoothstep(0.04, 0.1, abs(a_spoke))) * is_axis * smoothstep(15.5, 15.65, r) * (1.0 - smoothstep(24.1, 24.25, r));
	plaza = mix(plaza, line_white, spoke_out * 0.6);

	// spawn pad ring at (0, 10)
	float ds = length(p - vec2(0.0, 10.0));
	plaza = mix(plaza, line_amber, ring(ds, 1.55, 0.1) * 0.9);
	plaza = mix(plaza, line_cyan, ring(ds, 1.95, 0.05) * 0.7);

	// ---------- compose zones ----------
	float edge_apron = 45.7 + (n_low - 0.5) * 1.6;
	vec3 col = terrain;
	col = mix(col, apron, 1.0 - smoothstep(edge_apron, edge_apron + 0.8, r));
	col = mix(col, seam_color, ring(r, plaza_radius + 0.3, 0.32) * 0.85);
	col = mix(col, plaza, 1.0 - smoothstep(plaza_radius - 0.55, plaza_radius + 0.1, r));

	ALBEDO = col;
	float in_plaza = 1.0 - smoothstep(plaza_radius - 0.55, plaza_radius + 0.15, r);
	float in_apron = (1.0 - smoothstep(edge_apron, edge_apron + 0.8, r)) * (1.0 - in_plaza);
	ROUGHNESS = mix(0.96, mix(0.84, 0.5 + 0.22 * n_mid, in_plaza), max(in_plaza, in_apron));
	METALLIC = in_plaza * 0.22 + in_apron * 0.04;
	SPECULAR = 0.45;
}
