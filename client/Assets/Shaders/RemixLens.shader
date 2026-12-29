Shader "Ac/RemixLens"
{
    Properties
    {
        _FirstPerson("View model", Float) = 0
        _BaseColor("Tint", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" }
        Pass
        {
            Name "Coated glass"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex GlassVert
            #pragma fragment GlassFrag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "CloseCoverage.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _FirstPerson;
            CBUFFER_END
            struct Vary
            {
                float4 clip : SV_POSITION;
                float2 p : TEXCOORD0;
                float3 eye : TEXCOORD1;
            };
            Vary GlassVert(float3 p : POSITION)
            {
                Vary o;
                float3 w=TransformObjectToWorld(p);
                o.clip=TransformWorldToHClip(w);
                o.clip.z=lerp(o.clip.z,UNITY_NEAR_CLIP_VALUE*o.clip.w,_FirstPerson*.78);
                o.p=p.xy/float2(.028,.023);
                o.eye=TransformWorldToObject(GetCameraPositionWS());
                return o;
            }
            half4 GlassFrag(Vary i) : SV_Target
            {
                CloseCoverage(i.clip.xy, _BaseColor.a);
                float2 p=i.p;
                float3 eye=normalize(i.eye);
                float rim=smoothstep(.61,1.14,length(p));
                float sliver=p.x*.84-p.y*.44+eye.x*.59+.7;
                float haze=smoothstep(.5,1.1,abs(eye.x)*1.26+abs(eye.y));
                float surface=.049+.15*rim+.21*haze;
                surface+=.16*(1-smoothstep(0,.13,abs(sliver)))+.13*(1-smoothstep(0,.023,abs(sliver-.165)));
                half3 c=lerp(half3(.09,.62,.88),half3(.42,1,.81),saturate(p.y+rim));
                // A fine perimeter ring leaves the centre optically clear.
                float2 u=p*float2(1.215,1);
                float ring=1-smoothstep(.014,.047,abs(length(u)-.48));
                ring*=smoothstep(.06,.16,min(abs(u.x),abs(u.y)));
                ring*=1-smoothstep(.06,.19,length(eye.xy));
                return half4(lerp(c,half3(.94,.99,.56),ring),saturate(surface+ring*.65));
            }
            ENDHLSL
        }
    }
    FallBack Off
}
