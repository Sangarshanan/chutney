/*{
  "CREDIT": "by mojovideotech",
  "CATEGORIES": [
  	"generator",
  	"circuits",
    "2d",
    "fractal",
    "Kaliset"
  ],
  "ISFVSN" : "2",
  "DESCRIPTION": "",
  "INPUTS": [
	{
		"NAME" : 	"center",
		"TYPE" : 	"point2D",
		"DEFAULT" :	[ 0.0, 0.0 ],
		"MAX" : 	[ 3.0, 3.0 ],
     	"MIN" : 	[ -3.0, -3.0 ]
	},
	{
		"NAME" : 	"zoom",
		"TYPE" : 	"float",
		"DEFAULT" :	1.5,
		"MIN" : 	0.5,
		"MAX" : 	3.0
	},
	{
		"NAME" : 	"offset",
		"TYPE" : 	"float",
		"DEFAULT" :	0.05,
		"MIN" : 	0.01,
		"MAX" : 	0.1
	},
	{
		"NAME" : 	"glow",
		"TYPE" : 	"float",
		"DEFAULT" :	3.0,
		"MIN" : 	0.0,
		"MAX" : 	9.0
	},
	{
		"NAME" : 	"intensity",
		"TYPE" : 	"float",
		"DEFAULT" : 0.00125,
		"MIN" : 	0.0005,
		"MAX" : 	0.0025
	},
	{
		"NAME" : 	"trace",
		"TYPE" : 	"float",
		"DEFAULT" : 40.0,
		"MIN" : 	0.0,
		"MAX" : 	400.0,
		"INTEGRATE" : true,
		"WRAP" : 	400.0
	},
	{
		"NAME" : 	"runtime",
		"TYPE" : 	"float",
		"DEFAULT" : 24.0,
		"MIN" : 	6.0,
		"MAX" : 	60.0
	},
	{
		"NAME" : 	"rate",
		"TYPE" : 	"float",
		"DEFAULT" : 0.5,
		"MIN" : 	-8.0,
		"MAX" : 	8.0,
		"INTEGRATE" : true
	},
	{
		"NAME" : 	"fold",
		"TYPE" : 	"float",
		"DEFAULT" : 1.5,
		"MIN" : 	1.0,
		"MAX" : 	3.5
	},
	{
		"NAME" : 	"pad",
		"TYPE" : 	"float",
		"DEFAULT" : 0.25,
		"MIN" : 	0.05,
		"MAX" : 	0.6
	},
	{
		"NAME" : 	"angle",
		"TYPE" : 	"float",
		"DEFAULT" : 0.0,
		"MIN" : 	-6.2832,
		"MAX" : 	6.2832
	},
	{
		"NAME" : 	"spark",
		"TYPE" : 	"float",
		"DEFAULT" : 3.0,
		"MIN" : 	0.0,
		"MAX" : 	10.0
	},
	{
		"NAME" : 	"falloff",
		"TYPE" : 	"float",
		"DEFAULT" : 1.5,
		"MIN" : 	0.8,
		"MAX" : 	2.5
	},
	{
		"NAME" : 	"tint",
		"TYPE" : 	"color",
		"DEFAULT" : [ 0.0, 0.5, 0.0, 1.0 ]
	},
	{
		"NAME" : 	"sparkColor",
		"TYPE" : 	"color",
		"DEFAULT" : [ 1.0, 0.7, 0.3, 1.0 ]
	},
	{
		"NAME" : 	"samples",
		"TYPE" : 	"int",
		"DEFAULT" : 36,
		"MIN" : 	1,
		"MAX" : 	64
	}
  ]
}
*/

////////////////////////////////////////////////////////////
// UltimateKaliCircuits  by mojovideotech
//
// based on :
// shadertoy/XlX3Rj  by Kali
//
// Creative Commons Attribution-NonCommercial-ShareAlike 3.0
//
// Modified for chladni: rate and trace are integrated on the CPU (rate_phase,
// trace_phase) so audio can drive them without jumps, and constants that were
// hard-coded are inputs: fold, pad, angle, spark, falloff, tint, sparkColor, samples.
////////////////////////////////////////////////////////////



#define 	pisq  	9.869604401089359	// pi squared, pi^2
#define 	twpi  	6.283185307179586  	// two pi, 2*pi
#define 	phicu  	4.236067977499791 	// phi cubed, phi^3
#define 	cuphi  	1.173984996705329   // cube root of phi


vec3 color = vec3(0.0);
float S = 0.0;
float T = rate_phase*0.005;
float pulse = trace_phase*0.0025;	// WRAP 400 * 0.0025 = one whole cycle

vec2 hash22(vec2 p) { return fract(vec2(21.0, 97.0)*sin(dot(p, vec2(92.0, 61.0)))); }

void formula(vec2 z, float f) 
{
	float m = 0.0; 
	float o, ot2, ot=ot2=10000.0;
	for (int i=0; i<9; i++) {
		z = abs(z)/clamp(dot(z,z), 0.1, 0.5)-f;
		float l = length(z);
		o = min(max(abs(min(z.x, z.y)),-l+pad), abs(l-pad));
		ot = min(ot, o);
		ot2 = min(l*0.1, ot2);
		m = max(m, float(i)*(1.0-abs(sign(ot-o))));
	}
	m += 1.0;
	float w = intensity*m*2.0;
	float circ = pow(max(0.0,w-ot2)/w,6.0);
	S += max(pow(max(0.0,w-ot)/w,0.25),circ);
	vec3 col = vec3(hash22(z),f);
    color += col*(0.4+mod(m/9.0-pulse+ot2*2.0, 1.0)*1.6);
	color += sparkColor.rgb*circ*(10.0-m)*spark
			 *smoothstep(0.0, 0.5, vec3(f, isf_FragNormCoord));
}

void main()
{
	vec2 pos = 2.0 * gl_FragCoord.xy - RENDERSIZE.xy;
	pos /= max(RENDERSIZE.x,RENDERSIZE.y);
	vec2 uv = pos-center;
	uv *= 4.0-zoom;
	float a = T + mod(T, floor(runtime))*cuphi;
	float b = a*phicu + angle;
	uv *= mat2(cos(b),sin(b),-sin(b),cos(b));
	uv += vec2(sin(a),cos(a*cuphi))*pisq;
	uv *= offset;
	float pix = cuphi/RENDERSIZE.x*offset;
	int side = int(ceil(sqrt(float(clamp(samples, 1, 64)))));	// side*side grid, spread over the original 6x6 footprint
	for (int aa=0; aa<side*side; aa++) {
		vec2 aauv = vec2(aa/side, aa%side)*6.0/float(side);
		formula(uv+aauv*pix, fold);
	}
	float n = 1.0/float(side*side);
	S = S*n + glow/36.0, color = color*n + tint.rgb/36.0;	// 36: the original sample count, keeps brightness independent of samples
	vec3 colo = mix(vec3(0.025), color, S)*max(falloff-length(pos), 0.0);
	colo *= vec3(1.2, 1.1, 1.0);
	gl_FragColor = vec4(colo, 1.0);
}



