Shader "Ac/RemixGear"
{
    Properties
    {
        _FirstPerson("View model", Float) = 0
        _BaseColor("Tint", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+461" }
        Cull Back
        Pass
        {
            Name "Enamel"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex GearVert
            #pragma fragment GearFrag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "CloseCoverage.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _FirstPerson;
            CBUFFER_END
            struct Input { float3 pos : POSITION; half3 normal : NORMAL; half4 color : COLOR; };
            struct Vary {
                float4 clip : SV_POSITION;
                float3 n : TEXCOORD0;
                float3 world : TEXCOORD1;
                float3 local : TEXCOORD2;
                half4 color : COLOR;
            };
            Vary GearVert(Input v) {
                Vary o;
                o.world=TransformObjectToWorld(v.pos);
                o.clip=TransformWorldToHClip(o.world);
                // Preserve relative depth for the animated hands and scope while
                // keeping walls from cutting through a first-person view model.
                o.clip.z=lerp(o.clip.z,UNITY_NEAR_CLIP_VALUE*o.clip.w,_FirstPerson*.78);
                o.n=TransformObjectToWorldNormal(v.normal);
                o.local=v.pos; o.color=v.color;
                return o;
            }
            half4 GearFrag(Vary i) : SV_Target {
                CloseCoverage(i.clip.xy, _BaseColor.a);
                half3 c=i.color.rgb;
                half finish=i.color.a;
                if(finish<.05h) return half4(c,1);
                half3 n=normalize(i.n);
                half3 v=GetWorldSpaceNormalizeViewDir(i.world);
                half3 nView=mul((float3x3)UNITY_MATRIX_V,n);
                half3 reflection=mul((float3x3)UNITY_MATRIX_V,reflect(-v,n));
                Light light=GetMainLight();
                half studio=dot(nView,normalize(half3(-.43,.78,.47)));
                half sun=saturate(dot(n,light.direction));
                half fresnel=pow(saturate(1-dot(v,n)),3);
                half metal=step(.64h,finish)*(1-step(.93h,finish));
                half gloss=step(.35h,finish);
                half3 key=lerp(half3(.44,.48,.62),half3(1.04,1.07,1.14),saturate(studio*.75+.38));
                half3 lighting=key+light.color*(.10*sun)+half3(.15,.06,.024)*saturate(-nView.y+.1);
                half glint=dot(reflection,normalize(half3(-.7,.42,.56)));
                half strip=smoothstep(.955,1,glint)*.5+smoothstep(.82,1,glint)*.15;
                half bounce=pow(saturate(dot(reflection,normalize(half3(.31,.87,-.37)))),18);
                half edge=pow(saturate(dot(reflection,normalize(half3(.85,-.22,.47)))),24);
                half3 spec=(strip*half3(.92,.96,1)+bounce*half3(.45,.64,1)+edge*half3(.82,.48,.27));
                spec+=fresnel*(.16+.28*saturate(nView.y));
                half3 lit=c*lighting+spec*(.055+.26*gloss+.52*metal);
                // Long milled reflections break up the broad faces of the castings.
                half band=saturate(1-abs(reflection.y-.35)*3.5);
                lit+=half3(.08,.1,.14)*band*metal;
                float3 cell=floor(i.local*1650);
                float grain=frac(52.982*frac(dot(cell,float3(.0671,.00584,.0347))))-.5;
                lit+=grain*lerp(.048h,.014h,gloss);
                return half4(saturate(lit),1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
