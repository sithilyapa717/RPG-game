// All the fires of the game. The model holds the shape of each flame, this moves it: tongues sway and stretch, sparks and smoke rise and go out, coals glow and dim.
// Keep Moved in Fires.cs the same, the tests use that one.
Shader "Aldermere/Fire"
{
    Properties
    {
        [MainTexture] _BaseMap("Palette", 2D) = "white" {}
        _Bright("Brightness", Range(0.5,3)) = 1.35
        _Speed("Speed", Range(0,3)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" "IgnoreProjector"="True" }
        HLSLINCLUDE
        #pragma target 3.5
        #pragma multi_compile_instancing
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; float _Bright, _Speed;
        CBUFFER_END
        struct A { float4 at : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float4 from : TEXCOORD1; float4 how : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct V { float4 at : SV_POSITION; float3 n : TEXCOORD0; float2 uv : TEXCOORD1; float4 more : TEXCOORD2; /* fog, kind, glow */ UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
        // Two fires of the same model do not move alike.
        float Own() { float3 o = TransformObjectToWorld(float3(0, 0, 0)); return frac(dot(o.xz, float2(.3719, .7331))); }
        float3 Moved(float3 at, float4 from, float4 how, float time)
        {
            float start = from.w * 6.2832; float3 root = from.xyz, q = at - root;
            if (how.w < .5)
            {
                float h = how.x, beat = time * 6.1 + start; q.y *= 1 + h * (.13 * sin(beat) + .08 * sin(beat * 1.73 + 1.9) - .04);
                q.x += sin(beat * .9 - h * 4.2) * how.y * .34 * h; q.z += sin(beat * 1.31 - h * 5 + 2.1) * how.y * .26 * h; return root + q;
            }
            if (how.w > 2.5) return at;
            float life = frac(time * how.x + from.w);
            if (how.w < 1.5) { root += float3(sin(life * 9 + from.w * 40) * .13 * how.z * life, how.z * life, cos(life * 7 + from.w * 23) * .13 * how.z * life); return root + q * (saturate(life * 8) * (1 - life)); }
            root += float3(sin(life * 3 + from.w * 31) * .12 * how.z * life, how.z * life, cos(life * 2.4 + from.w * 17) * .1 * how.z * life); return root + q * (sin(life * 3.1416) * (.55 + .9 * life));
        }
        V Vert(A i)
        {
            V o = (V)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            float time = (_Time.y + Own() * 37) * _Speed; float3 world = TransformObjectToWorld(Moved(i.at.xyz, i.from, i.how, time)); o.at = TransformWorldToHClip(world); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv;
            float glow = i.how.w > 2.5 ? .72 + .34 * sin(time * 1.7 + i.from.w * 6.2832) : 1; o.more = float4(ComputeFogFactor(o.at.z), i.how.w, glow, 0); return o;
        }
        ENDHLSL
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Back ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            half4 Frag(V i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 n = normalize(i.n); half3 colour = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                // Every face keeps its own shade, so that flames look carved like the rest of the world and not like flat stickers.
                half3 c = colour * (_Bright * i.more.z * (.9 + .1 * n.y + .12 * n.x));
                if (i.more.y > 1.5 && i.more.y < 2.5) c = colour * (SampleSH(n) + GetMainLight().color * saturate(dot(n, GetMainLight().direction)) * .6);
                return half4(MixFog(c, i.more.x), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Depth
            half Depth(V i) : SV_Target { return i.at.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormalsOnly" }
            ZWrite On Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Normals
            half4 Normals(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
