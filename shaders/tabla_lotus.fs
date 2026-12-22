/*{
    "ISFVSN": "2",
    "DESCRIPTION": "Tabla-reactive camera filter with a lotus, paisley corners, and a jali-inspired brass border",
    "CREDIT": "chladni",
    "TYPE": "filter",
    "INPUTS": [
        { "NAME": "inputImage", "TYPE": "image" },
        { "NAME": "bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "strike", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "resonance", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "treble", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "flow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0, "INTEGRATE": true, "WRAP": 1.0 }
    ]
}*/

const float TAU = 6.28318530718;

float etchedLine(float distanceToLine, float width, float feather) {
    return 1.0 - smoothstep(width, width + feather, abs(distanceToLine));
}

float dotInlay(vec2 p, float radius, float pixel) {
    return 1.0 - smoothstep(radius, radius + pixel, length(p));
}

float rosette(vec2 p, float radius, float lobes, float pixel) {
    float r = length(p);
    float a = r > 0.0 ? atan(p.y, p.x) : 0.0;
    float edge = radius * (0.77 + 0.23 * cos(lobes * a));
    return etchedLine(r - edge, 0.0007, pixel);
}

float paisleyDistance(vec2 p) {
    // Narrow the shoulder and sweep the tip to one side.
    float t = clamp(0.5 + 0.5 * p.y, 0.0, 1.0);
    float bend = 1.38 * t * t * t - 0.68 * t;
    float width = 0.75 * pow(max(sin(3.14159265 * t), 0.0), 0.78) * (1.22 - t);
    return max(abs(p.x - bend) - width, abs(p.y) - 1.0);
}

vec3 cornerPaisley(vec3 color, vec2 inset, float turn, float energy, float glint, float pixel) {
    float phase = TAU * turn;
    vec2 orbit = 0.026 * energy * vec2(cos(phase), sin(phase));
    vec2 p = inset - vec2(0.143) - orbit;
    vec2 q = vec2(p.x - p.y, p.x + p.y) * 0.70710678;
    const float size = 0.081;
    float shell = paisleyDistance(q / size) * size;
    float lining = paisleyDistance((q + vec2(0.0, 0.006)) / (size * 0.74)) * size * 0.74;
    float fill = 1.0 - smoothstep(-pixel, pixel, shell);
    vec2 flower = q - vec2(-0.011, -0.024);
    float carving = rosette(flower, 0.015, 6.0, pixel) + dotInlay(flower, 0.002, pixel);
    vec2 curl = q - vec2(-0.011, 0.012);
    float curlAngle = atan(curl.y, curl.x + 0.00001);
    float scroll = etchedLine(length(curl) - (0.009 + 0.002 * curlAngle), 0.0006, pixel);
    scroll *= 1.0 - smoothstep(2.2, 2.8, abs(curlAngle));

    color = mix(color, vec3(0.043, 0.078, 0.087), 0.31 * fill);
    color += vec3(0.96, 0.59, 0.23) * (0.42 * etchedLine(shell, 0.0010, pixel)
             + 0.19 * etchedLine(lining, 0.0007, pixel));
    color += vec3(1.0, 0.76, 0.41) * (carving + scroll) * (0.28 + 0.34 * glint);
    return color;
}

vec3 jaliBorder(vec3 color, vec2 inset, vec2 p, float turn, float glint, float pixel) {
    float edge = min(inset.x, inset.y);
    float along = mix(p.y * sign(p.x), -p.x * sign(p.y), step(inset.y, inset.x));
    const float spacing = 0.045;
    float acrossTile = (fract(along / spacing - 4.0 * turn + 0.5) - 0.5) * spacing;
    vec2 tile = vec2(acrossTile, edge - 0.031);
    float diagonal = abs(tile.x) + 1.2 * abs(tile.y);
    float diamond = etchedLine(diagonal - 0.020, 0.0008, pixel);
    float flower = rosette(tile, 0.009, 4.0, pixel);
    float junction = dotInlay(vec2(abs(tile.x) - spacing * 0.5, tile.y), 0.0015, pixel);
    float bead = dotInlay(tile, 0.0016, pixel) + junction;
    float rails = etchedLine(edge - 0.012, 0.0008, pixel)
                + etchedLine(edge - 0.051, 0.0010, pixel);
    float cornerGap = smoothstep(0.041, 0.075, max(inset.x, inset.y));
    float band = smoothstep(0.010, 0.016, edge) * (1.0 - smoothstep(0.048, 0.054, edge));
    vec2 corner = inset - vec2(0.031);
    float cornerDiamond = etchedLine(abs(corner.x) + abs(corner.y) - 0.016, 0.0008, pixel);
    float cornerFlower = rosette(corner, 0.011, 8.0, pixel);
    float cornerPearl = dotInlay(corner, 0.002, pixel);

    color = mix(color, vec3(0.039, 0.013, 0.066), 0.45 * band);
    color += vec3(0.91, 0.48, 0.18) * (rails * 0.28 + (diamond * cornerGap + cornerDiamond) * 0.35);
    color += vec3(1.0, 0.76, 0.34) * ((flower * cornerGap + cornerFlower) * 0.25
             + (bead * cornerGap + cornerPearl) * (0.26 + 0.52 * glint));
    return color;
}

