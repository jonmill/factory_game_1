// The game's one surface material for baked buildings. Every part is painted the same way, so the whole
// fleet reads as one family of worked machines:
//   1. a base colour (optionally times a pattern: bricks, planks, stripes), with fine grain and soft mottling;
//   2. panel seams with rivets at their crossings, on panelled surfaces;
//   3. weathering tied to form and gravity: rain streaks down vertical faces, rust blooms low down,
//      dust settled on upward faces and grime splashed up from the ground;
//   4. bright worn metal on chamfered edges (flagged by the mesh's vertex colour, green = 0 on an edge).
// Positions are in world tiles (the bake's north-south stretch is undone), so detail is the same size on
// every building.
shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_burley, specular_schlick_ggx;

uniform vec4 base_color : source_color = vec4(0.5, 0.5, 0.5, 1.0);
uniform sampler2D pattern : source_color, filter_linear_mipmap, repeat_enable, hint_default_white;
uniform float pattern_scale = 1.0;
uniform float metallic = 0.2;
uniform float roughness = 0.6;
uniform vec4 wear_color : source_color = vec4(0.72, 0.7, 0.66, 1.0);
uniform vec4 rust_color : source_color = vec4(0.42, 0.2, 0.09, 1.0);
uniform vec4 dust_color : source_color = vec4(0.5, 0.42, 0.31, 1.0);
uniform float rust = 0.3;
uniform float grime = 0.5;
uniform float streaks = 0.5;
uniform float wear = 0.7;
uniform float panel = 0.0;
uniform float stretch = 1.3054;

// How panel seams wrap this part, set per part by the kit: 0 a grid on its own box faces, 1 staves and hoops
// round its own upright axis (cylinders, pipes, rings), 2 gores and latitude seams (spheres, domes), 3 none.
instance uniform float panel_mode = 0.0;

varying vec3 wpos;
varying vec3 wnrm;
varying vec3 lpos;
varying vec3 lnrm;

float hash(vec3 p) {
    p = fract(p * 0.3183099 + vec3(0.71, 0.113, 0.419));
    p *= 17.0;
    return fract(p.x * p.y * p.z * (p.x + p.y + p.z));
}

float noise(vec3 x) {
    vec3 i = floor(x);
    vec3 f = fract(x);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(mix(hash(i + vec3(0, 0, 0)), hash(i + vec3(1, 0, 0)), f.x),
                   mix(hash(i + vec3(0, 1, 0)), hash(i + vec3(1, 1, 0)), f.x), f.y),
               mix(mix(hash(i + vec3(0, 0, 1)), hash(i + vec3(1, 0, 1)), f.x),
                   mix(hash(i + vec3(0, 1, 1)), hash(i + vec3(1, 1, 1)), f.x), f.y), f.z);
}

float fbm(vec3 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.03;
        a *= 0.5;
    }
    return v;
}

void vertex() {
    vec3 w = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
    wpos = vec3(w.x, w.y, w.z / stretch);
    wnrm = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
    lpos = VERTEX;
    lnrm = NORMAL;
}

// Seam lines on a panel grid in one plane (x = line, y = rivet), rivets in a row just beside each seam.
vec2 seams(vec2 uv, float size) {
    vec2 g = uv / size;
    vec2 e = (0.5 - abs(fract(g) - 0.5)) * size;     // distance to the nearest seam on each axis
    float m = min(e.x, e.y);
    // A dark joint a pixel wide, with a lighter lip beside it where the next panel's edge catches light.
    float line = (1.0 - smoothstep(0.008, 0.014, m)) - 0.45 * (smoothstep(0.012, 0.016, m) - smoothstep(0.02, 0.026, m));
    float pitch = size / 4.0;
    vec2 along = (abs(fract(uv / pitch) - 0.5)) * pitch;
    float rx = 1.0 - smoothstep(0.011, 0.018, length(vec2(e.x - 0.04, along.y)));
    float ry = 1.0 - smoothstep(0.011, 0.018, length(vec2(e.y - 0.04, along.x)));
    // Only some panels are riveted along an edge, so the rows read as fastened joints, not a quilt.
    vec2 cell = floor(g);
    rx *= step(0.55, hash(vec3(cell, 7.0)));
    ry *= step(0.55, hash(vec3(cell, 13.0)));
    return vec2(line, max(rx, ry));
}

