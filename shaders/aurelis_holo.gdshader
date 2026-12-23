shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never;
// Holographic info panel surface (additive, animated scanlines + frame).

uniform vec4 tint : source_color = vec4(0.2, 0.85, 1.0, 1.0);
uniform float speed = 1.4;

void fragment() {
	float scan = 0.5 + 0.5 * sin(UV.y * 140.0 - TIME * speed * 5.0);
	float gx = 1.0 - smoothstep(0.0, 0.04, abs(fract(UV.x * 8.0) - 0.5) * 2.0 - 0.96);
	float gy = 1.0 - smoothstep(0.0, 0.04, abs(fract(UV.y * 12.0) - 0.5) * 2.0 - 0.96);
	vec2 e = min(UV, 1.0 - UV);
	float edge = 1.0 - smoothstep(0.0, 0.045, min(e.x, e.y));
	float sweep = smoothstep(0.06, 0.0, abs(fract(UV.y * 0.5 - TIME * 0.18) - 0.5) * 2.0 - 0.6);
	float alpha = 0.075 + 0.04 * scan + 0.07 * max(gx, gy) + 0.42 * edge + 0.10 * sweep;
	ALBEDO = tint.rgb * (0.62 + 0.35 * scan + 0.55 * edge + 0.5 * sweep);
	ALPHA = clamp(alpha * tint.a, 0.0, 0.92);
}
