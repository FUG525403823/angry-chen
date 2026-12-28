Shader "Ac/RemixCut"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" }
        Pass
        {
            Name "Swept blade"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex SlashVertex
            #pragma fragment SlashPixel
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Vary { float4 clip : SV_POSITION; half4 color : COLOR; };
            Vary SlashVertex(float3 p : POSITION, half4 color : COLOR)
            {
                Vary o;
                o.clip=TransformObjectToHClip(p);
                o.color=color;
                return o;
            }
            half4 SlashPixel(Vary i) : SV_Target { return i.color; }
            ENDHLSL
        }
    }
    FallBack Off
}
