Shader "Custom/NewSurfaceShader"
{
	Properties {
		texture_1 ("Texture 1", 2D) = "white" {}
		_MainTex ("Foo", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		
		sampler2D _MainTex;
		struct Input {
			float2 uv_MainTex;
		};
		UNITY_INSTANCING_BUFFER_START(Props)
		UNITY_INSTANCING_BUFFER_END(Props)
		
#define hlsl_atan(x,y) atan2(x, y)
#define mod(x,y) ((x)-(y)*floor((x)/(y)))
inline float4 textureLod(sampler2D tex, float2 uv, float lod) {
    return tex2D(tex, uv);
}
inline float2 tofloat2(float x) {
    return float2(x, x);
}
inline float2 tofloat2(float x, float y) {
    return float2(x, y);
}
inline float3 tofloat3(float x) {
    return float3(x, x, x);
}
inline float3 tofloat3(float x, float y, float z) {
    return float3(x, y, z);
}
inline float3 tofloat3(float2 xy, float z) {
    return float3(xy.x, xy.y, z);
}
inline float3 tofloat3(float x, float2 yz) {
    return float3(x, yz.x, yz.y);
}
inline float4 tofloat4(float x, float y, float z, float w) {
    return float4(x, y, z, w);
}
inline float4 tofloat4(float x) {
    return float4(x, x, x, x);
}
inline float4 tofloat4(float x, float3 yzw) {
    return float4(x, yzw.x, yzw.y, yzw.z);
}
inline float4 tofloat4(float2 xy, float2 zw) {
    return float4(xy.x, xy.y, zw.x, zw.y);
}
inline float4 tofloat4(float3 xyz, float w) {
    return float4(xyz.x, xyz.y, xyz.z, w);
}
inline float4 tofloat4(float2 xy, float z, float w) {
    return float4(xy.x, xy.y, z, w);
}
inline float2x2 tofloat2x2(float2 v1, float2 v2) {
    return float2x2(v1.x, v1.y, v2.x, v2.y);
}
// EngineSpecificDefinitions
float rand(float2 x) {
    return frac(cos(mod(dot(x, tofloat2(13.9898, 8.141)), 3.14)) * 43758.5453);
}
float2 rand2(float2 x) {
    return frac(cos(mod(tofloat2(dot(x, tofloat2(13.9898, 8.141)),
						      dot(x, tofloat2(3.4562, 17.398))), tofloat2(3.14))) * 43758.5453);
}
float3 rand3(float2 x) {
    return frac(cos(mod(tofloat3(dot(x, tofloat2(13.9898, 8.141)),
							  dot(x, tofloat2(3.4562, 17.398)),
                              dot(x, tofloat2(13.254, 5.867))), tofloat3(3.14))) * 43758.5453);
}
float param_rnd(float minimum, float maximum, float seed) {
	return minimum+(maximum-minimum)*rand(tofloat2(seed));
}
float3 rgb2hsv(float3 c) {
	float4 K = tofloat4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
	float4 p = c.g < c.b ? tofloat4(c.bg, K.wz) : tofloat4(c.gb, K.xy);
	float4 q = c.r < p.x ? tofloat4(p.xyw, c.r) : tofloat4(c.r, p.yzx);
	float d = q.x - min(q.w, q.y);
	float e = 1.0e-10;
	return tofloat3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}
float3 hsv2rgb(float3 c) {
	float4 K = tofloat4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
	float3 p = abs(frac(c.xxx + K.xyz) * 6.0 - K.www);
	return c.z * lerp(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}
float4 brick(float2 uv, float2 bmin, float2 bmax, float mortar, float round, float bevel, float brick_height) {
	float color;
	float2 size = bmax - bmin;
	float min_size = min(size.x, size.y);
	mortar *= brick_height;
	bevel *= brick_height;
	round *= brick_height;
	float2 center = 0.5*(bmin+bmax);
	float2 d = abs(uv-center)-0.5*(size)+tofloat2(round+mortar);
	color = length(max(d,tofloat2(0))) + min(max(d.x,d.y),0.0)-round;
	color = clamp(-color/bevel, 0.0, 1.0);
	float2 tiled_brick_pos = mod(bmin, tofloat2(1.0, 1.0));
	return tofloat4(color, center, tiled_brick_pos.x+7.0*tiled_brick_pos.y);
}
float4 brick_corner_bb(float2 uv, float2 bmin, float2 bmax, float mortar, float corner, float brick_height) {
	float2 center = 0.5*(bmin + bmax);
	float2 size = bmax - bmin;
	float max_size = max(size.x, size.y);
	float min_size = min(size.x, size.y);
	mortar *= brick_height;
	corner *= brick_height;
	
	float2 corner1 = tofloat2(bmin + mortar);
	float2 corner2 = tofloat2(bmax.x - mortar - corner, bmin.y + mortar);
	float2 corner3 = tofloat2(bmin.x + mortar, bmax.y - mortar - corner);
	float2 corner4 = tofloat2(bmax - mortar - corner);
	float2 top = uv.x < center.x ? corner1 : corner2;
	float2 bottom = uv.x < center.x ? corner3 : corner4;
	float2 positions = uv.y < center.y ? top : bottom;
	return tofloat4(round(frac(positions)*4096.0)/4096.0, corner, corner);
}
float4 bricks_rb(float2 uv, float2 count, float repeat, float offset) {
	count *= repeat;
	float x_offset = offset*step(0.5, frac(uv.y*count.y*0.5));
	float2 bmin = floor(tofloat2(uv.x*count.x-x_offset, uv.y*count.y));
	bmin.x += x_offset;
	bmin /= count;
	return tofloat4(bmin, bmin+tofloat2(1.0)/count);
}
float4 bricks_rb2(float2 uv, float2 count, float repeat, float offset) {
	count *= repeat;
	float x_offset = offset*step(0.5, frac(uv.y*count.y*0.5));
	count.x = count.x*(1.0+step(0.5, frac(uv.y*count.y*0.5)));
	float2 bmin = floor(tofloat2(uv.x*count.x-x_offset, uv.y*count.y));
	bmin.x += x_offset;
	bmin /= count;
	return tofloat4(bmin, bmin+tofloat2(1.0)/count);
}
float4 bricks_rb3(float2 uv, float2 count, float repeat, float offset) {
	float4 bb = bricks_rb(uv, count, repeat, offset);
	
	if ( (uv.x - bb.x) / (bb.z - bb.x) < 1.0/3.0) {
		bb.z = bb.x + (bb.z - bb.x) / 3.0;
	} else {
		bb.x = bb.x + (bb.z - bb.x) / 3.0;
	}
	return bb;
}
float4 bricks_hb(float2 uv, float2 count, float repeat, float offset) {
	float pc = count.x+count.y;
	float c = pc*repeat;
	float2 corner = floor(uv*c);
	float cdiff = mod(corner.x-corner.y, pc);
	if (cdiff < count.x) {
		return tofloat4((corner-tofloat2(cdiff, 0.0))/c, (corner-tofloat2(cdiff, 0.0)+tofloat2(count.x, 1.0))/c);
	} else {
		return tofloat4((corner-tofloat2(0.0, pc-cdiff-1.0))/c, (corner-tofloat2(0.0, pc-cdiff-1.0)+tofloat2(1.0, count.y))/c);
	}
}
float4 bricks_bw(float2 uv, float2 count, float repeat, float offset) {
	float2 c = 2.0*count*repeat;
	float mc = max(c.x, c.y);
	float2 corner1 = floor(uv*c);
	float2 corner2 = count*floor(repeat*2.0*uv);
	float cdiff = mod(dot(floor(repeat*2.0*uv), tofloat2(1.0)), 2.0);
	float2 corner;
	float2 size;
	if (cdiff == 0.0) {
		corner = tofloat2(corner1.x, corner2.y);
		size = tofloat2(1.0, count.y);
	} else {
		corner = tofloat2(corner2.x, corner1.y);
		size = tofloat2(count.x, 1.0);
	}
	return tofloat4(corner/c, (corner+size)/c);
}
float4 bricks_sb(float2 uv, float2 count, float repeat, float offset) {
	float2 c = (count+tofloat2(1.0)) * repeat;
	float mc = max(c.x, c.y);
	float2 corner1 = floor(uv*c);
	float2 corner2 = (count+tofloat2(1.0))*floor(repeat*uv);
	float2 rcorner = corner1 - corner2;
	float2 corner;
	float2 size;
	if (rcorner.x == 0.0 && rcorner.y < count.y) {
		corner = corner2;
		size = tofloat2(1.0, count.y);
	} else if (rcorner.y == 0.0) {
		corner = corner2+tofloat2(1.0, 0.0);
		size = tofloat2(count.x, 1.0);
	} else if (rcorner.x == count.x) {
		corner = corner2+tofloat2(count.x, 1.0);
		size = tofloat2(1.0, count.y);
	} else if (rcorner.y == count.y) {
		corner = corner2+tofloat2(0.0, count.y);
		size = tofloat2(count.x, 1.0);
	} else {
		corner = corner2+tofloat2(1.0);
		size = tofloat2(count.x-1.0, count.y-1.0);
	}
	return tofloat4(corner/c, (corner+size)/c);
}
float4 bricks_uneven(float2 uv, int iterations, float min_size, float randomness, float seed) {
	float2 a = tofloat2(0.0);
	float2 b = tofloat2(1.0);
	
	// Ensures pattern tiles
	float2 offset = floor(uv);
	uv = frac(uv);
	
	for (int i = 0; i < iterations; ++i) {
		float2 size = b-a;
		if (max(size.x, size.y) < min_size) {
		break;
		}
		float x = rand(rand2(tofloat2(rand(a+b), seed)))*randomness+(1.0-randomness)*0.5;
		if (size.x > size.y) {
			x *= size.x;
			if (uv.x > a.x+x) {
				a.x += x;
			} else {
				b.x = a.x + x;
			}
		} else {
			x *= size.y;
			if (uv.y > a.y+x) {
				a.y += x;
			} else {
				b.y = a.y + x;
			}
		}
	}
	
	// Ensures pattern tiles
	a += offset;
	b += offset;
	
	return tofloat4(a, b);
}
float wavelet(float2 uv, float2 size, float s, float frequency, float offset) {
	uv = mod(uv, size);
	float2 seed = frac(floor(uv)*0.1236754+tofloat2(s));
	uv = frac(uv);
	float2 ruv = uv-0.5;
	float a = rand(seed)*6.28;
	float ca = cos(a);
	float sa = sin(a);
	ruv = tofloat2(ca*ruv.x + sa*ruv.y, -sa*ruv.x + ca*ruv.y);
	return (0.5*sin(ruv.x*6.28*frequency+offset)+0.5)*max(0.0, 1.0-2.0*length(uv-tofloat2(0.5)));
}
float wavelet_noise(float2 uv, float2 size, int iterations, float persistence, float seed, float frequency, float offset, float type) {
	float rv = 0.0;
	float acc = 0.0;
	float2 seed2 = rand2(tofloat2(seed));
	float2 local_uv = uv * size;
	float q = 1.0;
	for (int i = 0; i < iterations; ++i) {
		rv += q*wavelet(local_uv, size, seed, frequency, offset);
		rv += q*wavelet(local_uv+tofloat2(0.5), size, seed+0.1, frequency, offset);
		acc += q;
		if (type > 0.0) {
			local_uv += type*uv;
			size += tofloat2(type);
		} else {
			local_uv *= -type;
			size *= -type;
		}
		local_uv += seed2; 
		seed2 = rand2(seed2);
		q *= persistence;
		seed += 0.1;
	}
	return rv / acc;
}
float perlin(float2 uv, float2 size, int iterations, float persistence, float seed) {
	float2 seed2 = rand2(tofloat2(seed, 1.0-seed));
	float rv = 0.0;
	float coef = 1.0;
	float acc = 0.0;
	for (int i = 0; i < iterations; ++i) {
		float2 step = tofloat2(1.0)/size;
		float2 xy = floor(uv*size);
		float f0 = rand(seed2+mod(xy, size));
		float f1 = rand(seed2+mod(xy+tofloat2(1.0, 0.0), size));
		float f2 = rand(seed2+mod(xy+tofloat2(0.0, 1.0), size));
		float f3 = rand(seed2+mod(xy+tofloat2(1.0, 1.0), size));
		float2 lerpval = smoothstep(0.0, 1.0, frac(uv*size));
		rv += coef * lerp(lerp(f0, f1, lerpval.x), lerp(f2, f3, lerpval.x), lerpval.y);
		acc += coef;
		size *= 2.0;
		coef *= persistence;
	}
	
	return rv / acc;
}
float2 transform(float2 uv, float2 translate, float rotate, float2 scale, bool repeat) {
 	float2 rv;
	uv -= translate;
	uv -= tofloat2(0.5);
	rv.x = cos(rotate)*uv.x + sin(rotate)*uv.y;
	rv.y = -sin(rotate)*uv.x + cos(rotate)*uv.y;
	rv /= scale;
	rv += tofloat2(0.5);
	if (repeat) {
		return frac(rv);
	} else {
		return clamp(rv, tofloat2(0.0), tofloat2(1.0));
	}	
}
float3 blend_normal(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*c1 + (1.0-opacity)*c2;
}
float3 blend_dissolve(float2 uv, float3 c1, float3 c2, float opacity) {
	if (rand(uv) < opacity) {
		return c1;
	} else {
		return c2;
	}
}
float3 blend_multiply(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*c1*c2 + (1.0-opacity)*c2;
}
float3 blend_screen(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*(1.0-(1.0-c1)*(1.0-c2)) + (1.0-opacity)*c2;
}
float blend_overlay_f(float c1, float c2) {
	return (c1 < 0.5) ? (2.0*c1*c2) : (1.0-2.0*(1.0-c1)*(1.0-c2));
}
float3 blend_overlay(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*tofloat3(blend_overlay_f(c1.x, c2.x), blend_overlay_f(c1.y, c2.y), blend_overlay_f(c1.z, c2.z)) + (1.0-opacity)*c2;
}
float3 blend_hard_light(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*0.5*(c1*c2+blend_overlay(uv, c1, c2, 1.0)) + (1.0-opacity)*c2;
}
float blend_soft_light_f(float c1, float c2) {
	return (c2 < 0.5) ? (2.0*c1*c2+c1*c1*(1.0-2.0*c2)) : 2.0*c1*(1.0-c2)+sqrt(c1)*(2.0*c2-1.0);
}
float3 blend_soft_light(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*tofloat3(blend_soft_light_f(c1.x, c2.x), blend_soft_light_f(c1.y, c2.y), blend_soft_light_f(c1.z, c2.z)) + (1.0-opacity)*c2;
}
float blend_burn_f(float c1, float c2) {
	return (c1==0.0)?c1:max((1.0-((1.0-c2)/c1)),0.0);
}
float3 blend_burn(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*tofloat3(blend_burn_f(c1.x, c2.x), blend_burn_f(c1.y, c2.y), blend_burn_f(c1.z, c2.z)) + (1.0-opacity)*c2;
}
float blend_dodge_f(float c1, float c2) {
	return (c1==1.0)?c1:min(c2/(1.0-c1),1.0);
}
float3 blend_dodge(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*tofloat3(blend_dodge_f(c1.x, c2.x), blend_dodge_f(c1.y, c2.y), blend_dodge_f(c1.z, c2.z)) + (1.0-opacity)*c2;
}
float3 blend_lighten(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*max(c1, c2) + (1.0-opacity)*c2;
}
float3 blend_darken(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*min(c1, c2) + (1.0-opacity)*c2;
}
float3 blend_difference(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*clamp(c2-c1, tofloat3(0.0), tofloat3(1.0)) + (1.0-opacity)*c2;
}
float3 blend_additive(float2 uv, float3 c1, float3 c2, float oppacity) {
	return c2 + c1 * oppacity;
}
float3 blend_addsub(float2 uv, float3 c1, float3 c2, float oppacity) {
	return c2 + (c1 - .5) * 2.0 * oppacity;
}
float blend_linear_light_f(float c1, float c2) {
	return (c1 + 2.0 * c2) - 1.0;
}
float3 blend_linear_light(float2 uv, float3 c1, float3 c2, float opacity) {
return opacity*tofloat3(blend_linear_light_f(c1.x, c2.x), blend_linear_light_f(c1.y, c2.y), blend_linear_light_f(c1.z, c2.z)) + (1.0-opacity)*c2;
}
float blend_vivid_light_f(float c1, float c2) {
	return (c1 < 0.5) ? 1.0 - (1.0 - c2) / (2.0 * c1) : c2 / (2.0 * (1.0 - c1));
}
float3 blend_vivid_light(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*tofloat3(blend_vivid_light_f(c1.x, c2.x), blend_vivid_light_f(c1.y, c2.y), blend_vivid_light_f(c1.z, c2.z)) + (1.0-opacity)*c2;
}
float blend_pin_light_f( float c1, float c2) {
	return (2.0 * c1 - 1.0 > c2) ? 2.0 * c1 - 1.0 : ((c1 < 0.5 * c2) ? 2.0 * c1 : c2);
}
float3 blend_pin_light(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*tofloat3(blend_pin_light_f(c1.x, c2.x), blend_pin_light_f(c1.y, c2.y), blend_pin_light_f(c1.z, c2.z)) + (1.0-opacity)*c2;
}
float blend_hard_lerp_f(float c1, float c2) {
	return floor(c1 + c2);
}
float3 blend_hard_lerp(float2 uv, float3 c1, float3 c2, float opacity) {
		return opacity*tofloat3(blend_hard_lerp_f(c1.x, c2.x), blend_hard_lerp_f(c1.y, c2.y), blend_hard_lerp_f(c1.z, c2.z)) + (1.0-opacity)*c2;
}
float blend_exclusion_f(float c1, float c2) {
	return c1 + c2 - 2.0 * c1 * c2;
}
float3 blend_exclusion(float2 uv, float3 c1, float3 c2, float opacity) {
	return opacity*tofloat3(blend_exclusion_f(c1.x, c2.x), blend_exclusion_f(c1.y, c2.y), blend_exclusion_f(c1.z, c2.z)) + (1.0-opacity)*c2;
}
uniform sampler2D texture_1;
static const float texture_1_size = 1024.0;
const float pack_size = 256.0;
float2 pack_1x32_to_2x16(float s) {
	return tofloat2(s - mod(s, 1.0/pack_size), mod(s, 1.0/pack_size)*pack_size);
}
float pack_2x16_to_1x32(float2 s) {
	return s.x + s.y/pack_size;
}
float4 pack_2x32_to_4x16(float2 s) {
	return tofloat4(s.xy - tofloat2(mod(s.x, 1.0/pack_size), mod(s.y, 1.0/pack_size)) , tofloat2(mod(s.x, 1.0/pack_size), mod(s.y, 1.0/pack_size))*pack_size);
}
float2 pack_4x16_to_2x32(float4 s) {
	return s.rg + s.ba/pack_size;
}
static const float4 p_o814313_albedo_color = tofloat4(1.000000000, 1.000000000, 1.000000000, 1.000000000);
static const float p_o814313_metallic = 0.000000000;
static const float p_o814313_roughness = 1.000000000;
static const float p_o814313_emission_energy = 1000.000000000;
static const float p_o814313_normal = 7.050000000;
static const float p_o814313_ao = 1.000000000;
static const float p_o814313_depth_scale = 0.500000000;
static const float p_o1157390_gradient_0_pos = 0.000000000;
static const float4 p_o1157390_gradient_0_col = tofloat4(1.000000000, 1.000000000, 1.000000000, 1.000000000);
static const float p_o1157390_gradient_1_pos = 1.000000000;
static const float4 p_o1157390_gradient_1_col = tofloat4(0.000000000, 0.000000000, 0.000000000, 1.000000000);
float4 o1157390_gradient_gradient_fct(float x) {
  if (x < p_o1157390_gradient_0_pos) {
    return p_o1157390_gradient_0_col;
  } else if (x < p_o1157390_gradient_1_pos) {
    return lerp(p_o1157390_gradient_0_col, p_o1157390_gradient_1_col, ((x-p_o1157390_gradient_0_pos)/(p_o1157390_gradient_1_pos-p_o1157390_gradient_0_pos)));
  }
  return p_o1157390_gradient_1_col;
}
static const float seed_o869034 = 0.000000000;
static const float p_o869034_iterations = 4.000000000;
static const float p_o869034_min_size = 0.310000000;
static const float p_o869034_randomness = 0.000000000;
static const float p_o869034_mortar = 0.055000000;
static const float p_o869034_bevel = 0.081000000;
static const float p_o869034_round = 0.140000000;
static const float p_o869034_corner = 0.250000000;
float o814313_input_depth_tex(float2 uv, float _seed_variation_) {
float4 o869034_0_rect = bricks_uneven((uv), int(p_o869034_iterations), p_o869034_min_size, p_o869034_randomness, float((seed_o869034+frac(_seed_variation_))));
float4 o869034_0 = brick((uv), o869034_0_rect.xy, o869034_0_rect.zw, p_o869034_mortar*1.0, p_o869034_round*1.0, max(0.00001, p_o869034_bevel*1.0), min(1.0 / 6.0, p_o869034_min_size) );
float o869034_0_2_f = o869034_0.x;
float4 o1157390_0_1_rgba = o1157390_gradient_gradient_fct(o869034_0_2_f);
return (dot((o1157390_0_1_rgba).rgb, tofloat3(1.0))/3.0);
}
static const float p_o898879_gradient_0_pos = 0.000000000;
static const float4 p_o898879_gradient_0_col = tofloat4(1.000000000, 1.000000000, 1.000000000, 1.000000000);
static const float p_o898879_gradient_1_pos = 1.000000000;
static const float4 p_o898879_gradient_1_col = tofloat4(0.000000000, 0.716094971, 0.964843750, 1.000000000);
float4 o898879_gradient_gradient_fct(float x) {
  if (x < p_o898879_gradient_0_pos) {
    return p_o898879_gradient_0_col;
  } else if (x < p_o898879_gradient_1_pos) {
    return lerp(p_o898879_gradient_0_col, p_o898879_gradient_1_col, ((x-p_o898879_gradient_0_pos)/(p_o898879_gradient_1_pos-p_o898879_gradient_0_pos)));
  }
  return p_o898879_gradient_1_col;
}
static const float p_o1974399_amount1 = 0.500000000;
static const float p_o1962455_gradient_0_pos = 0.135858709;
static const float4 p_o1962455_gradient_0_col = tofloat4(0.789062023, 0.748992980, 0.748992980, 1.000000000);
static const float p_o1962455_gradient_1_pos = 0.476767800;
static const float4 p_o1962455_gradient_1_col = tofloat4(0.144530997, 0.137191996, 0.137191996, 1.000000000);
float4 o1962455_gradient_gradient_fct(float x) {
  if (x < p_o1962455_gradient_0_pos) {
    return p_o1962455_gradient_0_col;
  } else if (x < p_o1962455_gradient_1_pos) {
    return lerp(p_o1962455_gradient_0_col, p_o1962455_gradient_1_col, ((x-p_o1962455_gradient_0_pos)/(p_o1962455_gradient_1_pos-p_o1962455_gradient_0_pos)));
  }
  return p_o1962455_gradient_1_col;
}
static const float seed_o1954842 = 0.039562000;
static const float p_o1954842_scale_x = 2.000000000;
static const float p_o1954842_scale_y = 2.000000000;
static const float p_o1954842_iterations = 2.000000000;
static const float p_o1954842_persistence = 0.500000000;
static const float p_o1954842_frequency = 2.000000000;
static const float p_o1954842_offset = 0.000000000;
static const float p_o1887002_gradient_0_pos = 0.371092640;
static const float4 p_o1887002_gradient_0_col = tofloat4(0.789062500, 0.748992920, 0.748992920, 1.000000000);
static const float p_o1887002_gradient_1_pos = 0.691133256;
static const float4 p_o1887002_gradient_1_col = tofloat4(0.144531250, 0.137191772, 0.137191772, 1.000000000);
float4 o1887002_gradient_gradient_fct(float x) {
  if (x < p_o1887002_gradient_0_pos) {
    return p_o1887002_gradient_0_col;
  } else if (x < p_o1887002_gradient_1_pos) {
    return lerp(p_o1887002_gradient_0_col, p_o1887002_gradient_1_col, ((x-p_o1887002_gradient_0_pos)/(p_o1887002_gradient_1_pos-p_o1887002_gradient_0_pos)));
  }
  return p_o1887002_gradient_1_col;
}
static const float p_o1871668_translate_x = 0.000000000;
static const float p_o1871668_translate_y = 0.000000000;
static const float p_o1871668_rotate = 0.000000000;
static const float p_o1871668_scale_x = 1.000000000;
static const float p_o1871668_scale_y = 1.000000000;
static const float p_o1871663_translate_x = 0.000000000;
static const float p_o1871663_translate_y = 0.000000000;
static const float p_o1871663_rotate = 0.000000000;
static const float p_o1871663_scale_x = 1.000000000;
static const float p_o1871663_scale_y = 1.000000000;
static const float seed_o1871664 = 55134.000000000;
static const float p_o1871664_scale_x = 8.000000000;
static const float p_o1871664_scale_y = 8.000000000;
static const float p_o1871664_iterations = 10.000000000;
static const float p_o1871664_persistence = 0.350000000;
static const float p_o1031703_amount = 2.000000000;
float3 o1031708_input_source(float2 uv, float _seed_variation_) {
float4 o1031697_0 = textureLod(texture_1, uv, 0.0);
return ((o1031697_0).rgb);
}
float o1031703_input_in(float2 uv, float _seed_variation_) {
float o1031708_0_1_f = pack_2x16_to_1x32(o1031708_input_source((uv), _seed_variation_).xy);
return o1031708_0_1_f;
}
float3 nm_o1031703(float2 uv, float amount, float size, float _seed_variation_) {
	float3 e = tofloat3(1.0/size, -1.0/size, 0);
	float2 rv;
	if (2 == 0) {
		rv = tofloat2(1.0, -1.0)*o1031703_input_in(uv+e.xy, _seed_variation_);
		rv += tofloat2(-1.0, 1.0)*o1031703_input_in(uv-e.xy, _seed_variation_);
		rv += tofloat2(1.0, 1.0)*o1031703_input_in(uv+e.xx, _seed_variation_);
		rv += tofloat2(-1.0, -1.0)*o1031703_input_in(uv-e.xx, _seed_variation_);
		rv += tofloat2(2.0, 0.0)*o1031703_input_in(uv+e.xz, _seed_variation_);
		rv += tofloat2(-2.0, 0.0)*o1031703_input_in(uv-e.xz, _seed_variation_);
		rv += tofloat2(0.0, 2.0)*o1031703_input_in(uv+e.zx, _seed_variation_);
		rv += tofloat2(0.0, -2.0)*o1031703_input_in(uv-e.zx, _seed_variation_);
		rv *= size*amount/128.0;
	} else if (2 == 1) {
		rv = tofloat2(3.0, -3.0)*o1031703_input_in(uv+e.xy, _seed_variation_);
		rv += tofloat2(-3.0, 3.0)*o1031703_input_in(uv-e.xy, _seed_variation_);
		rv += tofloat2(3.0, 3.0)*o1031703_input_in(uv+e.xx, _seed_variation_);
		rv += tofloat2(-3.0, -3.0)*o1031703_input_in(uv-e.xx, _seed_variation_);
		rv += tofloat2(10.0, 0.0)*o1031703_input_in(uv+e.xz, _seed_variation_);
		rv += tofloat2(-10.0, 0.0)*o1031703_input_in(uv-e.xz, _seed_variation_);
		rv += tofloat2(0.0, 10.0)*o1031703_input_in(uv+e.zx, _seed_variation_);
		rv += tofloat2(0.0, -10.0)*o1031703_input_in(uv-e.zx, _seed_variation_);
		rv *= size*amount/512.0;
	} else if (2 == 2) {
		rv = tofloat2(2.0, 0.0)*o1031703_input_in(uv+e.xz, _seed_variation_);
		rv += tofloat2(-2.0, 0.0)*o1031703_input_in(uv-e.xz, _seed_variation_);
		rv += tofloat2(0.0, 2.0)*o1031703_input_in(uv+e.zx, _seed_variation_);
		rv += tofloat2(0.0, -2.0)*o1031703_input_in(uv-e.zx, _seed_variation_);
		rv *= size*amount/64.0;
	} else {
		rv = tofloat2(1.0, 0.0)*o1031703_input_in(uv+e.xz, _seed_variation_);
		rv += tofloat2(0.0, 1.0)*o1031703_input_in(uv+e.zx, _seed_variation_);
		rv += tofloat2(-1.0, -1.0)*o1031703_input_in(uv, _seed_variation_);
		rv *= size*amount/20.0;
	}
	return tofloat3(0.5)+0.5*normalize(tofloat3(rv, -1.0));
}
		
		void surf (Input IN, inout SurfaceOutputStandard o) {
	  		float _seed_variation_ = 0.0;
			float2 uv = IN.uv_MainTex;
float4 o869034_0_rect = bricks_uneven((uv), int(p_o869034_iterations), p_o869034_min_size, p_o869034_randomness, float((seed_o869034+frac(_seed_variation_))));
float4 o869034_0 = brick((uv), o869034_0_rect.xy, o869034_0_rect.zw, p_o869034_mortar*1.0, p_o869034_round*1.0, max(0.00001, p_o869034_bevel*1.0), min(1.0 / 6.0, p_o869034_min_size) );
float o869034_0_2_f = o869034_0.x;
float4 o898879_0_1_rgba = o898879_gradient_gradient_fct(o869034_0_2_f);
float o1954842_0_1_f = wavelet_noise((uv), tofloat2(p_o1954842_scale_x, p_o1954842_scale_y), int(p_o1954842_iterations), p_o1954842_persistence, (seed_o1954842+frac(_seed_variation_)), p_o1954842_frequency, p_o1954842_offset, 1);
float4 o1962455_0_1_rgba = o1962455_gradient_gradient_fct(o1954842_0_1_f);
float o1871664_0_1_f = perlin((uv), tofloat2(p_o1871664_scale_x, p_o1871664_scale_y), int(p_o1871664_iterations), p_o1871664_persistence, (seed_o1871664+frac(_seed_variation_)));
float o1871664_0_3_f = perlin((transform((uv), tofloat2(p_o1871663_translate_x*(2.0*o1871664_0_1_f-1.0), p_o1871663_translate_y*(2.0*o1871664_0_1_f-1.0)), p_o1871663_rotate*0.01745329251*(2.0*1.0-1.0), tofloat2(p_o1871663_scale_x*(2.0*1.0-1.0), p_o1871663_scale_y*(2.0*1.0-1.0)), true)), tofloat2(p_o1871664_scale_x, p_o1871664_scale_y), int(p_o1871664_iterations), p_o1871664_persistence, (seed_o1871664+frac(_seed_variation_)));
float4 o1871663_0_1_rgba = tofloat4(tofloat3(o1871664_0_3_f), 1.0);
float o1871664_0_5_f = perlin((transform((uv), tofloat2(p_o1871668_translate_x*(2.0*(dot((o1871663_0_1_rgba).rgb, tofloat3(1.0))/3.0)-1.0), p_o1871668_translate_y*(2.0*(dot((o1871663_0_1_rgba).rgb, tofloat3(1.0))/3.0)-1.0)), p_o1871668_rotate*0.01745329251*(2.0*1.0-1.0), tofloat2(p_o1871668_scale_x*(2.0*1.0-1.0), p_o1871668_scale_y*(2.0*1.0-1.0)), true)), tofloat2(p_o1871664_scale_x, p_o1871664_scale_y), int(p_o1871664_iterations), p_o1871664_persistence, (seed_o1871664+frac(_seed_variation_)));
float4 o1871668_0_1_rgba = tofloat4(tofloat3(o1871664_0_5_f), 1.0);
float4 o1887002_0_1_rgba = o1887002_gradient_gradient_fct((dot((o1871668_0_1_rgba).rgb, tofloat3(1.0))/3.0));
float4 o1974399_0_b = o1962455_0_1_rgba;
float4 o1974399_0_l;
float o1974399_0_a;

o1974399_0_l = o1887002_0_1_rgba;
o1974399_0_a = p_o1974399_amount1*1.0;
o1974399_0_b = tofloat4(blend_normal((uv), o1974399_0_l.rgb, o1974399_0_b.rgb, o1974399_0_a*o1974399_0_l.a), min(1.0, o1974399_0_b.a+o1974399_0_a*o1974399_0_l.a));

float4 o1974399_0_2_rgba = o1974399_0_b;
float3 o1031703_0_1_rgb = nm_o1031703((uv), p_o1031703_amount, 1024.000000000, _seed_variation_);

			o.Albedo = ((o898879_0_1_rgba).rgb).rgb*p_o814313_albedo_color.rgb;
			o.Metallic = 1.0*p_o814313_metallic;
			o.Smoothness = 1.0-(dot((o1974399_0_2_rgba).rgb, tofloat3(1.0))/3.0)*p_o814313_roughness;
			o.Alpha = 1.0;
			o.Normal = o1031703_0_1_rgb*tofloat3(-1.0, 1.0, -1.0)+tofloat3(1.0, 0.0, 1.0);

		}
		ENDCG
	}
	FallBack "Diffuse"
}



