Shader "Ac/RemixSky"
{
    Properties
    {
        _Top("Zenith", Color) = (.06,.48,.92,1)
        _Low("Horizon", Color) = (.79,.96,1,1)
        _Sun("Sun", Color) = (1, .93, .55,1)
        _Stars("Stars", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Top, _Low, _Sun;
            half _Stars;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; float3 ray : TEXCOORD0; };
            Varyings vert(float4 pos : POSITION)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(pos.xyz);
                o.ray = pos.xyz;
                return o;
            }
            half4 frag(Varyings v) : SV_Target
            {
                float3 d = normalize(v.ray);
                float elevation = saturate(d.y*1.72);
                half3 sky = lerp(_Low.rgb, _Top.rgb, pow(elevation,.68));
                float sun = dot(d, normalize(float3(-.46,.39,.83)));
                sky += _Sun.rgb * pow(saturate(sun),34) * .28;
                sky = lerp(sky, _Sun.rgb, smoothstep(.9952,.9955,sun));
                if (_Stars > .01)
                {
                    float3 p = d*83;
                    float seed = frac(sin(dot(floor(p),float3(113.5,93.4,72.9)))*2611);
                    float star = saturate(1-length(frac(p)-.5)*5) * step(.89,seed);
                    sky += star * _Stars;
                }
                return half4(sky,1);
            }
            ENDHLSL
        }
    }
}
