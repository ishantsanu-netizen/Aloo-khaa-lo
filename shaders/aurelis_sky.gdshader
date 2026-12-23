shader_type sky;
// Aurelis District 1 — stylized arid-industrial sky.
// Cool zenith, warm hazy horizon, slow drifting cloud banks lit from the sun side.

uniform vec3 top_color : source_color = vec3(0.045, 0.105, 0.255);
uniform vec3 mid_color : source_color = vec3(0.17, 0.31, 0.52);
uniform vec3 horizon_color : source_color = vec3(0.88, 0.76, 0.64);
uniform vec3 ground_color : source_color = vec3(0.20, 0.19, 0.20);
uniform vec3 sun_color : source_color = vec3(1.0, 0.72, 0.42);
uniform vec3 cloud_lit : source_color = vec3(1.0, 0.93, 0.84);
uniform vec3 cloud_shade : source_color = vec3(0.40, 0.49, 0.64);
uniform float cloud_amount = 0.50;
uniform float cloud_speed = 0.006;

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
	for (int i = 0; i < 4; i++) {
		v += a * vnoise(p);
		p = p * 2.07 + vec2(13.7, 7.1);
		a *= 0.5;
	}
	return v;
}

void sky() {
	vec3 d = normalize(EYEDIR);
	float h = d.y;

	vec3 col = mix(mid_color, top_color, smoothstep(0.0, 0.85, h));
	col = mix(horizon_color, col, smoothstep(0.0, 0.30, h));
	col = mix(col, ground_color, smoothstep(0.0, -0.12, h));

	float sd = max(dot(d, LIGHT0_DIRECTION), 0.0);
	float horizon_glow = exp(-abs(h) * 7.0);
	col += sun_color * horizon_glow * (0.16 + 0.34 * pow(sd, 2.0));
	col += sun_color * (pow(sd, 8.0) * 0.26 + pow(sd, 64.0) * 0.55 + pow(sd, 900.0) * 3.0);

	if (h > 0.01) {
		vec2 uv = d.xz / (h + 0.22) * 0.9;
		uv += vec2(TIME * cloud_speed, TIME * cloud_speed * 0.35);
		float base = fbm(uv);
		float detail = fbm(uv * 2.6 + vec2(4.2, 1.7));
		float c = smoothstep(cloud_amount, cloud_amount + 0.24, base + detail * 0.22);
		c *= smoothstep(0.01, 0.12, h);
		float lit = smoothstep(0.35, 0.85, base * 0.6 + detail * 0.5 + sd * 0.25);
		vec3 ccol = mix(cloud_shade, cloud_lit, lit);
		ccol += sun_color * pow(sd, 3.0) * 0.45;
		ccol = mix(ccol, cloud_shade * 0.9, (1.0 - smoothstep(0.05, 0.35, h)) * 0.35);
		col = mix(col, ccol, c * 0.88);
	}

	COLOR = col;
}