vec3 lotusInlay(vec3 color, float r, float angle, float phase, float glint, float pixel) {
    float petalAngle = (angle - phase) * 12.0;
    float petal = pow(0.5 + 0.5 * cos(petalAngle), 1.7);
    float innerPetal = pow(0.5 - 0.5 * cos((angle + phase) * 12.0), 2.0);
    float outerDistance = r - (0.334 + (0.061 + 0.028 * resonance) * petal);
    float innerDistance = r - (0.274 + (0.060 + 0.025 * resonance) * innerPetal);
    float outerInk = etchedLine(outerDistance, 0.0011, pixel);
    float innerInk = etchedLine(innerDistance, 0.0008, pixel);
    float outerRim = etchedLine(outerDistance + 0.007, 0.00055, pixel);
    float innerRim = etchedLine(innerDistance + 0.006, 0.00055, pixel);
    float halo = etchedLine(outerDistance, 0.003, 0.018);

    // Each petal carries a pointed leaf and a fine central vein.
    float sector = fract(petalAngle / TAU + 0.5) - 0.5;
    float transverse = sector * r * (TAU / 12.0);
    float leafLength = 0.028 + 0.018 * resonance;
    float leafPosition = (r - 0.341) / leafLength;
    float leafWidth = 0.010 * sin(3.14159265 * clamp(leafPosition, 0.0, 1.0));
    float leafEdge = max(abs(transverse) - leafWidth, leafLength * max(-leafPosition, leafPosition - 1.0));
    float leaf = etchedLine(leafEdge, 0.00065, pixel);
    float vein = etchedLine(transverse, 0.00045, pixel)
               * smoothstep(0.07, 0.19, leafPosition) * (1.0 - smoothstep(0.69, 0.88, leafPosition));
    float tips = dotInlay(vec2(transverse, r - (0.407 + 0.028 * resonance)), 0.0028, pixel);

    vec3 brass = vec3(0.98, 0.55, 0.18);
    vec3 saffron = vec3(1.0, 0.39, 0.075);
    vec3 gold = vec3(1.0, 0.79, 0.39);
    color += brass * (outerInk * (0.24 + 0.31 * resonance) + innerInk * 0.24);
    color += saffron * (0.055 * halo + 0.22 * outerRim + 0.18 * innerRim);
    color += gold * (0.22 * leaf + 0.14 * vein + tips * (0.28 + 0.72 * glint));
    return color;
}

void main() {
    vec2 uv = isf_FragNormCoord;
    float pixel = 1.0 / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 aspect = RENDERSIZE * pixel;
    vec2 p = (uv - vec2(0.5, 0.51)) * aspect;
    float radius = length(p);
    float angle = radius > 0.0 ? atan(p.y, p.x) : 0.0;
    float phase = TAU * flow_phase;
    float bassEnergy = smoothstep(0.025, 0.65, bass);
    float energy = smoothstep(0.025, 0.68, max(bass, max(resonance, treble)));

    // Sustained sound drives a traveling wave; sharp bass onsets make a larger ring.
    float waveDistance = radius - mix(0.23, 0.72, 1.0 - strike);
    float waveStrength = strike * bassEnergy;
    float wave = exp(-700.0 * waveDistance * waveDistance);
    float ripplePhase = radius * 37.0 - 3.0 * phase;
    float rippleMask = smoothstep(0.13, 0.26, radius) * (1.0 - smoothstep(0.63, 0.91, radius));
    float ripple = sin(ripplePhase);
    vec2 radial = p / max(radius, 0.001);
    vec2 tangent = vec2(-radial.y, radial.x);
    vec2 warp = radial * (0.027 * bassEnergy * ripple * rippleMask
                         + 0.037 * waveStrength * wave * sin(waveDistance * 105.0));
    warp += tangent * (0.024 * energy * rippleMask * sin(3.0 * angle + 2.0 * phase - 8.0 * radius));
    vec3 camera = IMG_NORM_PIXEL(inputImage, clamp(uv + warp / aspect, 0.0, 1.0)).rgb;

    // Keep the center close to the camera's natural color and tint the edges.
    float luma = dot(camera, vec3(0.2126, 0.7152, 0.0722));
    vec3 plum = vec3(0.045, 0.019, 0.067);
    vec3 honey = vec3(1.0, 0.77, 0.46);
    vec3 grade = mix(plum, honey, luma);
    vec3 color = mix(camera, grade, mix(0.24, 0.60, smoothstep(0.25, 0.78, radius)));

    float glint = treble * (0.68 + 0.32 * cos(5.0 * angle - 3.0 * phase));
    vec3 saffron = vec3(1.0, 0.39, 0.075);
    float crests = pow(0.5 + 0.5 * cos(ripplePhase), 9.0);
    color += saffron * (0.17 * bassEnergy * crests * rippleMask);
    color += saffron * (0.18 * wave + 0.42 * etchedLine(waveDistance, 0.001, 0.012)) * waveStrength;

    // Let the lotus drift and expand as its two rows of petals turn against each other.
    vec2 lotusP = p - 0.034 * energy * vec2(sin(phase), 0.55 * cos(2.0 * phase));
    float lotusScale = 0.88 + 0.074 * bassEnergy + 0.040 * energy * sin(2.0 * phase);
    float lotusRadius = length(lotusP) / lotusScale;
    float lotusPixel = pixel / lotusScale;
    if (lotusRadius > 0.25 - lotusPixel && lotusRadius < 0.45 + lotusPixel) {
        float lotusAngle = atan(lotusP.y, lotusP.x);
        color = lotusInlay(color, lotusRadius, lotusAngle, phase, glint, lotusPixel);
    }
    vec2 inset = min(uv, 1.0 - uv) * aspect;
    if (max(inset.x, inset.y) < 0.28) {
        float cornerTurn = flow_phase + (p.x > 0.0 ? 0.0 : 0.5) + (p.y > 0.0 ? 0.0 : 0.25);
        color = cornerPaisley(color, inset, cornerTurn, energy, glint, pixel);
    }
    if (min(inset.x, inset.y) < 0.057) {
        color = jaliBorder(color, inset, p, flow_phase, glint, pixel);
    }

    gl_FragColor = vec4(color, 1.0);
}
