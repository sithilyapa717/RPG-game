// Window glass. From far off it looks like the lit pane it always was. Close by it clears, so that you look into the room behind it.
Shader "Aldermere/Window Glass"
{
    Properties
    {
        [MainTexture] _BaseMap("Palette", 2D) = "white" {}
        _EmissionMap("Night palette", 2D) = "white" {}
        [HDR] _EmissionColor("Light behind the glass", Color) = (0,0,0,0)
        _Near("Clear within (m)", Float) = 9
        _Far("Closed beyond (m)", Float) = 19
        _Clear("What stays when clear", Range(0,1)) = .14
        _Smoothness("Smoothness", Range(0,1)) = .08
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-10" "IgnoreProjector"="True" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_EmissionMap); SAMPLER(sampler_EmissionMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST; float4 _EmissionColor; float _Near, _Far, _Clear, _Smoothness;
            CBUFFER_END
            struct A { float4 at : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 at : SV_POSITION; float3 n : TEXCOORD0; float2 uv : TEXCOORD1; float3 world : TEXCOORD2; float fog : TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID };
            V Vert(A i)
            {
                V o = (V)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o);
                o.world = TransformObjectToWorld(i.at.xyz); o.at = TransformWorldToHClip(o.world); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; o.fog = ComputeFogFactor(o.at.z); return o;
            }
            half4 Frag(V i, bool front : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float3 n = normalize(i.n) * (front ? 1 : -1); float3 eye = GetWorldSpaceNormalizeViewDir(i.world);
                half3 colour = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb; half3 shine = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, i.uv).rgb * _EmissionColor.rgb;
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.world));
                half3 lit = colour * (SampleSH(n) + sun.color * (sun.shadowAttenuation * sun.distanceAttenuation * saturate(dot(n, sun.direction)))) * .96;
                float off = distance(i.world, _WorldSpaceCameraPos), closed = smoothstep(_Near, _Far, off), night = saturate(dot(_EmissionColor.rgb, .3));
                // Glass seen at a slant mirrors more than glass you stand in front of.
                float slant = pow(1 - saturate(abs(dot(n, eye))), 3) * .3; float solid = lerp(saturate(_Clear + slant + night * .1), 1, closed), glow = lerp(.09, 1, closed);
                half3 c = lit * solid + shine * glow; float fade = saturate(ComputeFogIntensity(i.fog)); c = lerp(unity_FogColor.rgb * solid, c, fade);
                return half4(c, solid);
            }
            ENDHLSL
        }
    }
}
