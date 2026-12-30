Shader "Aldermere/Sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _LandSunDir, _LandMoonDir, _LandZenith, _LandHorizon, _LandGlow; float _LandNight;
            struct A { float4 p : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float3 d : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.p = TransformObjectToHClip(i.p.xyz); o.d = i.p.xyz; return o; }
            float hash(float3 p) { p = frac(p * .3183099 + .1); p *= 17; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float stars(float3 d)
            {
                float3 g = d * 190, c = floor(g); float h = hash(c);
                float3 at = c + .25 + .5 * float3(hash(c + 11), hash(c + 23), hash(c + 37));
                return step(.9955, h) * smoothstep(.34, 0, length(g - at)) * (.35 + .65 * hash(c + 5));
            }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.d), s = _LandSunDir.xyz, m = _LandMoonDir.xyz; float up = saturate(d.y);
                float3 c = lerp(_LandHorizon.rgb, _LandZenith.rgb, pow(up, .55));
                float toward = saturate(dot(normalize(float3(d.x, 0, d.z) + 1e-5), normalize(float3(s.x, 0, s.z) + 1e-5)) * .5 + .5);
                c += _LandGlow.rgb * exp(-abs(d.y) * 6.5) * toward * toward;
                float sd = dot(d, s), md = dot(d, m), above = smoothstep(-.03, .01, d.y);
                c += (smoothstep(.99985, .99992, sd) * 9 + pow(saturate(sd), 900) * .9 + pow(saturate(sd), 24) * .12) * float3(1, .88, .7) * above * (1 - _LandNight * .7);
                float disc = smoothstep(.99982, .99988, md);
                c += stars(d) * _LandNight * _LandNight * smoothstep(0, .16, d.y) * (1 - disc) * 1.4;
                c += (disc * float3(.86, .9, 1) * .9 + pow(saturate(md), 500) * .07) * above * _LandNight;
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