void fragment() {
    vec3 n = normalize(wnrm);
    vec3 bw = pow(abs(n), vec3(4.0));
    bw /= (bw.x + bw.y + bw.z);
    vec3 p = wpos;

    // 1. Base with pattern, mottling and grain.
    vec3 pat = texture(pattern, p.zy * pattern_scale).rgb * bw.x
             + texture(pattern, p.xz * pattern_scale).rgb * bw.y
             + texture(pattern, p.xy * pattern_scale).rgb * bw.z;
    vec3 col = base_color.rgb * pat;
    float mottle = fbm(p * 5.5);
    float grain = noise(p * 90.0);
    col *= 0.88 + 0.22 * mottle;
    col *= 0.94 + 0.12 * grain;
    float rough = roughness;
    float metal = metallic;

    // 2. Panel seams and rivets, laid out on the part's own form, not the world's axes.
    if ((panel > 0.0) && (panel_mode < 2.5)) {
        vec2 s;
        vec3 ln = normalize(lnrm);
        if (panel_mode < 0.5) {
            vec3 lb = pow(abs(ln), vec3(4.0));
            lb /= (lb.x + lb.y + lb.z);
            s = seams(lpos.zy, panel) * lb.x + seams(lpos.xz, panel) * lb.y + seams(lpos.xy, panel) * lb.z;
        } else if (panel_mode < 1.5) {
            float r = max(length(lpos.xz), 0.001);
            float ang = atan(lpos.z, lpos.x);
            // Staves round the side, a whole number per turn so the last one closes; hoops up it.
            float staves = max(3.0, floor(6.2832 * r / panel));
            vec2 side = seams(vec2(ang / 6.2832 * staves * panel, lpos.y), panel);
            // On the caps: rings out from the middle and the same spokes.
            vec2 cap = seams(vec2(ang / 6.2832 * staves * panel, r), panel);
            s = mix(side, cap, smoothstep(0.6, 0.85, abs(ln.y)));
        } else {
            float rad = max(length(lpos), 0.001);
            float ang = atan(lpos.z, lpos.x);
            float lat = asin(clamp(lpos.y / rad, -1.0, 1.0));
            float gores = max(4.0, floor(6.2832 * rad / panel));
            s = seams(vec2(ang / 6.2832 * gores * panel, lat * rad), panel);
        }

        col *= 1.0 - 0.45 * s.x;
        col = mix(col, wear_color.rgb * 1.2, s.y * 0.6);
        metal = mix(metal, 0.8, s.y);
        rough = mix(rough, 0.25, s.y);
    }

    // 3. Weathering by form and gravity.
    float side = 1.0 - smoothstep(0.35, 0.7, abs(n.y));
    float streak = noise(vec3(p.x * 34.0 + p.z * 34.0, p.y * 2.2, 0.0)) * noise(vec3(p.x * 9.0 + p.z * 9.0, p.y * 0.8, 3.0));
    col *= 1.0 - side * streaks * smoothstep(0.15, 0.55, streak) * 0.45;

    float low = 1.0 - smoothstep(0.02, 0.42, p.y);
    float rustMask = smoothstep(0.55, 0.75, fbm(p * 2.2 + vec3(5.0)) + low * 0.25) * rust;
    col = mix(col, rust_color.rgb * (0.8 + 0.4 * noise(p * 25.0)), rustMask);
    rough = mix(rough, 0.9, rustMask);
    metal = mix(metal, 0.1, rustMask);

    float dust = smoothstep(0.55, 0.95, n.y) * smoothstep(0.4, 0.8, fbm(p * 11.0 + vec3(11.0))) * grime * 0.45;
    float splash = low * smoothstep(0.3, 0.7, fbm(p * 7.0 + vec3(2.0))) * grime;
    col = mix(col, dust_color.rgb, clamp(dust + splash * 0.7, 0.0, 0.85));
    rough = mix(rough, 0.95, dust + splash);

    // 4. Worn, bright edges on the chamfers, broken up so they read as chips and polish, not outlines.
    float edge = 1.0 - COLOR.g;
    float chip = smoothstep(0.3, 0.5, noise(p * 30.0) * 0.6 + noise(p * 9.0) * 0.6);
    float worn = edge * chip * wear;
    col = mix(col, min(wear_color.rgb * 1.3, vec3(0.97)), worn);
    metal = mix(metal, 0.9, worn);
    rough = mix(rough, 0.18, worn);

    ALBEDO = col;
    METALLIC = metal;
    ROUGHNESS = clamp(rough, 0.05, 1.0);
}
