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
            #include "RemixFlash.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _FirstPerson;
            CBUFFER_END
            float _RemixMagazine;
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
                // The red channel is the starting fraction of a magazine
                // segment. The bench and other players see a neutral readout.
                if(abs(finish-224.0/255.0)<.004) {
                    half amount=lerp(1.0,_RemixMagazine,_FirstPerson);
                    half on=step(c.r+.001,amount);
                    half3 lamp=amount<=.25?half3(1,.42,.11):half3(.21,1,.86);
                    if(amount<=.001) return half4(.92,.12,.06,1);
                    return half4(lerp(half3(.08,.14,.18),lamp,on),1);
                }
                half3 n=normalize(i.n);
                half3 v=GetWorldSpaceNormalizeViewDir(i.world);
                if(abs(finish-236.0/255.0)<.004) {
                    // Concave ocular with a cool coating and a reflected strip
                    // of sky. Crosshairs remain independent physical geometry.
                    float2 q=(i.local.xy-float2(0,.106))/.029;
                    half radius=dot(q,q);
                    half2 axis=mul((float3x3)UNITY_MATRIX_V,n).xy;
                    float stripe=q.y-.43*q.x+axis.y*.88-axis.x*.38;
                    half shine=(1-smoothstep(.0,.25,abs(stripe-.54)))*.46;
                    half core=1-smoothstep(.12,.95,radius);
                    half3 glass=lerp(half3(.052,.089,.184),half3(.105,.415,.61),core);
                    glass+=half3(.068,.072,.19)*saturate(.74-q.y);
                    glass+=half3(.4,.81,1)*shine+smoothstep(.82,.97,radius)*half3(.12,.22,.21);
                    return half4(glass,1);
                }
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
                // Brush marks run with the receiver. Fade at distance instead
                // of letting subpixel scratches scintillate on a moving rig.
                float3 p=i.local*float3(1360,1360,91);
                float lod=1-smoothstep(.42,2.2,length(fwidth(p)));
                float grain=frac(52.982*frac(dot(floor(p),float3(.0671,.00584,.0347))))-.5;
                half ribbon=(1-smoothstep(.001,.027,abs(reflection.y-.55)))*metal;
                lit+=lod*grain*lerp(.058h,.016h,gloss)+metal*lod*grain*.063;
                lit+=half3(.092,.132,.198)*ribbon;
                lit+=FlashLighting(i.world,n,c,metal);
                return half4(saturate(lit),1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
