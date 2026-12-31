Shader "Ac/RemixInk"
{
    Properties
    {
        _SquadRim("Team edge", Color) = (0,0,0,0)
        [MainColor] _BaseColor("Tint", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Cull Back
        ZWrite On

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _SquadRim;
        CBUFFER_END
        #include "CloseCoverage.hlsl"
        #include "RemixFlash.hlsl"
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex SheepVertex
            #pragma fragment SheepFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "RemixSurface.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half4 color : COLOR;
                half fogFactor : TEXCOORD2;
                float3 local : TEXCOORD4;
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    float4 screenShadowCoord : TEXCOORD3;
                #endif
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings SheepVertex(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                float3 local=input.positionOS.xyz;
                if(round(input.color.a*255)==28) {
                    float breeze=sin(local.x*1.4+local.z*1.7+_Time.y*2.47);
                    local.xz+=float2(.126,.042)*local.y*(.4+breeze);
                }
                VertexPositionInputs position = GetVertexPositionInputs(local);
                output.positionCS = position.positionCS;
                output.positionWS = position.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.local = input.positionOS.xyz;
                output.color = input.color;
                output.fogFactor = ComputeFogFactor(position.positionCS.z);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    output.screenShadowCoord = ComputeScreenPos(position.positionCS);
                #endif
                return output;
            }
            half4 SheepFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                CloseCoverage(input.positionCS.xy, _BaseColor.a);
                half3 albedo=input.color.rgb*_BaseColor.rgb;
                if(input.color.a<.01) return half4(MixFog(albedo,input.fogFactor),1);
                half3 normalWS = NormalizeNormalPerPixel(input.normalWS);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    float4 shadowCoord = input.screenShadowCoord;
                #else
                    float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                #endif
                Light mainLight = GetMainLight(shadowCoord, input.positionWS, half4(1, 1, 1, 1));
                half3 n=normalWS;
                half3 eye=GetWorldSpaceNormalizeViewDir(input.positionWS);
                half ndl=dot(n,mainLight.direction);
                half sun=mainLight.shadowAttenuation*mainLight.distanceAttenuation;
                half hemi=saturate(n.y*.53+.47);
                half band=smoothstep(-.16,.27,ndl)*.155+smoothstep(.38,.9,ndl)*.108;
                half3 key=mainLight.color*sun;
                half3 floorTint=lerp(half3(.77,.76,.87),half3(1.02,1.025,1.05),hemi);
                half3 lighting=max(half3(.31,.31,.38),SampleSH(n))*floorTint+
                    key*(.037+.128*saturate(ndl+.04)+band);
                half grazing=saturate(1-dot(n,eye));
                half rim=grazing*grazing*grazing*saturate(n.y+.56);
                half code=round(input.color.a*255);
                bool fur=code==212, metal=code==173, cloth=code==145, glaze=code==104, skin=code==84;
                half3 viewN=mul((float3x3)UNITY_MATRIX_V,n);
                half3 lit=albedo*lighting;
                half3 stud=half3(.64,.81,1)*saturate(viewN.y*.81-viewN.x*.45+.24);
                lit+=rim*(mainLight.color*.071+.062*stud);
                // Grazing fibres and grazing metals catch different colours.
                // Object-space detail follows a moving or recoiling puppet.
                if(fur || cloth) {
                    float3 p=input.local*(fur?73:165);
                    half visible=1-smoothstep(.47,2.72,length(fwidth(p)));
                    half fleece=sin(p.x+sin(p.z))*cos(p.y-sin(p.z*1.94));
                    half weave=sin(p.y+p.x+p.z)*cos(p.y-p.x-p.z);
                    lit+=albedo*visible*(fur?fleece*.036:weave*.069);
                    lit+=albedo*half3(1,.89,.76)*(fur?.185:.074)*grazing*grazing;
                    lit+=stud*rim*(fur?.072:.037);
                }
                if(metal || glaze) {
                    half3 refl=mul((float3x3)UNITY_MATRIX_V,reflect(-eye,n));
                    half sky=smoothstep(.02,.57,refl.y);
                    half strip=1-smoothstep(.012,.13,abs(refl.y-refl.x*.19-.37));
                    half3 reflected=lerp(half3(.082,.061,.083),half3(.57,.73,.95),sky);
                    half light=pow(saturate(dot(refl,half3(-.501,.652,.568))),glaze?58:28);
                    half kick=pow(saturate(dot(refl,half3(.814,-.238,.53))),20);
                    lit*=metal?.91:.976;
                    lit+=reflected*(metal?.231:.065)*(.52+.48*albedo);
                    lit+=half3(.88,.95,1)*(strip*(metal?.14:.045)+light*(metal?.52:.34));
                    lit+=half3(.99,.73,.39)*kick*(metal?.36:.079)+stud*rim*(metal?.30:.155);
                    // Keep edges visible on a sunlit silver or gold plate.
                    half3 peak=max(lit-.81,0);
                    lit=min(lit,.81)+peak/(1+peak*4.1);
                }
                if(skin) {
                    half warmth=smoothstep(-.64,.09,ndl)*(1-smoothstep(.13,.75,ndl));
                    lit+=half3(.118,.039,.013)*warmth*albedo+
                        half3(1,.76,.62)*.107*pow(saturate(dot(viewN,half3(-.41,.63,.655))),23);
                }
                if(code>=12 && code<=27)
                    lit=SurfaceLight(code,input.positionWS,n,eye,albedo,lit);
                if(code>=29 && code<=33)
                    lit=CourtLight(code,input.positionWS,n,lit);
                lit+=FlashLighting(input.positionWS,n,albedo,metal?1:0);
                // An ordinary depth-tested rim on the visible silhouette only.
                half3 col=lerp(lit,_SquadRim.rgb,_SquadRim.a*smoothstep(.48,.9,grazing));
                return half4(MixFog(col, input.fogFactor), 1);
            }
            ENDHLSL
        }

        // Keep world shadows stable when a nearby actor fades for one camera.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZTest LEqual
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            // Shadows.hlsl uses LerpWhiteTo from CommonMaterial in URP 14.
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex DepthOnlyVertex
            #pragma fragment InkDepth
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            half InkDepth(Varyings input) : SV_TARGET
            {
                CloseCoverage(input.positionCS.xy, _BaseColor.a);
                return DepthOnlyFragment(input);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
